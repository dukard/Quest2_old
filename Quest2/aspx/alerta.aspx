<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alerta.aspx.cs" Inherits="Quest2.aspx.alerta" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="../css/bootstrap.min.css" />
    <link rel="stylesheet" href="../css/animate.css" type="text/css" />
    <link rel="stylesheet" href="../css/rmodal.css" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/rmodal.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            var modal5 = new RModal(document.getElementById('modal5'), {
                beforeOpen: function (next) {
                    //console.log('beforeOpen');
                    //alert("antes de abrirse");
                    var cad3 = "totales=" + $("#lostotales").val() + "&pregunta=" + $("#lapregunta").val() + "&datos=" + $("#losdatos").val() + "&hseries=" + $("#hseries").val();
                    $('#laventana2').attr('src', 'sender.aspx?' + cad3);                    
                    next();
                }
                , afterOpen: function () {
                    //console.log('opened');
                    //alert("después de abrirse");
                }

                , beforeClose: function (next) {
                    //console.log('beforeClose');
                    //alert("antes de cerrarse");
                    next();
                }
                , afterClose: function () {
                    //console.log('closed');
                    ///alert("despues de cerrarse");
                }

                // , content: 'Abracadabra'

                // , bodyClass: 'modal-open'
                // , dialogClass: 'modal-dialog-lg'
                // , dialogOpenClass: 'fadeIn'
                // , dialogCloseClass: 'fadeOut'

                // , focus: true
                // , focusElements: ['input.form-control', 'textarea', 'button.btn-primary']

                // , escapeClose: true
            });

            document.addEventListener('keydown', function (ev) {
                modal5.keydown(ev);
            }, false);

            /*document.getElementById('showModal').addEventListener("click", function (ev) {
                ev.preventDefault();
                modal5.open();
            }, false);*/

            window.modal = modal5;
            setTimeout(function () { modal5.open() }, 700);
        }
    </script>
</head>
<body>
    <form id="form1" class="form-horizontal" runat="server">
         <asp:HiddenField ID="lapregunta" runat="server" />
        <asp:HiddenField ID="losdatos" runat="server" />
        <asp:HiddenField ID="hseries" runat="server" />
        <asp:HiddenField ID="lostotales" runat="server" />
     <div id="modal5" class="modal">
        <div class="modal-dialog animated">
            <div class="modal-content">

                   
                   <div class="modal-body">
                       
                           <center><iframe id="laventana2" src="" width="450" height="300" frameborder="0" ></iframe></center>
                       
                    </div>                    

            </div>
        </div>
    </div>

    </form>
</body>
</html>
