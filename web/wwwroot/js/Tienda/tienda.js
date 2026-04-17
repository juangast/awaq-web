document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.tienda-toast.show').forEach(toast => {
        setTimeout(() => toast.classList.remove('show'), 2500);
    });
});
