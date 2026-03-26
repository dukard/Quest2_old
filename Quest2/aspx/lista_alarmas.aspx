<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="lista_alarmas.aspx.cs" Inherits="Quest2.aspx.lista_alarmas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
    
    body {
      font-family: "Trebuchet MS", "Helvetica", "Arial",  "Verdana", "sans-serif";
	  font-size:small;
      color:#FFFFFF;
    }

    .bordo2
    {
    display:inline-block;
    -moz-border-radius-topleft: 5px;
    -webkit-border-top-left-radius: 5px;
    border-top-left-radius: 5px;
    -moz-border-radius-topright: 5px;
    -webkit-border-top-right-radius: 5px;
    border-top-right-radius: 5px;    
    -moz-border-radius-bottomright: 5px;
    -webkit-border-bottom-right-radius: 5px;
    border-bottom-right-radius: 5px;
    -moz-border-radius-bottomleft: 5px;
    -webkit-border-bottom-left-radius: 5px;
    border-bottom-left-radius: 5px;
    border:1px solid #470247;
    text-align: left;
    background-color: rgba(3,109,170,0.8);
    cursor:pointer;
    }

    .aplicar
    {
    color:#0000FF;
    }
   </style>

    <script src="../js/jquery-1.10.2.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#contenido").css({
                "width": 440,
                "height": (((screen.height) * 73) / 100)
            });
            $("[id^='caja']").click(pasar);
            $("#detalle").attr("width", 600);
            $("#detalle").attr("height", ((screen.height * 73) / 100));
        }

        function pasar() {
            var ini, fin,id,idenc;
            var cad = $.trim($(this).text());
            ini = cad.indexOf("Id:");
            fin = cad.indexOf("Idenc:");
            id = cad.substring((ini + 3), fin);
            ini= (fin+6);
            fin = cad.indexOf("Invord:");
            idenc = cad.substring(ini, fin);
            $("#detalle").attr("src", "detalle.aspx?id=" + id + "&idenc=" + idenc);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <table>
            <tr>
                <td><asp:Panel  runat="server" ID="contenido" ScrollBars="Auto" ></asp:Panel></td>
                <td><iframe id="detalle" src="" scrolling="auto" frameborder="0"></iframe></td>
            </tr>
        </table>
    </form>
</body>
</html>
