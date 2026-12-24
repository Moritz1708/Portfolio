// Worker zu pow.js: probiert alle Zahlen bis maxNumber durch.
const BATCH = 500;
const encoder = new TextEncoder();

async function digestHex(text) {
    const bytes = new Uint8Array(await crypto.subtle.digest('SHA-256', encoder.encode(text)));
    return Array.from(bytes, (byte) => byte.toString(16).padStart(2, '0')).join('');
}

async function solve({ salt, hash, maxNumber }) {
    for (let start = 0; start <= maxNumber; start += BATCH) {
        const length = Math.min(BATCH, maxNumber - start + 1);
        const hashes = await Promise.all(
            Array.from({ length }, (_, offset) => digestHex(`${salt}:${start + offset}`)));
        const found = hashes.indexOf(hash);
        if (found >= 0) return start + found;
    }
    throw new Error('Keine Lösung gefunden.');
}

self.onmessage = async ({ data }) => {
    try {
        self.postMessage({ number: await solve(data) });
    } catch (error) {
        self.postMessage({ error: String(error?.message ?? error) });
    }
};
