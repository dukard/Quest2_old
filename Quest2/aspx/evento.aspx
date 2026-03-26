<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="evento.aspx.cs" Inherits="Quest2.aspx.evento" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
<link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {            
            otravez3();
            $("#gv3").attr("style", "border-collapse:collapse;");
            $("[id^='gv3_wa0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:400px;");
            $("[id^='gv3_wa3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("[id^='gv3_wa8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("#lacab").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#FFFFFF");
            $("#lacab").attr("align", "left");
            $("[class^='cam1']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='cam1']").hover(estilo5, estilo6);
            ////$("[class^='cam']").click(function () { $("#t3").val($.trim($("#" + $(this).attr("id") + " td:first-child").text().toString())); });
            $("[class^='cam1']").click(function () { $("#t6").val($.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); });
            $("#larow2").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#larow3").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
           
            otravez4();
            $("[id^='gv4_wi0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:80px;");
            $("[id^='gv4_wi1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:300px;");
            $("[id^='gv4_wi2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:1px;");
            $("#lacab2").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#FFFFFF");
            $("#lacab2").attr("align", "left");
            $("[class^='cam2']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='cam2']").hover(estilo5, estilo6);
            $("[class^='cam2']").click(function () { $("#t8").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString())); $("#id_vendedor").val($.trim($("#" + $(this).attr("id") + " td:nth-child(1)").text().toString())); });

            /*
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": nuevo(); break;
                    case "Editar":  $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(6)").text()), $.trim($(el).children(":eq(7)").text()), $.trim($(el).children(":eq(8)").text()), $.trim($(el).children(":eq(9)").text()), $.trim($(el).children(":eq(10)").text()), $.trim($(el).children(":eq(11)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
		    );
            */

            $("#boton2").attr("value", "Guardar");

            /*if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "Guardar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }*/
        }
                

        function act_boton() {

            if (chekeo()) { return; } $("#cmd").val("nuevo");
            document.forms[0].submit();

        }

        function act_agregar() {

            if ($.trim($("#t6").val()) != "") {
                if ($.trim($("#t5").val()) == "") $("#t5").val($("#t6").val());
                else $("#t5").val($("#t5").val() + "," + $("#t6").val());
                $("#t6").val("");
            }

        }

        function act_limpiar() {
            $("#t5").val("");
            $("#t6").val("");
            $("#id_vendedor").val("");
        }

        function chekeo() {

            if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t5").val()) == "" || $.trim($("#t8").val()) == "") { alert("Campos son requeridos."); return true; }
            
            if ($.trim($("#t3").val()) == "" && $.trim($("#t4").val()) == "") { alert("Teléfono o Email es requerido."); return true; }

            if ($.trim($("#t3").val()) != "") {

                if (chk_int($.trim($("#t3").val()))) {
                    alert("sólo numero entero.");
                    return true;
                }                
                else {
                    if ($.trim($("#t3").val()).length != 10) { alert("No. telefónico de 10 dígitos."); return true; }
                }

            }

            if ($.trim($("#t4").val()) != "") {
                if (!email_val($.trim($("#t4").val()))) { alert("Correo no válido."); return true; }
            }
            
            return false;
        }

        function email_val(correo) {
            var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(correo);
        }

        function chk_int(valor) {
            var n, num;
            for (n = 0; n < valor.length; n++) {
                num = valor.charCodeAt(n);
                if (!((num > 47) && (num < 58))) return true;
            }

            return false;
        }

       

        function otravez3() {
            var i;

            i = 0;
            $("#gv3 tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i + "gv3");
                    $(this).attr("class", "cam1" + i);
                    $(this).children(":first").attr("id", "imp" + i);
                }
                else {
                    $(this).attr("id", "lacab");
                }
                i++;
            }
        );
        }

        function otravez4() {
            var i;

            i = 0;
            $("#gv4 tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i + "gv4");
                    $(this).attr("class", "cam2" + i);
                    $(this).children(":first").attr("id", "imp2" + i);
                }
                else {
                    $(this).attr("id", "lacab2");
                }
                i++;
            }
        );
        }

        function estilo5() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo6() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        
</script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="id_user" runat="server" />
    <asp:HiddenField ID="marca" runat="server" />
    <asp:HiddenField ID="agencia" runat="server" />
    <asp:HiddenField ID="id_vendedor" runat="server" />
                      
         <asp:Panel ID="snuevo" runat="server">
         <center>
         <asp:Label ID="laberror" runat="server"></asp:Label>
         <table>
         <tr>
         <td align="right">Evento:</td>
         <td><asp:DropDownList ID="ddl1" runat="server" Width="425px" AutoPostBack="false"></asp:DropDownList></td>
         </tr>
         <tr>
         <td align="right">Nombres:</td>
         <td><asp:TextBox ID="t1" runat="server" MaxLength="50" Width="425px"></asp:TextBox></td>
         </tr>         
         <tr>
         <td align="right">Apellidos:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="425px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Teléfono:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="10" Width="425px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Email:</td>
         <td><asp:TextBox ID="t4" runat="server" MaxLength="50" Width="425px"></asp:TextBox></td>
         </tr>
         <tr id="secreto">
         <td align="right" valign="top">Modelos:</td>
         <td>
            <asp:TextBox ID="t5" runat="server" MaxLength="500" Width="425px"></asp:TextBox><br />
            <asp:TextBox ID="t6" runat="server" Width="425px"></asp:TextBox>
            <table cellspacing="1" style="border-collapse:collapse;">
	        <tr id="larow2">
            <th align="left" width="1"></th>
            <th align="left" width="1"></th>
            <th align="left" width="420">Modelo</th>
            <th align="left" width="1"></th>
		    </tr>            </table>
            <asp:Panel ID="pan20" runat="server" Height="130px" ScrollBars="Auto">
             <asp:GridView ID="gv3" runat="server" GridLines="None" onrowdatabound="data_enlace3"></asp:GridView>
           </asp:Panel><br />
           <input id="bagregar" value="Agregar" type="button" onclick="act_agregar();" />
           <input id="blimpiar" value="Limpiar" type="button" onclick="act_limpiar();" /><br /><br />
         </td>
         </tr>
             
         <tr id="secreto2">
         <td align="right" valign="top">Vendedor:</td>
         <td>            
            <asp:TextBox ID="t8" runat="server" Width="425px"></asp:TextBox>
            <table cellspacing="1" style="border-collapse:collapse;">
	        <tr id="larow3">
            <th align="left" width="85">Id</th>
            <th align="left" width="315">Vendedor</th>
		    </tr>            </table>
            <asp:Panel ID="pan21" runat="server" Height="130px" ScrollBars="Auto">
             <asp:GridView ID="gv4" runat="server" GridLines="None" onrowdatabound="data_enlace4"></asp:GridView>
           </asp:Panel>
         </td>
         </tr>   
                                   
         </table><br /><br />
         <input id="boton2" type="button" style="width:600px;height:30px" onclick="act_boton();" />
         </center>
         </asp:Panel>
         
       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>

