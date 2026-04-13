const toast = document.querySelector('.tienda-toast[data-autoshow]');
if (toast) {
    const duration = parseInt(toast.dataset.autoshow, 10) || 2000;
    requestAnimationFrame(() => toast.classList.add('show'));
    setTimeout(() => toast.classList.remove('show'), duration);
}
