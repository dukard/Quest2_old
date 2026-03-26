<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="tablas.aspx.cs" Inherits="Quest2.aspx.tablas" %>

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
            //$("#pan1").width((((screen.width) * 70) / 100));
            //$("#pan1").height((((screen.height) * 70) / 100));
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">        
        <asp:Panel ID="pan1" runat="server" ScrollBars="Auto" Width="98%" Height="650">
            <center>
            <asp:GridView ID="gv2" runat="server" onrowdatabound="data_enlace2"></asp:GridView><br />
            <asp:GridView ID="gv3" runat="server"></asp:GridView><br />
            <asp:GridView ID="gv4" runat="server"></asp:GridView><br />
            <asp:GridView ID="gv" runat="server" onrowdatabound="data_enlace"></asp:GridView>           
            </center>
        </asp:Panel>
    </form>
</body>
</html>
