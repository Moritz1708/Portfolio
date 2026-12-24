// Einstiegspunkt der Portfolio-Skripte (ES-Module).
// Stellt die Interop-API window.portfolio bereit, die Blazor aufruft, und startet Blazor
// erst danach (autostart="false" in index.html), damit die API garantiert existiert.
import './rule.js';
import './dots.js';
import { initTheme, toggleTheme } from './theme.js';
import { initNav, closeMenu } from './nav.js';
import { solveChallenge } from './pow.js';

initTheme();
initNav();

/** Springt zur Sektion; wartet, falls die Seite noch rendert (~10 s für langsame Handys). Weich wird es in nav.js. */
function scrollToFragment(id, attempt = 0) {
    const el = document.getElementById(decodeURIComponent(id));
    if (el) {
        el.scrollIntoView();
    } else if (attempt < 40) {
        window.setTimeout(() => scrollToFragment(id, attempt + 1), 250);
    }
}

/** Sprache umschalten und merken. Den Startwert setzt das Inline-Script in index.html. */
function setLanguage(lang) {
    document.documentElement.lang = lang;
    try { localStorage.setItem('lang', lang); } catch { /* privater Modus */ }
}

window.portfolio = {
    onRouteChange: () => closeMenu(),
    toggleTheme,
    setLanguage,
    scrollToFragment,
    solveChallenge,
};

if (window.Blazor?.start && !window.__blazorStarted) {
    window.__blazorStarted = true;
    window.Blazor.start();
}
