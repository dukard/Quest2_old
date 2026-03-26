<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="send_sms.aspx.cs" Inherits="Quest2.aspx.send_sms" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#pan1").width((((screen.width) * 73) / 100));
            $("#pan1").height((((screen.height) * 55) / 100));
            $("#t2").width((((screen.width) * 50) / 100));
            $("#t2").height(78);

            $("#t2").keyup(function () {
                var limit = 160;
                var text = $(this).val();
                var chars = text.length;

                if (chars > limit) {                
                    var new_text = text.substr(0, limit);
                    $(this).val(new_text);
                }
            });
        }


        function act_boton() {
            if ($.trim($("#t3").val()) == "") {
                alert("no serial port");
                return;
            }
            if ($.trim($("#t1").val()) == "") {
                alert("no cellphone number");
                return;
            }
            if ($.trim($("#t2").val()) == "") {
                alert("no msg");
                return;
            }
            $("#cmd").val("enviar");
            document.forms[0].submit();
        }

</script>
</head>
<body>
    <form id="form1" runat="server"><br />
        <asp:HiddenField ID="cmd" runat="server" />
    <center>        
        <table border="0">
            <tr>
                <td align="right">Serial Port Name:</td>
                <td><asp:TextBox ID="t3" runat="server" Width="50px" MaxLength="5"></asp:TextBox></td>
            </tr>
            <tr>
                <td align="right">CellPhone Number:</td>
                <td><asp:TextBox ID="t1" runat="server" Width="80px" MaxLength="10"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2" align="center"><asp:TextBox ID="t2" style="overflow:auto;resize:none" MaxLength="160" runat="server" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2" align="center"><input id="Button1" value="ENVIAR" type="button" onclick="act_boton();" /></td>
            </tr>
        </table>
    </center>
    </form>
</body>
</html>
