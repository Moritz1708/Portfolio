// <folding-rule>: der Zollstock im Hero. Vier Glieder bilden ein M, klappen beim Scrollen zu,
// drehen sich dabei auf den Kopf und öffnen sich als W: Moritz, Waldau.
//
// Größe und Ort kommen aus css/shell.css (--L = Abstand zweier Gelenke). Das Skript setzt nur
// Winkel und --p (0 = M, 1 = W) und rechnet deshalb nirgends mit der Fenstergröße. Reine Deko:
// Der Rahmen in HeroSection.razor ist aria-hidden, ohne Skript fehlt nur das Bild.

const LENGTH = 1000;        // Gelenkabstand in SVG-Einheiten
const WIDTH = 232;          // Breite eines Glieds
const R = WIDTH / 2;
const OPEN_ANGLE = 70;      // Neigung der Glieder im aufgeklappten M
const UNFOLD_MS = 1100;
const RAD = Math.PI / 180;

const still = window.matchMedia('(prefers-reduced-motion: reduce)');

// Gilt für alle Instanzen: Blazor ersetzt das Startbild aus index.html durch die echte Seite,
// und das neue Element soll dort weitermachen, wo das alte war.
let born;

/** Eine Reihe Striche an beiden Kanten, als gestrichelte Linie statt als 200 einzelne Pfade. */
function ticks(length, stroke, step) {
    const y = R - length / 2;
    const run = `H${LENGTH + stroke / 2}`;
    return `<path class="ticks" stroke-width="${length}" stroke-dasharray="${stroke} ${step - stroke}"
        d="M${-stroke / 2} ${-y}${run}M${-stroke / 2} ${y}${run}"/>`;
}

function slatSvg(index) {
    let numbers = '';
    for (let n = 1; n < 10; n++) {
        numbers += `<text x="${n * 100}" y="21">${index * 10 + n}</text>`;
    }

    const rivet = index === 0 ? '' : `
        <circle class="rivet-drop" cx="3" cy="4" r="40"/>
        <circle class="rivet-body" r="36"/>
        <circle class="rivet-pin" r="15"/>`;

    return `<svg viewBox="${-R} ${-R} ${LENGTH + WIDTH} ${WIDTH}">
        <rect class="wood" x="${-R}" y="${-R}" width="${LENGTH + WIDTH}" height="${WIDTH}" rx="${R}"/>
        ${ticks(28, 2.2, 10)}${ticks(42, 2.6, 50)}${ticks(56, 3.4, 100)}${numbers}
        <rect class="edge" x="${2.5 - R}" y="${2.5 - R}" width="${LENGTH + WIDTH - 5}" height="${WIDTH - 5}" rx="${R - 2.5}"/>
        ${rivet}
    </svg>`;
}

/** Anfangspunkt und Winkel der vier Glieder, um die gemeinsame Mitte gedreht, in Vielfachen von --L. */
function geometry(open, turn) {
    const tilt = 90 - (90 - OPEN_ANGLE) * open;
    const joints = [[0, 0]];
    const angles = [];
    for (let i = 0; i < 4; i++) {
        const angle = i % 2 ? tilt : -tilt;
        const [x, y] = joints[i];
        angles.push(angle);
        joints.push([x + Math.cos(angle * RAD), y + Math.sin(angle * RAD)]);
    }

    const [cx, cy] = [joints[4][0] / 2, joints[1][1] / 2];
    const [cos, sin] = [Math.cos(turn * RAD), Math.sin(turn * RAD)];
    return angles.map((angle, i) => {
        const [x, y] = [joints[i][0] - cx, joints[i][1] - cy];
        return [x * cos - y * sin, x * sin + y * cos, angle + turn];
    });
}

const place = (x, y, angle) =>
    `translate(calc(var(--L) * ${x.toFixed(4)}), calc(var(--L) * ${y.toFixed(4)})) rotate(${angle.toFixed(2)}deg)`;

