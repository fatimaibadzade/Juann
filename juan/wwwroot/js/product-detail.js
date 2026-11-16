(() => {
    const image = document.querySelector('[data-detail-image]');
    if (image) {
        const hideBrokenImage = () => { image.hidden = true; };
        image.addEventListener('error', hideBrokenImage);
        if (image.complete && image.naturalWidth === 0) hideBrokenImage();
    }

    const form = document.querySelector('[data-detail-form]');
    if (!form) return;

    const select = form.querySelector('select[name="variantId"]');
    const quantity = form.elements.quantity;
    const stockLabel = form.querySelector('[data-detail-stock]');
    const add = form.querySelector('[data-detail-add]');
    const decrease = form.querySelector('[data-detail-step="-1"]');
    const increase = form.querySelector('[data-detail-step="1"]');
    const colors = [...form.querySelectorAll('[data-detail-color]')];
    const sizes = [...form.querySelectorAll('[data-detail-size]')];
    const variants = select ? [...select.options].filter(option => option.value) : [];
    const initial = select?.selectedOptions[0];
    let color = initial?.dataset.color;
    let size = initial?.dataset.size;

    const updateQuantity = () => {
        const max = Number(quantity.max);
        const value = quantity.valueAsNumber;
        const valid = Number.isInteger(value) && quantity.validity.valid;
        decrease.disabled = quantity.disabled || !valid || value <= 1;
        increase.disabled = quantity.disabled || !valid || value >= max;
        add.disabled = quantity.disabled || !valid;
    };

    const updateSelection = () => {
        if (select) {
            const matching = variants.filter(option => option.dataset.color === color && !option.disabled);
            const selected = matching.find(option => option.dataset.size === size);
            size = selected?.dataset.size;
            select.value = selected?.value ?? '';

            for (const button of colors) {
                button.setAttribute('aria-pressed', String(button.dataset.detailColor === color));
            }
            for (const button of sizes) {
                const value = button.dataset.detailSize;
                button.disabled = !matching.some(option => option.dataset.size === value);
                button.setAttribute('aria-pressed', String(value === size));
            }
            quantity.disabled = !selected;
            quantity.max = selected?.dataset.stock ?? 2147483647;
            if (selected && quantity.valueAsNumber > Number(quantity.max)) quantity.value = quantity.max;
            stockLabel.textContent = selected ? `Stokda ${selected.dataset.stock} ədəd var`
                : variants.every(option => option.disabled) ? 'Stokda yoxdur.'
                : color ? 'Ölçü seçin.' : 'Rəng və ölçü seçin.';
        }
        updateQuantity();
    };

    if (select) {
        form.querySelector('[data-detail-fallback]').hidden = true;
        form.querySelector('[data-detail-options]').hidden = false;
        for (const button of colors) {
            button.addEventListener('click', () => {
                color = button.dataset.detailColor;
                updateSelection();
            });
        }
        for (const button of sizes) {
            button.addEventListener('click', () => {
                size = button.dataset.detailSize;
                updateSelection();
            });
        }
    } else {
        quantity.max = 2147483647;
    }

    for (const button of [decrease, increase]) {
        button.hidden = false;
        button.addEventListener('click', () => {
            quantity.value = quantity.valueAsNumber + Number(button.dataset.detailStep);
            updateQuantity();
        });
    }
    quantity.addEventListener('input', updateQuantity);
    quantity.addEventListener('change', () => {
        const value = quantity.valueAsNumber;
        if (Number.isFinite(value)) quantity.value = Math.min(Number(quantity.max), Math.max(1, Math.trunc(value)));
        updateQuantity();
    });
    form.addEventListener('submit', event => {
        if (add.disabled) event.preventDefault();
    });
    updateSelection();
})();
