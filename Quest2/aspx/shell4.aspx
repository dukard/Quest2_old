<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="shell4.aspx.cs" Inherits="Quest2.aspx.shell4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' href='../css/estilo1.css' />
    <link rel="stylesheet" href='../css/jquery-ui.css' />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui.js"></script>    
<script type="text/javascript">
    var x, boton = true, boton2 = true,boton5=true;
    var ddrs = new Array();
    //ddrs[0] = "usuariostablets.aspx";
    ddrs[0] = "prospectos.aspx";
    ddrs[1] = "alarmasemail.aspx";
    ddrs[2] = "reporte5.aspx";    
    //ddrs[2] = "vendedores.aspx";
    ddrs[3] = "reporte3.aspx";
    ddrs[4] = "reportehyp.aspx";
    ddrs[5] = "prospectos_semi.aspx";
    ddrs[6] = "pedidoglobal.aspx";
    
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
        $("#check5").button();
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
        $("#check5").change(function () {
            boto = $(this).next('label:first').html();
            if (boton5) {
                boton5 = false;
                boto = boto.replace("venta", "postventa");
            }
            else {
                boton5 = true;
                boto = boto.replace("postventa", "venta");
            }
            $(this).next('label:first').html(boto);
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

    function cambio3() {
        var str, cadena;
        if (($.trim($("#datepicker3").val()) == "") || ($.trim($("#datepicker4").val()) == "")) return;
        str = $("#datepicker3").val() + "!" + $("#datepicker4").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&iduser=" + $("#iduser").val();
        $("#ventana1").attr("src", ddrs[0] + cadena);
    }


    function cambio10() {
        var str, cadena;
        if (($.trim($("#datepicker9").val()) == "") || ($.trim($("#datepicker10").val()) == "")) return;
        str = $("#datepicker9").val() + "!" + $("#datepicker10").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&iduser=" + $("#iduser").val();
        $("#ventana1").attr("src", ddrs[4] + cadena);
    }

    function cambio4() {
        var str, cadena;
        if (($.trim($("#datepicker5").val()) == "") || ($.trim($("#datepicker6").val()) == "")) return;
        str = $("#datepicker5").val() + "!" + $("#datepicker6").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&iduser=" + $("#iduser").val() + "&boton5=" + boton5;
        $("#ventana1").attr("src", ddrs[2] + cadena);
    }

    function cambio5() {
        var str, cadena;
        if (($.trim($("#datepicker7").val()) == "") || ($.trim($("#datepicker8").val()) == "")) return;
        str = $("#datepicker7").val() + "!" + $("#datepicker8").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&iduser=" + $("#iduser").val();
        $("#ventana1").attr("src", ddrs[5] + cadena);
    }

    function cambio20() {
        var prefijo, folio, idquest;

        idquest = $.trim($("#idquest").val()).toUpperCase();
        if (idquest == "") return;
        prefijo = idquest.substr(0, 1);
        folio = idquest.substr(1, (idquest.length - 1));
        if ((prefijo != 'N') && (prefijo != 'U')) { alert("Sólo prefijo N para nuevos y U para usados"); return; }

        if (chk_int(parseInt(folio))) { alert("Formato:  prefijo + idquest     ejemplo: U200 o  N512"); return true; }
        $("#ventana1").attr("src", ddrs[6] + "?idquest=" + $("#idquest").val() + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val());
    }


    function chk_int(valor) {
        if (isNaN(valor)) return true;
        var n, num;
        for (n = 0; n < valor.length; n++) {
            num = valor.charCodeAt(n);
            if (!((num > 47) && (num < 58))) return true;
        }

        return false;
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
	<h3>ALARMAS</h3>
	<div><center>
	      <div class='bordo2'>
          <br />
            <!-- <a id="0" class="menu" href="#"><font color="#FFFFFF">USUARIOS TABLETS</font></a><br /> 
            <a id="0" class="menu" href="#"><font color="#FFFFFF">PROSPECTOS</font></a><br /> -->
            <a id="1" class="menu" href="#"><font color="#FFFFFF">EMAILS ALARMAS</font></a><br />
       <!-- <a id="2" class="menu" href="#"><font color="#FFFFFF">VENDEDORES</font></a><br />
            <a id="4" class="menu" href="#"><font color="#FFFFFF">MODELOS</font></a><br />
       -->             
          <br /><br />
          </div>
     </center>
	</div>
    <h3>ENCUESTA DE SALIDA<br />REPORTE/EXPORTAR</h3>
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
                  <td align="right">Encuestas:</td>
                  <td><input type="checkbox" id="check1" checked><label for="check1">venta</label><br /><br /></td>
              </tr>
                <tr>
                  <td align="right">Tipo:</td>
                  <td><input type="checkbox" id="check2" checked><label for="check2">respuesta</label><br /><br /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio2()"; /></td>
              </tr>
          </table>
          <br />
      </div>
      </center>
	</div>
    <h3>PROSPECTOS</h3>
	<div><center>
	      <div class='bordo2'>
          <br />
              <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker3" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker4" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio3()"; /></td>
              </tr>
          </table>                          
          <br /><br />
          </div>
     </center>
	</div>

    <h3>PROSPECTOS SEMINUEVOS</h3>
	<div><center>
	      <div class='bordo5'>
          <br />
              <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker7" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker8" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio5()"; /></td>
              </tr>
          </table>                          
          <br /><br />
          </div>
     </center>
	</div>

    <h3>ENCUESTA DE SALIDA<br />HYP</h3>
	<div><center>
		<div class='bordo3'>
          <br />
            <table style="color:white">
              <tr>
                  <td align="right">De:</td><td><input type="text" id="datepicker9" /></td>
              </tr>
              <tr>
                  <td align="right">Hasta:</td><td><input type="text" id="datepicker10" /></td>
              </tr>                              
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio10()"; /></td>
              </tr>
          </table>
          <br />
      </div>
      </center>
	</div>



        <h3>SEGUIMIENTO</h3>
	<div><center>
		<div class='bordo4'>
          <br />
            <table style="color:white">
              <tr>
                  <td align="right">De:</td><td><input type="text" id="datepicker5" /></td>
              </tr>
              <tr>
                  <td align="right">Hasta:</td><td><input type="text" id="datepicker6" /></td>
              </tr> 
                <tr>
                  <td align="right">Encuestas:</td>
                  <td><input type="checkbox" id="check5" checked><label for="check5">venta</label><br /><br /></td>
              </tr>               
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio4()"; /></td>
              </tr>
          </table>
          <br />
      </div>
      </center>
	</div>


    <h3>SOLICITUD GLOBAL</h3>
	<div><center>
		<div class='bordo6'>
          <br />
            <table style="color:white">
              <tr>
                  <td align="right">IdQuest:</td><td><input type="text" id="idquest" /></td>
              </tr>              
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio20()"; /></td>
              </tr>
          </table>
          <br />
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

