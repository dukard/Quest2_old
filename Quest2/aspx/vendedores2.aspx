<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="vendedores2.aspx.cs" Inherits="Quest2.aspx.vendedores2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
    .estilo1
    {        
        background-color:#f98484;
        text-align: center;
    }
    .estilo2
    {        
        color:white;
        background-color:#0C7FA8;
        text-align: center;
    }
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script> 
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#pan1").width((((screen.width) * 73) / 100));
            $("#pan1").height((((screen.height) * 68) / 100));
            $("#boton1").click(exportar);
            $("#boton1").attr("style", "cursor:pointer;");
        }

        function exportar() {
            $("#cmd").val("export");
            document.forms[0].submit();
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="rango" runat="server" />
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
        <asp:Label ID="etiqueta" Text="" runat="server" />
    <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">
    <center>
        <asp:GridView ID="gv" onrowdatabound="data_enlace" runat="server"></asp:GridView>
        <asp:GridView ID="gv2" runat="server"></asp:GridView>
        <asp:GridView ID="gv3" onrowdatabound="data_enlace" runat="server"></asp:GridView>
    </center>
    </asp:Panel>
        <center>
            <img id="boton1" class="botones" src="../img/excel7.png" border="0" width="30" alt="" /></center>
    </form>
</body>
</html>
