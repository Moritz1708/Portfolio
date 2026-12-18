// Motion-Engine (GSAP + ScrollTrigger + SplitText).
//
// Regeln für das Zusammenspiel mit Blazor (siehe auch AnimatedText.razor):
//  1. Text wird nur in Elementen gesplittet, die Blazor bei neuem Text komplett ersetzt (@key).
//  2. Versteckt wird ausschließlich unter html.motion-ready (css/motion.css).
//  3. Nach jedem Scan werden Trigger/Splits entfernter Elemente aufgeräumt.
//  4. GSAP-Inline-Styles nur auf Elementen ohne Blazor-verwaltetes style-Attribut.
import { motionEnabled, reducedMotion, root, state, qsa } from './env.js';

const splits = new Set();   // { el, split }
const loops = new Set();    // { el, anim } – Endlos-Timelines (Wort-Rotator, Marquee)
let introTargets = [];
let refreshTimer = 0;
let lastPath = location.pathname;
let inviewObserver = null;

const REVEAL_FROM = {
    up: { y: 48 },
    fade: {},
    left: { x: -56 },
    right: { x: 56 },
    scale: { y: 24, scale: 0.94 },
};

const gsapLib = () => window.gsap;

function queueRefresh() {
    if (!motionEnabled) return;
    window.clearTimeout(refreshTimer);
    refreshTimer = window.setTimeout(() => window.ScrollTrigger.refresh(), 180);
}

function cleanup() {
    if (!motionEnabled) return;
    for (const st of window.ScrollTrigger.getAll()) {
        const trigger = st.trigger;
        if (trigger && !trigger.isConnected) st.kill();
    }
    for (const entry of splits) {
        if (!entry.el.isConnected) {
            entry.split.revert();
            splits.delete(entry);
        }
    }
    for (const entry of loops) {
        if (!entry.el.isConnected) {
            entry.anim.kill();
            loops.delete(entry);
        }
    }
}

/* ---------- Sichtbarkeit für CSS-/SMIL-Grafiken (auch ohne GSAP aktiv) ---------- */
function setSmil(el, running) {
    for (const svg of qsa(el, 'svg')) {
        if (typeof svg.pauseAnimations !== 'function') continue;
        if (running && !reducedMotion) svg.unpauseAnimations();
        else svg.pauseAnimations();
    }
}

function observeAnimated(scope) {
    for (const el of qsa(scope, '[data-animate]:not([data-animate-bound])')) {
        el.setAttribute('data-animate-bound', '');
        if (reducedMotion) {
            el.setAttribute('data-inview', '');
            setSmil(el, false);
            continue;
        }
        inviewObserver.observe(el);
    }
}

/* ---------- Scroll-Reveals ---------- */
function reveals(scope) {
    const els = qsa(scope, '[data-reveal]:not([data-reveal-bound])');
    if (!els.length) return;
    els.forEach(el => el.setAttribute('data-reveal-bound', ''));
    const from = el => REVEAL_FROM[el.dataset.reveal] ?? REVEAL_FROM.up;

    window.ScrollTrigger.batch(els, {
        start: 'top 90%',
        once: true,
        onEnter: batch => gsapLib().fromTo(batch,
            {
                opacity: 0,
                x: (i, t) => from(t).x ?? 0,
                y: (i, t) => from(t).y ?? 0,
                scale: (i, t) => from(t).scale ?? 1,
            },
            {
                opacity: 1, x: 0, y: 0, scale: 1,
                duration: 1,
                ease: 'power3.out',
                stagger: 0.09,
                overwrite: true,
                onComplete: () => batch.forEach(el => {
                    el.setAttribute('data-revealed', '');
                    gsapLib().set(el, { clearProps: 'opacity,transform' });
                }),
            }),
    });
}

