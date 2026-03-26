<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alta_redes.aspx.cs" Inherits="Quest2.aspx.alta_redes" %>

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
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("[id^='gv_nek10']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:450px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);

            otravez3();
            $("#gv3").attr("style", "border-collapse:collapse;");
            $("[id^='gv3_wa0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:50px;");
            $("[id^='gv3_wa1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("[id^='gv3_wa2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("#lacab").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#FFFFFF");
            $("#lacab").attr("align", "left");
            $("[class^='cam']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='cam']").hover(estilo5, estilo6);
            $("#larow2").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='cam']").click(function () { $("#hmarca").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString())); $("#hagencia").val($.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); });

            //$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            //$("#pan3").attr("style", "width:" + ($("#gv").width() + 50) + "px;height:" + (screen.height - 120).toString() + "px;overflow:auto;");
            $("#pan3").attr("width", (((screen.width) * 95) / 100));
            $("#pan3").attr("height", ((screen.height * 80) / 100));

            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan3").hide(); nuevo(); break;
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(6)").text()), $.trim($(el).children(":eq(7)").text()), $.trim($(el).children(":eq(8)").text()), $.trim($(el).children(":eq(9)").text()), $.trim($(el).children(":eq(10)").text())); break;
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
            $(".uploaders").show();
            $("#boton").hide();
            $("#press").val("ok");
            $("#snuevo").show();
            $("#trs1").val("");
            $("#trs2").val("");
            $("#trs3").val("");
            $("#trs4").val("");
            $("#trs5").val("");
            $("#trs6").val("");
            $("#trs7").val("");
            $("#trs8").val("");
            $("#boton2").attr("value", "Agregar");
        }

        function editar(rs1, rs2, rs3, rs4, rs5, rs6, rs7, rs8) {
            /////$(".uploaders").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#trs1").val(rs1);
            $("#trs2").val(rs2);
            $("#trs3").val(rs3);
            $("#trs4").val(rs4);
            $("#trs5").val(rs5);
            $("#trs6").val(rs6);
            $("#trs7").val(rs7);
            $("#trs8").val(rs8);
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo()) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo()) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function chekeo() {
            //if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("Los campos son requeridos."); return true; }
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
    <asp:HiddenField ID="hmarca" runat="server" />
    <asp:HiddenField ID="hagencia" runat="server" />    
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
          <th align="left" width="210">Agencia</th>
          <th align="left" width="460">RS1</th>
          <th align="left" width="460">RS2</th>
          <th align="left" width="460">RS3</th>
          <th align="left" width="460">RS4</th>
          <th align="left" width="460">RS5</th>
          <th align="left" width="460">RS6</th>
          <th align="left" width="460">RS7</th>
          <th align="left" width="460">RS8</th>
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
         <tr id="secreto">         
         <td colspan="2" align="center">
            <table cellspacing="1" style="border-collapse:collapse;">
	        <tr id="larow2">
            <th align="left" width="60">Id</th>
            <th align="left" width="130">Marca</th>
            <th align="left" width="130">Agencia</th>
		    </tr>            </table>
            <asp:Panel ID="pan20" runat="server" Height="150px" ScrollBars="Auto">
             <asp:GridView ID="gv3" runat="server" GridLines="None" onrowdatabound="data_enlace3"></asp:GridView>
           </asp:Panel>
            <br />
         </td>
         </tr>
         <tr>
         <td align="right">Link Rs1:</td>
         <td><asp:TextBox ID="trs1" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs2:</td>
         <td><asp:TextBox ID="trs2" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs3:</td>
         <td><asp:TextBox ID="trs3" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs4:</td>
         <td><asp:TextBox ID="trs4" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs5:</td>
         <td><asp:TextBox ID="trs5" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs6:</td>
         <td><asp:TextBox ID="trs6" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs7:</td>
         <td><asp:TextBox ID="trs7" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Link Rs8:</td>
         <td><asp:TextBox ID="trs8" runat="server" Width="300px" MaxLength="100"></asp:TextBox></td>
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