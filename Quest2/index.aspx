<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="Quest2.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <!-- <script type="text/javascript" src="js/jquery-1.11.3.min.js"></script>  -->
    <script type="text/javascript" src="js/jquery-3.6.0.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);
        
        function def_eventos() {
            
        }

        function ponerhora() {
            var date = new Date();
            $("#fecha").val(date.getDate() + '/' + val1(date.getMonth() + 1) + '/' + date.getFullYear());
            $("#hora").val(val1(date.getHours()) + ":" + val1(date.getMinutes()));
        }

        function val1(valor) {
            if (valor.toString().length < 2) return "0" + valor;
            else return valor;
        }

    </script>
</head>
<body style="font-family: Arial">
    <br />
    <br />
    <br />
    <form id="form1" runat="server">
        <asp:HiddenField ID="fecha" runat="server" />
        <asp:HiddenField ID="hora" runat="server" />
   <center>
   <table border="0">
   <tr>
   <td></td>
   <td align="center"><asp:Label ID="laberror" runat="server" ForeColor="#999999"></asp:Label></td>
   <td></td>
   </tr>
   <tr>
   <td align="right">Login:</td>
   <td align="left">
       <asp:TextBox ID="tblogin" runat="server" MaxLength="15"></asp:TextBox>
   </td>
   <td>
       <asp:RequiredFieldValidator ID="rv1" runat="server" 
           ErrorMessage="* Se requiere login" ControlToValidate="tblogin" 
           ValidationGroup="migrupo" ForeColor="#999999"></asp:RequiredFieldValidator>
   </td>
   </tr>
   <tr>
   <td align="right">Password:</td>
   <td align="left">
       <asp:TextBox ID="tbpass" runat="server" MaxLength="15" TextMode="Password"></asp:TextBox>
   </td>
   <td>
       <asp:RequiredFieldValidator ID="rv2" runat="server" 
           ErrorMessage="* Se requiere password" ControlToValidate="tbpass" 
           ValidationGroup="migrupo" ForeColor="#999999"></asp:RequiredFieldValidator>
   </td>
   </tr>
   <tr>
   <td></td>
   <td align="center">
       <asp:Button ID="b1" runat="server" Text="Enviar" ValidationGroup="migrupo" 
           onclick="b1_Click" />
   </td>
   <td></td>
   </tr>
   </table>
   </center>
    </form>
</body>
</html>
