$("#SeleccionarUsuario").change(function () {
    if ($(this).is(":checked")) {
        //$("#Asignadas").prop("checked", true);
        $("[name='UsuarioAceptar']").prop("checked", true);
    } else {
        //$("#Asignadas").prop("checked", false);
        $("[name='UsuarioAceptar']").prop("checked", false);
    }
});





function AceptarUsuarios() {

    var ids = $('input[type="checkbox"][name="UsuarioAceptar"]:checked')
        .map(function () { return this.id; })
        .get()
        .join(",");
    console.log(ids);

    if (ids == '') {
        Swal.fire({
            title: "Sin usuarios seleccionados!",
            text: "Seleccionar al menos un usuarios!",
            icon: "info",
            confirmButtonText: "Ok",
        }).then((resul) => {           
        });
        return;
    }



    Swal.fire({
        title: "¿Está seguro de aceptar los usuarios?",
        icon: "question",
        confirmButtonText: "Si",
        cancelButtonText: "No",
        showCancelButton: true,
    }).then((result) => {
        /* Read more about isConfirmed, isDenied below */
        if (result.isConfirmed) {

           

            $.ajax({
                url: '/Modificaciones/ActivarUsuarios',
                type: 'POST',
                data: { usuarios: ids }, // 👈 aquí se envía como string
                success: function (response) {

                    if (response =="ok") {
                        Swal.fire({
                            title: "Usuarios Activados!",
                            text: "Se activaron los usuarios correctamente!",
                            icon: "success",
                            confirmButtonText: "Continuar",
                        }).then((resul) => {
                            window.location.href = window.location.href;
                        });
                    } else {
                        Swal.fire({
                            title: "Error al activar!",
                            text: "Ocurrio un error al intentar activar los usuarios!",
                            icon: "error",
                            confirmButtonText: "Continuar",
                        }).then((resul) => {
                            window.location.href = window.location.href;
                        });
                    }
                    
                },
                error: function (xhr) {
                    console.log('Error:', xhr);
                }
            });

           

        }
    });



    //Obtenemos todoso los IDs de los checkbosx seleccionados con el nombre 'UsuarioAceptar'
   

}