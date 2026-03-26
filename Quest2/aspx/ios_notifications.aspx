<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ios_notifications.aspx.cs" Inherits="Quest2.aspx.ios_notifications" %>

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
            $("#pan1").width((((screen.width) * 73) / 100));
            $("#pan1").height((((screen.height) * 55) / 100));
            $("#t2").width((((screen.width) * 50) / 100));
            $("#t2").height(78);
            $("#t1").width((((screen.width) * 50) / 100));
            $("#t3").width((((screen.width) * 50) / 100));

            
            $("#t2").keyup(function () {
                var limit = 160;
                var text = $(this).val();
                var chars = text.length;

                if (chars > limit) {
                    var new_text = text.substr(0, limit);
                    $(this).val(new_text);
                }
            });

            //$("#t2").val("{\"aps\":{\"alert\":\"Alarma\",\"sound\":\"vida7.wav\",\"badge\":\"1\"}}");

            otravez3();
            $("#gv3").attr("style", "border-collapse:collapse;");
            $("[id^='gv3_wa0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("[id^='gv3_wa1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("[id^='gv3_wa2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:120px;");
            $("[id^='gv3_wa3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:700px;");
            $("[id^='gv3_wa4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;height:20px;width:80px;");
            $("#lacab").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;color:#FFFFFF");
            $("#lacab").attr("align", "left");
            $("[class^='cam']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='cam']").hover(estilo5, estilo6);
            ////$("[class^='cam']").click(function () { $("#t3").val($.trim($("#" + $(this).attr("id") + " td:first-child").text().toString())); });
            /////$("[class^='cam']").click(function () { $("#t3").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString()) + "-" + $.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); $("#marca").val($.trim($("#" + $(this).attr("id") + " td:nth-child(2)").text().toString())); $("#agencia").val($.trim($("#" + $(this).attr("id") + " td:nth-child(3)").text().toString())); });
            $("[class^='cam']").click(function () { $("#t1").val($.trim($("#" + $(this).attr("id") + " td:nth-child(4)").text().toString())); $("#t3").val($.trim($("#" + $(this).attr("id") + " td:nth-child(5)").text().toString())); });
            $("#larow2").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");

        }


        function act_boton() {            
            if ($.trim($("#t1").val()) == "") {
                alert("no token device");
                return;
            }
            if ($.trim($("#t2").val()) == "") {
                alert("no payload msg");
                return;
            }
            $("#cmd").val("enviar");
            document.forms[0].submit();
        }

        function estilo5() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo6() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function otravez3() {
            var i;

            i = 0;
            $("#gv3 tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", "filon_" + i);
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

</script>
</head>
<body>
    <form id="form1" runat="server"><br />
        <asp:HiddenField ID="cmd" runat="server" />
    <center>        
        <table border="0">
            <tr>
                <td colspan="2">
                    <table cellspacing="1" style="border-collapse:collapse;">
	                <tr id="larow2">
                    <th align="left" width="130">Nombres</th>
                    <th align="left" width="130">Apellidos</th>
                    <th align="left" width="130">Teléfono</th>
                    <th align="left" width="700">TokenDevice</th>
                    <th align="left" width="90">OS</th>
		            </tr>                    </table>
                    <asp:Panel ID="pan20" runat="server" Height="150px" ScrollBars="Auto">
                         <asp:GridView ID="gv3" runat="server" GridLines="None" onrowdatabound="data_enlace3"></asp:GridView>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td></td>
                <td align="center"><asp:TextBox ID="t1" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td></td>
                <td align="center"><asp:TextBox ID="t3" runat="server"></asp:TextBox></td>
            </tr>
            <tr>
                <td></td>
                <td align="center"><asp:TextBox ID="t2" style="overflow:auto;resize:none" MaxLength="160" runat="server" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2" align="center"><input id="Button1" value="ENVIAR" type="button" onclick="act_boton();" /></td>
            </tr>
        </table>
    </center>
    </form>
</body>
</html>
