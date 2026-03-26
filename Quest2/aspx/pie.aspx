<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pie.aspx.cs" Inherits="Quest2.aspx.pie" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href='../css/demo.css' rel='stylesheet' type='text/css'/>
   <style type="text/css">.highslide img {cursor: url(zoomin.cur), pointer !important;}.highslide-viewport-size {position: fixed; width: 100%; height: 100%; left: 0; top: 0}</style>
    
    <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>
   
    <% pedazo1(); %>
   
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="memoria" runat="server" />
    <center>
        <asp:Panel runat="server" ID="pan2" Visible="false">
        <!--    <asp:Label runat="server" ID="etiqueta" Font-Bold="True" Font-Size="Large"></asp:Label><br />   -->
          <!--  <asp:Panel runat="server" ID="pan20" Visible="true">
               <font size="+.3" face="arial"></font>
            </asp:Panel>    -->
            <asp:Label runat="server" ID="grantot"></asp:Label>
      <!--  <font size="-1" face="arial">POR MARCA Y FUENTES</font>  -->
        </asp:Panel>
    <div id="demo-content">	
	 <!-- <script type="text/javascript" src="../js/highcharts2.js"></script> --->

         <script type="text/javascript" src="../code/highcharts.js"></script>
         <script type="text/javascript" src="../js/exporting2.js"></script>
         <asp:Panel  runat="server" ScrollBars="Auto" Width="100%" Height="650" ID="pan1" />      
    </div>
    <script type="text/javascript" src="../js/dark-green.js"></script>
    </center>
    </form>
</body>
</html>

