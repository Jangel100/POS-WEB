


function GetPedidoStatus() {

    $("#idVenta").val("");
    $("#idTienda").val("");
    $("#idVendedor").val("");
    $("#fechaPedido").val("");
    $("#statusPedido").val("");

    var folio = $('#folioPedido').val();
    var tienda = $('#idListaTiendas').val();

    if ( tienda == "") {
        toastr.warning("Selecciona una tienda");
        return;
    }
    if (folio == "") {
        toastr.warning("Ingrese el número de pedido");
        return;
    }

    $.get("/Modificaciones/GetPedidoModificar/?folio=" + folio + "&idTienda=" + tienda, function (data) {
        if (data.length == 0) {
            Swal.fire("El pedido no existe!");
            return;
        }

        $("#idVenta").val(data[0].Idventa);
        $("#idTienda").val(data[0].idstore);
        $("#idVendedor").val(data[0].Idusuario);
        $("#fechaPedido").val(data[0].fechaventa);
        $("#statusPedido").val(data[0].StatusVenta);
        $("#idFolioPos").val(data[0].Comentarios);

    });
}
function GuardarPedidoStatus() {

    var idVenta = $("#idVenta").val();
    if (idVenta == "") {
        toastr.warning("No hay pedido para modificar");
        return;
    }


    Swal.fire({
        title: "Deseas guardar los cambios?",
        showCancelButton: true,
        cancelButtonText: "Cancelar",
        confirmButtonText: "Guardar",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {
           var idVenta = $("#idVenta").val();
           var status =  $("#statusPedido").val();

            $.get("/Modificaciones/ModificarStatusVenta/?idVenta=" + idVenta + "&Status=" + status, function (data) {

                if (data == 1) {
                    BorrarFormulario();
                    Swal.fire("Cambios guardados!", "", "success");
                } else {
                    Swal.fire("Ocurrio un error no se guardaron los cambios!", "", "error");
                }
            });
            
        }
    });
}

function BorrarFormulario() {
    $("#folioPedido").val("");
    $("#idVenta").val("");
    $("#idTienda").val("");
    $("#idVendedor").val("");
    $("#fechaPedido").val("");
    $("#statusPedido").val("");
    $("#idFolioPos").val("");
    $("#idListaTiendas").val("");
}

function GetAbono(){

    var prefijoAbono = $("#prefijoAbono").val();
    var folioAbono = $("#folioAbono").val();

    if (prefijoAbono == "") {
        toastr.warning("Ingrese el prefijo del abono");
        return;
    }
    if (folioAbono == "") {
        toastr.warning("Ingrese el folio del abono");
        return;
    }

    var data = {
        "prefijo": prefijoAbono,
        "folio": folioAbono
    }
    $.ajax({
        type: "GET",
        url: "/Modificaciones/GetAbono",
        data: data,
        success: (resultado) => {
            console.log(resultado);

            if (resultado.Id == null) {
                toastr.warning("No exíste abono");
                return;
            }

            $("#idAbono").val(resultado.Id);
            $("#montoAbono").val(resultado.Monto);
        }, error: (error) => {
            toastr.danger(error);
        }
    });
}

function ActualizarMontoAbono() {
    var idAbono = $("#idAbono").val();
    if (idAbono == "") {
        toastr.warning("No hay abono seleccionado");
        return;
    }


    Swal.fire({
        title: "Está seguro de actualizar el monto a 0.00?",
        showCancelButton: true,
        cancelButtonText: "Cancelar",
        confirmButtonText: "Guardar",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {           

            $.get("/Modificaciones/ActualizarMontoAbono/?idAbono=" + idAbono, function (data) {

                if (data == 1) {
                    Swal.fire("Cambios guardados!", "", "success");
                    BorraDatosAbono()
                } else {
                    Swal.fire("Ocurrio un error no se guardaron los cambios!", "", "error");
                    BorraDatosAbono()
                }
            });
        }
    });

}

function EliminarAbono() {
    var idAbono = $("#idAbono").val();
    if (idAbono == "") {
        toastr.warning("No hay abono seleccionado");
        return;
    }


    Swal.fire({
        title: "Está seguro de eliminar el abono?",
        showCancelButton: true,
        cancelButtonText: "Cancelar",
        confirmButtonText: "Guardar",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {
           

            $.get("/Modificaciones/EliminarAbono/?idAbono=" + idAbono, function (data) {
                if (data == 1) {
                    Swal.fire("Abono eliminado!", "", "success");
                    BorraDatosAbono()
                } else {
                    Swal.fire("Ocurrio un error no se guardaron los cambios!", "", "error");
                    BorraDatosAbono()
                }
            });
        }
    });
}

function BorraDatosAbono() {
    $("#prefijoAbono").val("");
    $("#folioAbono").val("");
    $("#idAbono").val("");
    $("#montoAbono").val("");
}

