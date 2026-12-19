// Die Seite nutzt keinen Service Worker mehr. Diese Datei bleibt bestehen, weil
// Browser früherer Besucher sie noch als Update ihres alten Offline-Caches abrufen:
// Sie löscht den Cache, meldet sich ab und lädt offene Seiten einmal neu.
// Nicht entfernen, sonst behalten diese Besucher die alte Version.

self.addEventListener('install', () => self.skipWaiting());

self.addEventListener('activate', event => event.waitUntil(cleanUp()));

async function cleanUp() {
    const keys = await caches.keys();
    await Promise.all(keys
        .filter(key => key.startsWith('offline-cache-'))
        .map(key => caches.delete(key)));

    await self.registration.unregister();

    const pages = await self.clients.matchAll({ type: 'window' });
    await Promise.allSettled(pages.map(page => page.navigate(page.url)));
}
