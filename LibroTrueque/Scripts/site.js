// Menú colapsable para celular: el botón ☰ muestra u oculta el menú.
(function () {
    var boton = document.getElementById("menuBoton");
    var menu = document.getElementById("menuPrincipal");
    if (!boton || !menu) return;

    boton.addEventListener("click", function () {
        var abierto = menu.classList.toggle("abierto");
        boton.setAttribute("aria-expanded", abierto ? "true" : "false");
    });
})();
