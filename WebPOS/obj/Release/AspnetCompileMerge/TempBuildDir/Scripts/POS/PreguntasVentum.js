
$(document).ready(function () {
    llenarListatoPreguntas();
});

function llenarListatoPreguntas() {
    $('#tablaPreguntas').dataTable({
        destroy: true,
        "ajax": {
            "url": "/PreguntasVentum/GetPreguntasList",
            "dataSrc": "",
        },
        "columns": [
            { "data": "nombre" },
            {
                "data": "Id",
                "render": function (data) {
                    return "<button class='btn btn-danger btn-sm' data - bs - toggle='modal' data - bs - target='#modalEliminar' onclick = eliminarPregunta(" + data + ") > Eliminar </button >";
                }
            }
        ],

        language: {
            "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
        },
        "lengthMenu": [
            [7, 7, 7, -1],
            [7, 7, 7, "Todos"] // change per page values here
        ],
        buttons: [
            'csv', 'excel'
        ],
        dom: 'Bfrtip'
    });
}



function CrearPrgeunta() {

    var pregunta = $("#pregunta").val();
    var descripcion = $("#descripcion").val();
    data = {
        "question": pregunta,
        "description": descripcion
    }

    $.ajax({
        type: "POST",
        url: "/PreguntasVentum/GuardarPregunta",
        data: data,
        success: (result) => {

            if (result == "OK") {
                Swal.fire({
                    title: "OK!",
                    text: "La pregunta se guardo correctamente!",
                    icon: "success",
                    confirmButtonText: "Continuar",
                }).then((resul) => {
                    $("#pregunta").val("");
                    $("#descripcion").val("");
                    llenarListatoPreguntas();
                });
            }
        }
        , error: (result) => {
        }
    });
}

function eliminarPregunta(id) {
    data = {
        "idPregunta": id,
    }

    Swal.fire({
        title: "Está seguro de eliminar la pregunta?",
        text: "",
        icon: "info",
        confirmButtonText: "Confirmar",
        showCancelButton: true,
        cancelButtonText: "Cancelar"
    }).then((result) => {

        if (result.isConfirmed) {

            $.ajax({
                type: "GET",
                url: "/PreguntasVentum/DeletePregunta",
                data: data,
                success: (result) => {
                    if (result == "OK") {
                        llenarListatoPreguntas();
                        Swal.fire("Pregunta eliminada!", "", "success");
                    }

                }, error: (error) => {

                }
            });

        }



    });







}