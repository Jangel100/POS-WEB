


    Home = {
        imprimirPedido: function (Pedido) {
        //console.log("Paso");
        //alert("Paso");
        let Store = sessionStorage.getItem('storeId').toString();
    let venta = Pedido.toString();
    let parametros = venta.concat(',', Store.replace(/['"]+/g, ''));
    let URLactual = window.location;
    let Url = URLactual.toString().split('/');

    //servidores pruebas y productivo
    let rutaReports = 'http://' + Url[2] + '/Home/Download_EntregaPedido_PDF?IdStore=' + parametros;


    //pruebas local
    //console.log(Url[2]);
    //let rutaReports = 'https://' + Url[2] + '/Home/Download_EntregaPedido_PDF?IdStore=' + parametros;


    window.location.href = rutaReports.replace("''", "");
        },
    modalHome: function () {
        Home.loadCmbTienda();
    Home.loadCmbFranquicia();

    $("#FranquiciaModal").modal({backdrop: 'static', keyboard: false });
        },
    loadCmbTienda: function () {
            if ($("#ActiveUS").val().toString() == '2') {
        $("#FranquiciaModal").on('shown.bs.modal', function () {
            Home.LoadUsuarioSesion();
            Home.GetTiendas();
        });
            }
        },
    GetTiendas: function () {
        $.ajax({
            type: "POST",
            url: '/Tienda/GetTiendas',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {

                if (result != null) {
                    var jsonData = JSON.parse(result);

                    Home.TiendaListSuccess(jsonData);
                }
                else {
                    toastr.warning('El usuario no tiene ninguna tienda Activa Asignada, preciona el boton de regreso a la pagina anterior en su navegador.');
                }

                return false;
            },
            error: function (xhr) {
                //debugger;
                console.log(xhr.responseText);
                alert("Error has occurred..");
            }
        });
        },
    loadCmbFranquicia: function () {
            if ($("#ActiveUS").val().toString() == '1') {
        $("#FranquiciaModal").on('shown.bs.modal', function () {
            Home.LoadUsuarioSesion();
            Home.GetFranquicia();
        });
            }
        },
    GetFranquicia: function () {
        $.ajax({
            type: "POST",
            url: '/Tienda/GetFranquicias',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {

                //console.log("/Tienda/GetFranquicias" + result)

                if (result != null) {
                    var jsonData = JSON.parse(result);

                    Home.FranquiciasListSuccess(jsonData);
                }
                else {
                    toastr.warning('El usuario no tiene ninguna Franquicia Activa Asignada, preciona el boton de regreso a la pagina anterior en su navegador.');
                }

                return false;
            },
            error: function (xhr) {
                //debugger;
                console.log(xhr.responseText);
                alert("Error has occurred..");
            }
        });
        },
    FranquiciasListSuccess: function (Franquicias) {
        $('#cmbFranquicia').empty();

    $('#cmbFranquicia').append(new Option("Seleccione una Franquicia", 0))
    $.each(Franquicias, function (id, item) {
        Home.FranquiciaAddRow(item.CardCode, item.CardName);
            });
        },
    FranquiciaAddRow: function (key, value) {
            var added = document.createElement('option');
    var select1 = $('#cmbFranquicia');
    added.value = key;
    added.innerHTML = value;
    select1.append(added);
        },
    GetFranquiciaTienda: function () {
        Home.OnChangeCmbFran();
        },
    OnChangeCmbFran: function () {
        $("#cmbFranquicia").change(function () {
            var valuecmb = JSON.stringify(this.value.toString());
            $.ajax({
                type: "POST",
                url: '/Tienda/GetFranquiciaTiendas',
                data: "{ 'frCardCode': " + valuecmb + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {

                    if (result != null) {
                        var jsonData = JSON.parse(result);

                        Home.TiendaFranListSuccess(jsonData);
                    }
                    else {
                        toastr.warning('El usuario no tiene ninguna tienda Activa Asignada, preciona el boton de regreso a la pagina anterior en su navegador.');
                    }

                    return false;
                },
                error: function (xhr) {
                    //debugger;
                    console.log(xhr.responseText);
                    alert("Error has occurred..");
                }
            });
        });
        },
    OnChangeCmbTiendaFran: function () {
        $("#cmbTienda").change(function () {
            let valuecmbTienda = this.value.toString();
            let TextcmbTienda = this.Text;
            let GetToken = '';
            //$('#modalPreguntasVentum').modal('show');
            let Accestoken = {
                "id": valuecmbTienda,
                "webtoken": GetToken
            }
            
            sessionStorage.setItem('storeId', valuecmbTienda);

            $.ajax({
                type: "POST",
                url: '/Tienda/GetSelectedTienda',
                data: "{ 'Accestoken': " + JSON.stringify(Accestoken) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    var idStore = '';
                    if (result != null) {
                        if (result != null) {
                            var lsPedidos = JSON.parse(result);

                            var lsPedidoDiaView = lsPedidos.lsPedidoDiaView;
                            var textoMarquesina = lsPedidos.TextoMarquesina;
                            var Usuario = lsPedidos.Usuario;

                            if (textoMarquesina != null) {
                                Home.LoadTextoMarquesina(textoMarquesina);
                            }
                            if (Usuario != null) {
                                Home.LoadUsuarioSesion(Usuario);
                            }
                            if (TextcmbTienda != null) {
                                Home.LoadTiendaSesion(TextcmbTienda);
                            }

                            var Tienda = $("#cmbTienda option:selected").text();

                            Home.ShowMessageBienvenida(Tienda);
                            Home.hiddenModalTienda(valuecmbTienda);                            

                            //Inicio Agenda Admin
                              $.ajax({
                                  type: "GET",
                                  url: "/PreguntasVentum/ConsultarRegistroVentum",
                                  success: (result) => {
                                      console.log("result = " + result.DBName);
                                      if (result.DBName == "SiMostrar") {
                                          if (result.Franquicia == "C1011") {
                                              //$('#AgendaVendedorPg').show();
                                              GenerarReporteCotizaciones();
                                              GetPreguntasVentumRandom();
                                              //$('#modalPreguntasVentum').modal('show');                                              
                                          }
                                      } else {
                                          $('#entregasHoy').show();
                                      }
                                  }
                                  , error: (result) => {
                                  }
                              });
                            //Fin Agenda Admin





                            if (result != null) {
                                Home.EnvioDiaListSuccess(valuecmbTienda);
                            }
                        }
                    }
                    return false;
                },
                error: function (xhr) {
                    //debugger;
                    console.log(xhr.responseText);
                    alert("Error has occurred..");
                }
            });

        });
        },
    TiendaFranListSuccess: function (tiendas) {
        $('#cmbTienda').empty();

    $('#cmbTienda').append(new Option("Seleccione una Tienda", 0))
    $.each(tiendas, function (id, item) {
        Home.TiendaFranAddRow(item.AdminStoreID, item.StoreName);
            });
        },
    TiendaFranAddRow: function (key, value) {
            var added = document.createElement('option');
    var select1 = $('#cmbTienda');
    added.value = key;
    added.innerHTML = value;
    select1.append(added);
        },
    LoadUsuarioSesion: function () {
        $.ajax({
            type: "POST",
            url: '/Login/GetUsuarioSesion',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (result) {

                if (result != null) {
                    var usuarioSesion = "" + result.Usuario.toString().toUpperCase() + "";
                    console.log(usuarioSesion);
                    //$("#UsuarioSesion").append(usuarioSesion);
                    $("#UsuarioSesion").html(usuarioSesion);
                    $("#nombreVendedorV").val(usuarioSesion);
                    sessionStorage.setItem('Usuario', usuarioSesion);
                }
                return false;
            },
            error: function (xhr) {
                //debugger;
                console.log(xhr.responseText);
                alert("Error has occurred.. LoadUsuarioSesion");
            }
        });
        },
    TiendaListSuccess: function (tiendas) {
        $('#cmbFranTienda').empty();

    $('#cmbFranTienda').append(new Option("Seleccione una Tienda", 0))
    $.each(tiendas, function (id, item) {
        Home.TiendaAddRow(item.AdminStoreID, item.StoreName);
            });
        },
    TiendaAddRow: function (key, value) {
            var added = document.createElement('option');
    var select1 = $('#cmbFranTienda');
    added.value = key;
    added.innerHTML = value;
    select1.append(added);
        },
    OnChangeCmbTienda: function () {
        $("#cmbFranTienda").change(function () {
            let valuecmbTienda = this.value.toString();
            let TextcmbTienda = this.Text;

            let Accestoken = {
                "id": valuecmbTienda,
                "webtoken": ""
            }

            $.ajax({
                type: "POST",
                url: '/Tienda/GetSelectedTienda',
                data: "{ 'Accestoken': " + JSON.stringify(Accestoken) + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    var idStore = '';
                    if (result != null) {
                        sessionStorage.setItem('storeId', valuecmbTienda);

                        $('input[name=txtIdStore]').val(valuecmbTienda);
                        if (result != null) {
                            var lsPedidos = JSON.parse(result);

                            var lsPedidoDiaView = lsPedidos.lsPedidoDiaView;
                            var textoMarquesina = lsPedidos.TextoMarquesina;
                            var Usuario = lsPedidos.Usuario;

                            sessionStorage.setItem('usuario', lsPedidos.Franquicia);

                            if (textoMarquesina != null) {
                                Home.LoadTextoMarquesina(textoMarquesina);
                            }
                            if (Usuario != null) {
                                Home.LoadUsuarioSesion(Usuario);
                            }
                            if (TextcmbTienda != null) {
                                Home.LoadTiendaSesion(TextcmbTienda);
                            }
                            var Tienda = $("#cmbFranTienda option:selected").text();

                           Home.ShowMessageBienvenida(Tienda);
                            Home.hiddenModalTienda(valuecmbTienda);

                            //Inicio Agenda Franquicia
                            //GenerarReporteCotizaciones();
                            //Fin Agenda Franquicia




                          //new $.fn.dataTable.FixedHeader(table);                        

                          //  $.ajax({
                          //      type: "GET",
                          //      url: "/PreguntasVentum/ConsultarRegistroVentum",
                          //      success: (result) => {
                          //          console.log("result = " + result.DBName);
                          //          if (result.DBName == "SiMostrar") {
                          //              if (result.Franquicia == "C1011") {
                          //                  console.log("result = " + result.Franquicia);
                          //                  GetPreguntasVentumRandom();
                          //                  $('#modalPreguntasVentum').modal('show');
                          //              }
                          //          }
                          //      }
                          //      , error: (result) => {
                          //      }
                          //  });



                            if (result != null) {
                                Home.EnvioDiaListSuccess(valuecmbTienda);
                            }
                        }
                    }
                    return false;
                },
                error: function (xhr) {
                    //debugger;
                    console.log(xhr.responseText);
                    alert("Error has occurred..");
                }
            });

        });
        },
    LoadTextoMarquesina: function (textoMarquesina) {
        $("#textoMarquesina").html(textoMarquesina);
        },
    EnvioDiaListSuccess: function (id) {
            var jsonIdStore = JSON.parse(id);

    var spanish = {
        "processing": "Procesando...",
    "lengthMenu": "Mostrar _MENU_ registros",
    "zeroRecords": "No se encontraron resultados",
    "emptyTable": "Ningún dato disponible en esta tabla",
    "info": "Mostrando registros del _START_ al _END_ de un total de _TOTAL_ registros",
    "infoEmpty": "Sin resultados",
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

    let table = $('#tbEnviosDelDia').dataTable({
        language: {
        url: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json',
                },
    destroy: true,
    language: spanish,
    searching: false,
    //scrollX: true,
    //scrollCollapse: true,
    //fixedColumns: true,
    //select: false,
    ajax:
    {
        type: "POST",
    url: '/Tienda/GetEnvioDia',
    dataType: "json"
                },
    'columns': [
    {"data": "IdVenta", "autoWidth": true },
    {"data": "IdStore", "autoWidth": true },
    {"data": "Pedido", "autoWidth": true },
    {"data": "Vendedor", "autoWidth": true },
    {"data": "Fecha_Creacion", "autoWidth": true },
    {"data": "tienda", "autoWidth": true },
    {"data": "Estatus", "autoWidth": true },
    {"data": "Fecha_entrega", "autoWidth": true },
    {'data': "IdVenta", title: 'Imprimir', wrap: true, "render": function (item) { return '<div class="btn-group"> <button type="button" id="btnFacturaPdf" onclick="Home.imprimirPedido(' + item + ')" value="0" class="btn btn-success" aria-label="Left Align" data-toggle="modal" data-target="#myModal">  <span class="glyphicon glyphicon-list-alt" aria-hidden="true"></span>Imprimir Pedido</button></div>' } },
    ],
    "columnDefs": [
    {"searchable": true, "orderable": true, targets: "_all" },
    {"className": "text-center custom-middle-align", targets: "_all" },
    {
        "targets": [0],
    "visible": false
                    },
    {
        "targets": [1],
    "visible": false
                    }
    ],
    "processing": false,
    "pageLength": 5,
    "lengthChange": false,
    "responsive": true,
    "rowReorder": {
        "selector": 'td:nth-child(2)'
                },
    "fixedHeader": {
        "header": true
                },
    "dom": '<"dt-buttons"Bf><"clear">lirtp',
    buttons: []
            });
        },
    ShowMessageBienvenida: function (Tienda) {
        $("#BienvidoInicial").hide();

    $("#TiendaSesion").find('p').remove();
    $("#UsuarioSesion").find('p').first().remove();

    if ($("#TiendaSesion").children.length == 2) {
        $("#TiendaSesion").html(Tienda);
        $("#tiendaVendedorV").val(Tienda);


            }
    else {
        $("#TiendaSesion").find('p').remove();
    $("#UsuarioSesion").find('p').first().remove();
            }
    //$("#Bienvenido").html("Bienvenidos al Punto de Venta Dormimundo");

    sessionStorage.setItem('Tienda', Tienda);
        },
    hiddenModalTienda: function () {
        $("#FranquiciaModal").modal("hide");
        },
        getModSolGarantias: () => {
        $('#SolGarantiasId').click(() => {
            window.open("http://10.0.128.108/GarantiasFDO/Garantias.aspx");
        });
        }
    };

    $(document).ready(function () {
        Home.modalHome();
    Home.OnChangeCmbTienda();
    Home.GetFranquiciaTienda();
    Home.OnChangeCmbTiendaFran();
    Home.getModSolGarantias();
    });


function GetPreguntasVentumRandom() {
        data = {
            "limit": 5,
            "random": true
        }

        $.ajax({
        type: "GET",
    url: "/PreguntasVentum/GetPreguntasRandomList",
    data: data,
            success: (result) => {

        console.log('imrimir result');
    console.log(result);

                result.forEach((element, index) => {
        index = index + 1
                    $("#labelPregunta" + index + "").html(element.nombre);
    $("#pregunta" + index+"").val(element.Id);
                });
            }
            , error: (result) => {
    }
        });
    }

    function EnviasRespuestasVentum() {

    var idPregunta1 = $("#pregunta1").val();
    var idPregunta2 = $("#pregunta2").val();
    var idPregunta3 = $("#pregunta3").val();
    var idPregunta4 = $("#pregunta4").val();
    var idPregunta5 = $("#pregunta5").val();


        var respuesta1 = $('input[name="respuesta1"]:checked').val();
        var respuesta2 = $('input[name="respuesta2"]:checked').val();
        var respuesta3 = $('input[name="respuesta3"]:checked').val();
        var respuesta4 = $('input[name="respuesta4"]:checked').val();
        var respuesta5 = $('input[name="respuesta5"]:checked').val();

        if (respuesta1 == undefined || respuesta2 == undefined || respuesta3 == undefined || respuesta4 == undefined || respuesta5 == undefined) {
        Swal.fire({
            title: "Sin Respuestas!",
            text: "Debes contestar todas las preguntas!",
            icon: "warning",
            confirmButtonText: "OK",
        }).then((resul) => {
            return;
        });
    return;
        }

    var correo = '@Session["CorreoUsuario"]';

    var json = '{'
        + '"email": "' + correo + '",'
        + '"respuestas":['
        + '{ "id_respuesta": ' + idPregunta1 + ', "respuesta": "' + respuesta1 + '" },'
        + '{ "id_respuesta": ' + idPregunta2 + ', "respuesta": "' + respuesta2 + '" },'
        + '{ "id_respuesta": ' + idPregunta3 + ', "respuesta": "' + respuesta3 + '" },'
        + '{ "id_respuesta": ' + idPregunta4 + ', "respuesta": "' + respuesta4 + '" },'
        + '{ "id_respuesta": ' + idPregunta5 + ', "respuesta": "' + respuesta5 + '" }'
        + ']'
        + '}'

                
        $('#btnPreguntasFisicas').hide();
    var jsonString = JSON.stringify(json);
    console.log(jsonString);
    var JsonString = JSON.stringify(json);

    console.log(JsonString);
    data = {
        "JsonStringon": JsonString
        }
    $.ajax({
        type: "POST",
    url: "/PreguntasVentum/EnviarRespuestas",
    traditional: true,
    data: data,
            success: (result) => {

        console.log(result);
    var content = JSON.parse(result);
    console.log("content.success: "+content.success)

    if (content.success == true) {
        Swal.fire({
            title: "OK!",
            text: "Se enviaron tus respuestas correctamente!",
            icon: "success",
            confirmButtonText: "Continuar",
        }).then((resul) => {
            $('#btnPreguntasFisicas').hide();
            $("#modalPreguntasVentum").modal("hide");
        });
                }
            }
            , error: (result) => {
    }
        });
    }

