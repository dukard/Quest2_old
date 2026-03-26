<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="agenandroid.aspx.cs" Inherits="Quest2.aspx.agenandroid" %>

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
        var x, boton;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            $("#fotos").hide();
            $("[class^='pict']").attr("style", "cursor:pointer;");
            $("[class^='pict']").click(clic_ima);
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            //$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            //$("#pan3").attr("style", "width:" + ($("#gv").width() + 50) + "px;height:" + (screen.height - 120).toString() + "px;overflow:auto;");
            $("#pan3").attr("width", (((screen.width) * 95) / 100));
            $("#pan3").attr("height", ((screen.height * 80) / 100));

            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan3").hide(); nuevo(); break;
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(8)").text()), $.trim($(el).children(":eq(9)").text())); break;
                    case "Delete": /*$("#index").val(el.attr("id").substring(6)); $("#fot1").val($("#foto1" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#fot2").val($("#foto2" + $.trim($(el).children(":eq(0)").text())).attr("alt"));*/ $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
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
            $("#t1").val("");
            $("#t2").val("");
            $("#t3").val("");
            $("#t4").val("");
            $("#t5").val("");
            $("#t6").val("");
            $("#t7").val("");
            $("#t8").val("");
            $("#boton2").attr("value", "Agregar");
        }

        function editar(marca, lug, coord1, coord2, tel, minemp, odbc) {
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#ddl1").val(marca);
            $("#t1").val(lug);
            $("#t2").val(coord1);
            $("#t3").val(coord2);
            $("#t4").val(tel);
            $("#t7").val(minemp);
            $("#t8").val(odbc);
            $("#f1").hide();
            $("#f2").hide();
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": $("#cmd").val("nuevo"); break;
                case "Editar": $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function otravez() {
            var i;

            i = 0;
            $("#gv tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", "index_" + i);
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

        function show_images(ansina) {
            boton = ansina;
            $("#todo").hide();
            $("#fotos").show();
        }

        function clic_ima() {
            if (boton == 0) {
                $("#fot1").val($(this).attr('id'));
                $("#t5").val($(this).attr('id'));
            }
            else {
                $("#fot2").val($(this).attr('id'));
                $("#t6").val($(this).attr('id'));
            }

            $("#todo").show();
            $("#fotos").hide();
        }

</script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ids" runat="server" />
    <asp:HiddenField ID="counter" runat="server" />
    <asp:HiddenField ID="index" runat="server" />
    <asp:HiddenField ID="fot1" runat="server" />
    <asp:HiddenField ID="fot2" runat="server" />
    <div id="todo">
          <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="40">Id</th>
          <th align="left" width="130">Marca</th>
          <th align="left" width="130">Lugar</th>
          <th align="left" width="200">Coord1</th>
          <th align="left" width="190">Coord2</th>
          <th align="left" width="120">Tel</th>
          <th align="left" width="100">Fach</th>
          <th align="left" width="110">Croq</th>
          <th align="left" width="100">Minempresas</th>
          <th align="left" width="100">ODBC</th>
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
         <td align="right">Marca:</td>
         <td><asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList></td>
         </tr>         
         <tr>
         <td align="right">Lugar:</td>
         <td><asp:TextBox ID="t1" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr>
          <tr>
         <td align="right">Coordenada 1:</td>
         <td><asp:TextBox ID="t2" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Coordenada 2:</td>
         <td><asp:TextBox ID="t3" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Teléfono:</td>
         <td><asp:TextBox ID="t4" runat="server" Width="300px" MaxLength="30"></asp:TextBox></td>
         </tr>
         <tr id="f1">
         <td align="right">Fachada:</td>
         <td><asp:TextBox ID="t5" runat="server" Width="215px" MaxLength="30"></asp:TextBox><input id="boton20" type="button" value="Seleccionar" onclick="show_images(0);" /></td>
         </tr>
         <tr id="f2">
         <td align="right">Croquis:</td>
         <td><asp:TextBox ID="t6" runat="server" Width="215px" MaxLength="30"></asp:TextBox><input id="boton40" type="button" value="Seleccionar" onclick="show_images(1);" /></td>
         </tr>
         <tr>
         <td align="right">MinEmpresas:</td>
         <td><asp:TextBox ID="t7" runat="server" Width="300px" MaxLength="15"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">ODBC:</td>
         <td><asp:TextBox ID="t8" runat="server" Width="300px" MaxLength="30"></asp:TextBox></td>
         </tr>
         </table>
         <input id="boton2" type="button" onclick="act_boton();" />
         </center>
         </asp:Panel>
         </div>
         <asp:Panel ID="fotos" runat="server">
         </asp:Panel>
       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>

