const BUNDLE_URL = '../../bootstrap-italia/js/bootstrap-italia.bundle.min.js';
const SUPPORTED_VERSION = '2.18'; // major.minor of the shipped bundle

let versionChecked = false;

async function ensureBootstrap() {
    if (!window.bootstrap) {
        // Not provided by the host page: load the library's own copy.
        await import(BUNDLE_URL);
    } else if (!versionChecked) {
        // Provided by the host page: reuse it, but flag unsupported versions.
        const detected = window.BOOTSTRAP_ITALIA_VERSION;
        if (!detected?.startsWith(`${SUPPORTED_VERSION}.`)) {
            console.warn(
                `[BitBlazor] Bootstrap Italia ${detected ?? '(unknown)'} detected; ` +
                `supported version is ${SUPPORTED_VERSION}.x. Use at your own risk.`);
        }
    }
    versionChecked = true;

    if (!window.bootstrap?.Popover) {
        throw new Error('[BitPopover] Bootstrap Italia Popover plugin is not available.');
    }
}

function clean(options) {
    return Object.fromEntries(
        Object.entries(options ?? {}).filter(([, v]) => v !== null && v !== undefined));
}

function restoreAttribute(target, name, value) {
    if (value === null) {
        target.removeAttribute(name);
    } else {
        target.setAttribute(name, value);
    }
}

function createInstanceHandle(instance, target, originalAttributes, generatedAriaLabel) {
    const insertedEvent = 'inserted.bs.popover';
    const hiddenEvent = 'hidden.bs.popover';
    const hideEvent = 'hide.bs.popover';
    let isVisible = false;
    let generatedDescription = null;
    let latestDescription = originalAttributes.ariaDescribedBy;
    let latestTitle = originalAttributes.title;
    const bootstrapTitle = target.getAttribute('data-bs-original-title');

    const processMutations = (records, ignoreLastDescription = false) => {
        for (let i = 0; i < records.length; i++) {
            const record = records[i];
            const next = records.slice(i + 1).find(item => item.attributeName === record.attributeName);
            const value = next ? next.oldValue : target.getAttribute(record.attributeName);

            if (record.attributeName === 'title') {
                latestTitle = value;
            } else if (!(ignoreLastDescription && !next)) {
                latestDescription = value;
            }
        }
    };

    const observer = new MutationObserver(records => processMutations(records));
    observer.observe(target, {
        attributes: true,
        attributeFilter: ['aria-describedby', 'title'],
        attributeOldValue: true
    });

    const restoreDescription = (bootstrapRemoved = false) => {
        processMutations(observer.takeRecords(), bootstrapRemoved);
        restoreAttribute(target, 'aria-describedby', latestDescription);
        observer.takeRecords();
        generatedDescription = null;
    };

    const onInserted = () => {
        isVisible = true;
        generatedDescription = target.getAttribute('aria-describedby');
        processMutations(observer.takeRecords(), true);
    };
    const onAfterHideHandlers = () => processMutations(observer.takeRecords());
    const onHideStart = () => {
        target.removeEventListener(hideEvent, onAfterHideHandlers);
        target.addEventListener(hideEvent, onAfterHideHandlers, { once: true });
    };
    const onHidden = () => {
        isVisible = false;
        target.removeEventListener(hideEvent, onAfterHideHandlers);
        restoreDescription(target.getAttribute('aria-describedby') === null && generatedDescription !== null);
    };

    target.addEventListener(insertedEvent, onInserted);
    target.addEventListener(hideEvent, onHideStart, true);
    target.addEventListener(hiddenEvent, onHidden);

    async function hideIfVisible() {
        if (!isVisible) return;

        let resolveHidden;
        const hidden = new Promise(resolve => { resolveHidden = resolve; });
        let dispatchedHideEvent;
        const onHide = event => { dispatchedHideEvent = event; };
        const onHiddenDuringDispose = () => resolveHidden();

        target.addEventListener(hideEvent, onHide);
        target.addEventListener(hiddenEvent, onHiddenDuringDispose, { once: true });
        try {
            instance.disable();
            // Bootstrap's disabled focus/hover handlers still set active triggers.
            instance._activeTrigger = new Proxy(instance._activeTrigger, {
                set: (triggers, name, value) => Reflect.set(triggers, name, value === true ? false : value)
            });
            for (const name of Object.keys(instance._activeTrigger)) {
                instance._activeTrigger[name] = false;
            }
            const tip = instance.tip;
            let transitionMs = 0;
            if (tip) {
                const style = getComputedStyle(tip);
                const seconds = value => value.trim().endsWith('ms')
                    ? parseFloat(value) / 1000
                    : parseFloat(value);
                const durations = style.transitionDuration.split(',').map(seconds);
                const delays = style.transitionDelay.split(',').map(seconds);
                transitionMs = Math.max(0, ...durations.map((duration, index) =>
                    (duration + delays[index % delays.length]) * 1000));
            }
            instance.hide();
            if (isVisible) {
                let timeout;
                await Promise.race([
                    dispatchedHideEvent?.defaultPrevented ? new Promise(() => {}) : hidden,
                    new Promise(resolve => {
                        timeout = setTimeout(resolve, transitionMs + 100);
                    })
                ]);
                clearTimeout(timeout);
            }
        } finally {
            target.removeEventListener(hideEvent, onHide);
            target.removeEventListener(hiddenEvent, onHiddenDuringDispose);
        }
    }

    return {
        async dispose() {
            try {
                await hideIfVisible();
            } finally {
                processMutations(observer.takeRecords());
                try {
                    instance.dispose();
                } finally {
                    target.removeEventListener(insertedEvent, onInserted);
                    target.removeEventListener(hideEvent, onHideStart, true);
                    target.removeEventListener(hideEvent, onAfterHideHandlers);
                    target.removeEventListener(hiddenEvent, onHidden);
                    observer.takeRecords();
                    observer.disconnect();
                    if (generatedDescription !== null) {
                        restoreAttribute(target, 'aria-describedby', latestDescription);
                    }
                    restoreAttribute(target, 'title', latestTitle);
                    const currentBootstrapTitle = target.getAttribute('data-bs-original-title');
                    if (currentBootstrapTitle === null || currentBootstrapTitle === bootstrapTitle) {
                        restoreAttribute(target, 'data-bs-original-title', originalAttributes.dataBsOriginalTitle);
                    }

                    if (generatedAriaLabel !== null &&
                        target.getAttribute('aria-label') === generatedAriaLabel) {
                        restoreAttribute(target, 'aria-label', originalAttributes.ariaLabel);
                    }
                }
            }
        }
    };
}

