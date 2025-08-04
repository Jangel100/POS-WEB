var table;

ConsultasF = {
    GetClientesF: function () {
        $('#txtClienteConsultF').attr("autocomplete", true);
        $('#txtClienteConsultF').autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: "/VentasConsultasFranquicias/GetInfoClienteConsultasF",
                    type: "POST",
                    dataType: "json",
                    data: { Prefix: request.term },
                    success: function (data) {
                        response($.map(data, function (item) {
                            return { id: item.Id, label: item.Nombre, value: item.Nombre };
                        }))

                    }
                })
            }, select: function (event, ui) {
                $('input[name=txtidClienteConsultaF]').val(ui.item.id);
                ConsultasF.GetPeriodoF(ui.item.id);

                var Folio = null, Periodo = null, Pedido = null;
                if ($('#cmbFolioConsultF').val() > 0) {
                    Folio = $('#cmbFolioConsultF').val();
                }

                if ($('#cmbPeriodoConsultF').val() > 0) {
                    Periodo = $('#cmbPeriodoConsultF').val();
                }

                ConsultasF.GetPedidoBusquedaF($('input[name=txtidClienteConsultaF]').val(), Periodo, '', Folio, 0, null);
            }
        });
    },
    GetPeriodoF: function (idCliente) {
        var clientes = {
            'id': idCliente
        };

        $.ajax({
            type: "POST",
            url: '/VentasConsultasFranquicias/GetPeriodoClienteConsultasF',
            data: "{'clientes':" + JSON.stringify(clientes) + "}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {

                $('#cmbPeriodoConsultF').empty();
                $("#cmbPeriodoConsultF").append('<option value=0 >Seleccione un Periodo</option>');
                for (var i = 0; i <= result.length - 1; i++) {
                    $("#cmbPeriodoConsultF").append('<option value=' + result[i].Periodo + '>' + result[i].Periodo + '</option>');
                }
            },
            error: function (xhr) {
                console.log(xhr.responseText);
                alert("Error has ocurred..");
            }
        });
    },
    GetDiaF: function () {
        $('#cmbPeriodoConsultF').change(function () {
            $("#tblConsultaPedidosF").dataTable().empty();

            var periodo = {
                'idCliente': $('input[name=txtidClienteConsultaF]').val(),
                'Periodo': $('#cmbPeriodoConsultF').val()
            };

            $.ajax({
                type: "POST",
                url: '/VentasConsultasFranquicias/GetDiaClienteConsultasF',
                data: "{'periodo':" + JSON.stringify(periodo) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {

                    $('#cmbDiaConsultF').empty();
                    $("#cmbDiaConsultF").append('<option value=0 >Seleccione Dia</option>');
                    for (var i = 0; i <= result.length - 1; i++) {
                        $("#cmbDiaConsultF").append('<option value=' + result[i].dia + '>' + result[i].dia + '</option>');
                    }
                },
                error: function (xhr) {
                    console.log(xhr.responseText);
                    alert("Error has ocurred..");
                }
            });
        });
    },
    GetFolioF: function () {
        $('#cmbDiaConsultF').change(function () {
            var periodo = {
                'idCliente': $('input[name=txtidClienteConsultaF]').val(),
                'Periodo': $('#cmbPeriodoConsultF').val(),
                'Dia': $("#cmbDiaConsultF").val()
            };

            $.ajax({
                type: "POST",
                url: '/VentasConsultasFranquicias/GetFolioClienteConsultasF',
                data: "{'periodo':" + JSON.stringify(periodo) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {

                    $('#cmbFolioConsultF').empty();
                    $("#cmbFolioConsultF").append('<option value=0 >Seleccione Folio</option>');
                    for (var i = 0; i <= result.length - 1; i++) {
                        $("#cmbFolioConsultF").append('<option value=' + result[i].FolioPref + '>' + result[i].FolioPref + '</option>');
                    }
                },
                error: function (xhr) {
                    console.log(xhr.responseText);
                    alert("Error has ocurred..");
                }
            });
        });
    },
    GetPedidoBusquedaF: function (IdCliente, Fecha, Prefijo, Folio, Boton, Pedido) {

        var pedido = {
            'IdCliente': IdCliente,
            'Fecha': Fecha,
            'Prefijo': Prefijo,
            'Folio': Folio,
            'Boton': Boton,
            'Pedido': Pedido
        };

        $.ajax({
            type: "POST",
            url: '/VentasConsultasFranquicias/GetClientePedidoConsultF',
            data: "{'pedido':" + JSON.stringify(pedido) + "}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                ConsultasF.ShowDataTablePedidoF(result);
            },
            error: function (xhr) {
                console.log(xhr.responseText);
                toastr.error("Error has ocurred..");
            }
        });
    },
    ShowDataTablePedidoF: function (result) {
        var dataset = result

        if (dataset != null) {
            var columnDefs = [];
            //loop for populating column defs
            for (let k in dataset[0]) {
                if (columnDefs.indexOf(k) === -1) {
                    columnDefs.push({ width: 200, targets: 0, title: dataset[0][k] });
                }
            }
            //loop for populating data
            var data = [];
            for (let j of dataset) {
                var arr = [];
                for (let k in j) {
                    if (columnDefs.indexOf(k) === -1) {
                        arr.push(j[k]);
                    }
                }
                data.push(arr);
            }

            var spanish = {
                "processing": "Procesando...",
                "lengthMenu": "Mostrar _MENU_ registros",
                "zeroRecords": "No se encontraron resultados",
                "emptyTable": "Ningún dato disponible en esta tabla",
                "info": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                "infoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                "infoFiltered": "(filtrado de un total de _MAX_ registros)",
                "search": "Buscar:",
                "infoThousands": ",",
                "loadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "Primero",
                    "sLast": "Último",
                    "sNext": "Siguiente",
                    "sPrevious": "Anterior"
                },
                " oAria ": {
                    " sSortAscending ": ": Activar para ordenar la columna de manera ascendente ",
                    " sSortDescending ": ": Activar para ordenar la columna de manera descendente "
                }
            }

            table = $("#tblConsultaPedidosF").dataTable({
                destroy: true,
                language: spanish,
                //searching: false,
                ////scrollX: true,
                //scrollCollapse: true,
                scrollX: true,
                fixedColumns: false,
                select: true,
                data: data,
                columns: [
                    { visible: false, title: "id", },
                    { title: "Venta" },
                    { title: "Abono" },
                    { title: "Fecha Abono" },
                    { title: "Fecha Recibo" },
                    { title: "Monto Pagado" }, //formato
                    { title: "Estatus del Pedido" },
                    { title: "Factura" },
                    { title: "Complemento de Pago" },
                    { 'data': null, title: 'Pedido', wrap: true, "render": function (item) { return '<div class="btn-group"> <button type="button" id="btnFacturaPdfF" onclick="ConsultasF.GetPedidoPDFF()" value="0" class="btn btn-success btn-sm" aria-label="Left Align" data-toggle="modal" data-target="#myModal"><span class="fa fa-download"></span> Imprimir</button></div>' } },
                    { 'data': null, title: 'Abono', wrap: true, "render": function (item) { return ' <button type="button" id ="btnAbonoPdfF"  onclick="ConsultasF.GetAbonoPDFF()" value="1" class="btn btn-warning btn-sm  aria-label="Left Align" data-toggle="modal" data-target="#myModal""><span class="fa fa-download"></span>Imprimir</button>' } },
                    { 'data': null, title: 'Editar Desc', wrap: true, "render": function (item) { return ' <button type="button" id ="btnEditarPedidoF" onclick="getDetallesVentaF()" class="btn btn-secondary btn-sm  aria-label="Left Align""><span class="fa fa-edit"></span>Editar Desc</button>' } },
                    //{ title: "Editar Desc" },

                ],
                "pageLength": 10,
                "lengthChange": false,
                "responsive": true,
                "rowReorder": {
                    "selector": 'td:nth-child(2)'
                },
                "fixedHeader": {
                    "header": true
                }
            });

            $('#tblConsultaPedidosF tbody').on('click', 'tr', function () {
                var data = table.api().row(this).data();

            });
        }
        else {
            $(".DTFC_Cloned tbody").empty();
            $("#tblConsultaPedidosF").dataTable().empty();
        }
    },
    SearchPedidoF: function () {
        $('#btnPedidoConsultF').click(function () {
            if ($('#txtPedidoConsultF').val() != "") {
                ConsultasF.GetPedidoBusquedaF(null, null, '', null, 1, $('#txtPedidoConsultF').val());
            }
            else {
                toastr.warning('Introduzca un folio a buscar');
            }
        });
    },
    GetAbonoPDFF: function () {

        $('#tblConsultaPedidosF tbody').on('click', 'tr', function () {
            var data = table.api().row(this).data();
            let URLactual = window.location;
            let Url = URLactual.toString().split('/');
            //if (Url[2] == "localhost:44370") {
            //    Url[2] = "170.245.190.28:89";
            //}
            let rutaReports = 'http://' + Url[2] + '/VentasRPTS/Download_AbonoVentaDormimundo_PDF?IdAbono=' + data[0] + '';
            window.location = rutaReports.replace("''", "");
        });
    },
    GetPedidoPDFF: function () {
        $('#tblConsultaPedidosF tbody').on('click', 'tr', function () {
            var data = table.api().row(this).data();
            let URLactual = window.location;
            let Url = URLactual.toString().split('/');

            let rutaReports = 'http://' + Url[2] + '/VentasRPTS/Download_PedidoVentaDormimundoFranquicias_PDF?IDVENTA=' + data[0] + '';

            //window.location.href = "/VentasRPTS/Download_PedidoVentaDormimundo_PDF?IDVENTA=" + data[0];

            window.location = rutaReports.replace("''", "");
        });
    },
    GetPedidoxFolioPrefijoF: function () {
        $('#cmbFolioConsultF').change(function () {
            ConsultasF.GetPedidoBusquedaF($('input[name=txtidClienteConsultaF]').val(), $('#cmbPeriodoConsultF').val(), $('#cmbFolioConsultF').val().split('-')[0], $('#cmbFolioConsultF').val().split('-')[1], 0, null);
        });
    },
    ClearFiltroF: function () {
        $('#btnNuevoFiltroF').click(function () {
            $('#txtClienteConsultF').val('');
            $('#cmbPeriodoConsultF').val(0);
            $('#cmbDiaConsultF').val(0);
            $('#cmbFolioConsultF').val(0);
            $('#txtPedidoConsultF').val('');

            $("#tblConsultaPedidosF").dataTable().empty();
        });
    },
    GetFacturaPDFF: function (id, doc, fechaventa) {
        if (id != null) {
            if (doc == 1) {
                doc = "Factura";
            } else { doc = "Complemento"; }
            $.ajax({
                type: 'POST',
                url: '/VentasConsultasFranquicias/GetCFDIF',
                data: "{ 'IdAbono': '" + id + "','Documento':'" + doc + "','fechaventa':'" + fechaventa + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data == "No existe archivo") {
                        MessageError("El pdf que esta intentando accesar aun no se a creado,intentelo mas tarde ...");
                        return;
                    } else {
                        window.location.href = "/VentasConsultasFranquicias/Download_FactPDF?source=" + data;
                    }
                }
            });
        }
    },
    GetComplementoPDFF: function (id) {
        if (id != null) {
            $.ajax({
                type: 'POST',
                url: '/VentasConsultasFranquicias/GetCFDIF',
                data: "{ 'IdAbono': '" + id + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    if (data == "No existe archivo") {
                        MessageError("El pdf que esta intentando accesar aun no se a creado,intentelo mas tarde ...");
                        return;
                    } else {
                        window.location.href = "/VentasConsultasFranquicias/Download_FactPDF?source=" + data;
                    }
                }
            });
        }
    }

}

