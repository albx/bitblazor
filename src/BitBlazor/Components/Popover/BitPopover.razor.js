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

function restoreAttributeIfOwned(target, name, originalValue, expectedValue) {
    const currentValue = target.getAttribute(name);
    if (currentValue === null || currentValue === expectedValue) {
        restoreAttribute(target, name, originalValue);
    }
}

function createInstanceHandle(instance, target, originalAttributes, title, generatedAriaLabel) {
    const insertedEvent = 'inserted.bs.popover';
    const hiddenEvent = 'hidden.bs.popover';
    const hideEvent = 'hide.bs.popover';
    let isVisible = false;
    let generatedDescription = null;

    const restoreDescription = () => {
        if (generatedDescription === null) return;

        const currentDescription = target.getAttribute('aria-describedby');
        if (currentDescription === null || currentDescription === generatedDescription) {
            restoreAttribute(target, 'aria-describedby', originalAttributes.ariaDescribedBy);
        }
        generatedDescription = null;
    };

    const onInserted = () => {
        isVisible = true;
        generatedDescription = target.getAttribute('aria-describedby');
    };
    const onHidden = () => {
        isVisible = false;
        restoreDescription();
    };

    target.addEventListener(insertedEvent, onInserted);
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
            instance.hide();
            if (!dispatchedHideEvent?.defaultPrevented && isVisible) {
                await hidden;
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
                try {
                    instance.dispose();
                } finally {
                    target.removeEventListener(insertedEvent, onInserted);
                    target.removeEventListener(hiddenEvent, onHidden);
                    restoreDescription();
                    restoreAttributeIfOwned(target, 'title', originalAttributes.title, title);
                    restoreAttributeIfOwned(target, 'data-bs-original-title', originalAttributes.dataBsOriginalTitle, title);

                    if (generatedAriaLabel !== null &&
                        target.getAttribute('aria-label') === generatedAriaLabel) {
                        restoreAttribute(target, 'aria-label', originalAttributes.ariaLabel);
                    }
                }
            }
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

        const target = wrapper.firstElementChild;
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

        return createInstanceHandle(instance, target, originalAttributes, originalAttributes.title, generatedAriaLabel);
    }
};
