<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="testconnections.aspx.cs" Inherits="Quest2.aspx.testconnections" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#pan1").width((((screen.width) * 73) / 100));
            $("#pan1").height((((screen.height) * 55) / 100));
            $("#t1").width((((screen.width) * 73) / 100));
            $("#t1").height(78);
        }


        function act_boton() {            
            document.forms[0].submit();
        }

</script>
</head>
<body>
    <form id="form1" runat="server"><br />
        <asp:HiddenField ID="cmd2" runat="server" />
    <center>        
        <asp:TextBox ID="t1" runat="server" Height="78px" TextMode="MultiLine"></asp:TextBox><br />
        Servidor:&nbsp;<asp:TextBox ID="t2" runat="server" Width="30px" MaxLength="3"></asp:TextBox>&nbsp;&nbsp;&nbsp;<input id="boton" value="ENVIAR" type="button" onclick="act_boton();" /><br /><br />
        <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">
             <asp:GridView ID="gv" onrowdatabound="data_enlace" runat="server"></asp:GridView>
        </asp:Panel>
        
    </center>
    </form>
</body>
</html>
