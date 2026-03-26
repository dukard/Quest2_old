<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="altalogo.aspx.cs" Inherits="Quest2.aspx.altalogo" %>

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
            ////$("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:70px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:95px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("[class^='hor']").click(function () {
                $("#ids").val($.trim($(this).children(":eq(0)").text()));                
                $("#t2").val($.trim($(this).children(":eq(1)").text()));
                if ($.trim($(this).children(":eq(3)").text()) == "p") $('input:radio[name=tipo]:nth(0)').attr('checked', true);
                else $('input:radio[name=tipo]:nth(1)').attr('checked', true);
            });
            $("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 260) + "px;overflow:auto;");
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "Delete": $("#ima").val($("#marka" + $.trim($(el).children(":eq(0)").text())).attr("alt")); $("#cmd").val("delete"); $("#ids").val($.trim($(el).children(":eq(0)").text())); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
		    );
            $("#m1").click(function () {
                if ($.trim($("#t2").val()) == "") return false;
                $("#cmd").val("upload");
                document.forms[0].submit();
            });
            $("#m2").click(function () {
                if ($.trim($("#ids").val()) == "" || $.trim($("#t2").val()) == "") return false;                
                $("#cmd").val("actualizar");
                document.forms[0].submit();
            });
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
    <asp:HiddenField ID="ima" runat="server" />
    <center><asp:Label ID="laberror" runat="server"></asp:Label></center>
    <br /><br />
    <center>
    <table border="0">
    <tr>
    <td>
    <asp:Panel ID="pan3" runat="server">
          <table cellspacing="0" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="40">Id</th>
          <th align="left" width="160">marca</th>
          <th align="left" width="100">Logo</th>
          <th align="left" width="40">Tipo</th>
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
        <td align="right">Marca:</td>
        <td><asp:TextBox ID="t2" runat="server" MaxLength="50"></asp:TextBox></td>
        </tr>
        <tr>
        <td align="right">Logo:</td>
        <td><asp:FileUpload ID="fu1" runat="server" /></td>
        </tr>
        <tr>
        <td align="right">Tipo:</td>
          <td>&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="rb1" name="rb1" runat="server" Checked="True" GroupName="tipo" Text="Portrait" />
              &nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="rb2" name="rb2" runat="server" GroupName="tipo" Text="Landscape" />
          </td>
        </tr>
        <tr>
        <td colspan="2" align="center">
          <br /><img id="m1" class="menu" border="0" alt="" src="../img/3.png" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <img id="m2" class="menu" src="../img/cambiar.png" alt="" border="0" />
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
