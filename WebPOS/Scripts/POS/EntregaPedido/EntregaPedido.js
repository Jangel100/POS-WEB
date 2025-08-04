$(document).ready(function () {
    //$('#staticBackdrop').modal('show');
});

function LogEntregaPedido() {

    var user = $("#usuarioEP").val().toString();
    var password = $("#ContraseñaEP").val().toString();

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

                        $('#idUsuarioEP').val(data.AdminUserID)
                        $('#staticBackdrop').modal('hide');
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

function PrimerEscaneo() {
    Swal.fire({
        title: "¿Desea realizar el primer escaneo?",
        confirmButtonText: "Realizar primer escaneo",
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {

            var idventa = $('#IdVentaEP').val();
            var idUsuario = $('#idUsuarioEP').val();

            let datos = {
                "idVenta": idventa,
                "idUsuario": idUsuario
            }

            $.ajax({
                type: "GET",
                url: "/EntregaPedido/PrimerEscaneo",
                data: datos,
                success: (result) => {
                    if (result == 'ok'){
                        Swal.fire({
                            title: "Buen trabajo!",
                            text: "Se realizó el primer escaneo!",
                            icon: "success",
                            confirmButtonText: "Continuar",
                        }).then((resul) => {
                            location.reload();
                        });
                    }
                    else {                       
                            Swal.fire({
                                title: "Ocurrio un error!",
                                text: "No se pudo realizar el escaneo!",
                                icon: "error",
                                confirmButtonText: "Continuar",
                            }).then((resul) => {
                                location.reload();
                            });

                          }                   
                }
                , error: (result) => {
                    Swal.fire({
                        title: "Ocurrio un error!",
                        text: "No se pudo realizar el escaneo!",
                        icon: "error",
                        confirmButtonText: "Continuar",
                    }).then((resul) => {
                        location.reload();
                    });
                }
            });




        }
    });
}