var id_user = 0

$(document).ready(function () {
    checkPageAccess("clientes")
    id_user = obtenerValorParametro('id');
    getClienteGeralInfo()
    setFechasDDL()
    getArchivos()
});

function getClienteGeralInfo() {
    var postData = new FormData();
    postData.append("method", "getClienteGeralInfo")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            var datos = JSON.parse(data);
            datos = datos.Table;

            $("#lbl_nombre").html(datos[0].name);
            $("#lbl_rfc").html(datos[0].rfc);
            $("#lbl_email1").html(datos[0].email1);            
            $("#lbl_email2").html(datos[0].email2);
            $("#lbl_email3").html(datos[0].email3);
            
        },
        complete: function () {
            //hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                logout();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });
}

function setFechasDDL() {
    var today = new Date();
    today.setDate(1);
    var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
    var anio = today.getFullYear()
    var mes = parseMonth(today.getMonth() + 1)
    
    $('#ddl_fecha').append($('<option>', {
        value: date,
        text: mes + ' - ' + anio.toString()
    }));
    
    for (var i = 3; i > 0; i--) {
        today.setMonth(today.getMonth() - 1);
        var date = (today.getMonth() + 1) + '/' + today.getDate() + '/' + today.getFullYear()
        var anio = today.getFullYear()
        var mes = parseMonth(today.getMonth() + 1)
        $('#ddl_fecha').append($('<option>', {
            value: date,
            text: mes + ' - ' + anio.toString()
        }));
    }
}

function subirArchivo() {
    var fechaArchivo = $('#ddl_fecha').val();
    var fileUpload = $("#archivos").get(0)
    var files = fileUpload.files;    

    if (files.length == 0) {
        $("#divMsgNuevoArchivo").html(showErrorLabel("Seleccione almenos un archivo"))
    } else if (fechaArchivo === '-') {
        $("#divMsgNuevoArchivo").html(showErrorLabel("Seleccione el mes"))
    } else {
        var errorMsg = ""
        $("#divMsgNuevoArchivo").empty()
        var postData = new FormData();
        postData.append("method", "subirArchivo")
        postData.append("id_user", id_user)
        postData.append("fechaArchivo", fechaArchivo)
        postData.append("userName", userName)
        postData.append("token", token)

        for (x = 0; x < files.length; x++) {
            var filename = files[x].name
            var filesize = ((files[x].size / 1024) / 1024).toFixed(4);

            if (!validateFile(filename)) {
                errorMsg += "No es valida la extencion del archivo: " + filename + "<br />"
            }
            if (filesize > 2) {
                errorMsg += "El archivo: " + filename + " sobrepasa el limite de 2mb<br />"
            }

            postData.append(files[x].name, files[x]);

        }

        if (errorMsg === "") {
            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                beforeSend: function () {
                    showLoading();
                    $("#btn_subirArchivo").attr({ disabled: "disabled" });
                },
                success: function (data) {
                    if (data === "ok") {
                        showToaster("Archivo agregada con éxito", "Transacción exitosa", "success", "center")
                        $("#archivos").val('')
                        getArchivos()
                    } else {
                        $("#divMsgNuevoArchivo").html(data)
                    }
                },
                complete: function () {
                    hideLoading();
                    $("#btn_subirArchivo").removeAttr("disabled");
                },
                error: function (data) {
                    if (data.status === 401) {
                        logout();
                    }
                    if (data.status === 403) {
                        showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                    }
                }
            });
        } else {
            $("#divMsgNuevoArchivo").html(showErrorLabel(errorMsg))
        }
    }

}

function validateFile(file) {
    var allowedExtensions = /(\.jpg|\.jpeg|\.pdf|\.xml|\.xlsx|\.xls|\.doc|\.docx|\.png|\.bmp)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function getArchivos() {
    var postData = new FormData();
    postData.append("method", "getArchivos")
    postData.append("id_user", id_user)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/configuracion_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            $("#divArchivos").html(data);
        },
        complete: function () {
            //hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                logout();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });

    //var alternateData = [
    //    {
    //        text: 'Parent 1',
    //        tags: ['2'],
    //        nodes: [
    //            {
    //                text: 'Child 1',
    //                tags: ['3'],
    //                nodes: [
    //                    {
    //                        text: 'Grandchild 1',
    //                        tags: ['6']
    //                    },
    //                    {
    //                        text: 'Grandchild 2',
    //                        tags: ['3']
    //                    }
    //                ]
    //            },
    //            {
    //                text: 'Child 2',
    //                tags: ['3']
    //            }
    //        ]
    //    },
    //    {
    //        text: 'Parent 2',
    //        tags: ['7']
    //    },
    //    {
    //        text: 'Parent 3',
    //        icon: 'glyphicon glyphicon-earphone',
    //        href: '#demo',
    //        tags: ['11']
    //    },
    //    {
    //        text: 'Parent 4',
    //        icon: 'glyphicon glyphicon-cloud-download',
    //        href: '/demo.html',
    //        tags: ['19'],
    //        selected: true
    //    },
    //    {
    //        text: 'Parent 5',
    //        icon: 'glyphicon glyphicon-certificate',
    //        color: 'pink',
    //        backColor: 'red',
    //        href: 'http://www.tesco.com',
    //        tags: ['available', '1']
    //    }
    //];

    //$('#divArchivos').treeview({
    //    selectedBackColor: "#03a9f3",
    //    onhoverColor: "rgba(0, 0, 0, 0.05)",
    //    expandIcon: 'ti-plus',
    //    collapseIcon: 'ti-minus',
    //    nodeIcon: 'fa fa-folder',
    //    data: alternateData
    //});
}

function bajarArchivo(id_record) {
    var URI = "/controllers/configuracion_controller.aspx?"
    URI += "method=bajarArchivo"
    URI += "&id_record=" + id_record
    URI += "&userName=" + userName
    URI += "&token=" + token

    var iframe = document.createElement("iframe");
    iframe.src = encodeURI(URI);
    document.body.appendChild(iframe);
    return false;
}

function borrarArchivo(id_record) {
    swal({
        title: "Borrar archivo",
        text: "¿Esta seguro que desea borrar el archivo?",
        type: "warning",
        showCancelButton: true,
        confirmButtonColor: "#73c45c",
        confirmButtonText: "Deseo borrarlo",
        cancelButtonColor: "#DD6B55",
        cancelButtonText: "Cancelar"
    }, function (isConfirm) {
        if (isConfirm) {

            var postData = new FormData();
            postData.append("method", "borrarArchivo")
            postData.append("id_record", id_record)
            postData.append("userName", userName)
            postData.append("token", token)

            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "/controllers/configuracion_controller.aspx",
                success: function (data) {
                    showToaster("¡Archivo borrado!", "Transacción exitosa", "success", "center")
                    getArchivos()                    
                },
                error: function (data) {
                    if (data.status === 401) {
                        logout();
                    }
                    if (data.status === 403) {
                        showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
                    }
                }
            });
        }
    });
}



