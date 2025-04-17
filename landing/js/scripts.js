/*!
* Start Bootstrap - New Age v6.0.7 (https://startbootstrap.com/theme/new-age)
* Copyright 2013-2023 Start Bootstrap
* Licensed under MIT (https://github.com/StartBootstrap/startbootstrap-new-age/blob/master/LICENSE)
*/
//
// Scripts
// 

window.addEventListener('DOMContentLoaded', event => {

    // Activate Bootstrap scrollspy on the main nav element
    const mainNav = document.body.querySelector('#mainNav');
    if (mainNav) {
        new bootstrap.ScrollSpy(document.body, {
            target: '#mainNav',
            offset: 74,
        });
    };

    // Collapse responsive navbar when toggler is visible
    const navbarToggler = document.body.querySelector('.navbar-toggler');
    const responsiveNavItems = [].slice.call(
        document.querySelectorAll('#navbarResponsive .nav-link')
    );
    responsiveNavItems.map(function (responsiveNavItem) {
        responsiveNavItem.addEventListener('click', () => {
            if (window.getComputedStyle(navbarToggler).display !== 'none') {
                navbarToggler.click();
            }
        });
    });

});

function gotoSocios() {
    location.href = '../c_login.aspx'
}

function gotoAdmin() {
    location.href = '../admin.aspx'
}

function mandarComentario() {
    var nombre, correo, telefono, comentario;
    var goodFile = true
    nombre = $("#tbx_nombre").val()
    correo = $("#tbx_correo").val()
    telefono = $("#tbx_telefono").val()
    comentario = $("#tbx_comentario").val()
    var fileUpload = $("#file_cedula").get(0)
    var files = fileUpload.files;

    if (nombre === "") {
        $("#submitMessage").html("<div class='text-center text-danger mb-3'>Ingrese su nombre</div>")
    } else if (correo === "") {
        $("#submitMessage").html("<div class='text-center text-danger mb-3'>Ingrese su correo electronico</div>")
    } else if (telefono === "") {
        $("#submitMessage").html("<div class='text-center text-danger mb-3'>Ingrese su telefono</div>")
    } else if (comentario === "") {
        $("#submitMessage").html("<div class='text-center text-danger mb-3'>Ingrese su comentario</div>")
    } else if (!(esCorreo(correo))) {
        $("#submitMessage").html("<div class='text-center text-danger mb-3'>Ingrese un correo valido</div>")
    } else {
        $("#submitMessage").html("")

        var postData = new FormData();
        postData.append("method", "mandarComentario")
        postData.append("nombre", nombre)
        postData.append("correo", correo)
        postData.append("telefono", telefono)
        postData.append("comentario", comentario)

        if (files.length > 0) {
            var filename = files[0].name
            if (!validateFile(filename)) {
                goodFile = false
                $("#submitMessage").html("<div class='text-center text-danger mb-3'>Solo es permitido adjuntar archivos PDF</div>")
            }
            else {
                postData.append(filename, files[0]);
            }            
        }

        if (goodFile) {
            $.ajax({
                type: "POST",
                data: postData,
                processData: false,
                contentType: false,
                url: "server_controller.aspx",
                beforeSend: function () {
                    showLoading();
                    $("#submitButton").attr({ disabled: "disabled" });
                },
                success: function (data) {
                    $("#tbx_nombre").val("")
                    $("#tbx_correo").val("")
                    $("#tbx_telefono").val("")
                    $("#tbx_comentario").val("")
                    $("#file_cedula").val("")
                    $("#submitMessage").html("<div class='text-center text-success mb-3'><h3>Su comentario fue recibido, en breve nos comunicaremos con usted</h3></div>")
                },
                complete: function () {
                    hideLoading();
                    $("#submitButton").removeAttr("disabled");
                },
                error: function (data) {

                }
            });
        }
    }
}

function esCorreo(correo) {
    var regex = /^([a-zA-Z0-9_.+-])+\@(([a-zA-Z0-9-])+\.)+([a-zA-Z0-9]{2,4})+$/;
    return regex.test(correo);
}

function validateFile(file) {
    var allowedExtensions = /(\.pdf)$/i;
    if (!allowedExtensions.exec(file)) {
        return false;
    } else {
        return true;
    }
}

function showLoading() {
    $('#contact-form').block({
        message: '<h4><img style="width:100px" src="assets/img/logo_draw.gif" /> Enviando...</h4>',
        css: {
            border: '1px solid #fff',
            background_color: '#fff'
        }
    });
}

function hideLoading() {
    $('#contact-form').unblock();
}