/* ---------- SplitText-Headlines ---------- */
function splitTexts(scope) {
    for (const el of qsa(scope, '[data-split]:not([data-split-bound])')) {
        el.setAttribute('data-split-bound', '');
        const chars = el.dataset.split === 'chars';
        const inIntro = !!el.closest('[data-intro-split]') && !root.classList.contains('intro-done');

        // U+200B (TextBreaks.CamelCase) als Wortgrenze: lange CamelCase-Namen brechen dort um.
        const softBreaks = el.textContent.includes('​')
            ? { wordDelimiter: { delimiter: /​/, replaceWith: '​' } }
            : {};

        const split = window.SplitText.create(el, {
            type: chars ? 'lines,words,chars' : 'lines,words',
            mask: 'lines',
            linesClass: 'split-line',
            autoSplit: !chars || !!softBreaks.wordDelimiter,
            ...softBreaks,
            onSplit(self) {
                el.setAttribute('data-split-ready', '');
                const targets = chars ? self.chars : self.words;
                if (inIntro) {
                    gsapLib().set(targets, { yPercent: 115 });
                    introTargets.push(...targets);
                    return undefined;
                }
                return gsapLib().from(targets, {
                    yPercent: 115,
                    rotate: chars ? 8 : 3,
                    duration: 1.1,
                    ease: 'power4.out',
                    stagger: chars ? 0.03 : 0.045,
                    scrollTrigger: { trigger: el, start: 'top 90%', once: true },
                });
            },
        });
        splits.add({ el, split });
    }
}

/* ---------- Zähler ---------- */
function counters(scope) {
    for (const el of qsa(scope, '[data-count-to]:not([data-count-bound])')) {
        el.setAttribute('data-count-bound', '');
        const target = Number(el.dataset.countTo) || 0;
        const format = new Intl.NumberFormat(root.lang || 'de');
        const counter = { value: 0 };
        el.textContent = '0';
        window.ScrollTrigger.create({
            trigger: el,
            start: 'top 92%',
            once: true,
            onEnter: () => gsapLib().to(counter, {
                value: target,
                duration: 2.2,
                ease: 'expo.out',
                onUpdate: () => { el.textContent = format.format(Math.round(counter.value)); },
            }),
        });
    }
}

/* ---------- Rotierende Wörter (Hero) ---------- */
function rotators(scope) {
    for (const el of qsa(scope, '[data-rotator]:not([data-rotator-bound])')) {
        el.setAttribute('data-rotator-bound', '');
        const words = [...el.querySelectorAll('.rot-word')];
        if (words.length < 2) continue;
        const gsap = gsapLib();
        gsap.set(words, { yPercent: i => (i === 0 ? 0 : 110), opacity: i => (i === 0 ? 1 : 0) });
        const tl = gsap.timeline({ repeat: -1, delay: 1.6 });
        words.forEach((word, i) => {
            const next = words[(i + 1) % words.length];
            tl.to(word, { yPercent: -110, opacity: 0, duration: 0.55, ease: 'power3.in' }, '+=1.9')
              .fromTo(next, { yPercent: 110, opacity: 0 }, { yPercent: 0, opacity: 1, duration: 0.75, ease: 'power3.out' }, '-=0.4');
        });
        loops.add({ el, anim: tl });
    }
}

/* ---------- Werdegang: Linie zeichnet sich mit dem Scroll ---------- */
function timelines(scope) {
    for (const tl of qsa(scope, '[data-timeline]:not([data-timeline-bound])')) {
        tl.setAttribute('data-timeline-bound', '');
        const entries = [...tl.querySelectorAll('[data-timeline-entry]')];
        window.ScrollTrigger.create({
            trigger: tl,
            start: 'top 70%',
            end: 'bottom 60%',
            onUpdate(self) {
                tl.style.setProperty('--progress', self.progress.toFixed(4));
                const lineEnd = self.progress * tl.offsetHeight;
                for (const entry of entries) entry.toggleAttribute('data-lit', entry.offsetTop + 24 <= lineEnd);
            },
        });
    }
}

/* ---------- Parallax ---------- */
function parallax(scope) {
    for (const el of qsa(scope, '[data-parallax]:not([data-parallax-bound])')) {
        el.setAttribute('data-parallax-bound', '');
        const speed = Number(el.dataset.parallax) || 0.2;
        gsapLib().fromTo(el, { yPercent: -speed * 100 }, {
            yPercent: speed * 100,
            ease: 'none',
            scrollTrigger: { trigger: el.closest('[data-parallax-scope]') ?? el, start: 'top bottom', end: 'bottom top', scrub: true },
        });
    }
}

