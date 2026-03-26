<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin_alarmas.aspx.cs" Inherits="Quest2.aspx.admin_alarmas" %>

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
    <script type="text/javascript" src="../js/plugin_popup.js"></script>  
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:220px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:220px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:210px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek10']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek11']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:250px;");
            otravez3();
            $("#gv3").attr("style", "border-collapse:collapse;");
            $("[id^='gv3_wa0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:50px;");
            $("[id^='gv3_wa1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("[id^='gv3_wa2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("#lacab").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#FFFFFF");
            $("#lacab").attr("align", "left");
            $("[class^='cam']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='cam']").hover(estilo5, estilo6);
            ////$("[class^='cam']").click(function () { $("#t3").val($.trim($("#" + $(this).attr("id") + " td:first-child").text().toString())); });
            $("[class^='cam']").click(function () { $("#t3").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString()) + "-" + $.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); $("#marca").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString())); $("#agencia").val($.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); });

            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#larow2").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            ////$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            $("#pan1").attr("width", (((screen.width) * 95) / 100));
            $("#pan1").attr("height", ((screen.height * 80) / 100));
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan3").hide(); nuevo(); break;
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(6)").text()), $.trim($(el).children(":eq(7)").text()), $.trim($(el).children(":eq(8)").text()), $.trim($(el).children(":eq(9)").text()), $.trim($(el).children(":eq(10)").text()), $.trim($(el).children(":eq(11)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
		    );
            if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "Guardar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }
        }

        function nuevo() {
            $("#boton").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Guardar");
            $("#t1").val("");
            $("#t2").val("");
            $("#t3").val("");
            $("#t4").val("");
            $("#t5").val("");
            $("#t6").val("");
            $("#t7").val("");
            $("#t8").val("");
            $("#t9").val("");
            $("#t10").val("");
            $("#t11").val("");
            $("#t12").val("");
            $("#marca").val("");
            $("#agencia").val("");
        }

        function editar(nombres, apellidos,tipoencuesta,agencias, email, tel, log, pass,baneado,os,token) {
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#t1").val(nombres);
            $("#t2").val(apellidos);
            $("#t4").val(email);
            $("#t5").val(tel);
            $("#t6").val(log);
            $("#t7").val(pass);
            $("#t8").val(tipoencuesta);
            $("#t9").val(agencias);
            $("#t10").val(baneado);
            $("#t11").val(os);
            $("#t12").val(token);
            $("#secreto").hide();
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Guardar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function act_agregar() {

            if ($.trim($("#t3").val()) != "") {
                if ($.trim($("#t9").val()) == "") $("#t9").val($("#t3").val());
                else $("#t9").val($("#t9").val() + "," + $("#t3").val());
                $("#t3").val("");
            }

        }

        function act_limpiar() {
            $("#t9").val("");
            $("#t3").val("");
        }

        function chekeo(quien) {
            if (quien) {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t8").val()) == "" || $.trim($("#t9").val()) == "" || $.trim($("#t6").val()) == "" || $.trim($("#t7").val()) == "" || $.trim($("#t10").val()) == "" || $.trim($("#t11").val()) == "") { alert("Campos son requeridos."); return true; }
            }
            else {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t8").val()) == "" || $.trim($("#t9").val()) == "" || $.trim($("#t6").val()) == "" || $.trim($("#t7").val()) == "" || $.trim($("#t10").val()) == "" || $.trim($("#t11").val()) == "") { alert("Campos son requeridos."); return true; }
            }
            
            if (!email_val($.trim($("#t4").val()))) { alert("Correo no válido."); return true; }
            ///if (chk_int($.trim($("#t3").val()))) { alert("Agencia:sólo numero entero."); return true; }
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

        function otravez() {
            var i;

            i = 0;
            $("#gv tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i);
                    $(this).attr("class", "hor" + i);
                    $(this).children(":first").attr("id", "ver" + i);
                }
                else {
                    $(this).attr("id", "encab0");
                }
                i++;
            }
        );
        }

        function otravez3() {
            var i;

            i = 0;
            $("#gv3 tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i + "gv3");
                    $(this).attr("class", "cam" + i);
                    $(this).children(":first").attr("id", "imp" + i);
                }
                else {
                    $(this).attr("id", "lacab");
                }
                i++;
            }
        );
        }

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function estilo5() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo6() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function po1() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3b.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7b.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3a.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7a.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4a.png"); break;
            }
            $("#" + id).animate({ opacity: 0.3 }, 500);
            $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
        }
</script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ids" runat="server" />
    <asp:HiddenField ID="marca" runat="server" />
    <asp:HiddenField ID="agencia" runat="server" />
          <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="50">Id</th>
          <th align="left" width="160">Nombres</th>
          <th align="left" width="160">Apellidos</th>
          <th align="left" width="90">Tipo Encuesta</th>
          <th align="left" width="220">Agencias</th>
          <th align="left" width="220">Email</th>
          <th align="left" width="210">Teléfono</th>
          <th align="left" width="120">Login</th>
          <th align="left" width="120">Password</th>
          <th align="left" width="100">Baneado</th>
          <th align="left" width="120">Os</th>
          <th align="left" width="250">TokenDevice</th>
		  </tr>          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
          </td>
          </tr>
          </table>
          </center>
          </asp:Panel>
         <asp:Panel ID="snuevo" runat="server">
         <center>
         <asp:Label ID="laberror" runat="server"></asp:Label>
         <table>
         <tr>
         <td align="right">Nombres:</td>
         <td><asp:TextBox ID="t1" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>         
         <tr>
         <td align="right">Apellidos:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Tipo Encuesta:</td>
         <td><asp:TextBox ID="t8" runat="server" MaxLength="10" Width="300px"></asp:TextBox></td>
         </tr>
         <tr id="secreto">
         <td align="right" valign="top">Agencias:</td>
         <td>
            <asp:TextBox ID="t9" runat="server" MaxLength="500" Width="300px"></asp:TextBox><br />
            <asp:TextBox ID="t3" runat="server" Width="300px"></asp:TextBox>
            <table cellspacing="1" style="border-collapse:collapse;">
	        <tr id="larow2">
            <th align="left" width="60">Id</th>
            <th align="left" width="130">Marca</th>
            <th align="left" width="130">Agencia</th>
		    </tr>            </table>
            <asp:Panel ID="pan20" runat="server" Height="150px" ScrollBars="Auto">
             <asp:GridView ID="gv3" runat="server" GridLines="None" onrowdatabound="data_enlace3"></asp:GridView>
           </asp:Panel><br />
           <input id="bagregar" value="Agregar" type="button" onclick="act_agregar();" />
           <input id="blimpiar" value="Limpiar" type="button" onclick="act_limpiar();" />
         </td>
         </tr>
         <tr>
         <td align="right">Email:</td>
         <td><asp:TextBox ID="t4" runat="server" MaxLength="30" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Teléfono:</td>
         <td><asp:TextBox ID="t5" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Login:</td>
         <td><asp:TextBox ID="t6" runat="server" MaxLength="15" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Pass:</td>
         <td><asp:TextBox ID="t7" runat="server" MaxLength="15" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Baneado:</td>
         <td><asp:TextBox ID="t10" runat="server" MaxLength="2" Width="30px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Os:</td>
         <td><asp:TextBox ID="t11" runat="server" MaxLength="10" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">TokenDevice:</td>
         <td><asp:TextBox ID="t12" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
             
                      
         </table>
         <input id="boton2" type="button" onclick="act_boton();" />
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

