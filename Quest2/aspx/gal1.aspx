<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="gal1.aspx.cs" Inherits="Quest2.aspx.gal1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
<meta http-equiv="Expires" content="0" />
<meta http-equiv="Cache-Control" content="no-cache" />
<meta http-equiv="Pragma" content="no-cache" />
    <title></title>
    <link rel="stylesheet" type="text/css" href="../css/estilo_popup.css"  />
    <style type="text/css">
        body
        {
            font-family:Arial;
            font-size:smaller;
        }
        .menu:hover{cursor:pointer;}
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
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:225px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:225px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 260) + "px;overflow:auto;");
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "Delete": $("#index").val(el.attr("id").substring(6)); $("#fachada").val($("#fac" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#croquis").val($("#cro" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#cmd").val("delete"); $("#ids").val($.trim($(el).children(":eq(0)").text())); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
		    );
            $("#m1").click(function () {
                $("#cmd").val("upload");
                if (chk_int($.trim($("#t1").val()))) { alert("Valor entero"); return false; }
                document.forms[0].submit();
            });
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
                case "pop3": $("#" + id).attr("src", "../img/4b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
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
    <asp:HiddenField ID="fachada" runat="server" />
    <asp:HiddenField ID="croquis" runat="server" />
    <asp:HiddenField ID="counter" runat="server" />
    <asp:HiddenField ID="index" runat="server" />
    <center><asp:Label ID="laberror" runat="server"></asp:Label></center>
    <br /><br />
    <center>
    <table border="0">
    <tr>
    <td>
    <asp:Panel ID="pan3" runat="server">
          <table cellspacing="0" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="50">Id</th>
          <th align="left" width="225">Fachada</th>
          <th align="left" width="225">Croquis</th>
          <th align="left" width="50">Pos</th>
		  </tr>          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
    </asp:Panel>
    </td>
    <td valign="top">
        <asp:Panel ID="pan2" runat="server">
        <table border="0">
        <tr>
        <td align="right">Posición:</td>
        <td>
            <asp:TextBox ID="t1" runat="server" MaxLength="2" Width="20"></asp:TextBox></td>
        </tr>
        <tr>
        <td align="right">Fachada:</td>
        <td><asp:FileUpload ID="fu1" runat="server" /></td>
        </tr>
        <tr>
        <td align="right">Croquis:</td>
        <td><asp:FileUpload ID="fu2" runat="server" /></td>
        </tr>
        <tr>
        <td colspan="2" align="center">
          <br /><img id="m1" class="menu" border="0" alt="" src="../img/3.png" />
        </td>
        </tr>
        </table>
        </asp:Panel>
    </td>
    </tr>
    </table>
    </center>
        <ul id="myMenu" class="contextMenu">
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>

