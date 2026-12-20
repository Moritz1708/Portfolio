// Löst die Rechenaufgabe des Kontaktformulars (Spamschutz ohne CAPTCHA-Dienst).
// Gerechnet wird in einem Worker, damit die Seite beim Tippen nicht ruckelt.

/** Findet die Zahl, für die SHA-256("salt:zahl") dem Hash entspricht. */
export function solveChallenge(salt, hash, maxNumber) {
    return new Promise((resolve, reject) => {
        const worker = new Worker(new URL('./pow-worker.js', import.meta.url));
        const finish = (settle, value) => {
            worker.terminate();
            settle(value);
        };
        worker.onmessage = ({ data }) => data.error
            ? finish(reject, new Error(data.error))
            : finish(resolve, data.number);
        worker.onerror = () => finish(reject, new Error('Worker konnte nicht starten.'));
        worker.postMessage({ salt, hash, maxNumber });
    });
}
