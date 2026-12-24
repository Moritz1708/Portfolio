// Kopfzeile: Menü auf schmalen Bildschirmen, der Name als Weg nach oben und die Farbe, die
// sich nach der Fläche darunter richtet.
// Delegierte Listener, damit alles unabhängig vom Blazor-Render-Zyklus reagiert.
const root = document.documentElement;
const wide = window.matchMedia('(min-width: 860px)');
const still = window.matchMedia('(prefers-reduced-motion: reduce)');

function setMenu(open) {
    root.classList.toggle('menu-open', open);
    document.querySelectorAll('[data-menu-toggle]').forEach(btn => btn.setAttribute('aria-expanded', String(open)));

    // Das Menü füllt den Bildschirm; was darunter liegt, soll per Tab nicht erreichbar sein.
    document.querySelectorAll('main, footer').forEach(el => { el.inert = open; });
    queueMatch();
}

export function closeMenu() {
    if (root.classList.contains('menu-open')) setMenu(false);
    queueMatch();
}

/** Dunkle Kopfzeile, solange eine dunkle Fläche (.night) unter ihr liegt. */
function matchSurface() {
    const header = document.querySelector('.site-header');
    if (!header) return;
    const middle = header.offsetHeight / 2;
    const dark = [...document.querySelectorAll('main .night, footer.night')].some(el => {
        const { top, bottom } = el.getBoundingClientRect();
        return top <= middle && bottom > middle;
    });
    header.classList.toggle('night', dark && !root.classList.contains('menu-open'));
}

/**
 * Weich scrollen nur bei Links innerhalb der Seite. Als feste Regel im Stylesheet würde es auch
 * den Seitenwechsel treffen: Die neue Seite rollte dann erst sichtbar nach oben.
 */
let smoothTimer = 0;
function scrollSmoothly() {
    if (still.matches) return;
    root.style.scrollBehavior = 'smooth';
    clearTimeout(smoothTimer);
    smoothTimer = setTimeout(() => { root.style.scrollBehavior = ''; }, 1000);
}

let queued = 0;
function queueMatch() {
    queued ||= requestAnimationFrame(() => {
        queued = 0;
        matchSurface();
    });
}

export function initNav() {
    window.addEventListener('scroll', queueMatch, { passive: true });
    window.addEventListener('resize', queueMatch);

    document.addEventListener('click', e => {
        // Wegen <base href="/"> wäre „#main-content" auf Unterseiten ein Link zur Startseite.
        if (e.target.closest('.skip-link')) {
            e.preventDefault();
            document.getElementById('main-content')?.focus();
            return;
        }

        if (e.target.closest('[data-menu-toggle]')) {
            setMenu(!root.classList.contains('menu-open'));
        } else if (e.target.closest('.mobile-menu a, .brand')) {
            closeMenu();
        }

        const link = e.target.closest('a[href]');
        if (link?.host !== location.host || link.pathname !== location.pathname) return;
        if (link.hash) {
            scrollSmoothly();
        } else if (link.matches('.brand')) {
            // Auf der Startseite ändert der Name die Adresse nicht, Blazor bliebe also stehen.
            scrollSmoothly();
            window.scrollTo({ top: 0 });
        }
    });

    document.addEventListener('keydown', e => {
        if (e.key !== 'Escape' || !root.classList.contains('menu-open')) return;
        closeMenu();
        document.querySelector('[data-menu-toggle]')?.focus();
    });

    wide.addEventListener('change', closeMenu);
}
