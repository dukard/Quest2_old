<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="agencias.aspx.cs" Inherits="Quest2.aspx.agencias" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <center>
            <asp:GridView ID="gv" runat="server" onrowdatabound="data_enlace"></asp:GridView> 
        </center>
    </form>
</body>
</html>
