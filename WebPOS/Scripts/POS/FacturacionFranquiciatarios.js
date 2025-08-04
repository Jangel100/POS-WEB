$(document).ready(function () {

    $('#tablaFactFran').DataTable({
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

    var txtFechaInicio = $('#fechaInicioFF').val();
    var txtFechaFin = $('#fechaFinFF').val();


    if (txtFechaInicio == '') {
        toastr.warning('Seleccione una Fecha Hasta', 'Fecha Hasta');
        return;
    }
    if (txtFechaFin == '') {
        toastr.warning('Seleccione una Fecha Del', 'Fecha Del');
        return;
    }

    $.get("/Reportes/ReporteFacturacionFranquiciatarios/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin, function (data) {
        console.log(data);
    });




    $("#tablaFactFran").dataTable({
        destroy: true,
        "ajax": {
            "url": "/Reportes/ReporteFacturacionFranquiciatarios/?fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin,
            "dataSrc": "",
        },
        "columns": [
            { "data": "socioDeNegocio" },
            { "data": "franquicia" },
            { "data": "fecha" },
            { "data": "fechaPago" },
            { "data": "status" },
            { "data": "personaDeContacto" },
            { "data": "foliPOS" },
            { "data": "documentoSAP" },
            { "data": "referenciaSAP" },
            { "data": "tipoFactura" },
            { "data": "total" },
            { "data": "cantidadPagada" },
            { "data": "restante" },            
            { "data": "toalVentaSinIva" },            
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