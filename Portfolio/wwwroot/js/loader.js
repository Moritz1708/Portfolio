// Intro-Loader (#boot-loader in index.html): zeigt den WASM-Ladefortschritt und
// verschwindet mit einem Vorhang-Effekt, sobald Blazor gerendert hat (portfolio.appReady).
import { motionEnabled } from './env.js';

const MIN_VISIBLE_MS = 900;
let hiding = null;
let errorWatch = 0;

export function initLoader() {
    // Fällt Blazor beim Start aus, blendet sich der Loader zugunsten der Fehlermeldung aus.
    errorWatch = window.setInterval(() => {
        const errorUi = document.getElementById('blazor-error-ui');
        if (errorUi && getComputedStyle(errorUi).display !== 'none') hideLoader();
    }, 500);
}

/** Resolved, sobald der Inhalt sichtbar wird (Intro kann parallel zum Vorhang starten). */
export function hideLoader() {
    if (hiding) return hiding;
    window.clearInterval(errorWatch);

    const loader = document.getElementById('boot-loader');
    if (!loader) return (hiding = Promise.resolve());

    const wait = Math.max(0, MIN_VISIBLE_MS - performance.now());

    hiding = new Promise(resolve => {
        window.setTimeout(() => {
            if (!motionEnabled) {
                loader.classList.add('is-done');
                window.setTimeout(resolve, 250);
                window.setTimeout(() => loader.remove(), 700);
                return;
            }

            const { gsap } = window;
            gsap.timeline({ onComplete: () => loader.remove() })
                .to(loader.querySelector('.boot-inner'), { y: -24, opacity: 0, duration: 0.45, ease: 'power2.in' })
                .fromTo(loader,
                    { clipPath: 'inset(0% 0% 0% 0%)' },
                    { clipPath: 'inset(0% 0% 100% 0%)', duration: 0.9, ease: 'power4.inOut' }, '-=0.05')
                .call(resolve, null, '-=0.6');

            // Fallback, falls requestAnimationFrame gedrosselt ist (z.B. Tab im Hintergrund):
            // Seite trotzdem freigeben, statt hinter dem Loader festzuhängen.
            window.setTimeout(resolve, 1200);
            window.setTimeout(() => {
                if (loader.isConnected) {
                    loader.classList.add('is-done');
                    window.setTimeout(() => loader.remove(), 700);
                }
            }, 2600);
        }, wait);
    });

    return hiding;
}
