<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pedidoglobal.aspx.cs" Inherits="Quest2.aspx.pedidoglobal" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>      
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#enviar20").click(act_boton);
        }

        function act_boton() {
            $("#cmd").val("editar");
            document.forms[0].submit();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="idquest" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
        <asp:HiddenField ID="hprefijo" runat="server" />
        <asp:HiddenField ID="hfolio" runat="server" />
        <center><br /><br /><br />

        <table>
            <tr>
                <td>
                    <table runat="server" id="tabla1" border="1">         
         <tr>
         <td align="right" class="titu">IdQuest:</td>
         <td><asp:Label runat="server" ID="c1" /></td>
         </tr>
         <tr>
         <td align="right" class="titu">Nombre:</td>
         <td><asp:Label runat="server" ID="c2" /></td>
         </tr>
         <tr>
         <td align="right" class="titu">Teléfono:</td>
         <td><asp:Label runat="server" ID="c3" /></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Email:</td>
         <td><asp:Label runat="server" ID="c4" /></td>
         </tr>
         <tr>
         <td align="right" class="titu">Vendedor:</td>
         <td><asp:Label runat="server" ID="c5" /></td>
         </tr>                                             
         <tr>
         <td align="right" class="titu">A Cuenta:</td>
         <td><asp:Label runat="server" ID="c6" /></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Modelo:</td>
         <td><asp:Label runat="server" ID="c7" /></td>
         </tr>
         <tr>
         <td align="right" class="titu">Fecha:</td>
         <td><asp:Label runat="server" ID="c8" /></td>
         </tr>
         <tr>
         <td align="right" class="titu">Hora:</td>
         <td><asp:Label runat="server" ID="c9" /></td>
         </tr>    
         </table>
                </td>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td>                    
         <table runat="server" id="tabla2">
         <tr>
         <td colspan="2">
             <center>Datos para pedir Envio</center><br /><br />
         </td>
         </tr>                  
         <tr>
         <td align="right" class="titu">Nombre:</td>
         <td><asp:TextBox ID="t1" runat="server" Width="300px" MaxLength="200"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right" class="titu">Teléfono:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>         
         <tr>
         <td align="right" class="titu">Email:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
         </tr>  
         <tr>
         <td colspan="2">
             <center><input id="enviar20" value="Enviar" type="button" /></center>
         </td>           
         </tr>
         </table><br />
         
                </td>
            </tr>
        </table>

         

        

        </center>
    </form>
</body>
</html>
