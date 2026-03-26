<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alta_catalogo.aspx.cs" Inherits="Quest2.aspx.alta_catalogo" %>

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
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:400px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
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
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#arch1").val($.trim($(el).children(":eq(4)").text())); $("#arch2").val($.trim($(el).children(":eq(5)").text())); $("#arch3").val($.trim($(el).children(":eq(6)").text())); $("#arch4").val($.trim($(el).children(":eq(7)").text())); $("#arch5").val($.trim($(el).children(":eq(8)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#arch1").val($.trim($(el).children(":eq(4)").text())); $("#arch2").val($.trim($(el).children(":eq(5)").text())); $("#arch3").val($.trim($(el).children(":eq(6)").text())); $("#arch4").val($.trim($(el).children(":eq(7)").text())); $("#arch5").val($.trim($(el).children(":eq(8)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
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
            $(".uploaders").show();
            $("#boton").hide();
            $("#press").val("ok");
            $("#snuevo").show();
            $("#t1").val("");
            $("#t2").val("");
            $("#boton2").attr("value", "Agregar");
        }

        function editar(marca, modelo, liga) {
            /////$(".uploaders").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#ddl1").val(marca);
            $("#t1").val(modelo);
            $("#t2").val(liga);            
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo()) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo()) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function chekeo() {
            if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("Los campos son requeridos."); return true; }
            //if (chk_int($.trim($("#t2").val()))) { alert("Posición:  sólo numero entero."); return true; }
            /*if (!($.trim($("#t4").val()) == "")) {
                if (chk_int($.trim($("#t4").val()))) { alert("Valor:  sólo numero entero."); return true; }
            }*/
            return false;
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
    <asp:HiddenField ID="press" runat="server" />
    <asp:HiddenField ID="arch1" runat="server" />    
    <asp:HiddenField ID="arch2" runat="server" />    
    <asp:HiddenField ID="arch3" runat="server" />    
    <asp:HiddenField ID="arch4" runat="server" />    
    <asp:HiddenField ID="arch5" runat="server" />    
    <div id="todo">
          <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="45">Id</th>
          <th align="left" width="210">Marca</th>
          <th align="left" width="310">Modelo</th>
          <th align="left" width="400">Link</th>
          <th align="left" width="100">Archivo1</th>
          <th align="left" width="100">Archivo2</th>
          <th align="left" width="100">Archivo3</th>
          <th align="left" width="100">Archivo4</th>
          <th align="left" width="100">Archivo5</th>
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
         <td><asp:DropDownList ID="ddl1" runat="server" Width="300px" AutoPostBack="false"></asp:DropDownList></td>
         </tr>
         <tr>
         <td align="right">Modelo:</td>
         <td><asp:TextBox ID="t1" runat="server" Width="300px" MaxLength="50"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Youtube:</td>
         <td><asp:TextBox ID="t2" runat="server" Width="300px" MaxLength="300"></asp:TextBox></td>
         </tr>
         <tr class="uploaders">
         <td align="right">Archivo1:</td>
         <td><asp:FileUpload ID="fu1" runat="server" /></td>
         </tr>
         <tr class="uploaders">
         <td align="right">Archivo2:</td>
         <td><asp:FileUpload ID="fu2" runat="server" /></td>
         </tr>
         <tr class="uploaders">
         <td align="right">Archivo3:</td>
         <td><asp:FileUpload ID="fu3" runat="server" /></td>
         </tr>
         <tr class="uploaders">
         <td align="right">Archivo4:</td>
         <td><asp:FileUpload ID="fu4" runat="server" /></td>
         </tr>
         <tr class="uploaders">
         <td align="right">Archivo5:</td>
         <td><asp:FileUpload ID="fu5" runat="server" /></td>
         </tr>
         </table><br /><br />
         <input id="boton2" type="button" onclick="act_boton();" />
         </center>
         </asp:Panel>
         </div>         
       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>



