// Einstiegspunkt der Portfolio-Skripte (ES-Module).
// Blazor rendert den DOM erst nach dem WASM-Start und bei jedem Sprachwechsel neu —
// ein MutationObserver registriert neue Elemente daher laufend nach (scan ist idempotent).
// Blazor selbst wird erst am Ende dieses Moduls gestartet (autostart="false" in index.html),
// damit die Interop-API window.portfolio garantiert bereitsteht.
import { motionEnabled, root, state } from './env.js';
import { initTheme, toggleTheme, getTheme } from './theme.js';
import { initLoader, hideLoader } from './loader.js';
import { initNav, updateNav } from './nav.js';
import { initMotion, scan as scanMotion, playIntro, onRouteChange as motionRouteChange } from './motion.js';
import { initHero } from './hero.js';
import { initCursor } from './cursor.js';
import { initUi, scanUi, initCommandPalette, focusElement, scrollToFragment } from './ui.js';

if (motionEnabled) root.classList.add('motion-ready');

initTheme();
initLoader();
initNav();
initMotion();
initCursor();
initUi();

function scan(scope) {
    scanUi(scope);
    if (scope.querySelectorAll) scope.querySelectorAll('canvas.hero-canvas').forEach(initHero);
    scanMotion(scope);
}

// Nur den Blazor-Root beobachten: ScrollTrigger hängt beim Refresh selbst Mess-Elemente
// an <body> — würden die mitgescannt, entstünde eine Refresh-Endlosschleife.
const appRoot = document.getElementById('app');
new MutationObserver(mutations => {
    const added = [];
    for (const m of mutations) {
        for (const node of m.addedNodes) {
            if (node.nodeType === Node.ELEMENT_NODE) added.push(node);
        }
    }
    if (!added.length) return;
    if (added.length > 24) {
        scan(appRoot);
    } else {
        for (const node of added) scan(node);
    }
    updateNav();
}).observe(appRoot, { childList: true, subtree: true });

let readyCalled = false;

async function appReady() {
    if (readyCalled) return;
    readyCalled = true;
    await hideLoader();
    state.ready = true;
    scan(appRoot);
    playIntro();
    updateNav();
}

// Sicherheitsnetz: Rendert Blazor eine Seite ohne MainLayout (kein appReady-Aufruf),
// startet die Seite nach kurzer Wartezeit trotzdem, statt hinter dem Loader festzuhängen.
new MutationObserver((_, observer) => {
    if (!appRoot.children.length) return;
    observer.disconnect();
    window.setTimeout(appReady, 4000);
}).observe(appRoot, { childList: true });

function onRouteChange() {
    motionRouteChange();
    updateNav();
}

/** Setzt html[lang]; persist=false beim Start (Browsersprache soll nicht festgeschrieben werden). */
function setLanguage(lang, persist = true) {
    root.lang = lang;
    if (!persist) return;
    try { localStorage.setItem('lang', lang); } catch { /* privater Modus */ }
}

window.portfolio = {
    appReady,
    onRouteChange,
    toggleTheme: () => toggleTheme(),
    getTheme,
    setLanguage,
    getBrowserLanguage: () => navigator.language || 'de',
    initCommandPalette,
    focusElement,
    scrollToFragment,
};

scan(appRoot);

if (window.Blazor?.start && !window.__blazorStarted) {
    window.__blazorStarted = true;
    window.Blazor.start();
}

// Test-/Debug-Zugriff (z.B. für die Verifikation in der Preview)
window.__siteFx = { scan, state };
