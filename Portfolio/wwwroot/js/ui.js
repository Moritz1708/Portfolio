// Kleine UI-Helfer: Copy-to-Clipboard mit Toast, Spotlight-Karten, Command-Palette-
// Tastenkürzel sowie die Interop-Helfer, die Blazor aufruft.
import { finePointer, reducedMotion, qsa } from './env.js';
import { bindMagnetic } from './cursor.js';

let cmdkRef = null;
let toast = null;
let toastTimer = 0;

export function showToast(text) {
    if (!toast) {
        toast = document.createElement('div');
        toast.className = 'toast';
        toast.setAttribute('role', 'status');
        toast.setAttribute('aria-live', 'polite');
        toast.innerHTML = '<span class="toast-icon"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="m5 13 4 4L19 7"/></svg></span><span class="toast-text"></span>';
        document.body.appendChild(toast);
    }
    toast.querySelector('.toast-text').textContent = text;
    requestAnimationFrame(() => toast.classList.add('is-visible'));
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(() => toast.classList.remove('is-visible'), 2200);
}

function bindSpotlight(card) {
    if (!finePointer || card.hasAttribute('data-spot-bound')) return;
    card.setAttribute('data-spot-bound', '');
    card.addEventListener('pointermove', e => {
        const rect = card.getBoundingClientRect();
        card.style.setProperty('--spot-x', `${(e.clientX - rect.left).toFixed(0)}px`);
        card.style.setProperty('--spot-y', `${(e.clientY - rect.top).toFixed(0)}px`);
    });
}

export function scanUi(scope) {
    qsa(scope, '.spot').forEach(bindSpotlight);
    qsa(scope, '[data-magnetic]').forEach(bindMagnetic);
}

export function initUi() {
    document.addEventListener('click', e => {
        const copy = e.target.closest('[data-copy]');
        if (copy && navigator.clipboard) {
            e.preventDefault();
            navigator.clipboard.writeText(copy.dataset.copy)
                .then(() => showToast(copy.dataset.copiedLabel || 'Kopiert'))
                .catch(() => { });
            return;
        }
        if (e.target.closest('[data-cmdk-open]')) {
            cmdkRef?.invokeMethodAsync('Toggle');
        }
    });

    document.addEventListener('keydown', e => {
        const key = e.key.toLowerCase();
        if ((e.ctrlKey || e.metaKey) && key === 'k') {
            e.preventDefault();
            cmdkRef?.invokeMethodAsync('Toggle');
        } else if (key === 'escape') {
            cmdkRef?.invokeMethodAsync('CloseIfOpen');
        }
    });
}

export function initCommandPalette(dotNetRef) {
    cmdkRef = dotNetRef;
}

export function focusElement(el) {
    el?.focus();
}

/** Scrollt zur Sektion; wartet, falls die Seite noch rendert (~10 s für langsame Handys). */
export function scrollToFragment(id, attempt = 0) {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({ behavior: reducedMotion ? 'auto' : 'smooth' });
    } else if (attempt < 40) {
        window.setTimeout(() => scrollToFragment(id, attempt + 1), 250);
    }
}
