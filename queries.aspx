<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPageAdmin.master" AutoEventWireup="false" CodeFile="queries.aspx.vb" Inherits="queries" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <section class="content">
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                         <div class="form-group">
                             <label>query</label>
                             <textarea id="tbx_query" class="form-control" rows="10"></textarea>
                         </div>
                        <button onclick="getMyQuery()" type="button" class="btn btn-primary">GET</button>
                        <button onclick="execMyQuery()" type="button" class="btn btn-primary">EXEC</button>
                        <hr />
                        <div id="divResultados"></div>
                        <hr />
                    </div>
                 
                </div>
            </div>
        </div>
    </div>
</section>

 

<script type="text/javascript">
    function getMyQuery() {
        qry = $("#tbx_query").val()
        var postData = new FormData();
        postData.append("method", "getMyQuery")
        postData.append("userName", userName)
        postData.append("token", token)
        postData.append("qry", qry)
        postData.append("tableName","tabla_query")
        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                $("#divResultados").html(data)

                $("#tabla_query").DataTable({
                    "responsive": false,
                    "lengthChange": false,
                    "paging": true,
                    "ordering": true,
                    "info": true,
                    "autoWidth": false,
                    "buttons": ["excel", "print"]
                }).buttons().container().appendTo('#tabla_query_wrapper .col-md-6:eq(0)');

            },
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opcion en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });


    }


    function execMyQuery() {
        qry = $("#tbx_query").val()
        var postData = new FormData();
        postData.append("method", "execMyQuery")
        postData.append("userName", userName)
        postData.append("token", token)
        postData.append("qry", qry)

        $.ajax({
            type: "POST",
            data: postData,
            processData: false,
            contentType: false,
            url: "/Controllers/configuracion_controller.aspx",
            beforeSend: function () {
                showLoading();
            },
            success: function (data) {
                $("#divResultados").html(data)

            },
            complete: function () {
                hideLoading();
            },
            error: function (data) {
                if (data.status === 401) {
                    logout();
                }
                if (data.status === 403) {
                    showToaster('Usted no tiene acceso a esta opcion en el sistema', 'Error de acceso', 'error', 'full')
                }
            }
        });


    }

</script>
</asp:Content>

