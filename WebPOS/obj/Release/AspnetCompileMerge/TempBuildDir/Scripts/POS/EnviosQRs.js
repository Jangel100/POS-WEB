


$(document).ready(function () {




    var userToken = localStorage.getItem("userToken");

    if (userToken == null) {
        $('#staticBackdropEnvioQR').modal('show');
    }    

    let latitud = "";
    let longitud = "";

    //console.log(navigator);
    //console.log(navigator.geolocation);

    if (navigator.geolocation) {
        const success = function (position) {
            latitud = position.coords.latitude;
            longitud = position.coords.longitude;
            $("#geolocalizacion").val(latitud + ", " + longitud);
        };
        const error = function (msg) {
            console.error(msg);
            alert("No se puede acceder a tu ubicación");
        };
        navigator.geolocation.getCurrentPosition(success, error, {
            enableHighAccuracy: true,
            timeout: 5000,
            maximumAge: 0
        });
    } else {
        alert("Es necesario permitir la ubicación en su navegador");
    }
        
    // Mostrar valores después de obtenerlos
    //console.log("Latitud: " + latitud);
    //console.log("Longitud: " + longitud);


});

function LogEntregaQR() {

    var user = $("#usuarioEQR").val().toString();
    var password = $("#contraseñaEQR").val().toString();

    if (user.trim() === "" || password.trim() === "") {
        toastr.warning("Ingrese usuario y contraseña");
        return true;
    }
    else {
        var Users = {
            "usuario": user,
            "password": password
        };

        var stringifydata = JSON.stringify(Users);
        $.ajax({
            type: "POST",
            url: '/Login/login',
            data: stringifydata,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {
                if (result != "SinUsuario") {
                    var data = JSON.parse(result);
                    if (data.Status == 'I') {

                        Swal.fire({
                            title: '¡Acceso Incorrecto!',
                            text: 'El usuario está inactivo',
                            icon: 'info', // success, error, warning, info, question
                            confirmButtonText: 'Aceptar'
                        });
                        //alert("Su cuenta ha sido inactivada. Pongase en contacto con el administrador del sistema para que le solicite la reactivación de la misma");
                    }
                    else {

                        $('#idUsuarioEQR').val(data.AdminUserID);                        
                        $('#staticBackdropEnvioQR').modal('hide');


                        // Guardar credenciales
                        localStorage.setItem("userToken", data.AdminUserID);

                        // Configurar un temporizador para borrarlas en 5 minutos (300000 ms)
                        setTimeout(() => {
                            localStorage.removeItem("userToken");
                            $('#idUsuarioEQR').val("");                        
                            console.log("Credenciales eliminadas.");
                        }, 300000);
                    }
                }
                else {
                    Swal.fire({
                        title: '¡Acceso Incorrecto!',
                        text: 'El usuario ó contraseña no existen',
                        icon: 'warning', // success, error, warning, info, question
                        confirmButtonText: 'Aceptar'
                    });
                }
            }
        })
    }
}

function CambiarStatus() {

    

    var userToken = localStorage.getItem("userToken");

    if (userToken == null) {
        location.reload();
    }

    var TableArticulos = new Array();

    var Fila = $('#tablaQrArticulos tr').length;
    $('#tablaQrArticulos tr').each(function (row, tr) {
        TableArticulos[row] = {
            "Id": Fila,
            "linea": $(tr).find('td:eq(0)').text(),
            "nombreArticulo": $(tr).find('td:eq(1)').text(),
            "cantidad": $(tr).find('td:eq(2)').text(),
            "cantidadAceptada": $(tr).find('td:eq(3) input').val(),
            "tiendaOrigen": $(tr).find('td:eq(4)').text(),
            "nombreOrigen": $(tr).find('td:eq(5)').text(),
            "tiendaDestino": $(tr).find('td:eq(6)').text(),
            "nombreDestino": $(tr).find('td:eq(7)').text()
        };
    });
    console.log(TableArticulos);

    TableArticulos.shift();

    var idUsuario = $('#idUsuarioEQR').val();
    var IDEnvio = $("#IDEnvio").val().trim();
    var Status = $("#Status").val().trim();
    var boton = "Recibir";
    var titulo = "";

    if (Status == "O") {
        titulo = "¿Estás seguro de entregar la mercancía para su envío?"
        boton = "Entregar";
    } else if (Status == "C") {
        titulo = "¿Confirmas que estás recibiendo la mercancía completa?"
    } else if (Status == "E") {
        titulo = "¿Estás entregando la mercancía completa al destino correcto?"
        boton = "Entregar";
    } else if (Status == "P") {
        titulo = "¿Confirmas que estás recibiendo la mercancía completa?"
    }
    var geolocalizacion = $("#geolocalizacion").val()
    var comentarios = $("#qrComentarios").val()

    data = {
        "IDEnvio": IDEnvio,
        "Status": Status,
        "listaDetalle": TableArticulos,
        "Geolocalizacion": geolocalizacion,
        "comentarios": comentarios,
        "idUsuario": idUsuario
    }


    Swal.fire({
        title: titulo,
        text: "El QR cambiará de estatus para su posterior lectura!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: boton,
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: "/EnviosQR/CambiarStatus",
                data: data,
                success: (result) => {
                    if (result == "1") {
                        Swal.fire({
                            title: "Estatus de QR Actualizado!",
                            text: "el QR se actualizo correctamente.",
                            icon: "success"
                        }).then((resul) => {
                            if (resul.isConfirmed) {
                                window.location.reload();
                            }
                        });
                    } else {
                        Swal.fire({
                            title: "Error!",
                            text: "Ocurrio un error al guardar los cambios!",
                            icon: "error",
                            confirmButtonText: "Continuar",
                        }).then((resul) => {
                        });
                    }
                }
            });
        }
    });





}