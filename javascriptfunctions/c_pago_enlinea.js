$(document).ready(function () {
    id_cobro = obtenerValorParametro("id_cobro")
    setTimeout(cargarInfoCobro,500)
    //cargarPagosPendientesCliente()
});

(window.pagando = window.pagando || function (pa, gan, d0, api) {
    pa._pAFTS = { uid: 'c5d58f5eca9a5ca135ffe23590beb10a156b0782', cbf: api }
    var z = gan.createElement("stript");
    z.async = 1;
    z.type = "text/javascript";
    z.src = d0;
    var y = gan.getElementsByTagName("script")[0]; y.parentNode.insertBefore(z, y);
}), pagando(window, document, ' https://static.pagando.mx/pagando-aft.js', 'getATF');

function getATF(response) {
    console.log("User AFT token: " + response.aftToken);
    window.localStorage.setItem('aftT', response.aftToken);
}

const tokenAntifraude = PagandoCheck.getAFT();



PagandoCheckout.setCredentials({
    user: 'c5d58f5eca9a5ca135ffe23590beb10a156b0782',
    publicKey: 'Test 9bf98f1b0eb2236c1c7270b1d622d7fc549e621b'
})

//{
//    "userId": "e13452da-847d-4281-ae3a-96cb8e6d35c5",
//        "pan": "1111111111111111",
//            "cvv": "171",
//                "exp_month": "02",
//                    "exp_year": "23",
//                        "name": "FRANCISCO TORRES BENAVIDES",
//                            "street": "Diego Rivera",
//                                "noExt": "720",
//                                    "district": "Insurgentes",
//                                        "zipCode": "31104",
//                                            "city": "Chihuahua",
//                                                "state": "Chihuahua",
//                                                    "country": "MX"
//}

var queryString = window.location.search;
var urlParams = new URLSearchParams(queryString);
var orderId = urlParams.get('orderId')

//PagandoCheckout.getStatusOrder(orderId ? orderId : '').then((info) => {
//    console.log('info: ', info)
//})

PagandoCheckout.onError((err) => {
    console.log('err: ', err.message)
    console.log('err: ', err.code)
})

function cargarInfoCobro() {
    var postData = new FormData();
    postData.append("method", "cargarInfoCobro")
    postData.append("id_cobro", userName)
    postData.append("userName", userName)
    postData.append("token", token)

    $.ajax({
        type: "POST",
        data: postData,
        processData: false,
        contentType: false,
        url: "/controllers/clientes_controller.aspx",
        beforeSend: function () {
            //showLoading();
        },
        success: function (data) {
            
            if (data === "bad") {
                showToaster('Este cobro no es valido, pongase en contacto con el administrador del sistema', 'Error del sistema', 'error', 'full')
            } else {

                PagandoCheckout.button('pagando-button-container', {
                    createOrder: function () {
                        return {
                            amount: data,
                            orderId: id_cobro
                        }
                    }
                })
            }
            
        },
        complete: function () {
            //hideLoading();
        },
        error: function (data) {
            if (data.status === 401) {
                //logout();
            }
            if (data.status === 403) {
                showToaster('Usted no tiene acceso a esta opción en el sistema', 'Error de acceso', 'error', 'full')
            }
        }
    });
}