(() => {
    let pending = false;

    document.addEventListener('submit', async event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.hasAttribute('data-cart-update')) return;

        event.preventDefault();
        if (pending) return;

        pending = true;
        const button = event.submitter;
        const focusedControl = document.activeElement === button ? button?.dataset.cartControl : null;
        const line = form.closest('[data-cart-line]');
        const url = button?.hasAttribute('formaction') ? button.formAction : form.action;
        if (button) button.disabled = true;

        try {
            const response = await fetch(url, {
                method: 'POST',
                body: new FormData(form),
                cache: 'no-store'
            });
            if (!response.ok) throw new Error('Cart update failed');

            const updated = new DOMParser().parseFromString(await response.text(), 'text/html');
            for (const selector of ['[data-cart-page]', '[data-cart-mini]', '[data-cart-feedback]']) {
                const current = document.querySelector(selector);
                const replacement = updated.querySelector(selector);
                if (current && replacement) current.replaceChildren(...replacement.childNodes);
            }
            if (focusedControl && line) {
                const lineSelector = `[data-cart-line="${CSS.escape(line.dataset.cartLine)}"]`;
                const newLine = document.querySelector(lineSelector);
                const nextControl = newLine?.querySelector(`[data-cart-control="${focusedControl}"]:enabled`)
                    ?? newLine?.querySelector('[data-cart-control]:enabled')
                    ?? document.querySelector('.cart-item [data-cart-control]:enabled')
                    ?? document.getElementById('cart-title');
                nextControl?.focus({ preventScroll: true });
            }
            const count = updated.querySelector('[data-cart-count]')?.textContent;
            if (count !== undefined) {
                document.querySelectorAll('[data-cart-count]').forEach(badge => { badge.textContent = count; });
            }
        } catch {
            const status = document.querySelector('[data-cart-feedback]');
            if (status) status.textContent = 'Səbəti yeniləmək mümkün olmadı. Son vəziyyəti görmək üçün səhifəni yeniləyin.';
        } finally {
            if (button?.isConnected) button.disabled = false;
            pending = false;
        }
    });
})();
