$(document).ready(function () {

    $('#tablaReporteVentas').DataTable({
        destroy: true,

        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [10, 15, 20, -1],
            [10, 15, 20, "Todos"] // change per page values here
        ],
        buttons: [
            'csv', 'excel'
        ],
        scrollY: true,
        scrollX: true,
        dom: 'Bfrtip'
    });


    var ctx = document.getElementById("graficaVentas").getContext("2d");
    var myChart = new Chart(ctx, {
        type: "bar",
        data: {
            labels: ['Miercoles', 'Jueves', 'Viernes', 'Sabado', 'Domingo', 'Lunes', 'Martes'],
            datasets: [{
                label: 'Garfica de Ventas',
                data: [8530, 12200, 8245, 2300]
            }]
        }
    });


    var ctx2 = document.getElementById("graficaVentas2").getContext("2d");
    var myChart2 = new Chart(ctx2, {
        type: "pie",
        data: {
            labels: ["Meta Abarcada", "Meta Faltante"],
            datasets: [{
                label: 'Garfica de Ventas',
                data: [35842, 15250]
            }]
        }


    });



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



function GenerarReporteVentas() {
    var idTienda = $('#idTienda').val();
    var txtFechaInicio = $('#fechaInicial').val();
    var txtFechaFin = $('#fechaFinal').val();



    if (txtFechaInicio == '') {
        $("fechaInicial").addClass("required");
        $("fechaInicial").css('outline-color', 'red');
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Fecha inicial es obligatoria!",
        });
        return;
    }
    if (txtFechaFin == '') {
        $("fechaFinal").addClass("required");
        Swal.fire({
            icon: "error",
            title: "Oops...",
            text: "Fecha final es obligatoria!",
        });
        return;
    }


    $("#tablaReporteVentas").dataTable({
        destroy: true,
        "ajax": {
            "url": "/ReporteVentas/ObtenerReporteVentas/?idTienda=" + idTienda + "&fechaDel=" + txtFechaInicio + "&fechaHasta=" + txtFechaFin,
            "dataSrc": "",
            type: 'GET'
        },
        "columns": [
            { "data": "ID" },
            { "data": "Fecha" },
            { "data": "FechaCFDI" },
            { "data": "Tienda" },
            { "data": "Tipo_Documento" },
            { "data": "Documento" },
            { "data": "Facturado" },
            { "data": "Vendedor" },
            { "data": "Cliente" },
            { "data": "Status_Venta" },
            { "data": "Codigo_Articulo" },
            { "data": "Linea" },
            { "data": "Articulo" },
            { "data": "Lista_de_Precios" },
            { "data": "Cantidad" },
            { "data": "Origen" },
            { "data": "Precio_unitario" },
            { "data": "Descuento" },
            { "data": "subTotal" },
            { "data": "IVA" },
            { "data": "TotalLinea" },
            { "data": "Total_Venta" },
            { "data": "Monto_pagado" },
            { "data": "Saldo" },
            { "data": "Codigo_Cliente_SAP" },
            { "data": "Cliente_SAP" },
            { "data": "Comentarios" },
            { "data": "Fecha_de_Entrega" },
            { "data": "Fecha_Completado" },
        ],
        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [10, 15, 20, -1],
            [10, 15, 20, "Todos"] // change per page values here
        ],
        buttons: [
            'csv', 'excel'
        ],
        scrollY: true,
        scrollX: true,
        dom: 'Bfrtip'
    });


}

function Agenda() {
    window.location.replace("/Home/Agenda");
}

function OcultarChecklistFisica() {
    //$("#ckecklistFisica").css("display", "none");
    Swal.fire({
        title: "¿Desea enviar las respuestas?",
        confirmButtonText: "Enviar",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {
            EnviasRespuestasVentum();
            Swal.fire({
                title: "Buen trabajo!",
                text: "se enviaron tus respuestas!",
                icon: "success",
                confirmButtonText: "Continuar",
            }).then((resul) => {                
                //window.location.replace("/Home/CheckListOperativo");
                //$('#btnNext').on('click');
                $('#btnPreguntasFisicas').hide();
                
            });

        }
    });
}


function OcultarChecklistOperativa() {
    //$("#ckecklistFisica").css("display", "none");
    Swal.fire({
        title: "¿Desea enviar las respuestas?",
        confirmButtonText: "Enviar",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {
            $('#btnPreguntasOperativas').hide();
            Swal.fire({
                title: "Buen trabajo!",
                text: "se enviaron tus respuestas!",
                icon: "success",
                confirmButtonText: "Continuar",
            }).then((resul) => {
                //window.location.replace("/Home/Informacion");    
                //GenerarReporteCotizaciones();
            });

        }
    });    
}


function IrVentasPOS() {
    $('#entregasHoy').show();
    $('#AgendaVendedorPg').hide();
    
}



function GenerarReporteCotizaciones() {
    // Fecha actual
    var fechaActual = new Date();

    // Día 1 del mes actual
    var primerDia = new Date(fechaActual.getFullYear(), fechaActual.getMonth(), 1);

    // Último día del mes actual
    var ultimoDia = new Date(fechaActual.getFullYear(), fechaActual.getMonth() + 1, 0);

    // Función para formatear en YYYY-MM-DD
    function formatearFecha(fecha) {
        var año = fecha.getFullYear();
        var mes = String(fecha.getMonth() + 1).padStart(2, '0');
        var dia = String(fecha.getDate()).padStart(2, '0');
        return año + '-' + mes + '-' + dia
    }

    // Obtener fechas formateadas
    var fechaInicio = formatearFecha(primerDia);
    var fechaFin = formatearFecha(ultimoDia);

    $("#tablaCotizacionAgenda").dataTable({
        destroy: true,
        "ajax": {
            "url": "/Cotizacion/ReporteCotizacion/?fechaDel=" + fechaInicio + "&fechaHasta=" + fechaFin,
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
                    return " <button class='btn btn-success btn-sm' onclick=DescargarCotizacionAgenda("+data+")> Descargar </button> ";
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


function DescargarCotizacionAgenda(IdCotizacion) {
    IdCotizacion = parseInt(IdCotizacion);
    window.location.href = "/VentasRPTS/Download_CotizacionDormimundo_PDF?IDCOTIZACION=" + IdCotizacion;
    setTimeout(Confirmacion(IdCotizacion), 10000);
}

