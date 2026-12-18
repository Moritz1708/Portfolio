// Mobiles Menü: Auf/Zu per Button, Schließen per Link-Klick, Escape oder breitem Fenster.
// Delegierte Listener, damit das Menü unabhängig vom Blazor-Render-Zyklus reagiert.
const root = document.documentElement;

function setMenu(open) {
    root.classList.toggle('menu-open', open);
    document.querySelectorAll('[data-menu-toggle]').forEach(btn => btn.setAttribute('aria-expanded', String(open)));
}

export function closeMenu() {
    setMenu(false);
}

export function initNav() {
    document.addEventListener('click', e => {
        if (e.target.closest('[data-menu-toggle]')) {
            setMenu(!root.classList.contains('menu-open'));
        } else if (e.target.closest('.mobile-menu a')) {
            setMenu(false);
        }
    });

    document.addEventListener('keydown', e => {
        if (e.key === 'Escape') setMenu(false);
    });

    window.addEventListener('resize', () => {
        if (window.innerWidth >= 900) setMenu(false);
    });
}
