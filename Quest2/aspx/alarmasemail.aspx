<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="alarmasemail.aspx.cs" Inherits="Quest2.aspx.alarmasemail" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
        }

        function cambio() {
            if (chekeo()) return;
            $("#cmd").val("ok");
            document.forms[0].submit();
        }

        function chekeo() {            
            if ($.trim($("#t1").val()) != "") { if (!email_val($.trim($("#t1").val()))) { alert($("#t1").val() + "  Correo no válido."); return true; } }
            if ($.trim($("#t2").val()) != "") { if (!email_val($.trim($("#t2").val()))) { alert($("#t2").val() + "  Correo no válido."); return true; } }
            if ($.trim($("#t3").val()) != "") { if (!email_val($.trim($("#t3").val()))) { alert($("#t3").val() + "  Correo no válido."); return true; } }
            if ($.trim($("#t4").val()) != "") { if (!email_val($.trim($("#t4").val()))) { alert($("#t4").val() + "  Correo no válido."); return true; } }
            if ($.trim($("#t5").val()) != "") { if (!email_val($.trim($("#t5").val()))) { alert($("#t5").val() + "  Correo no válido."); return true; } }
            if ($.trim($("#t6").val()) != "") { if (!email_val($.trim($("#t6").val()))) { alert($("#t6").val() + "  Correo no válido."); return true; } }
            return false;
        }

        function email_val(correo) {
            var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(correo);
        }
        
        
</script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ids" runat="server" />
    <asp:HiddenField ID="iduser" runat="server" />    
    <asp:HiddenField ID="marc" runat="server" />
    <asp:HiddenField ID="agen" runat="server" />    
        
         <center>   
         <table>       
         <tr>
         <td align="right">Gerente General:</td>
         <td><asp:TextBox ID="t1" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Gerente Ventas:</td>
         <td><asp:TextBox ID="t2" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Gerente Servicio:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Calidad:</td>
         <td><asp:TextBox ID="t4" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Extra1:</td>
         <td><asp:TextBox ID="t5" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>
         <tr>
         <td align="right">Extra2:</td>
         <td><asp:TextBox ID="t6" runat="server" MaxLength="100" Width="300px"></asp:TextBox></td>
         </tr>    
         </table>
         <input type="button" value="Guardar" onclick="cambio()"; />
         </center>
         
       
    </form>
</body>
</html>
