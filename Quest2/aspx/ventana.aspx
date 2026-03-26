<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ventana.aspx.cs" Inherits="Quest2.aspx.ventana" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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

    #detalle{
display:none;
-webkit-border-radius:8px;
-moz-border-radius:8px;
border-radius:8px;
position:absolute !important;
z-index:101;
}

    #detalle2{
display:none;
-webkit-border-radius:8px;
-moz-border-radius:8px;
border-radius:8px;
position:absolute !important;
z-index:200;
}

#equis3{
position:relative;
left:800px;
}

#equis4{
position:relative;
left:645px;
}

.close:hover
 {
    cursor: pointer;
 }

.close2:hover
 {
    cursor: pointer;
 }

#correo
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
}
    </style>
    
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery.reveal.js"></script> 
    <script type="text/javascript" src="../js/jquery-ui.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            var i = 0;
            
            if ($('#tipopreg').val() == "opinion") {
                $("#gv1 tr").each(function () {
                    if (i > 0) {
                        $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i);
                        $(this).attr("class", "hor" + i);
                        $(this).children(":first").attr("id", "ver" + i);
                    }
                    else {
                        $(this).attr("id", "encab0");
                    }
                    i++;
                }
                );
                $("[id^='gv1_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
                $("[id^='gv1_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:90px;");
                $("[id^='gv1_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:500px;");
                $("[class^='hor']").attr("style", "font-size:18px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
                $("[class^='hor']").hover(estilo3, estilo4);
                $("#encab0").attr("style", "font-size:18px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#0C7FA8;color:#FFFFFF");
                $("[class^='hor']").click(pasar2);
            }
            else {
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
                }
                );
                $("[id^='gv2_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
                $("[id^='gv2_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
                $("[id^='gv2_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
                $("[id^='gv2_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
                $("[id^='gv2_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");                
                $("[id^='gv2_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
                ///$("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
                $("[class^='hor']").hover(estilo1, estilo2);
                $("#encab0").attr("style", "text-align: left;font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#0C7FA8;");
                $("[class^='hor']").click(pasar1);
            }

            $('#alarmas').hide();
            $('#laventana').load(function () {
                $('#waiting').hide();
                $('#alarmas').show();
            });

            if ($('#boton').val() == "3D-Pie") $('#correo').show();
            else $('#correo').hide();

            $("#correo").mouseover(function () {
                 $(this).attr("src", "../img/alerta2.png");
            }).mouseout(function () {
                $(this).attr("src", "../img/alerta1.png");
            });

            $(".close").click(function () { $('#laventana2').attr('src', '') });
            $(".close2").click(function () { $('#laventana2').attr('src', '')});
          
        }

        function pasar1() {
            var l, invord;
            $('#botregre').show();
            $('#laventana').attr('src', '');
            $('#gv2').hide();
            $('#alarmas').hide();
            $('#waiting').show();

            if ($("#quien").val() == "venta") l = "true";
            else l = "false";

            invord = $.trim($(this).children(":eq(2)").text());
            var cad = "quien=" + l + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&invord=" + invord;
            
            $('#laventana').attr('src', 'modal.aspx?' + cad);                                    
        }

        function pasar2() {
            var l, invord;
            $('#botregre').hide();
            revelar();
            $('#laventana').attr('src', '');
            $('#gv2').hide();
            $('#alarmas').hide();
            $('#waiting').show();

            if ($("#quien").val() == "venta") l = "true";
            else l = "false";

            invord = $.trim($(this).children(":eq(0)").text());
            var cad = "quien=" + l + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&invord=" + invord;
            
            $('#laventana').attr('src', 'modal.aspx?' + cad);
        }

        function regre() {            
            $('#alarmas').hide();
            $('#gv2').show();
        }

        function revelar() {           
            $('#detalle').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close'
            });
        }

        function revelar2() {
            $('#detalle2').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close2'
            });            
        }

        function email() {
            var cad2 = "totales=" + $("#lostotales").val().toString() + "&pregunta=" + $("#lapregunta").val() + "&datos=" + $("#losdatos").val() + "&hseries=" + $("#hseries").val();
            ///alert(cad2);
            $('#laventana2').attr('src', 'alerta.aspx?' + cad2);
            //$('#laventana2').attr('src', 'alerta.aspx');
            revelar2();
        }

        function estilo1() {            
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");
        }

        function estilo2() {            
            $("#" + $(this).attr("id")).attr("style", "font-size:14px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function estilo3() {
            $("#" + $(this).attr("id")).attr("style", "font-size:19px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");
        }

        function estilo4() {
            $("#" + $(this).attr("id")).attr("style", "font-size:18px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

    </script>
    <% pedazo1(); %>
</head>
<body>
    <form id="form1" runat="server">
             <div id='detalle'>
             <div id='equis3' style="margin-left: 120px;display:inline-block"><img class='close' src='../img/equis2.png' alt='' /></div>             
             <div style="width:800px;height:420px;margin-left: 100px;padding:20px 20px 20px 20px;background-color: rgba(139,0,139,0.8)" class="bordo2">
                
                <div style="height:100%;overflow:auto" >
                     <img id="waiting" src="../img/circle3.gif" class="bordo3" alt="" border="0" />
                     <div id="alarmas"><center><iframe id="laventana" src="" width="760" height="380" frameborder="0" class="bordo1"></iframe><br /><input id="botregre" type="button" value="Regresar" onclick="regre()"; /></center></div>
                     <center><asp:GridView ID="gv2" onrowdatabound="data_enlace2" GridLines="None" style="background-color:white;font-family: Arial,'Helvetica Neue',Helvetica, sans-serif;font-size: 14px" runat="server"></asp:GridView></center>
                </div>
                
            </div>
            </div>
        <div id='detalle2'>
<div id='equis4' style="margin-left: 120px;display:inline-block"><img class='close2' src='../img/equis2.png' alt='' /></div>             
<div style="width:540px;height:410px;margin-left: 100px;padding:2px 2px 2px 2px;background-color: rgba(139,0,139,0.8)" class="bordo2">
<div style="height:100%;overflow:auto" >
    <center><iframe id="laventana2" src="" width="520" height="400" frameborder="0"></iframe></center>
</div>
</div>
</div>
        <asp:HiddenField ID="boton" runat="server" />
        <asp:HiddenField ID="tipopreg" runat="server" /> 
        <asp:HiddenField ID="question" runat="server" />
        <asp:HiddenField ID="cond" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
        <asp:HiddenField ID="quien" runat="server" />
        <asp:HiddenField ID="lapregunta" runat="server" />
        <asp:HiddenField ID="losdatos" runat="server" />
        <asp:HiddenField ID="hseries" runat="server" />
        <asp:HiddenField ID="lostotales" runat="server" />
          
       
        <center>
            <asp:Label ID="titulo" runat="server" Font-Bold="True" Font-Size="Large" ForeColor="#FFFFFF" CssClass="bordo1" />
            <img src="../img/alerta1.png"  style="float:right;clear:left;" id="correo" onclick="email()"; />            
        <asp:Panel  runat="server" ID="cont1" >        
            <br />
            <asp:Label ID="promedios" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="#000000" />   
        <table border="0" cellspacing="30">
            <tr style="vertical-align: top">
                <td><asp:GridView ID="gv" runat="server"></asp:GridView></td>
                <td><asp:GridView ID="gv1" runat="server" onrowdatabound="data_enlace"></asp:GridView></td>
            </tr>
        </table>
        </asp:Panel>
        <asp:Panel  runat="server" ID="cont2" > 
            <br /><br />
	        <script type="text/javascript" src="../js/highcharts5.js"></script>
            <script type="text/javascript" src="../js/highcharts-3d.js"></script> 
            <script type="text/javascript" src="../js/exporting5.js"></script>
            <asp:Panel  runat="server" ScrollBars="Auto" Width="100%" Height="500" ID="pan1" />            
        </asp:Panel>
        <script type="text/javascript" src="../js/dark-green.js"></script>
        </center>
    </form>
</body>
</html>