const clamp = value => Math.min(1, Math.max(0, value));

/** Aufklappen beim ersten Erscheinen: schwingt minimal über und bleibt dann stehen. */
function unfold(elapsed) {
    const t = clamp(elapsed / UNFOLD_MS) - 1;
    return 1 + 2.1 * t ** 3 + 1.1 * t ** 2;
}

class FoldingRule extends HTMLElement {
    #slats = [];
    #shown = 0;
    #frame = 0;
    #last = 0;
    #pinned = false;

    connectedCallback() {
        if (this.#slats.length === 0) this.#build();
        if (still.matches) {
            this.#pose(0, 1);
            return;
        }

        born ??= performance.now();
        window.addEventListener('scroll', this.#wake, { passive: true });
        window.addEventListener('resize', this.#measure);
        this.#measure();
        this.#shown = this.#progress();
        this.#pose(this.#shown, unfold(performance.now() - born));
    }

    disconnectedCallback() {
        window.removeEventListener('scroll', this.#wake);
        window.removeEventListener('resize', this.#measure);
        cancelAnimationFrame(this.#frame);
        this.#frame = 0;
    }

    #build() {
        const add = (parent, className) => {
            const el = document.createElement('div');
            el.className = className;
            parent.append(el);
            return el;
        };

        const ground = add(this, 'ground');
        for (let i = 0; i < 4; i++) {
            const shadow = add(ground, 'slat');
            const contact = add(this, 'slat contact');
            const body = add(this, 'slat');
            body.innerHTML = slatSvg(i);
            this.#slats.push({ shadow, contact, body, shade: add(body, 'shade') });
        }
    }

    #measure = () => {
        this.#pinned = getComputedStyle(this.parentElement).position === 'sticky';
        this.#wake();
    };

    /** Breite Fenster: Weg der feststehenden Bühne. Schmale: vom Startplatz bis ins obere Drittel. */
    #progress() {
        const stage = this.parentElement;
        if (this.#pinned) {
            const track = stage.parentElement;
            return clamp(-track.getBoundingClientRect().top / (track.offsetHeight - stage.offsetHeight));
        }

        const start = stage.getBoundingClientRect().top + window.scrollY + stage.offsetHeight / 2;
        const end = document.documentElement.clientHeight * 0.34;
        return clamp(window.scrollY / Math.max(160, start - end));
    }

    #wake = () => {
        this.#frame ||= requestAnimationFrame(this.#step);
    };

    // Läuft nur, solange sich etwas bewegt. Der Zollstock zieht dem Scrollrad leicht gedämpft nach.
    #step = now => {
        this.#frame = 0;
        const target = this.#progress();
        const elapsed = Math.min(64, now - this.#last);
        this.#last = now;
        this.#shown += (target - this.#shown) * (1 - Math.exp(-elapsed / 70));
        if (Math.abs(target - this.#shown) < 0.0005) this.#shown = target;

        const age = now - born;
        this.#pose(this.#shown, unfold(age));
        if (this.#shown !== target || age < UNFOLD_MS) this.#wake();
    };

    #pose(progress, unfolded) {
        const eased = progress * progress * (3 - 2 * progress);
        const open = Math.abs(Math.cos(Math.PI * progress)) ** 1.25 * unfolded;
        this.style.setProperty('--p', eased.toFixed(4));

        geometry(open, -180 * eased).forEach(([x, y, angle], i) => {
            const slat = this.#slats[i];
            const height = i + 1;
            slat.shadow.style.transform = place(x + 0.016 * height, y + 0.024 * height, angle);
            slat.contact.style.transform = place(x + 0.008, y + 0.012, angle);
            slat.body.style.transform = place(x, y, angle);
            slat.shade.style.opacity = (0.1 * Math.sin((angle - 20) * RAD) ** 2).toFixed(3);
        });
    }
}

customElements.define('folding-rule', FoldingRule);