/* ---------- Marquee: Endlosband, Tempo reagiert auf Scroll-Geschwindigkeit ---------- */
function marquees(scope) {
    for (const el of qsa(scope, '[data-marquee]:not([data-marquee-bound])')) {
        el.setAttribute('data-marquee-bound', '');
        const gsap = gsapLib();
        const tweens = [...el.querySelectorAll('.marquee-track')].map(track => {
            const reverse = track.dataset.direction === 'reverse';
            const tween = gsap.fromTo(track,
                { xPercent: reverse ? -50 : 0 },
                { xPercent: reverse ? 0 : -50, duration: Number(track.dataset.duration) || 50, ease: 'none', repeat: -1 });
            loops.add({ el: track, anim: tween });
            return tween;
        });
        window.ScrollTrigger.create({
            trigger: el,
            start: 'top bottom',
            end: 'bottom top',
            onToggle: self => tweens.forEach(t => (self.isActive ? t.resume() : t.pause())),
            onUpdate(self) {
                const boost = 1 + Math.min(Math.abs(self.getVelocity()) / 450, 5);
                tweens.forEach(t => gsap.to(t, {
                    timeScale: boost, duration: 0.2, overwrite: true,
                    onComplete: () => gsap.to(t, { timeScale: 1, duration: 1.2, ease: 'power2.out' }),
                }));
            },
        });
    }
}

/* ---------- Code-Fenster tippt Zeile für Zeile ---------- */
function typing(scope) {
    for (const el of qsa(scope, '[data-typing]:not([data-typing-bound])')) {
        el.setAttribute('data-typing-bound', '');
        const lines = [...el.querySelectorAll('.code-line')];
        const gsap = gsapLib();
        gsap.set(lines, { clipPath: 'inset(0 100% 0 0)' });
        const tl = gsap.timeline({ paused: true });
        for (const line of lines) {
            const len = Math.max(1, line.textContent.length);
            tl.to(line, { clipPath: 'inset(0 0% 0 0)', duration: Math.min(1.2, 0.08 + len * 0.028), ease: `steps(${len})` });
        }
        window.ScrollTrigger.create({ trigger: el, start: 'top 85%', once: true, onEnter: () => tl.play() });
    }
}

/* ---------- Hero: Inhalt gleitet beim Scrollen weg ---------- */
function heroScroll(scope) {
    for (const hero of qsa(scope, '.hero:not([data-hero-scroll-bound])')) {
        hero.setAttribute('data-hero-scroll-bound', '');
        const gsap = gsapLib();
        const st = { trigger: hero, start: 'top top', end: 'bottom top', scrub: true };
        const inner = hero.querySelector('.hero-inner');
        if (inner) gsap.to(inner, { yPercent: 14, opacity: 0.1, ease: 'none', scrollTrigger: st });
        const aurora = hero.querySelector('.hero-aurora');
        if (aurora) gsap.to(aurora, { yPercent: 22, ease: 'none', scrollTrigger: { ...st } });
    }
}

/* ---------- Footer-Wortmarke baut sich scroll-gekoppelt auf ---------- */
function wordmarks(scope) {
    for (const el of qsa(scope, '[data-wordmark]:not([data-wordmark-bound])')) {
        el.setAttribute('data-wordmark-bound', '');
        const split = window.SplitText.create(el, { type: 'chars', charsClass: 'wm-char' });
        splits.add({ el, split });
        gsapLib().from(split.chars, {
            yPercent: 70,
            opacity: 0,
            stagger: 0.05,
            ease: 'power3.out',
            scrollTrigger: { trigger: el, start: 'top bottom', end: 'bottom 92%', scrub: 1 },
        });
    }
}

/* ---------- Öffentliche API ---------- */
export function initMotion() {
    inviewObserver = new IntersectionObserver(entries => {
        for (const entry of entries) {
            const el = entry.target;
            if (entry.isIntersecting) el.setAttribute('data-inview', '');
            el.toggleAttribute('data-offscreen', !entry.isIntersecting);
            setSmil(el, entry.isIntersecting);
        }
    }, { threshold: 0.15 });

    if (!motionEnabled) return;
    const { gsap, ScrollTrigger, SplitText } = window;
    gsap.registerPlugin(ScrollTrigger, SplitText);
    gsap.defaults({ ease: 'power3.out', duration: 0.9 });
    ScrollTrigger.config({ ignoreMobileResize: true });
    document.fonts?.ready.then(queueRefresh);
    window.addEventListener('load', queueRefresh);
}

