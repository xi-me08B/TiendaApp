// La Económica - scripts de interfaz
document.addEventListener('DOMContentLoaded', function () {
    // Cierra el menú en móvil al hacer clic en un enlace
    const navLinks = document.querySelectorAll('.navbar-nav .nav-link, .navbar-nav .btn');
    const navCollapse = document.getElementById('mainNav');
    if (navCollapse) {
        navLinks.forEach(function (link) {
            link.addEventListener('click', function () {
                if (navCollapse.classList.contains('show')) {
                    const bsCollapse = bootstrap.Collapse.getInstance(navCollapse);
                    if (bsCollapse) { bsCollapse.hide(); }
                }
            });
        });
    }
});
