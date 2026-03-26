<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="matrices.aspx.cs" Inherits="Quest2.aspx.matrices" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="../css/jquery-ui.css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script> 
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui.js"></script>
    <link rel="stylesheet" href="../css/style5.css" />
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#ven1").width((((screen.width) * 84) / 100));
            $("#ven1").height((((screen.height) * 78) / 100));
            $("#ven2").width((((screen.width) * 84) / 100));
            $("#ven2").height((((screen.height) * 78) / 100));
            $("#ven3").width((((screen.width) * 84) / 100));
            $("#ven3").height((((screen.height) * 78) / 100));
            $("#ven4").width((((screen.width) * 84) / 100));
            $("#ven4").height((((screen.height) * 78) / 100));
            $("#ven5").width((((screen.width) * 84) / 100));
            $("#ven5").height((((screen.height) * 78) / 100));
            $("#ven6").width((((screen.width) * 84) / 100));
            $("#ven6").height((((screen.height) * 78) / 100));
            $("#ven6").attr("src", "matriz6.aspx" + $("#url").val());  //pie
            $("#ven3").attr("src", "matriz3.aspx" + $("#url").val());  //sencillo
            $("#ven2").attr("src", "matriz2.aspx" + $("#url").val());  //celdas
            $("#ven1").attr("src", "matriz.aspx" + $("#url").val());   //columnas
            $("#ven4").attr("src", "matriz4.aspx" + $("#url").val());  //filas
            $("#ven5").attr("src", "matriz5.aspx" + $("#url").val());  //rangos
            $("#ven2").hide();
            $("#ven1").hide();
            $("#ven4").hide();
            $("#ven5").hide();
            $("#ven3").hide();
            $("#radios").buttonset();
            ////$("#radio").on("click", function (event, ui) { alert("hola"); });
            $("#radios").change(function () {
                $("#ven1").hide();
                $("#ven2").hide();
                $("#ven3").hide();
                $("#ven4").hide();
                $("#ven5").hide();
                $("#ven6").hide();
                switch ($('input[name="radio"]:checked').next('label:first').text()) {
                    case "Pie": $("#ven6").show(); break;
                    case "Sencillo": $("#ven3").show(); break;
                    case "Celdas": $("#ven2").show(); break;
                    case "Columnas": $("#ven1").show(); break;
                    case "Filas": $("#ven4").show(); break;
                    case "Rangos": $("#ven5").show(); break;
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="url" runat="server" /> 
    <center><h3>PROSPECTOS POR HORA</h3>
        <iframe id="ven6" src="" scrolling="no" frameborder="0"></iframe>
        <iframe id="ven1" src="" scrolling="no" frameborder="0"></iframe>
        <iframe id="ven2" src="" scrolling="no" frameborder="0"></iframe>
        <iframe id="ven3" src="" scrolling="no" frameborder="0"></iframe>
        <iframe id="ven4" src="" scrolling="no" frameborder="0"></iframe>
        <iframe id="ven5" src="" scrolling="no" frameborder="0"></iframe>
    
    <div id="radios">
    <input type="radio" id="radio6" name="radio" checked="checked"><label for="radio6">Pie</label>
    <input type="radio" id="radio1" name="radio"><label for="radio1">Sencillo</label>
    <input type="radio" id="radio2" name="radio"><label for="radio2">Celdas</label>
    <input type="radio" id="radio3" name="radio"><label for="radio3">Columnas</label>
    <input type="radio" id="radio4" name="radio"><label for="radio4">Filas</label>
    <input type="radio" id="radio5" name="radio"><label for="radio5">Rangos</label>
    </div>
    </center>
    </form>
</body>
</html>

