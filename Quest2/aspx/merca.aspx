<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="merca.aspx.cs" Inherits="Quest2.aspx.merca" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' href='../css/estilo1.css' />
    <link rel="stylesheet" href='../css/jquery-ui.css' />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui.js"></script>    
<script type="text/javascript">
    var x, boton = true, boton2 = true;
    var ddrs = new Array();
    ddrs[0] = "promocionmes.aspx";
    ddrs[1] = "razon.aspx";

    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        $("#nada").attr("width", (((screen.width) * 88) / 100));
        $("#nada").attr("height", ((screen.height * 83) / 100));
        $("#ventana1").attr("width", (((screen.width) * 87) / 100));
        $("#ventana1").attr("height", ((screen.height * 82) / 100));
        $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
        $("[id^='datepicker']").css({ "width": "75px" });
        $("#check1").button();
        $("#check2").button();
        $("#check1").change(function () {
            boto = $(this).next('label:first').html();
            if (boton) {
                boton = false;
                boto = boto.replace("venta", "postventa");
            }
            else {
                boton = true;
                boto = boto.replace("postventa", "venta");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check2").change(function () {
            boto2 = $(this).next('label:first').html();
            if (boton2) {
                boton2 = false;
                boto2 = boto2.replace("respuesta", "valor");
            }
            else {
                boton2 = true;
                boto2 = boto2.replace("valor", "respuesta");
            }
            $(this).next('label:first').html(boto2);
        });
        $("input[type=button]").button();
        $("#accordion").accordion({
            heightStyle: "content"
        });
        $("#accordion").on("accordionactivate", function (event, ui) {
            switch ($("#accordion").accordion("option", "active")) {
                case 0: $("#secc").val("uno"); break;
                case 1: $("#secc").val("dos"); break;
                case 2: $("#secc").val("tres"); break;
                case 3: $("#secc").val("cuatro"); break;
                case 4: $("#secc").val("cinco"); break;
                case 5: $("#secc").val("seis"); break;
            }
        });
        $(".menu").click(cambiar);
    }

    function cambiar() {
        var id = $(this).attr("id");
        $("#ventana1").attr("src", ddrs[id] + "?iduser=" + $("#iduser").val() + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val());
    }

    function cambio2() {
        var str, cadena;
        if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
        str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&iduser=" + $("#iduser").val() + "&boton=" + boton + "&boton2=" + boton2;
        $("#ventana1").attr("src", ddrs[3] + cadena);
    }

</script>    
</head>
<body>
    <form id="form1" runat="server"> 
        <asp:HiddenField ID="secc" runat="server" />
        <asp:HiddenField ID="iduser" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
         
    <center>    
    <table id="latabla" width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr valign="top">
    <td>


    <div id="accordion">
	<h3>ALTAS</h3>
	<div><center>
	      <div class='bordo2'>
          <br />
            <a id="0" class="menu" href="#"><font color="#FFFFFF">PROMOCIÓN DEL MES</font></a><br />
            <a id="1" class="menu" href="#"><font color="#FFFFFF">RAZÓN SOCIAL</font></a><br />                    
          <br /><br />
          </div>
     </center>
	</div>
    
 

     </td>
    <td id="nada">
        <iframe id="ventana1" src="" scrolling="no" frameborder="0">    
    </td>
    </tr>
    </table>
    </center>
    </form>
</body>
</html>


