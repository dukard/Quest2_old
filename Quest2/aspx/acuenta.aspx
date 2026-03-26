<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="acuenta.aspx.cs" Inherits="Quest2.aspx.acuenta" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">

        .bordo1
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
    /*border:2px solid #CDD8E4;*/
    border:1px solid #078DA4;
    background-color:#0C7FA8;
    text-align: left;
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
    }

    .bordo3
    {
    width:760px;
    height:380px;
    position:relative;
    display:none;
    /*display:inline-block;*/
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
    /*border:2px solid #CDD8E4;*/
    border:1px solid #078DA4;
    }

    #modal{
display:none;
-webkit-border-radius:8px;
-moz-border-radius:8px;
border-radius:8px;
position:absolute !important;
z-index:101;
}

#equis3{
position:relative;
left:800px;
}

.close:hover
 {
    cursor: pointer;
 }

.reveal-modal-bg {
position: fixed;
height: 100%;
width: 100%;
z-index: 100;
display: none;
top: 0;
left: 0;

    </style>
    <link href='../css/demo.css' rel='stylesheet' type='text/css'/>
    <style type="text/css">.highslide img {cursor: url(zoomin.cur), pointer !important;}.highslide-viewport-size {position: fixed; width: 100%; height: 100%; left: 0; top: 0}</style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery.reveal.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            var i = 0;
            $("#gv2 tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i);
                    $(this).attr("class", "hor" + i);
                    $(this).children(":first").attr("id", "ver" + i);
                }
                else {
                    $(this).attr("id", "encab0");
                }
                i++;
            });
            $("[id^='gv2_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv2_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv2_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv2_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:250px;");
            $("[id^='gv2_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv2_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv2_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("#encab0").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#0C7FA8;");
        }

        function revelar() {
            $('#modal').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close'
            });
            $('#alarmas').hide();
            $('#laventana').load(function () {
                $('#waiting').hide();
                $('#alarmas').show();
            });            
        }

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:14px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

    </script>


    <% pedazo1(); %>
   
</head>
<body>
    <form id="form1" runat="server">
        <div id='modal'>
             <div id='equis3' style="margin-left: 120px;display:inline-block"><img class='close' src='../img/equis2.png' alt='' /></div>             
             <div style="width:800px;height:420px;margin-left: 100px;padding:20px 20px 20px 20px;background-color: rgba(139,0,139,0.8)" class="bordo2">
                <div style="height:100%;overflow:auto" >
                     <img id="waiting" src="../img/circle3.gif" class="bordo3" alt="" border="0" />
                     <div id="alarmas"><center><iframe id="laventana" src="" width="760" height="380" frameborder="0" class="bordo1"></iframe><br /><input id="botregre" type="button" value="Regresar" onclick="regre()"; /></center></div>
                     <asp:GridView ID="gv2" onrowdatabound="data_enlace2" GridLines="None" style="background-color:white;font-family: Arial,'Helvetica Neue',Helvetica, sans-serif;font-size: 14px" runat="server"></asp:GridView>
                </div>
            </div>
            </div>
        <asp:HiddenField ID="memoria" runat="server" />
    <center>
        <asp:Panel runat="server" ID="pan2" Visible="false">
        <font size="+.5" face="arial">NÚMERO DE PROSPECTOS</font><asp:Label runat="server" ID="grantot"></asp:Label><br />
      <!--  <font size="-1" face="arial">POR MARCA Y FUENTES</font>  -->
        </asp:Panel>
    <div id="demo-content">	
	  <script type="text/javascript" src="../js/highcharts2.js"></script> 
         <script type="text/javascript" src="../js/exporting2.js"></script>
         <asp:Panel  runat="server" ScrollBars="Auto" Width="100%" Height="500" ID="pan1" />      
    </div>
    <script type="text/javascript" src="../js/dark-green.js"></script>
    </center>
    </form>
</body>
</html>


