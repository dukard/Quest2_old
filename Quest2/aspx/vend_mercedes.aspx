<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="vend_mercedes.aspx.cs" Inherits="Quest2.aspx.vend_mercedes" %>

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
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:50px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:350px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("#pan3").width((((screen.width) * 90) / 100))
            $("#pan3").height((((screen.height) * 80) / 100));
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan3").hide(); $("#t1").val(""); $("#t2").val(""); $("#t3").val(""); $("#t4").val(""); $("#t5").val(""); $("#t6").val(""); nuevo(); break;
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(6)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
		    );
            if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "agregar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }
        }

        function nuevo() {
            $("#boton").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Agregar");
        }

        function editar(marca, agencia, clave, nombre, email,depto) {
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#t1").val(marca);
            $("#t2").val(agencia);
            $("#t3").val(clave);
            $("#t4").val(nombre);
            $("#t5").val(email);
            $("#t6").val(depto);
            $("#secreto").hide();
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function chekeo(quien) {
            if (quien) {
                if (($.trim($("#t1").val()) == "") || ($.trim($("#t2").val()) == "") || ($.trim($("#t3").val()) == "") || ($.trim($("#t4").val()) == "") || ($.trim($("#t5").val()) == "")) { alert("Todos Los campos son requeridos."); return true; }
            }
            else {
                if (($.trim($("#t1").val()) == "") || ($.trim($("#t2").val()) == "") || ($.trim($("#t3").val()) == "") || ($.trim($("#t4").val()) == "") || ($.trim($("#t5").val()) == "")) { alert("Todos Los campos son requeridos."); return true; }
            }
            if (!email_val($.trim($("#t5").val()))) { alert("Correo no válido."); return true; }
            if (chk_int($.trim($("#t3").val()))) { alert("Clave:sólo numero entero."); return true; }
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



        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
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
    <asp:HiddenField ID="iduser" runat="server" />
    <asp:HiddenField ID="marca" runat="server" />
    <asp:HiddenField ID="agencia" runat="server" />
    <asp:HiddenField ID="marc" runat="server" />
    <asp:HiddenField ID="agen" runat="server" />    
          <center>
          <asp:Panel ID="pan3" ScrollBars="Auto"  runat="server">
          
          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="60">Id</th>
          <th align="left" width="185">Marca</th>
          <th align="left" width="185">Agencia</th>
          <th align="left" width="85">Clave</th>
          <th align="left" width="355">Nombre</th>
          <th align="left" width="305">Email</th>
          <th align="left" width="305">Departamento</th>          
		  </tr>
          </table>        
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
         <td align="right">Marca:</td>
         <td><asp:TextBox ID="t1" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Agencia:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Clave:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="6" Width="80px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Nombre:</td>
         <td><asp:TextBox ID="t4" runat="server" MaxLength="70" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Email:</td>
         <td><asp:TextBox ID="t5" runat="server" MaxLength="30" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Departamento:</td>
         <td><asp:TextBox ID="t6" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>
         </table>
         <input id="boton2" type="button" onclick="act_boton();" />
         
         </asp:Panel>
         </center>

       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>
