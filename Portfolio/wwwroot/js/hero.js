// Hero-Hintergrund: „Service-Mesh" auf Canvas — Knoten driften, Verbindungen entstehen
// nach Nähe, Datenpakete wandern entlang der Kanten, der Zeiger zieht Linien an.
// Farben kommen aus CSS-Variablen (--mesh-*) und wechseln mit dem Theme.
// Zusätzlich folgt ein Aurora-Lichtfleck weich dem Zeiger.
import { finePointer, motionEnabled, reducedMotion } from './env.js';

const LINK_DIST = 130;
const MOUSE_DIST = 180;

function readColors() {
    const cs = getComputedStyle(document.documentElement);
    return {
        node: cs.getPropertyValue('--mesh-node').trim() || '180, 210, 255',
        link: cs.getPropertyValue('--mesh-link').trim() || '110, 160, 255',
        packet: cs.getPropertyValue('--mesh-packet').trim() || '56, 214, 245',
    };
}

export function initHero(canvas) {
    if (canvas.hasAttribute('data-bound')) return;
    canvas.setAttribute('data-bound', '');

    const hero = canvas.closest('.hero');
    const ctx = canvas.getContext('2d');
    if (!hero || !ctx) return;

    const s = {
        w: 0, h: 0,
        dots: [], packets: [],
        mouse: { x: -9999, y: -9999 },
        colors: readColors(),
        visible: true,
        frame: 0,
        lastSpawn: 0,
    };

    function spawnDots() {
        const count = Math.round(Math.min(90, Math.max(34, (s.w * s.h) / 17000)));
        s.dots = Array.from({ length: count }, () => ({
            x: Math.random() * s.w,
            y: Math.random() * s.h,
            vx: (Math.random() - 0.5) * 0.3,
            vy: (Math.random() - 0.5) * 0.3,
            r: 0.8 + Math.random() * 1.6,
        }));
        s.packets = [];
    }

    function resize() {
        const rect = hero.getBoundingClientRect();
        const dpr = Math.min(window.devicePixelRatio || 1, 2);
        s.w = rect.width;
        s.h = rect.height;
        canvas.width = Math.round(rect.width * dpr);
        canvas.height = Math.round(rect.height * dpr);
        canvas.style.width = `${rect.width}px`;
        canvas.style.height = `${rect.height}px`;
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
        spawnDots();
        if (reducedMotion) draw(0);
    }

    function spawnPacket(now) {
        if (now - s.lastSpawn < 240 || s.packets.length > 16) return;
        s.lastSpawn = now;
        const a = s.dots[Math.floor(Math.random() * s.dots.length)];
        let best = null;
        let bestDist = LINK_DIST;
        for (const b of s.dots) {
            if (b === a) continue;
            const d = Math.hypot(a.x - b.x, a.y - b.y);
            if (d < bestDist && Math.random() > 0.4) {
                best = b;
                bestDist = d;
            }
        }
        if (best) s.packets.push({ a, b: best, t: 0, speed: 0.012 + Math.random() * 0.012 });
    }

    function draw(now) {
        const { w, h, dots, mouse, colors } = s;
        ctx.clearRect(0, 0, w, h);

        for (const d of dots) {
            if (!reducedMotion) {
                const dx = d.x - mouse.x;
                const dy = d.y - mouse.y;
                const dist = Math.hypot(dx, dy);
                if (dist < 100 && dist > 0.01) {
                    d.vx += (dx / dist) * 0.035;
                    d.vy += (dy / dist) * 0.035;
                }
                d.vx = Math.max(-0.55, Math.min(0.55, d.vx * 0.995));
                d.vy = Math.max(-0.55, Math.min(0.55, d.vy * 0.995));
                if (Math.abs(d.vx) < 0.05) d.vx += (Math.random() - 0.5) * 0.02;
                if (Math.abs(d.vy) < 0.05) d.vy += (Math.random() - 0.5) * 0.02;
                d.x += d.vx;
                d.y += d.vy;
                if (d.x < 0 || d.x > w) d.vx *= -1;
                if (d.y < 0 || d.y > h) d.vy *= -1;
            }
        }

        ctx.lineWidth = 1;
        for (let i = 0; i < dots.length; i++) {
            const a = dots[i];
            for (let j = i + 1; j < dots.length; j++) {
                const b = dots[j];
                const dist = Math.hypot(a.x - b.x, a.y - b.y);
                if (dist < LINK_DIST) {
                    ctx.strokeStyle = `rgba(${colors.link}, ${(0.26 * (1 - dist / LINK_DIST)).toFixed(3)})`;
                    ctx.beginPath();
                    ctx.moveTo(a.x, a.y);
                    ctx.lineTo(b.x, b.y);
                    ctx.stroke();
                }
            }
            const md = Math.hypot(a.x - mouse.x, a.y - mouse.y);
            if (md < MOUSE_DIST) {
                ctx.strokeStyle = `rgba(${colors.packet}, ${(0.5 * (1 - md / MOUSE_DIST)).toFixed(3)})`;
                ctx.beginPath();
                ctx.moveTo(a.x, a.y);
                ctx.lineTo(mouse.x, mouse.y);
                ctx.stroke();
            }
        }

        ctx.fillStyle = `rgba(${colors.node}, 0.7)`;
        for (const d of dots) {
            ctx.beginPath();
            ctx.arc(d.x, d.y, d.r, 0, Math.PI * 2);
            ctx.fill();
        }

        if (!reducedMotion) {
            spawnPacket(now);
            s.packets = s.packets.filter(p => (p.t += p.speed) < 1);
            for (const p of s.packets) {
                const x = p.a.x + (p.b.x - p.a.x) * p.t;
                const y = p.a.y + (p.b.y - p.a.y) * p.t;
                const fade = Math.sin(p.t * Math.PI);
                ctx.fillStyle = `rgba(${colors.packet}, ${(0.18 * fade).toFixed(3)})`;
                ctx.beginPath();
                ctx.arc(x, y, 7, 0, Math.PI * 2);
                ctx.fill();
                ctx.fillStyle = `rgba(${colors.packet}, ${(0.95 * fade).toFixed(3)})`;
                ctx.beginPath();
                ctx.arc(x, y, 2.2, 0, Math.PI * 2);
                ctx.fill();
            }
        }
    }

    function loop(now) {
        s.frame = 0;
        if (!canvas.isConnected) return;
        if (!s.visible || document.hidden) return;
        draw(now);
        s.frame = requestAnimationFrame(loop);
    }

    function start() {
        if (reducedMotion || s.frame) return;
        s.frame = requestAnimationFrame(loop);
    }

    resize();
    new ResizeObserver(() => {
        if (canvas.isConnected) resize();
    }).observe(hero);

    new IntersectionObserver(([entry]) => {
        s.visible = entry.isIntersecting;
        if (s.visible) start();
    }).observe(hero);

    document.addEventListener('visibilitychange', () => {
        if (!document.hidden) start();
    });

    window.addEventListener('themechange', () => {
        s.colors = readColors();
        if (reducedMotion) draw(0);
    });

    hero.addEventListener('pointermove', e => {
        const rect = canvas.getBoundingClientRect();
        s.mouse.x = e.clientX - rect.left;
        s.mouse.y = e.clientY - rect.top;
    });
    hero.addEventListener('pointerleave', () => {
        s.mouse.x = s.mouse.y = -9999;
    });

    // Aurora-Lichtfleck folgt dem Zeiger
    const follower = hero.querySelector('.aurora-pointer');
    if (follower && motionEnabled && finePointer) {
        const { gsap } = window;
        const xTo = gsap.quickTo(follower, 'x', { duration: 1.6, ease: 'power3.out' });
        const yTo = gsap.quickTo(follower, 'y', { duration: 1.6, ease: 'power3.out' });
        hero.addEventListener('pointermove', e => {
            const rect = hero.getBoundingClientRect();
            xTo(e.clientX - rect.left - rect.width / 2);
            yTo(e.clientY - rect.top - rect.height / 2);
        });
    }

    start();
}
