<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alta_prosp_permiso.aspx.cs" Inherits="Quest2.aspx.alta_prosp_permiso" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui.css' />
    <link rel="stylesheet" type="text/css" href="../css/wickedpicker.min.css" />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;       
    }

    .titu
    {
        font-size:medium;
         color:white;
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
    }

    </style>
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>      
    <script type="text/javascript" src="../js/jquery-ui.js"></script>     
    <script type="text/javascript" src="../js/wickedpicker.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
            $("[id^='datepicker']").css({ "width": "75px" });
            $("#t2").css({ "width": "75px" });
            $('.timepicker-24-hr').wickedpicker({ twentyFour: true });
            $('.timepicker-24-hr').css({ "width": "75px" });
            var y = 0;
            for (z = 0; z < 20; z++) {
                $("#fuentes").append("<div id='bot" + z + "' style='display: inline-block;padding:5px 5px 5px 5px;'><img src='../img/fuentes/f" + (z + 1) + ".png' width='116' height='30' /></div>");
                y++;
                if (y == 3) {
                    $("#fuentes").append("<br/>");
                    y = 0;
                }
            }

            $("[id^='bot']").click(elclick);
            $("#enviar2").click(act_boton);

            switch ($("#cmd").val()) {
                case "nuevo": $("#enviar2").attr("value", "Agregar"); break;
                case "editar": $("#enviar2").attr("value", "Editar"); $("[id^='datepicker']").hide(); $('.timepicker-24-hr').hide(); ini_fuente($("#tfuente").val()); break;
            }
        }

        function ini_fuente(n) {
            $("#bot" + n).css({ "background-color": "rgba(12, 127, 168, 0.7)", "-moz-border-radius-topleft": "5px", "-webkit-border-top-left-radius": "5px", "border-top-left-radius": "5px", "-moz-border-radius-topright": "5px", "-webkit-border-top-right-radius": "5px", "border-top-right-radius": "5px", "-moz-border-radius-bottomright": "5px", "-webkit-border-bottom-right-radius": "5px", "border-bottom-right-radius": "5px", "-moz-border-radius-bottomleft": "5px", "-webkit-border-bottom-left-radius": "5px", "border-bottom-left-radius": "5px" });
            if ($.trim($("#radiocuenta").val()) == "Si") $('input:radio[name=cuenta]:nth(0)').attr('checked', true);
            else $('input:radio[name=cuenta]:nth(1)').attr('checked', true);
        }

        function elclick() {
            var i = 0;
            for (i = 0; i < 20; i++) {
                $("#bot" + i).css({ "background-color": "rgba(0, 0, 0, 0)" });
            }
            $("#tfuente").val($(this).attr("id").substring(3));
            $(this).css({ "background-color": "rgba(12, 127, 168, 0.7)", "-moz-border-radius-topleft": "5px", "-webkit-border-top-left-radius": "5px", "border-top-left-radius": "5px", "-moz-border-radius-topright": "5px", "-webkit-border-top-right-radius": "5px", "border-top-right-radius": "5px", "-moz-border-radius-bottomright": "5px", "-webkit-border-bottom-right-radius": "5px", "border-bottom-right-radius": "5px", "-moz-border-radius-bottomleft": "5px", "-webkit-border-bottom-left-radius": "5px", "border-bottom-left-radius": "5px" });
        }

        function act_boton() {
            //$('.timepicker-24-hr').val($('.timepicker-24-hr').val().replace(/\+/g, ' '));
            //$('#thora').val($('#thora').val().replace(/\+/g, ' '));

            switch ($("#enviar2").attr("value")) {
                case "Agregar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }

            document.forms[0].submit();
        }

        function chekeo(quien) {
            if (quien) {
                if ($.trim($("#t1").val()) == "" || $.trim($("#tfuente").val()) == "") { alert("Nombre y Fuente son requeridos."); return true; }
                if ($.trim($(".timepicker-24-hr").val()) == "" || $.trim($("#datepicker1").val()) == "") { alert("Fecha y Hora son requeridos."); return true; }
                if (chk_int($.trim($("#tfuente").val()))) { alert("Fuente: sólo número entero."); return true; }
                if ($.trim($("#t3").val()) != "") {
                    if (!email_val($.trim($("#t3").val()))) { alert("Correo no válido."); return true; }
                }
                if ($.trim($('input:radio[name=cuenta]:checked').val()) == "") { alert("Auto a cuenta?:  s/n"); return true; }
                else $("#radiocuenta").val($.trim($('input:radio[name=cuenta]:checked').val()));

                $("#fecha").val($.trim($("#datepicker1").val()));
                $("#hora").val($.trim($(".timepicker-24-hr").val()));
            }
            else {
                if ($.trim($("#tfecha").val()) == "" || $.trim($("#thora").val()) == "" || $.trim($("#t1").val()) == "" || $.trim($("#tfuente").val()) == "" || $.trim($("#tmodelo").val()) == "") { alert("Campos son requeridos."); return true; }
                if ($.trim($("#tfecha").val()).length != 10) { alert("Fecha en formato dd/mm/aaaa."); return true; }
                if (($.trim($("#tfecha").val()).charAt(2) != "/") || ($.trim($("#tfecha").val()).charAt(5) != "/")) { alert("Fecha en formato dd/mm/aaaa.  Ejemplo, 31/12/1980"); return true; }
                if (chequeo($.trim($("#tfecha").val()), "/")) { alert("Fecha en formato dd/mm/aaaa.  Ejemplo, 31/12/1980"); return true; }
                if ($.trim($("#thora").val()).length != 5) { alert("Hora en formato hh:ss."); return true; }
                if ($.trim($("#thora").val()).charAt(2) != ":") { alert("Hora en formato hh:ss."); return true; }
                if (chequeo($.trim($("#thora").val()), ":")) { alert("Hora en formato hh:ss."); return true; }
                if (chk_int($.trim($("#tfuente").val()))) { alert("Fuente Sólo número entero."); return true; }
                $("#radiocuenta").val($('input:radio[name=cuenta]:checked').val());
            }

            return false;
        }

        function chequeo(cadena, caracter) {
            var iz;
            var pedazo = cadena.split(caracter);
            for (iz = 0; iz < pedazo.length; iz++) {
                if (chk_int(parseInt(pedazo[iz]))) return true;
            }

            return false;
        }

        function email_val(correo) {
            var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(correo);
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
    <form id="form2" runat="server">
   <asp:HiddenField ID="cmd" runat="server" />
   <asp:HiddenField ID="marc" runat="server" />
   <asp:HiddenField ID="agen" runat="server" />
   <asp:HiddenField ID="iduser" runat="server" />
   <asp:HiddenField ID="fecha" runat="server" />
   <asp:HiddenField ID="hora" runat="server" />
   <asp:HiddenField ID="radiocuenta" runat="server" />
   <asp:HiddenField ID="idquest" runat="server" />
   <asp:HiddenField ID="data" runat="server" />
   <asp:HiddenField ID="lasclaves1" runat="server" />
   <asp:HiddenField ID="losemails1" runat="server" />
   
    <center>
        
        <asp:Panel ID="pan1" runat="server">
         <asp:Label ID="laberror" runat="server"></asp:Label>
         <table>
         <tr>
         <td align="right" class="titu">Fecha:</td>
         <td><input type="text" id="datepicker1" /><asp:TextBox ID="tfecha" Visible="false" runat="server" Width="75px" MaxLength="10"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right" class="titu">Hora:</td>
         <td><input type="text" id="timepicker-24-hr" name="timepicker-24-hr" class="timepicker-24-hr" /><asp:TextBox ID="thora" Visible="false" runat="server" Width="75px" MaxLength="5"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right" class="titu">Nombre:</td>
         <td><asp:TextBox ID="t1" runat="server" Width="300px" MaxLength="200"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right" class="titu">Teléfono:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="150px"></asp:TextBox></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Email:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right" class="titu">Vendedor:</td>
         <td><asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList><asp:TextBox ID="tvendedor" Visible="false" runat="server" Width="300" MaxLength="200"></asp:TextBox></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Fuente:</td>
         <td><asp:TextBox ID="tfuente" runat="server" MaxLength="2" Width="30px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right"></td>
         <td><div id="fuentes" style="background-color: rgba(139,0,139,0.8);border:1px solid #ac66c4; padding:5px 5px 5px 5px;-moz-border-radius-topleft: 5px;-webkit-border-top-left-radius: 5px;border-top-left-radius: 5px;-moz-border-radius-topright: 5px;-webkit-border-top-right-radius: 5px;border-top-right-radius: 5px;-moz-border-radius-bottomright: 5px;-webkit-border-bottom-right-radius: 5px;border-bottom-right-radius: 5px;-moz-border-radius-bottomleft: 5px;-webkit-border-bottom-left-radius: 5px;border-bottom-left-radius: 5px;"></div>
         </td>
         </tr>                           
         <tr>
         <td align="right" class="titu">A Cuenta:</td>
         <td class="titu"><input type="radio" name="cuenta" value="Si">Si</input>&nbsp;&nbsp;&nbsp;<input type="radio" name="cuenta" value="No">No</input></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Modelo:</td>
         <td><asp:DropDownList ID="ddl2" runat="server" AutoPostBack="false"></asp:DropDownList><asp:TextBox ID="tmodelo" Visible="false" runat="server" Width="300" MaxLength="30"></asp:TextBox></td>
         </tr>    
         </table><br />
         <input id="enviar2" type="button" />

         </asp:Panel>

         </center>
    </form>
</body>
</html>