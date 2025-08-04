

$('#IdFranquicia').on('change', function () {
    var franquiciaId = $(this).val();  
    
    if (franquiciaId !== "0") {
        $.ajax({
            url: '/Reportes/GetTiendasFranquicias?franquicia=' + franquiciaId,
            method: 'GET',
            success: function (data) {
                var $sucursal = $('#IdTienda');
                $sucursal.empty(); // Limpiar select
                $sucursal.append('<option value="0">--Todas las Tiendas--</option>');
                $.each(data, function (index, item) {                    
                    $sucursal.append(
                        $('<option></option>').val(item.AdminStoreID).text(item.StoreName)
                    );
                });
                $("#colTienda").fadeIn("slow");
            },
            error: function () {
                alert("Error al cargar tiendas");
            }
        });
    } else {
        $("#colTienda").fadeOut();
        $('#IdSucursal').empty().append('<option value="0" selected>-- Selecciona una sucursal --</option>');
    }
});




$('#btnRVFran').click(() => {
    let valFranquicia = $('#IdFranquicia').val().toString();
    let valTienda = $('#IdTienda').val().toString();    
    let valEstatus = $('#IdStatus').val().toString();
    let dtFechaInicioReportsV = $('#FechaRInicio').val().toString();
    let dtFechaFinReportsV = $('#FechaRFin').val().toString();

    if (dtFechaInicioReportsV == '' && dtFechaFinReportsV == '') {
        toastr.warning('Seleccione una fecha de inicio y fecha final', 'Seleccione Fechas');
        return;
    } else {
        let Reports = {
            "AdminUserID": 0,
            "FRCARDCODE": valFranquicia,
            "Tiendas": valTienda,
            "Estatus": valEstatus,
            "Fecha1": dtFechaInicioReportsV,
            "Fecha2": dtFechaFinReportsV
        }

        try {

            $("#modalLoading").modal("show");

            $.ajax({
                type: "POST",
                url: "/Reportes/GetReporteventasFranquicias",
                data: "{'reports' : " + JSON.stringify(Reports) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: (result) => {
                    if (result === null || result === '[]') {
                        $("#modalLoading").modal("hide");
                        AlertNotification("Ningún dato disponible en esta tabla ", "", "warning");
                        return;
                    }
                    var dataset = JSON.parse(result)
                    var columns = "";
                    if (dataset != null) {
                        var columnDefs = [];
                        //loop for populating column defs

                        //$('#tblConsultaVTxTiendaReport > thead').append('<tr>');
                        for (let k in dataset[0]) {
                            if (columnDefs.indexOf(k) === -1) {
                                columnDefs.push({ title: dataset[0][k] });
                            }

                            columns = columns + '<th>' + k.toString() + '</th>'; //
                        }

                        $('#tablaReporteVentasFranquicias > thead').append('<tr>' + columns + '</tr>');  //Se Agrega encabezados a la tabla creada
                        //loop for populating data
                        var data = [];
                        for (let j of dataset) {
                            var arr = [];

                            for (let k in j) {
                                if (columnDefs.indexOf(k) === -1) {
                                    if (k.toString() == 'ID') {
                                        arr.push(j[k]);
                                    }
                                    else {
                                        if (k.toString() == 'Fecha_Completado' ||
                                            k.toString() == 'Fecha de Entrega' ||
                                            k.toString() == 'Fecha' ||
                                            k.toString() == 'FechaCFDI') {
                                            if (j[k] == '0') {
                                                arr.push('');
                                            }
                                            else {
                                                if (j[k] === null) {
                                                    arr.push('');
                                                }
                                                else {
                                                    if (j[k].toString() == '1900/01/01') {
                                                        arr.push('');
                                                    }
                                                    else {
                                                        //let fecha = moment(j[k]).format("DD/MM/YYYY")

                                                        let fecha = j[k].substring(0, 10)
                                                        arr.push(fecha);
                                                    }
                                                }
                                                if (j[k] === '1900-01-01' ||
                                                    typeof j[k] === 'undefined' ||
                                                    j[k] == '1900-01-01' ||
                                                    j[k] === '') {
                                                    arr.push('');
                                                }

                                            }
                                        }
                                        else {
                                            if (k.toString() == 'Cantidad') {
                                                arr.push(j[k]);
                                            }
                                            else {
                                                if (j[k] != null) {
                                                    if (k.toString() == 'Comentarios') {
                                                        arr.push(j[k]);
                                                    } else {
                                                        arr.push(j[k].toLocaleString('en-US', { style: 'currency', currency: 'USD' }));
                                                    }

                                                }
                                                else
                                                    arr.push(0);
                                            }
                                        }
                                    }
                                }
                            }
                            data.push(arr);
                        }

                        $('.DTFC_LeftWrapper').empty() //Se elimina contenido de tabla clon de datatable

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

                        var tableT = $("#tablaReporteVentasFranquicias").dataTable({
                            destroy: true,
                            language: spanish,
                            //searching: false,
                            scrollX: true,
                            //scrollCollapse: true,
                            fixedColumns: true,
                            select: false,
                            data: data,
                            "pageLength": 20,
                            "lengthChange": false,
                            //"responsive": true,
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
                        $("#tablaReporteVentasFranquicias").dataTable().empty();
                    }
                    //Tiempo para cerrar el modal loading
                    setTimeout(function () { $("#modalLoading").modal("hide"); },
                        5000);
                    //Se agrega icono al boton excel
                    $('.buttons-excel').prepend('<i class="fa fa-file-excel-o" aria-hidden="true"></i>');
                },
                error: (xhr) => {
                    console.log(xhr.responseText);
                    alert("Ha ocurrido un error al generar la consulta del reporte de ventas");
                    $("#modalLoading").modal("hide");
                }
            });

        } catch (ex) {
            alert(ex);
            $("#modalLoading").modal("hide");
        }

    }


});