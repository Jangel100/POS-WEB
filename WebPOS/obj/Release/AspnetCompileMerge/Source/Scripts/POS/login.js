login = {
    modalLogin: function () {
        //$("#ext-gen11").click(function () {
        //    $("#LoginModal").modal({ backdrop: 'static', keyboard: false });
        //    login.Acceso();
        //});
    },
    Acceso: function () {
        $("#btnAceptar").click(function (e) {
            e.preventDefault();

            var user = $("#txtUsername2").val().toString();
            var password = $("#txtPassword2").val().toString();

            if (user.trim() === "" || password.trim() === "") {
                toastr.warning("Ingrese usuario y contraseña");
                return true;
            }
            else
            {
                //$("#LoginModal").modal("hide");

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
                                window.location.href = '/Home/Index';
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

        });
    },

};

$(document).ready(function () {
    login.modalLogin();
    login.Acceso();
});