function attachPopover(target, title, content, options) {
    const originalAttributes = {
        title: target.getAttribute('title'),
        dataBsOriginalTitle: target.getAttribute('data-bs-original-title'),
        ariaLabel: target.getAttribute('aria-label'),
        ariaDescribedBy: target.getAttribute('aria-describedby')
    };
    const settings = { ...clean(options), content };
    if (title) settings.title = title;
    const instance = bootstrap.Popover.getOrCreateInstance(target, settings);
    const generatedAriaLabel =
        originalAttributes.ariaLabel === null &&
        !target.textContent?.trim() &&
        originalAttributes.title &&
        target.getAttribute('aria-label') === originalAttributes.title
            ? originalAttributes.title
            : null;

    return createInstanceHandle(
        instance,
        target,
        originalAttributes,
        generatedAriaLabel);
}

/**
 * Keeps the popover on the first child of the wrapper, also when Blazor replaces that element.
 */
function followFirstChild(wrapper, attach) {
    let target = wrapper.firstElementChild;
    let handle = attach(target);
    let disposed = false;
    let pending = Promise.resolve();

    const update = async () => {
        if (disposed || wrapper.firstElementChild === target) return;

        const previous = handle;
        handle = null;
        await previous?.dispose();

        target = wrapper.firstElementChild;
        if (!disposed && target) {
            handle = attach(target);
        }
    };

    const observer = new MutationObserver(() => {
        pending = pending.then(update).catch(error => console.error('[BitPopover]', error));
    });
    observer.observe(wrapper, { childList: true });

    return {
        async dispose() {
            disposed = true;
            observer.disconnect();
            await pending;
            await handle?.dispose();
        }
    };
}

export const BitPopover = {
    /**
     * Creates a Bootstrap Italia Popover on the first child of the wrapper.
     * @param {HTMLElement} wrapper - The <bit-popover> wrapper element.
     * @param {string|null} title - The popover header text (optional).
     * @param {string} content - The popover body text.
     * @param {object} options - Popover options (Bootstrap JS API).
     * @returns {Promise<{ dispose: () => void } | null>} A handle bound to the created instance.
     */
    async create(wrapper, title, content, options) {
        if (!wrapper?.firstElementChild) {
            console.warn('[BitPopover] No child element found for popover.');
            return null;
        }

        await ensureBootstrap();

        if (!wrapper.firstElementChild) {
            console.warn('[BitPopover] Child element disappeared while loading Bootstrap Italia.');
            return null;
        }

        return followFirstChild(wrapper, element => attachPopover(element, title, content, options));
    }
};
