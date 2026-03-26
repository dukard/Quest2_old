<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="detalle.aspx.cs" Inherits="Quest2.aspx.detalle" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
    
    body {
      font-family: "Trebuchet MS", "Helvetica", "Arial",  "Verdana", "sans-serif";
	  font-size:small;
      color:#FFFFFF;
    }

    .bordo2
    {
    display:inline-block;
    -moz-border-radius-topleft: 5px;
    -webkit-border-top-left-radius: 5px;
    border-top-left-radius: 5px;
    -moz-border-radius-topright: 5px;
    -webkit-border-top-right-radius: 5px;
    border-top-right-radius: 5px;    
    -moz-border-radius-bottomright: 5px;
    -webkit-border-bottom-right-radius: 5px;
    border-bottom-right-radius: 5px;
    -moz-border-radius-bottomleft: 5px;
    -webkit-border-bottom-left-radius: 5px;
    border-bottom-left-radius: 5px;
    border:1px solid #470247;
    text-align: left;
    background-color: rgba(3,109,170,0.8);
    cursor:pointer;
    padding:4px 4px 4px 4px;
    }

   </style>

    <script src="../js/jquery-1.10.2.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
           
        }

        

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:Panel  runat="server" ScrollBars="Auto" ID="pan1"></asp:Panel>
    </form>
</body>
</html>
