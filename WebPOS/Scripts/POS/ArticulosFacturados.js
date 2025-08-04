$(document).ready(function () {

    $('#tablaArtFact').DataTable({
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

function GenerarReporteArticulosFacturados() {

    var txtFechaInicio = $('#fechaInicioAF').val();
    var txtFechaFin = $('#fechaFinAF').val();


    if (txtFechaInicio == '') {
        toastr.warning('Seleccione una Fecha Hasta', 'Fecha Hasta');
        return;
    }
    if (txtFechaFin == '') {
        toastr.warning('Seleccione una Fecha Del', 'Fecha Del');
        return;
    }

    //$.get("/Reportes/ReporteFacturacionFranquiciatarios/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin, function (data) {
    //    console.log(data);
    //});




    $("#tablaArtFact").dataTable({
        destroy: true,
        "ajax": {
            "url": "/Reportes/ReporteArticulosFacturados/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin,
            "dataSrc": "",
        },
        "columns": [
            { "data": "fecha" },
            { "data": "cliente" },
            { "data": "factura" },
            { "data": "descripcion" },
            { "data": "cantidad" },
            { "data": "pUnitario" },
            { "data": "nTienda" },
            { "data": "fPOS" },
            { "data": "comentarios" }            
            //{                    
            //    "data": 'nombreUsuario',
            //    "bSortable": false,
            //    "mRender": function (data, type, value) {
            //        return '<button id="btnActivar" class="btn btn-primary">' + value["nombreUsuario"] + '</button>';
            //    }
            //}                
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