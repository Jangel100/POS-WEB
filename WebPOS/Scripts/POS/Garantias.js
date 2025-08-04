function ConfirmaGarantia() {   
    
    var txtFranquicia = $("#Franquicia").val();
    var txtTienda = $("#Tienda").val();
    var txtCiudad = $("#Ciudad").val();
    var txtFechaVenta = $("#Fechaventa").val();
    var txtFechaGarantia = $("#Fechagarantia").val();
    var rHundimiento = $('#Hundimiento').prop('checked');
    var rResortes = $('#Resortes').prop('checked');
    var rTela = $('#Tela').prop('checked');
    var rOtros = $('#Otros').prop('checked');
    var txtOtros = $("#txtOtros").val();
    var sModelo = $("#Modelo").val();
    var txtCliente = $("#Cliente").val();
    var txtDireccion = $("#Direccion").val();
    var txtSolicita = $("#Solicita").val();
    var txtEmail = $("#Email").val();
    var txtPedido = $("#Pedido").val();
    var txtAutoriza = $("#Autoriza").val();
    var txtComentarios = $("#Comentarios").val();
    var txtModelo = $("#Modelo option:selected").text();    
    var fArchivo = $("#Archivo").val();
    var txtnombreArchivo = "";
    if (txtFranquicia == "") {
        toastr.warning("ingrese una franquicia");
        return;
    }
    if (txtTienda == "") {
        toastr.warning("ingrese una tienda");
        return;
    }
    if (txtCiudad == "") {
        toastr.warning("ingrese una ciudad");
        return;
    }
    if (txtFechaVenta == "") {
        toastr.warning("ingrese una fecha de venta");
        return;
    }
    if (txtFechaGarantia == "") {
        toastr.warning("ingrese una fecha de garantía");
        return;
    }

    if (txtFechaVenta != "" && txtFechaGarantia != "") {
        var fecha1 = new Date(txtFechaVenta);
        var fecha2 = new Date(txtFechaGarantia);

        if (fecha1 >= fecha2) {
            toastr.warning('La fecha de la venta  no puede ser mayor o igual a la fecha de la garantía', 'Fechas Incorrectas');
            return;
        }
    }

    if (rHundimiento == false && rResortes == false && rTela == false) {
        if (rOtros == false) {
            toastr.warning('debe seleccionar mínimo un defecto');
            return;
        } else {
            if (txtOtros == '') {
                toastr.warning('debe especificar el defecto si selecciono el defecto "otros"');
                return;
            }
        }
    }

    if (rOtros == true && txtOtros=='') {
        toastr.warning('debe especificar el defecto si selecciono el defecto "otros"');
        return;
    }
    if (sModelo == "") {
        toastr.warning("ingrese un modelo de articulo");
        return;
    }
    if (txtCliente == "") {
        toastr.warning("ingrese un cliente");
        return;
    }
    if (txtDireccion == "") {
        toastr.warning("ingrese dirección del cliente");
        return;
    }
    if (txtSolicita == "") {
        toastr.warning("ingrese quien solicita la garantía");
        return;
    }
    if (txtEmail == "") {
        toastr.warning("ingrese un email");
        return;
    }
    if (txtPedido == "") {
        toastr.warning("ingrese un pedido");
        return;
    }
    if (txtAutoriza == "") {
        toastr.warning("ingrese quien autoriza");
        return;
    }
    if (fArchivo == "") {
        toastr.warning("ingrese un archivo zip");
        return;
    }

    var extencionarchivo = $("#Archivo").val().split('.');
    if (extencionarchivo[1] != "zip") {
        toastr.warning("ingrese un archivo zip");
        return;
    } else {
        txtnombreArchivo = ($("#Archivo"))[0].files[0].name;
        //alert(txtnombreArchivo);
    }

     
    

    //creamos Objeto de clase Garantías
    const garantia = new Object();
    garantia.Franquicia = txtFranquicia;
    garantia.Tienda = txtTienda;
    garantia.FechaVentaString = txtFechaVenta;
    garantia.FechaGarantiaString = txtFechaGarantia;
    garantia.Cliente = txtCliente;
    garantia.Direccion = txtDireccion;
    garantia.QuienSol = txtSolicita;
    garantia.ItemName = sModelo;
    garantia.NombreModelo = txtModelo;
    garantia.Auditor = txtAutoriza;
    garantia.e_mail = txtEmail;
    garantia.rutaArchivo = txtnombreArchivo;
    garantia.Comentarios = txtComentarios;
    garantia.pedidoPOS = txtPedido;
    garantia.Hundimiento = rHundimiento;
    garantia.Resortes = rResortes;
    garantia.Tela = rTela;
    garantia.Otros = rOtros;
    garantia.OtrosComentarios = txtOtros;
     garantia.Ciudad = txtCiudad;



    



    $.ajax
        ({            
            url: "/Garantias/CrearGarantia/",
            type: "POST",                       
            data: garantia,
            success: function (idGarantia) {

                if (idGarantia == 0) {
                    Swal.fire("Ocurrio un error al guardar la garantia!", "", "error");                    
                    //toastr.error('NO se registro la garantía', 'Error en Garantía');
                    return;
                }   

                //creamo objeto para Archivo ZIP
                var Archivo = ($("#Archivo"))[0].files[0];

                var formData = new FormData();
                formData.append('archivo', Archivo);
                formData.append('idGarantia', idGarantia);

                $.ajax
                    ({
                        type: 'POST',
                        url: "/Garantias/GuardarArchivo/",
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function (data) {
                            if (data == 1) {
                                Swal.fire("Se registro con éxito la garantía", "", "success");
                                //toastr.success('Se registro con éxito la garantía', 'Garantía Registrada');
                                borrarDatos();
                            } else {
                                Swal.fire("NO se registro la garantía, error al envíar correo  o guardar los archivos.", "", "success");
                                //toastr.error('NO se registro la garantía, error al envíar correo  o guardar los archivos.', 'Error en Garantía');
                            }
                        }, error: function (data) {
                            console.log(data)
                        }
                    });


            }
        });
}

function borrarDatos() {
    $("#Franquicia").val("");
    $("#Tienda").val("");
    $("#Ciudad").val("");
    $("#Fechaventa").val("");
    $("#Fechagarantia").val("");
    $('#Hundimiento').prop('checked', false);
    $('#Resortes').prop('checked', false);
    $('#Tela').prop('checked', false);
    $('#Otros').prop('checked', false);
    $("#txtOtros").val("");
    $("#Modelo").val("");
    $("#Cliente").val("");
    $("#Direccion").val("");
    $("#Solicita").val("");
    $("#Email").val("");
    $("#Pedido").val("");
    $("#Autoriza").val("");
    $("#Comentarios").val("");
    $("#Archivo").val("");
}