$(document).ready(function () {
    ConsultasF.GetClientesF();
    ConsultasF.GetDiaF();
    ConsultasF.GetFolioF();
    ConsultasF.SearchPedidoF();
    ConsultasF.GetPedidoxFolioPrefijoF();
    ConsultasF.ClearFiltroF();
});

//ShowDataTable: function (result) {
//    var data = result;
//    if (data != null) {
//        $("#tblConsultaPedidos  tr:gt(0)").remove();
//        for (var i = 0; i <= data.length - 1; i++) {
//            var table = $("#tblConsultaPedidos > tbody");
//            table.append("<tr id='row" + i + "'>" +
//                "<td>" + data[i].id + "</td>" +
//                "<td>" + data[i].venta + "</td>" +
//                "<td>" + data[i].abono + "</td>" +
//                "<td>" + data[i].fechareciboOutput + "</td>" +
//                "<td>" + data[i].fechaventaOutput + "</td>" +
//                "<td>" + data[i].motopagado + "</td>" +
//                "<td>" + data[i].Reimprimir + "</td>" +
//                "<td>" + '<div class="btn-group"> <button type="button" id="btnFacturaPdf" onclick="Consultas.GetPedidoPDF()" value="0" class="btn btn-success" aria-label="Left Align" data-toggle="modal" data-target="#myModal">  <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span>Imprimir</button></div>' + "</td>" +
//                "<td>" + '<div class="btn-group"> <button type="button" id ="btnAbonoPdf"  onclick="Consultas.GetAbonoPDF()" value="1" class="btn btn-warning" data-toggle="modal" data-target="#myModal">Imprimir</button></div>' + "</td>" +
//                "<td>" + '<div class="btn-group"> <button type="button" onclick="Consultas.GetFacturaPDF()" value="3" class="btn btn-warning" data-toggle="modal" data-target="#myModal">Imprimir</button></div>' + "</td>" +
//                "</tr>");
//        }
//    }
//    else {
//        $(".DTFC_Cloned tbody").empty();
//        $("#tblConsultaPedidos").dataTable().empty();
//    }
//}

