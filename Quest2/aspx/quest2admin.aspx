<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="quest2admin.aspx.cs" Inherits="Quest2.aspx.quest2admin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' href='../css/estilo1.css' />
    <script src="../js/jquery-1.10.2.js"></script> 
<script type="text/javascript">
    var x, boton = true, boton2 = true, boton5 = true;
    var ddrs = new Array();
    ddrs[0] = "tabla_updates.aspx";
    ddrs[1] = "usersquesttablets.aspx";
    ddrs[2] = "adminfuentes.aspx";
    ddrs[3] = "addmodelos.aspx";
    ddrs[4] = "rsalert_users.aspx";
    ddrs[5] = "tomadeautos_users.aspx";
    ddrs[6] = ".aspx";
    ddrs[7] = ".aspx";

    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        $("#nada").attr("width", (((screen.width) * 90) / 100));
        $("#nada").attr("height", ((screen.height * 83) / 100));
        $("#ventana1").attr("width", (((screen.width) * 89) / 100));
        $("#ventana1").attr("height", ((screen.height * 82) / 100));        
        $(".menu").click(cambiar);
    }

    function cambiar() {
        var id = $(this).attr("id");
        $("#ventana1").attr("src", ddrs[id] + "?iduser=" + $("#iduser").val() + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val());
    }


</script>    
</head>
<body>
    <form id="form1" runat="server"> 
        <asp:HiddenField ID="secc" runat="server" />
        <asp:HiddenField ID="iduser" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
         
    <center>    
    <table id="latabla" width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr valign="top">
    <td>
        <br />
        <a id="0" class="menu" href="#"><font color="#000000">TABLA UPDATES</font></a><br />
        <a id="1" class="menu" href="#"><font color="#000000">QUEST USERS</font></a><br />
        <a id="2" class="menu" href="#"><font color="#000000">ALTA FUENTES</font></a><br />
        <a id="3" class="menu" href="#"><font color="#000000">CATALOGO MODELOS</font></a><br />
        <a id="4" class="menu" href="#"><font color="#000000">RS_ALERT USERS</font></a><br />
        <a id="5" class="menu" href="#"><font color="#000000">TOMA DE AUTOS USERS</font></a><br />          
          <br /><br />


     </td>
    <td id="nada">
        <iframe id="ventana1" src="" scrolling="auto" frameborder="0">    
    </td>
    </tr>
    </table>
    </center>
    </form>
</body>
</html>
