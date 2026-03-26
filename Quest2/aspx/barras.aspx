<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="barras.aspx.cs" Inherits="Quest2.aspx.barras" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script type="text/javascript" src="../js/jquery-1.10.2.js"></script>
    <script src="../js/highcharts3.js"></script>
    <script src="../js/data3.js"></script>
    <script src="../js/drilldown3.js"></script>
    <script type="../js/text/javascript">
        jQuery.noConflict();
    </script>
    <% pedazo1(); %>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Panel runat="server" ID="pan1" Visible="false">
             <center><div id="container" style="min-width: 400px; height: 400px; margin: 0 auto"></div></center>
        </asp:Panel>
    </form>
</body>
</html>
