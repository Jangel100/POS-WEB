$(document).ready(function () {

    $('#tablaReporteGeneral').DataTable({
        destroy: true,
        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [25, 15, 20, -1],
            [25, 15, 20, "Todos"] // change per page values here
        ],
        buttons: [
            'csv', 'excel'
        ],
        dom: 'Bfrtip'
    });

});

function GenerarReporteFacturacion() {

    var txtFechaInicio = $('#fechaInicioRL').val();
    var txtFechaFin = $('#fechaFinRL').val();


    if (txtFechaInicio == '') {
        toastr.warning('Seleccione una Fecha Hasta', 'Fecha Hasta');
        return;
    }
    if (txtFechaFin == '') {
        toastr.warning('Seleccione una Fecha Del', 'Fecha Del');
        return;
    }

    $.get("/Reportes/GetReporteLogs/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin, function (data) {
        console.log(data);
    });

    $("#tablaReporteGeneral").dataTable({
        destroy: true,
        "ajax": {
            "url": "/Reportes/GetReporteLogs/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin,
            "dataSrc": "",
        },
        "columns": [
            { "data": "id" },
            { "data": "idOperacion" },
            { "data": "responsable" },
            { "data": "tipoOperacion" },
            { "data": "tipoMovimiento" },
            { "data": "fecha" },
            { "data": "comentarioDescriptivo" },
            { "data": "modulo" },
            { "data": "folio" }             
        ],

        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [25, 15, 20, -1],
            [25, 15, 20, "Todos"] // change per page values here
        ],
        buttons: [
            'csv', 'excel'
        ],
        dom: 'Bfrtip'
    });

}