// Navigation: mobiles Menü, Scrollspy mit gleitendem Indikator, Hide-on-scroll,
// Scroll-Fortschritt und Back-to-top. Läuft über delegierte Listener — so reagiert
// das Menü sofort, unabhängig davon, wann Blazor die Elemente (neu) rendert.
import { motionEnabled, reducedMotion, root } from './env.js';

const SECTION_IDS = ['start', 'ueber-mich', 'schwerpunkte', 'projekte', 'werdegang', 'skills', 'kontakt'];

let lastY = window.scrollY;
let queued = false;
let hoverLink = null;

function setMenu(open) {
    if (root.classList.contains('menu-open') === open) return;
    root.classList.toggle('menu-open', open);
    document.querySelectorAll('[data-menu-toggle]').forEach(btn => btn.setAttribute('aria-expanded', String(open)));

    if (open && motionEnabled) {
        window.gsap.fromTo('.mobile-menu [data-menu-item]',
            { yPercent: 120, opacity: 0 },
            { yPercent: 0, opacity: 1, duration: 0.8, ease: 'power4.out', stagger: 0.05, delay: 0.15, overwrite: true });
    }
}

function activeSection() {
    let current = null;
    for (const id of SECTION_IDS) {
        const section = document.getElementById(id);
        if (section && section.getBoundingClientRect().top <= window.innerHeight * 0.35) current = id;
    }
    return current;
}

function moveIndicator(link) {
    const indicator = document.querySelector('.nav-indicator');
    if (!indicator) return;
    if (!link) {
        indicator.style.setProperty('--ind-o', '0');
        return;
    }
    indicator.style.setProperty('--ind-x', `${link.offsetLeft}px`);
    indicator.style.setProperty('--ind-w', `${link.offsetWidth}px`);
    indicator.style.setProperty('--ind-o', '1');
}

export function updateNav() {
    const y = window.scrollY;

    root.classList.toggle('nav-scrolled', y > 24);
    if (Math.abs(y - lastY) > 8) {
        root.classList.toggle('nav-hidden', y > lastY && y > 520 && !root.classList.contains('menu-open'));
        lastY = y;
    }
    if (y < 120) root.classList.remove('nav-hidden');
    root.classList.toggle('show-back-to-top', y > 700);

    const max = document.documentElement.scrollHeight - window.innerHeight;
    root.style.setProperty('--scroll', max > 0 ? Math.min(1, y / max).toFixed(4) : '0');

    // Scrollspy
    const current = activeSection();
    let activeLink = null;
    for (const link of document.querySelectorAll('[data-nav-link]')) {
        const isActive = current !== null && (link.getAttribute('href') ?? '').endsWith('#' + current);
        link.toggleAttribute('data-active', isActive);
        if (isActive && link.closest('.nav-links')) activeLink = link;
    }
    moveIndicator(hoverLink ?? activeLink);
}

export function initNav() {
    const bar = document.createElement('div');
    bar.id = 'scroll-progress';
    bar.setAttribute('aria-hidden', 'true');
    document.body.appendChild(bar);

    document.addEventListener('click', e => {
        if (e.target.closest('[data-menu-toggle]')) {
            setMenu(!root.classList.contains('menu-open'));
        } else if (e.target.closest('.mobile-menu a')) {
            setMenu(false);
        } else if (e.target.closest('[data-back-to-top]')) {
            window.scrollTo({ top: 0, behavior: reducedMotion ? 'auto' : 'smooth' });
        }
    });

    document.addEventListener('keydown', e => {
        if (e.key === 'Escape') setMenu(false);
    });

    // Indikator folgt beim Hovern dem Link, danach zurück zum aktiven Abschnitt
    document.addEventListener('pointerover', e => {
        const link = e.target.closest?.('.nav-links [data-nav-link]');
        if (link !== hoverLink && (link || !e.target.closest?.('.nav-links'))) {
            hoverLink = link;
            updateNav();
        }
    });

    window.addEventListener('scroll', () => {
        if (queued) return;
        queued = true;
        requestAnimationFrame(() => {
            queued = false;
            updateNav();
        });
    }, { passive: true });

    window.addEventListener('resize', () => {
        if (window.innerWidth >= 1024) setMenu(false);
        updateNav();
    });

    updateNav();
}
