document.addEventListener('DOMContentLoaded', function () {
    const input = document.getElementById('nombreResponsable');
    const hiddenId = document.getElementById('idResponsable');
    const options = document.getElementById('datalistOptionsJi').options;

    const idActual = hiddenId.value;

    for (let i = 0; i < options.length; i++) {
        // Aquí comparamos el data-code
        if (options[i].dataset.code === idActual) {
            input.value = options[i].value; // Aquí ponemos el nombre en el input
            break;
        }
    }
});



    usuariosAdmin = {
        Save: function () {
        $("#btnAgregar").on("click", function () {
            var txtFirstName = $("#txtFirstName").val();
            var txtApellidos = $("#txtApellidos").val();
            var txtCorreoElectronico = $("#txtCorreoElectronico").val();
            var txtEmployeeNum = $("#txtEmployeeNum").val();
            var txtNTUserDomain = $("#txtNTUserDomain").val();
            var txtNTUserAccount = $("#txtNTUserAccount").val()
            var txtNoCelular = $("#txtNoCelular").val();
            var cmbEstatus = document.getElementById('cmbEstatus').value;
            var cmbRol = document.getElementById('cmbRol').value;
            var txtAccion = $("#txtAccion").val();
            var val = $('#nombreResponsable').val()
            var idRespondableInmediato = $('#datalistOptionsJi').find('option[value="' + val + '"]').data('code');
            var txtAdminUserID = $("#txtAdminUserID").val();
            
            
                $('#txtFirstName').prop('required', true);
                $('#txtApellidos').prop('required', true);
                $('#txtCorreoElectronico').prop('required', true);
                $('#txtNTUserDomain').prop('required', true);
                $('#txtNTUserAccount').prop('required', true);
                $('#txtNoCelular').prop('required', true);
                $('#nombreResponsable').prop('required', true);

            if (txtFirstName == "" || txtApellidos == "" || txtCorreoElectronico == "" || txtNTUserDomain == "" || txtNTUserAccount == "" || txtNoCelular == "" || idRespondableInmediato == undefined || idRespondableInmediato == "") {
                return;
            }
            if (txtAccion.toString() == "Agregar") {
                //noempleado y celular pueden ir vacios
                var usersAdmin = {
                    'FirstName': txtFirstName.toString(),
                    'LastName': txtApellidos.toString(),
                    'CorreoElectronico': txtCorreoElectronico.toString(),
                    'EmployeeNum': txtEmployeeNum.toString(),
                    'NTUserAccount': txtNTUserAccount.toString(),
                    'NTUserDomain': txtNTUserDomain.toString(),
                    'Status': cmbEstatus.toString(),
                    'AdminRoleID': cmbRol.toString(),
                    'NoCelular': txtNoCelular.toString(),
                    'idJefeInmediato': idRespondableInmediato
                }

                
                    $.ajax({
                        type: "POST",
                        url: '/Usuarios/Save',
                        data: "{'usersAdmin': " + JSON.stringify(usersAdmin) + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (result) {

                            if (result == "duplicado") {
                                Swal.fire({
                                    title: "El usuario ya exíste!",
                                    text: "ingresa un usuario que no exista!",
                                    icon: "warning",
                                    confirmButtonText: "OK",
                                }).then((resul) => {
                                    //location.reload();
                                });
                            }
                            var usuario = JSON.parse(result);
                            if (usuario.AdminUserID > 0) {

                                StoreAdmin.Add(parseInt(usuario.AdminUserID));

                                //alert("Se creo un nuevo usuario" + usuario.AdminUserID);

                                Swal.fire({
                                    title: "Usuario creado!",
                                    text: "Se creo el usuario correctamente!",
                                    icon: "success",
                                    confirmButtonText: "OK",
                                }).then((resul) => {
                                    window.location.href = "/Usuarios";
                                });                                
                            }

                        },
                        error: function (xhr) {
                            console.log(xhr.responseText);
                            alert("Error has ocurred..");
                        }
                    });
                
            }
            else {
                /*Region Tiendas*/
                var StoreByUserUpdate = new Array();
                $('#tblTiendas tr').each(function (row, tr) {
                    if (row > 0 || row != "0") {
                        StoreByUserUpdate[row] = {
                            "Asignadas": $(tr).find('td:eq(0)').find(':checkbox').is(':checked'),
                            "Traspaso": $(tr).find('td:eq(1)').find(':checkbox').is(':checked'),
                            "StoreName": $(tr).find('td:eq(2)').text(),
                            "AdminstoreID": $(tr).find('td:eq(3)').text(),
                        }
                    }

                });
                StoreByUserUpdate.shift();
                /*End Region Tiendas*/
                var usersAdmin = {
                    'AdminUserID': txtAdminUserID.toString(),
                    'FirstName': txtFirstName.toString(),
                    'LastName': txtApellidos.toString(),
                    'CorreoElectronico': txtCorreoElectronico.toString(),
                    'EmployeeNum': txtEmployeeNum.toString(),
                    'NTUserAccount': txtNTUserAccount.toString(),
                    'NTUserDomain': txtNTUserDomain.toString(),
                    'Status': cmbEstatus.toString(),
                    'AdminRoleID': cmbRol.toString(),
                    'NoCelular': txtNoCelular.toString(),
                    'lsTiendas': StoreByUserUpdate,
                    'idJefeInmediato': idRespondableInmediato
                }
                if ($('#txtCorreoElectronico').val() != "") {

                    $.ajax({
                        type: "POST",
                        url: '/Usuarios/Update',
                        data: "{'usersAdmin': " + JSON.stringify(usersAdmin) + "}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (result) {

                            if (result == "duplicado") {
                                Swal.fire({
                                    title: "El usuario ya exíste!",
                                    text: "ingresa un usuario que no exista!",
                                    icon: "warning",
                                    confirmButtonText: "OK",
                                }).then((resul) => {
                                    //location.reload();
                                });
                            }

                            var usuario = JSON.parse(result);

                            if (usuario.AdminUserID > 0) {

                                StoreAdmin.Add(parseInt(usuario.AdminUserID));

                                Swal.fire({
                                    title: "Usuario actualizado!",
                                    text: "Se actualizo el usuario correctamente!",
                                    icon: "success",
                                    confirmButtonText: "OK",
                                }).then((resul) => {
                                    window.location.href = "/Usuarios";
                                });
                            }

                        },
                        error: function (xhr) {
                            console.log(xhr.responseText);
                            alert("Error has ocurred..");
                        }
                    });
                }
                else {
                    toastr.warning("Falta el campo Correo!", "Correo.");
                }
            }
        });
            },
    Cancelar: function () {
        $('#btnCancelar').click(function () {
            window.location.href = "/Usuarios/Index";
        });
            }
        },

    StoreAdmin = {
        Add: function (AdminUserID) {

                    var TableData;
    TableData = StoreAdmin.Get(AdminUserID);
    TableData = JSON.stringify(TableData);

    $.ajax({
        type: "POST",
    url: '/Usuarios/AddStore/',
    data: TableData.toString(),
    contentType: "application/json; charset=utf-8",
    dataType: "json",
    success: function (result) {
                            var usuario = JSON.parse(result);

                        },
    error: function (xhr) {
        console.log(xhr.responseText);
    alert("Error has ocurred..");
                        }
                    });
                },
    Delete: function () {

    },
    Get: function (AdminUserID) {
                    //var ArrayStore = new Array();
                    var list = {
        'AdminStore': []
                    };
    $("#tblTiendas tr").each(function (row, tr) {

                        var chkbox1 = $(tr).find('td:eq(0)').find(':checkbox');
    var chkbox2 = $(tr).find('td:eq(1)').find(':checkbox');
    var Asignadas;
    var Traspaso;

    if (chkbox1.is(':checked')) {
        Asignadas = true;
                        }
    else {
        Asignadas = false;
                        }

    if (chkbox2.is(':checked')) {
        Traspaso = true;
                        }
    else {
        Traspaso = false;
                        }

    list.AdminStore.push({
        "AdminUserID": AdminUserID,
    "Asignadas": Asignadas,
    "Traspaso": Traspaso,
    "StoreName": $(tr).find('td:eq(2)').text(),
    "AdminStoreID": parseInt($(tr).find('td:eq(3)').text())
                        });
                        //ArrayStore[row] = {
        //    "Asignadas": $(tr).find('td:eq(0)').text
        //    , "Traspaso": $(tr).find('td:eq(1)').text
        //    , "StoreName": $(tr).find('td:eq(2)').text
        //}
    });

    //ArrayStore.shift();  // first row will be empty - so remove

    return list;
                }
            }

    $(document).ready(function () {
        $("#frmUsuarios").validate({
            rules: {
                txtFirstName: {
                    required: true,
                }
            }
        });
    usuariosAdmin.Save();
    usuariosAdmin.Cancelar();
    });

$("#todasCheck").change(function () {
    if ($(this).is(":checked")) {
        //$("#Asignadas").prop("checked", true);
        $("[name='item.Asignadas']").prop("checked", true); 
        


    } else {
        //$("#Asignadas").prop("checked", false);
        $("[name='item.Asignadas']").prop("checked", false); 
    }
});
