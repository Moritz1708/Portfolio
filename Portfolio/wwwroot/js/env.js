// Gemeinsamer Laufzeit-Zustand aller Module.
export const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
export const finePointer = window.matchMedia('(hover: hover) and (pointer: fine)').matches;
export const hasGsap = typeof window.gsap !== 'undefined'
    && typeof window.ScrollTrigger !== 'undefined'
    && typeof window.SplitText !== 'undefined';

/** Animationen nur mit geladenem GSAP und ohne Wunsch nach reduzierter Bewegung. */
export const motionEnabled = hasGsap && !reducedMotion;

export const root = document.documentElement;

/** ready = Loader ist weg, Scroll-Animationen dürfen starten. */
export const state = { ready: false };

/** Liefert alle Treffer unterhalb von el — inklusive el selbst. */
export function qsa(el, selector) {
    if (!el || !el.querySelectorAll) return [];
    const found = [...el.querySelectorAll(selector)];
    if (el.matches?.(selector)) found.unshift(el);
    return found;
}