const UNBOUND = [
    '[data-reveal]:not([data-reveal-bound])',
    '[data-split]:not([data-split-bound])',
    '[data-count-to]:not([data-count-bound])',
    '[data-rotator]:not([data-rotator-bound])',
    '[data-timeline]:not([data-timeline-bound])',
    '[data-parallax]:not([data-parallax-bound])',
    '[data-marquee]:not([data-marquee-bound])',
    '[data-typing]:not([data-typing-bound])',
    '.hero:not([data-hero-scroll-bound])',
    '[data-wordmark]:not([data-wordmark-bound])',
].join(', ');

export function scan(scope) {
    observeAnimated(scope);
    if (!motionEnabled || !state.ready) return;
    // Nichts Neues (z.B. SplitText-Re-Split, Zähler-Text) → kein Refresh, sonst ruckelt das Scrollen.
    if (!qsa(scope, UNBOUND).length) return;
    cleanup();
    reveals(scope);
    splitTexts(scope);
    counters(scope);
    rotators(scope);
    timelines(scope);
    parallax(scope);
    marquees(scope);
    typing(scope);
    heroScroll(scope);
    wordmarks(scope);
    queueRefresh();
}

/** Hero-Auftritt nach dem Loader: Aurora → Badge → Name → Wörter → CTAs → Orbit → Navigation. */
export function playIntro() {
    const finish = () => {
        if (root.classList.contains('intro-done')) return;
        root.classList.add('intro-done');
        if (motionEnabled) {
            gsapLib().set('.site-header', { clearProps: 'opacity,transform' });
            const heroEls = document.querySelectorAll('[data-hero]');
            if (heroEls.length) gsapLib().set(heroEls, { clearProps: 'opacity,transform' });
            if (introTargets.length) gsapLib().set(introTargets, { clearProps: 'transform' });
        }
        introTargets = [];
    };

    if (!motionEnabled) {
        finish();
        return;
    }

    const gsap = gsapLib();
    const heroEls = gsap.utils.toArray('[data-hero]')
        .sort((a, b) => (Number(a.dataset.hero) || 0) - (Number(b.dataset.hero) || 0));
    const header = document.querySelector('.site-header');
    const tl = gsap.timeline({ defaults: { ease: 'power4.out' }, onComplete: finish });

    heroEls.forEach((el, i) => {
        const kind = el.dataset.heroFrom;
        const at = 0.05 + i * 0.1;
        if (kind === 'wipe') {
            tl.fromTo(el,
                { opacity: 1, clipPath: 'inset(-20% 100% -20% 0%)' },
                { clipPath: 'inset(-20% 0% -20% 0%)', duration: 1.3, ease: 'power4.inOut' }, at + 0.35);
            return;
        }
        const fromVars = kind === 'scale' ? { opacity: 0, scale: 0.82 }
            : kind === 'fade' ? { opacity: 0 }
            : { opacity: 0, y: 34 };
        tl.fromTo(el, fromVars, { opacity: 1, y: 0, scale: 1, duration: kind === 'fade' ? 1.6 : 1.1 }, at);
    });

    if (introTargets.length) {
        tl.to(introTargets, { yPercent: 0, duration: 1.2, stagger: 0.035 }, 0.2);
    }

    if (header) tl.fromTo(header, { opacity: 0, y: -24 }, { opacity: 1, y: 0, duration: 1 }, 0.55);

    // Sicherheitsnetz, falls die Timeline unterbrochen wird
    window.setTimeout(finish, 6000);
}

/** Wird bei jeder Navigation aufgerufen (MainLayout → portfolio.onRouteChange). */
export function onRouteChange() {
    cleanup();
    const path = location.pathname;
    if (path === lastPath) return;
    lastPath = path;

    if (!location.hash) window.scrollTo({ top: 0, behavior: 'instant' });
    if (motionEnabled) {
        gsapLib().fromTo('main', { opacity: 0, y: 18 }, { opacity: 1, y: 0, duration: 0.7, ease: 'power3.out', clearProps: 'opacity,transform' });
    }
    queueRefresh();
}
