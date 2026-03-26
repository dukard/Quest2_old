<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="bitacora.aspx.cs" Inherits="Quest2.aspx.bitacora" %>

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

    #quick
    {
    position:relative;
    background-image: url('../img/quick.png');
    background-size: cover;
    background-size: 100% 100%;
    width:204px;
    height:48px;
    /*background-attachment: fixed;*/
    }
    
    #caja
    {
        position:absolute;
        top:13px;
        left:58px;
    }
    
    #box
    {
        border:none;
        width:118px;
        height:18px;
    }
    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script> 
    <script type="text/javascript" src="../js/filters.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#pan1").width((((screen.width) * 73) / 100));
            $("#pan1").height((((screen.height) * 65) / 100));
            $("#box").keyup(function () {
                $.uiTableFilter($('#gv'), this.value);
            });
        }

        

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">
    <center>
        <asp:GridView ID="gv" onrowdatabound="data_enlace" runat="server"></asp:GridView>
    </center>
    </asp:Panel><br />
        <center>
                 <table>
                    <tr>
                       <td><div id="quick"><div id="caja"><input id="box" name="box" type="text" /></div></div></td>                       
                    </tr>
                 </table>                          
             </center>            
    </form>
</body>
</html>
