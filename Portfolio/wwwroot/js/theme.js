// Dark/Light Mode: Startwert setzt bereits das Inline-Script in index.html (kein Flackern).
// Umschalten mit View-Transition-Kreis-Reveal ab der Klickposition.
import { reducedMotion, root } from './env.js';

const KEY = 'theme';
const THEME_COLORS = { dark: '#05070d', light: '#f5f7fc' };

function stored() {
    try { return localStorage.getItem(KEY); } catch { return null; }
}

export function getTheme() {
    return root.dataset.theme === 'light' ? 'light' : 'dark';
}

function apply(theme) {
    root.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute('content', THEME_COLORS[theme]);
    window.dispatchEvent(new CustomEvent('themechange', { detail: theme }));
}

export function toggleTheme(x, y) {
    const next = getTheme() === 'dark' ? 'light' : 'dark';
    try { localStorage.setItem(KEY, next); } catch { /* privater Modus */ }

    if (!document.startViewTransition || reducedMotion) {
        apply(next);
        return;
    }

    const cx = x ?? window.innerWidth - 48;
    const cy = y ?? 40;
    const radius = Math.hypot(Math.max(cx, window.innerWidth - cx), Math.max(cy, window.innerHeight - cy));

    root.classList.add('theme-switching');
    const transition = document.startViewTransition(() => apply(next));
    transition.ready.then(() => {
        root.animate(
            { clipPath: [`circle(0px at ${cx}px ${cy}px)`, `circle(${radius}px at ${cx}px ${cy}px)`] },
            { duration: 700, easing: 'cubic-bezier(0.65, 0, 0.35, 1)', pseudoElement: '::view-transition-new(root)' });
    }).catch(() => { });
    transition.finished.finally(() => root.classList.remove('theme-switching'));
}

export function initTheme() {
    document.addEventListener('click', e => {
        const btn = e.target.closest('[data-theme-toggle]');
        if (!btn) return;
        const r = btn.getBoundingClientRect();
        toggleTheme(r.left + r.width / 2, r.top + r.height / 2);
    });

    // Systemwechsel übernehmen, solange der Nutzer nichts explizit gewählt hat
    window.matchMedia('(prefers-color-scheme: light)').addEventListener('change', e => {
        if (!stored()) apply(e.matches ? 'light' : 'dark');
    });

    document.querySelector('meta[name="theme-color"]')?.setAttribute('content', THEME_COLORS[getTheme()]);
}
