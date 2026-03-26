<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="matriz6.aspx.cs" Inherits="Quest2.aspx.matriz6" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href='../css/demo.css' rel='stylesheet' type='text/css'/>
   <style type="text/css">.highslide img {cursor: url(zoomin.cur), pointer !important;}.highslide-viewport-size {position: fixed; width: 100%; height: 100%; left: 0; top: 0}</style>
    <script type="text/javascript" src="../js/jquery.min.js" />
    <script type="text/javascript">
        jQuery.noConflict();
    </script>
    <% pedazo1(); %>
   
</head>
<body>
    <form id="form1" runat="server">
    <center>
    <div id="demo-content">	
	  <!-- <script type="text/javascript" src="../js/highcharts2.js"></script>  -->
        <script type="text/javascript" src="../code/highcharts.js"></script>
         <script type="text/javascript" src="../js/exporting2.js"></script>
         <asp:Panel  runat="server" ScrollBars="Auto" Width="100%" Height="650" ID="pan1" />      
    </div>
    <script type="text/javascript" src="../js/dark-green.js"></script>
    </center>
    </form>
</body>
</html>
