

$(document).ready(function () {

    $('#tablaCotizacionAgenda').DataTable({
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

function GenerarReporteCotizaciones() {

    var txtFechaInicio = $('#fechaInicioCF').val();
    var txtFechaFin = $('#fechaFinCF').val();


    if (txtFechaInicio == '') {
        toastr.warning('Seleccione una Fecha Hasta', 'Fecha Hasta');
        return;
    }
    if (txtFechaFin == '') {
        toastr.warning('Seleccione una Fecha Del', 'Fecha Del');
        return;
    }

    //$.get("/Cotizacion/ReporteCotizacion/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin, function (data) {
    //    console.log(data);
    //});




    $("#tablaCotizacion").dataTable({
        destroy: true,
        "ajax": {
            "url": "/Cotizacion/ReporteCotizacion/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin,
            "dataSrc": "",
        },
        "columns": [
            { "data": "ID" },
            { "data": "Consecutivo" },
            { "data": "Vendedor" },
            { "data": "Cliente" },
            { "data": "TelCliente" },
            { "data": "Tienda" },
            { "data": "FechaCreacion" },
            { "data": "FechaValida" },
            {
                "data": "ID",
                "render": function (data) {
                    return " <div class='row'><button class='btn btn-success btn-sm' data-bs-toggle='modal' data-bs-target='#modalEditar' onclick=DescargarGarantia(" + data + ")> Descargar </button> </div>";
                }
            }            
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


function DescargarGarantia(IdCotizacion) {    
    IdCotizacion = parseInt(IdCotizacion);
    window.location.href = "/VentasRPTS/Download_CotizacionDormimundo_PDF?IDCOTIZACION=" + IdCotizacion;
    setTimeout(Confirmacion(IdCotizacion), 10000);
}