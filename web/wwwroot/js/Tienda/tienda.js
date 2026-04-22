document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.tienda-toast.show').forEach(toast => {
        setTimeout(() => toast.classList.remove('show'), 2500);
    });

    const overlay = document.getElementById('tienda-confirm-overlay');
    const messageEl = document.getElementById('tienda-confirm-message');
    const yesBtn = document.getElementById('tienda-confirm-yes');
    const noBtn = document.getElementById('tienda-confirm-no');
    let pendingForm = null;

    const closeConfirm = () => {
        overlay.classList.remove('show');
        pendingForm = null;
    };

    document.querySelectorAll('form[data-confirm]').forEach(form => {
        form.addEventListener('submit', e => {
            if (form.dataset.confirmed === 'true') return;
            e.preventDefault();
            pendingForm = form;
            const action = form.dataset.confirm;
            const skinName = form.dataset.skinName || '';
            if (action === 'buy') {
                messageEl.textContent = `¿Estás seguro que quieres comprar la skin "${skinName}"?`;
            } else if (action === 'equip') {
                messageEl.textContent = `¿Quieres equipar la skin "${skinName}"?`;
            } else {
                messageEl.textContent = '¿Estás seguro?';
            }
            overlay.classList.add('show');
        });
    });

    yesBtn?.addEventListener('click', () => {
        if (!pendingForm) return;
        pendingForm.dataset.confirmed = 'true';
        const form = pendingForm;
        closeConfirm();
        form.submit();
    });

    noBtn?.addEventListener('click', closeConfirm);

    overlay?.addEventListener('click', e => {
        if (e.target === overlay) closeConfirm();
    });
});
