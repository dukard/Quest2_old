<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="tabla1.aspx.cs" Inherits="Quest2.aspx.tabla1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <center>
            <table cellspacing="10">
            <tr>
                <td><asp:Label ID="tit1" runat="server"></asp:Label><br /><asp:GridView ID="gv1" runat="server" onrowdatabound="data_enlace1"></asp:GridView></td>                
                <td><asp:Label ID="tit2" runat="server"></asp:Label><br /><asp:GridView ID="gv2" runat="server" onrowdatabound="data_enlace2"></asp:GridView></td>
                <td><asp:Label ID="porcentaje1" runat="server"></asp:Label></td>                
                <td><asp:Label ID="tit3" runat="server"></asp:Label><br /><asp:GridView ID="gv3" runat="server" onrowdatabound="data_enlace3"></asp:GridView></td>
                <td><asp:Label ID="porcentaje2" runat="server"></asp:Label></td>
            </tr>
            </table>
            
        </center>
    </form>
</body>
</html>