function MessageError(message) {
    toastr.options.timeOut = 6000;
    toastr.warning(message);
    return;
}
function AlertNotification(title, text, icon) {
    Swal.fire(title, text, icon)
}

function getDetallesVentaF() {

    $("#IdDetalleF").val("");
    $("#CantDescuentoF").val("");
    $("#CantEfectivoDescuentoF").val("");
    var folio = $('#txtPedidoConsultF').val();

    if (folio == "") {        
        toastr.warning("Ingrese el número de pedido");        
        return;
    }

    $('#editarDescuentoModalF').modal('show');
    $.get("/VentasConsultasFranquicias/GetDetallesVentasF/?folio=" + folio, function (data) {
        var contenido = "";
        data.forEach(function (data) {
            console.log(data);
            contenido += "<tr>";
            contenido += "<td> " + data.IdVenta + "</td>";
            contenido += "<td> " + data.Nombre + "</td>";
            contenido += "<td> " + data.Cantidad + "</td>";
            contenido += "<td> " + data.Descuento + "</td>";
            contenido += "<td> " + data.IVA + "</td>";
            contenido += "<td> " + data.PUnitario + "</td>";
            contenido += "<td> " + data.Total + "</td>";
            contenido += "</tr>";
        });
        document.getElementById("contenidoVentasF").innerHTML = contenido;
    });


}

function GuardarDescuentoF() {
    var id = $("#IdDetalleF").val();
    var descuento = $("#CantDescuentoF").val();
    var cantidadDinero = $("#CantEfectivoDescuentoF").val();


    if (id == "") {
        toastr.warning("Ingrese un ID");
        return;
    }

    if (descuento == "" && cantidadDinero =="") {
        toastr.warning("Ingrese Descuento");
        return;
    }

    if (descuento != "" && cantidadDinero != "") {
        toastr.warning("Solo debe ingresar una cantidad");
        return;
    }



    $.get("/VentasConsultasFranquicias/InsertarDescuentoF/?id=" + id + "&descuento=" + descuento + "&Cantidad=" + cantidadDinero, function (data) {

        if (data == 1) {
            toastr.success("DESCUENTO APLICADO CORRECTAMENTE");
            getDetallesVentaF();

        } else {
            toastr.error("Error, comuníquese con el departramente de sistemas");
            console.log("Error al insertar el descuento en /VentasConsultasFranquicias/InsertarDescuento/ ")
        }

    });


}