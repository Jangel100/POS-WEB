$(document).ready(function () {

    $('#tablaResporteQR').DataTable({
        destroy: true,
        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [25, 15, 20, -1],
            [25, 15, 20, "Todos"] 
        ],
        dom: 'Bfrtip',
        buttons: [
            'excel',
            'pdf'
        ]
    });

});

function ActualizarReporte() {
    location.reload();
}