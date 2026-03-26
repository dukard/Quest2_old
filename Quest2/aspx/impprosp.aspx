<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="impprosp.aspx.cs" Inherits="Quest2.aspx.impprosp" %>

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
        .menu:hover{cursor:pointer;}
    </style>
    <script src="../js/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {  
            //$("#pan1").css("width", ((screen.width * 88) / 100));
            //$("#pan1").css("height", ((screen.height * 88) / 100));
            //$("#ventana2").attr("width", (screen.width - 150));
            //$("#ventana2").attr("height", (screen.height - 160));
            $("#m1").click(function () {
                $("#cmd").val("upload");
                document.forms[0].submit();
            });
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">  
        <asp:HiddenField ID="cmd" runat="server" />
        <center>
        <asp:GridView ID="gv1" runat="server"></asp:GridView>
        <img id="m1" class="menu" border="0" alt="" src="../img/3.png" />
        </center>
    </form>
</body>
</html>