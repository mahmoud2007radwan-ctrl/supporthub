document.querySelectorAll('.alert[data-autohide]').forEach(function (alertEl) {
    setTimeout(function () {
        alertEl.classList.remove('show');
        setTimeout(function () { alertEl.remove(); }, 200);
    }, 5000);
});

document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
        if (!window.confirm(form.getAttribute('data-confirm'))) {
            e.preventDefault();
        }
    });
});
