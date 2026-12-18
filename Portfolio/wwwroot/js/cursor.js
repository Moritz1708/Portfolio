// Custom Cursor (Punkt + nachziehender Ring mit Label) und magnetische Elemente.
// Nur mit Maus/Trackpad und ohne reduzierte Bewegung.
import { finePointer, motionEnabled, root } from './env.js';

const enabled = motionEnabled && finePointer;

export function initCursor() {
    if (!enabled) return;
    const { gsap } = window;

    const dot = document.createElement('div');
    dot.className = 'cursor-dot';
    const ring = document.createElement('div');
    ring.className = 'cursor-ring';
    const label = document.createElement('span');
    label.className = 'cursor-label';
    ring.appendChild(label);
    dot.setAttribute('aria-hidden', 'true');
    ring.setAttribute('aria-hidden', 'true');
    document.body.append(ring, dot);
    root.classList.add('has-cursor');

    const dotX = gsap.quickTo(dot, 'x', { duration: 0.08, ease: 'power3' });
    const dotY = gsap.quickTo(dot, 'y', { duration: 0.08, ease: 'power3' });
    const ringX = gsap.quickTo(ring, 'x', { duration: 0.45, ease: 'power3' });
    const ringY = gsap.quickTo(ring, 'y', { duration: 0.45, ease: 'power3' });

    window.addEventListener('pointermove', e => {
        if (e.pointerType !== 'mouse') return;
        root.classList.add('cursor-visible');
        dotX(e.clientX);
        dotY(e.clientY);
        ringX(e.clientX);
        ringY(e.clientY);
    }, { passive: true });

    document.documentElement.addEventListener('mouseleave', () => root.classList.remove('cursor-visible'));
    window.addEventListener('pointerdown', () => ring.classList.add('is-down'));
    window.addEventListener('pointerup', () => ring.classList.remove('is-down'));

    document.addEventListener('pointerover', e => {
        const target = e.target instanceof Element ? e.target : null;
        if (!target) return;
        root.classList.toggle('cursor-text', !!target.closest('input, textarea, [contenteditable="true"]'));
        const labelled = target.closest('[data-cursor-label]');
        const interactive = target.closest('a, button, [role="button"], label, summary, .chip, [data-cursor]');
        label.textContent = labelled?.dataset.cursorLabel ?? '';
        ring.classList.toggle('has-label', !!labelled);
        ring.classList.toggle('is-hover', !!interactive && !labelled);
    });
}

/** Element folgt dem Zeiger ein Stück (data-magnetic="0.35" = Stärke). */
export function bindMagnetic(el) {
    if (!enabled || el.hasAttribute('data-magnetic-bound')) return;
    el.setAttribute('data-magnetic-bound', '');
    const { gsap } = window;
    const strength = Number.parseFloat(el.dataset.magnetic) || 0.3;
    const xTo = gsap.quickTo(el, 'x', { duration: 0.8, ease: 'elastic.out(1, 0.45)' });
    const yTo = gsap.quickTo(el, 'y', { duration: 0.8, ease: 'elastic.out(1, 0.45)' });

    el.addEventListener('pointermove', e => {
        const r = el.getBoundingClientRect();
        xTo((e.clientX - (r.left + r.width / 2)) * strength);
        yTo((e.clientY - (r.top + r.height / 2)) * strength);
    });
    el.addEventListener('pointerleave', () => {
        xTo(0);
        yTo(0);
    });
}
