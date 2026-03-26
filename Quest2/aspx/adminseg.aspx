<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="adminseg.aspx.cs" Inherits="Quest2.aspx.adminseg" %>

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
        ddrs[0] = "respuestas2.aspx";
        ddrs[1] = "preguntas2.aspx";
        ddrs[2] = ".aspx";
        ddrs[3] = ".aspx";
        ddrs[4] = ".aspx";
        ddrs[5] = ".aspx";
        ddrs[6] = ".aspx";
        ddrs[7] = ".aspx";
        ddrs[8] = ".aspx";
        ddrs[9] = ".aspx";
        ddrs[10] = ".aspx";
        ddrs[11] = ".aspx";
        ddrs[12] = ".aspx";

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
     <a id="0" class="menu" href="#">Respuestas</a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="1" class="menu" href="#">Preguntas</a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="2" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="3" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="4" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="5" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="6" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="7" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="8" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="12" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="9" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="10" class="menu" href="#"></a>&nbsp;&nbsp;&nbsp;&nbsp;
     <a id="11" class="menu" href="#"></a>
    <iframe id="ventana2" src="" scrolling="auto" frameborder="0"></iframe>
    </center>
    </form>
</body>
</html>


