// Hell/Dunkel: Den Startwert setzt bereits das Inline-Script in index.html (kein Flackern).
const KEY = 'theme';
const THEME_COLORS = { dark: '#18181b', light: '#f4f4f5' };
const root = document.documentElement;

function stored() {
    try { return localStorage.getItem(KEY); } catch { return null; }
}

function apply(theme) {
    root.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute('content', THEME_COLORS[theme]);
}

export function toggleTheme() {
    const next = root.dataset.theme === 'dark' ? 'light' : 'dark';
    try { localStorage.setItem(KEY, next); } catch { /* privater Modus */ }
    apply(next);
}

export function initTheme() {
    document.addEventListener('click', e => {
        if (e.target.closest('[data-theme-toggle]')) toggleTheme();
    });

    // Systemwechsel übernehmen, solange der Nutzer nichts explizit gewählt hat
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', e => {
        if (!stored()) apply(e.matches ? 'dark' : 'light');
    });

    apply(root.dataset.theme === 'dark' ? 'dark' : 'light');
}
