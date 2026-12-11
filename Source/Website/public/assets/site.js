'use strict';

const demo = document.querySelector('[data-demo]');
if (demo && window.CSS?.supports('aspect-ratio', '16 / 9')
    && window.CSS.supports('object-fit', 'cover') && window.CSS.supports('transform', 'scale(var(--zoom))')
    && typeof window.matchMedia === 'function') {
    const viewfinder = demo.querySelector('.viewfinder');
    const image = viewfinder.querySelector('img');
    if (getComputedStyle(viewfinder).getPropertyValue('--demo-ready').trim() === '1') {
        if (image.complete) {
            if (image.naturalWidth) startDemo(demo);
        } else {
            image.addEventListener('load', () => startDemo(demo), { once: true });
        }
    }
}

async function startDemo(demo) {
    const gallery = demo.querySelector('[data-demo-gallery]');
    const interactive = demo.querySelector('[data-demo-interactive]');
    const viewfinder = interactive.querySelector('.viewfinder');
    const buttons = demo.querySelectorAll('[data-view]');
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    let timers = [];

    function showView(view) {
        demo.dataset.active = view;
        for (const button of buttons) {
            button.setAttribute('aria-pressed', String(button.dataset.view === view));
        }
    }

    function stopDemo() {
        timers.forEach(clearTimeout);
        timers = [];
    }

    function playDemo() {
        stopDemo();
        if (reducedMotion.matches) {
            showView(demo.dataset.active === 'lectern' ? 'wide' : 'lectern');
            return;
        }
        showView('wide');
        timers = [
            setTimeout(() => showView('lectern'), 1250),
            setTimeout(() => showView('wide'), 3100),
        ];
    }

    for (const button of buttons) {
        button.addEventListener('click', () => {
            stopDemo();
            showView(button.dataset.view);
        });
    }
    demo.querySelector('[data-play]').addEventListener('click', playDemo);
    reducedMotion.addEventListener?.('change', stopDemo);

    await Promise.all([...gallery.querySelectorAll('img')].map(image => image.decode?.().catch(() => {})));
    await new Promise(resolve => setTimeout(resolve, 1100));
    const thumbnail = gallery.querySelector('img').getBoundingClientRect();

    showView('wide');
    demo.dataset.intro = '';
    interactive.hidden = false;
    gallery.hidden = true;
    const stage = viewfinder.getBoundingClientRect();

    try {
        if (!reducedMotion.matches && viewfinder.animate && thumbnail.width && stage.width) {
            const offsetX = thumbnail.left - stage.left;
            const offsetY = thumbnail.top - stage.top;
            const scale = thumbnail.width / stage.width;
            const zoom = viewfinder.animate([
                { transformOrigin: 'top left', transform: `translate(${offsetX}px, ${offsetY}px) scale(${scale})` },
                { transformOrigin: 'top left', transform: 'none' },
            ], { duration: 600, easing: 'cubic-bezier(.25,.65,.3,1)' });
            await zoom.finished;
        }
    } finally {
        delete demo.dataset.intro;
    }
}

const archive = document.querySelector('[data-desktop-archive]');
if (archive && window.chrome?.webview) {
    window.chrome.webview.addEventListener('message', ({ data }) => {
        if (typeof data?.archive !== 'string' || data.archive.length > 11184812 || archive.files.length !== 0) {
            return;
        }
        const bytes = Uint8Array.from(atob(data.archive), character => character.charCodeAt(0));
        const files = new DataTransfer();
        files.items.add(new File([bytes], 'CameraControlStudio-support.zip', { type: 'application/zip' }));
        archive.files = files.files;
    }, { once: true });
    window.chrome.webview.postMessage('support-form-ready');
}
