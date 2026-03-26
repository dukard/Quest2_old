<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="eventos_report.aspx.cs" Inherits="Quest2.aspx.eventos_report" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' href='../css/estilo1.css' />
    <link rel="stylesheet" href='../css/jquery-ui.css' />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui.js"></script>    
<script type="text/javascript">
    var x;    
    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        $("#ventana1").attr("width", (((screen.width) * 78) / 100));
        $("#ventana1").attr("height", ((screen.height * 73) / 100));
        $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
        $("[id^='datepicker']").css({ "width": "75px" });
        $("input[type=button]").button();
    }

    function cambio2() {
        var str, cadena;
        if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
        str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
        cadena = "?rango=" + str.replace(/\//g, "!");
        $("#ventana1").attr("src", "reporte6.aspx" + cadena);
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
    
	<div><center>
		<div class='bordo3'>
          <br />
            <table style="color:white">
              <tr>
                  <td align="right">De:</td><td><input type="text" id="datepicker1" /></td>
              </tr>
              <tr>
                  <td align="right">Hasta:</td><td><input type="text" id="datepicker2" /></td>
              </tr>
                
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio2()"; /></td>
              </tr>
          </table>
          <br />
      </div>
      </center>
	</div>
     </td>
    <td id="nada">
        <iframe id="ventana1" src="" scrolling="auto" frameborder="0">    
    </td>
    </tr>
      
    </table>
    </center>
    </form>
</body>
</html>

