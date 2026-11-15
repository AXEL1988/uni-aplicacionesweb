// Buscador de la lista de clientes: oculta las filas que no contienen el texto escrito
$(function () {
    $("#buscador").on("keyup", function () {
        var texto = $(this).val().toLowerCase();

        $("#tablaClientes tbody tr").each(function () {
            var coincide = $(this).text().toLowerCase().indexOf(texto) > -1;
            $(this).toggle(coincide);
        });
    });
});
