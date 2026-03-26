<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin.aspx.cs" Inherits="Quest2.aspx.admin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
  <link rel='stylesheet' href='../css/shell2.css' />
  <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);
        var ddrs = new Array();        
        ddrs[0] = "altalogo.aspx";
        ddrs[1] = "gal1.aspx";
        ddrs[2] = "agenandroid.aspx";
        ddrs[3] = "fondos.aspx";
        ddrs[4] = "gerentenc.aspx";
        ddrs[5] = "respuestas.aspx";
        ddrs[6] = "preguntas.aspx";
        ddrs[7] = "datclient.aspx";
        ddrs[8] = "testconnections.aspx";
        //ddrs[9] = "impprosp.aspx";
        ///ddrs[9] = "adminfuentes.aspx";
        ///ddrs[10] = "usersquesttablets.aspx";
        //// ddrs[11] = "depurar.aspx";
        ddrs[11] = "letter_send.aspx";
        ddrs[12] = "send_sms.aspx";
        ddrs[13] = "ios_notifications.aspx";

        function def_eventos() {
            $("#ventana2").attr("width", (screen.width - 160));
            $("#ventana2").attr("height", (screen.height - 170));
            $(".menu").click(function () { $("#ventana2").attr("src", ddrs[$(this).attr("id")]); });
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <center>     
     <a id="0" class="menu" href="#">Logos</a>&nbsp;&nbsp;&nbsp;
     <a id="1" class="menu" href="#">Fachada-Croquis</a>&nbsp;&nbsp;&nbsp;
     <a id="2" class="menu" href="#">Agencias</a>&nbsp;&nbsp;&nbsp;
     <a id="3" class="menu" href="#">Fondos</a>&nbsp;&nbsp;&nbsp;
     <a id="4" class="menu" href="#">Usuarios Quest2</a>&nbsp;&nbsp;&nbsp;
     <a id="5" class="menu" href="#">Respuestas</a>&nbsp;&nbsp;&nbsp;
     <a id="6" class="menu" href="#">Preguntas</a>&nbsp;&nbsp;&nbsp;
     <a id="7" class="menu" href="#">Datos Cliente</a>&nbsp;&nbsp;&nbsp;
     <a id="8" class="menu" href="#">Test Connections</a>&nbsp;&nbsp;&nbsp;
     <a id="13" class="menu" href="#">Ios Remote Notifications</a>&nbsp;&nbsp;&nbsp;
     <a id="12" class="menu" href="#">SMS</a>&nbsp;&nbsp;|&nbsp;
     <a id="11" class="menu" href="#">depurar</a>
    <iframe id="ventana2" src="" scrolling="auto" frameborder="0"></iframe>
    </center>
    </form>
</body>
</html>

