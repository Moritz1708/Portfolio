// Einstiegspunkt der Portfolio-Skripte (ES-Module).
// Stellt die Interop-API window.portfolio bereit, die Blazor aufruft, und startet Blazor
// erst danach (autostart="false" in index.html), damit die API garantiert existiert.
import { initTheme, toggleTheme } from './theme.js';
import { initNav, closeMenu } from './nav.js';
import { solveChallenge } from './pow.js';

initTheme();
initNav();

const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

/** Scrollt zur Sektion; wartet, falls die Seite noch rendert (~10 s für langsame Handys). */
function scrollToFragment(id, attempt = 0) {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({ behavior: reducedMotion ? 'auto' : 'smooth' });
    } else if (attempt < 40) {
        window.setTimeout(() => scrollToFragment(id, attempt + 1), 250);
    }
}

/** Setzt html[lang]; persist=false beim Start (Browsersprache soll nicht festgeschrieben werden). */
function setLanguage(lang, persist = true) {
    document.documentElement.lang = lang;
    if (!persist) return;
    try { localStorage.setItem('lang', lang); } catch { /* privater Modus */ }
}

window.portfolio = {
    appReady: () => { },
    onRouteChange: () => closeMenu(),
    toggleTheme,
    setLanguage,
    getBrowserLanguage: () => navigator.language || 'de',
    scrollToFragment,
    solveChallenge,
};

if (window.Blazor?.start && !window.__blazorStarted) {
    window.__blazorStarted = true;
    window.Blazor.start();
}
