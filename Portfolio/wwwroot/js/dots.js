// <dot-field value="13.000" dots="13000">: genau so viele Punkte, wie "dots" angibt. Die Zahl
// aus "value" wächst aus dem Raster heraus, sobald das Feld ins Bild kommt. Farben kommen aus
// dem Stylesheet (color und --dot), damit Hell und Dunkel ohne Sonderfall stimmen.

const GROW_MS = 900;
const SAMPLES = 4;          // Abtastpunkte je Raster und Achse, glättet die Ziffernkanten
const SMALL = 0.12;         // Punktradius im Verhältnis zum Rasterabstand
const LARGE = 0.43;
const FONT = '"Instrument Sans"';

const still = window.matchMedia('(prefers-reduced-motion: reduce)');

/** Spalten und Zeilen mit exakt "count" Punkten, deren Verhältnis der Fläche am nächsten kommt. */
function gridFor(count, ratio) {
    let best = [count, 1];
    for (let rows = 1; rows * rows <= count * 4; rows++) {
        if (count % rows) continue;
        const candidate = [count / rows, rows];
        if (Math.abs(Math.log(candidate[0] / rows / ratio)) < Math.abs(Math.log(best[0] / best[1] / ratio))) {
            best = candidate;
        }
    }
    return best;
}

/** Anteil jeder Rasterzelle, den die Ziffern bedecken (0–1). */
function coverage(text, cols, rows) {
    const canvas = document.createElement('canvas');
    canvas.width = cols * SAMPLES;
    canvas.height = rows * SAMPLES;
    const ctx = canvas.getContext('2d', { willReadFrequently: true });
    ctx.font = `700 100px ${FONT}, Arial`;
    ctx.letterSpacing = '-2px';
    const box = ctx.measureText(text);
    const width = box.actualBoundingBoxRight + box.actualBoundingBoxLeft;
    const height = box.actualBoundingBoxAscent + box.actualBoundingBoxDescent;
    const scale = Math.min(canvas.width * 0.96 / width, canvas.height * 0.8 / height);
    ctx.translate((canvas.width - width * scale) / 2, (canvas.height + height * scale) / 2);
    ctx.scale(scale, scale);
    ctx.fillText(text, box.actualBoundingBoxLeft, -box.actualBoundingBoxDescent);

    const { data } = ctx.getImageData(0, 0, canvas.width, canvas.height);
    const cells = new Float32Array(cols * rows);
    for (let y = 0; y < canvas.height; y++) {
        for (let x = 0; x < canvas.width; x++) {
            const cell = Math.floor(y / SAMPLES) * cols + Math.floor(x / SAMPLES);
            cells[cell] += data[(y * canvas.width + x) * 4 + 3];
        }
    }
    return cells.map(sum => sum / (255 * SAMPLES * SAMPLES));
}

class DotField extends HTMLElement {
    static observedAttributes = ['value'];

    #canvas = document.createElement('canvas');
    #grown = still.matches ? 1 : 0;
    #observers = [];
    #cells;
    #size;

    connectedCallback() {
        this.append(this.#canvas);

        const resize = new ResizeObserver(() => this.#layout());
        resize.observe(this);

        const theme = new MutationObserver(() => this.#draw());
        theme.observe(document.documentElement, { attributeFilter: ['data-theme'] });

        const view = new IntersectionObserver(entries => {
            if (!entries.some(entry => entry.isIntersecting)) return;
            view.disconnect();
            this.#grow(performance.now());
        }, { threshold: 0.45 });
        view.observe(this);

        this.#observers = [resize, theme, view];
        document.fonts.load(`700 100px ${FONT}`).then(() => this.#layout(), () => { });
    }

    disconnectedCallback() {
        this.#observers.forEach(observer => observer.disconnect());
    }

    attributeChangedCallback() {
        if (this.isConnected) this.#layout();
    }

    #layout() {
        const { clientWidth: width, clientHeight: height } = this;
        if (!width || !height) return;

        const [cols, rows] = gridFor(Number(this.getAttribute('dots')), width / height);
        const pitch = Math.min(width / cols, height / rows);
        const scale = Math.min(window.devicePixelRatio || 1, 2);
        this.#size = { cols, rows, pitch, scale, left: (width - cols * pitch) / 2, top: (height - rows * pitch) / 2 };
        this.#canvas.width = Math.round(width * scale);
        this.#canvas.height = Math.round(height * scale);
        this.#cells = coverage(this.getAttribute('value'), cols, rows);
        this.#draw();
    }

    #grow(start) {
        const step = now => {
            const t = Math.min(1, Math.max(0, (now - start) / GROW_MS));
            this.#grown = 1 - (1 - t) ** 3;
            this.#draw();
            if (t < 1 && this.isConnected) requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    }

    #draw() {
        if (!this.#cells) return;
        const { cols, rows, pitch, scale, left, top } = this.#size;
        const ctx = this.#canvas.getContext('2d');
        const style = getComputedStyle(this);
        ctx.setTransform(scale, 0, 0, scale, 0, 0);
        ctx.clearRect(0, 0, this.#canvas.width, this.#canvas.height);

        const ink = style.color;
        const grey = style.getPropertyValue('--dot') || ink;

        // Zwei Pfade je Zeile: das Raster in Grau, die Ziffern in Tinte. Ein einziger Pfad mit
        // allen Punkten wäre um ein Vielfaches langsamer und ruckelt auf schwachen Geräten.
        for (let row = 0; row < rows; row++) {
            const field = new Path2D();
            const digits = new Path2D();
            for (let col = 0; col < cols; col++) {
                const part = this.#cells[row * cols + col] * this.#grown;
                const radius = pitch * (SMALL + (LARGE - SMALL) * part);
                const x = left + (col + 0.5) * pitch;
                const y = top + (row + 0.5) * pitch;
                const path = part > 0.05 ? digits : field;
                path.moveTo(x + radius, y);
                path.arc(x, y, radius, 0, 2 * Math.PI);
            }
            ctx.fillStyle = grey;
            ctx.fill(field);
            ctx.fillStyle = ink;
            ctx.fill(digits);
        }
    }
}

customElements.define('dot-field', DotField);