function GetCompra() {
    var idTienda = $("#idTiendaCompra").val();
    var folioCompra = $("#folioCompra").val();
    if (idTienda == '' ) {
        toastr.warning("Ingrese la tienda");
        return;
    }
    if (folioCompra == '') {
        toastr.warning("Ingrese folio de la compra");
        return;
    }
    var parametros = {
        idTienda: idTienda
        , idCompra: folioCompra
    }

    $.ajax({
        type: "POST",
        url: "/Modificaciones/GetCompraCancelar",
        data: parametros ,
        dataType: "json",
        success: (result) => {
            var dataset = result;
            var result1 = result;

            var idCompra = dataset[0].U_FOLPOS;
            var statusCompra = dataset[0].Status;
            var facturaSAP = dataset[0].DocumentoSAP;
           
            if (statusCompra = "CA")
            {
                $("#idCompra").val(idCompra);
                $("#botonCancelarCompra").prop('disabled', false);
            }
            else
            {
                $("#botonCancelarCompra").prop('disabled', true);
            }
            var columns = "";

            if (dataset != null) {
                var spanish = {
                    "processing": "Procesando...",
                    "lengthMenu": "Mostrar _MENU_ registros",
                    "zeroRecords": "No se encontraron resultados",
                    "emptyTable": "Ningún dato disponible en esta tabla",
                    "info": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
                    "infoEmpty": "Mostrando registros del 0 al 0 de un total de 0 registros",
                    "infoFiltered": "(filtrado de un total de _MAX_ registros)",
                    "search": "Buscar por tienda:",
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

                var tableT = $("#tablaCancelacionCompras").dataTable({
                    destroy: true,
                    language: spanish,
                    //scrollX: true,
                    iDisplayLength: 12,
                    select: false,
                    data: result1,
                    columns: [
                        //{ title: "IdInterno", data: "IdInterno" },
                        { title: "Folio Pos", data: "U_FOLPOS" },
                        { title: "Documento SAP", data: "DocumentoSAP" },
                        { title: "Referencia SAP", data: "ReferenciaSAP" },
                        { title: "Artículo", data: "Articulo" },
                        { title: "Cantidad", data: "Cantidad" },
                        //{ title: "Linea SAP", data: "LineaSAP" },
                        { title: "Fecha SAP", data: "FechaSAP" },
                        { title: "Socio de Negocio", data: "Socio" },
                        { title: "Usuario", data: "Usuario" },
                        { title: "Tienda", data: "Tienda" },
                        { title: "Status", data: "StatusCompra" },
                        //{ title: "Id Comrpa", data: "btnDownloadcompra" }
                    ],
                    "columnDefs": [
                        { "type": "numeric-comma", targets: 3 }
                    ],
                    "lengthChange": false,
                    "responsive": true,
                    "rowReorder": {
                        "selector": 'td:nth-child(2)'
                    },
                    "fixedHeader": {
                        "header": true
                    },
                    dom: 'Bfrtip',
                    buttons: [
                        'excel'
                    ]
                });
            }
            else {
                $(".DTFC_Cloned tbody").empty();
                $("#tablaCancelacionCompras").dataTable().empty();
            }
            //Tiempo para cerrar el modal loading
            setTimeout(function () { $("#modalLoading").modal("hide"); },
                5000);
            //Se agrega icono al boton excel
            $('.buttons-excel').prepend('<i class="fa fa-file-excel-o" aria-hidden="true"></i>');
        },
        error: (xhr) => {
            console.log(xhr.responseText);
            alert("Ha ocurrido un error al generar la consulta del reporte");
            $("#modalLoading").modal("hide");
        }
    });
}

function CancelarCompra() {
    var idCompra = $("#idCompra").val();
    if (idCompra == "") {
        toastr.warning("No hay compra por cancelar");
        return;
    }
    Swal.fire({
        title: "¿Está seguro?",
        html: "¡No podrás revertir esto! </br> escribe un comentario",        
        showCancelButton: true,
        icon: "warning",
        input: "text",
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "¡Si, cancelar orden!",
        cancelButtonText: "¡No!",
        customClass: {
            validationMessage: 'my-validation-message',
        },
        preConfirm: (value) => {
            if (!value) {
                Swal.showValidationMessage('<i class="fa fa-info-circle"></i> El comentario es requerido')
            }
        },
    }).then((result) => {
        if (result.isConfirmed) {
            var comentario = result.value; 
            $.get("/Modificaciones/CancelarCompra/?idCompra=" + idCompra + "&comentario=" + comentario, function (data) {
                if (data == 1) {
                    Swal.fire("Se envío notificación al área de facturación para cancelar la compra: </br> </br> OCPOS-" + idCompra, "", "success");
                    BorrarFormularioCompra();
                } else {
                    Swal.fire("Ocurrio un error, no se guardaron los cambios!", "", "error");
                    BorrarFormularioCompra();
                }
            });
        }
    });
}

function BorrarFormularioCompra() {
    $(".DTFC_Cloned tbody").empty();
    $("#tablaCancelacionCompras").dataTable().empty();
    $("#folioCompra").val("");
    $("#idTiendaCompra").val("");
    $("#botonCancelarCompra").prop('disabled', true);
}



