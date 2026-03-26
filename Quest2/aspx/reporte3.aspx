<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reporte3.aspx.cs" Inherits="Quest2.aspx.reporte3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="../css/jquery-ui3.css" />
    <style type="text/css">        
    body
    {
        font-family:Arial;
        font-size:small;
    }
    .sorti:hover
    {
    cursor: pointer;
    }
    .bordo1
    {
    /*position:fixed;*/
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
    }

    .bordo2
    {
    width:800px;
    height:400px;
    position:relative;
    left:150px;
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
}


.ui-tooltip, .arrow:after {
    background: #0C7FA8;
    border: 2px solid white;
  }
  .ui-tooltip {
    padding: 10px 20px;
    color: white;
    border-radius: 20px;
    font: bold 14px "Helvetica Neue", Sans-Serif;
    text-transform: uppercase;
    box-shadow: 0 0 7px black;
  }
  .arrow {
    width: 70px;
    height: 16px;
    overflow: hidden;
    position: absolute;
    left: 50%;
    margin-left: -35px;
    bottom: -16px;
  }
  .arrow.top {
    top: -16px;
    bottom: auto;
  }
  .arrow.left {
    left: 20%;
  }
  .arrow:after {
    content: "";
    position: absolute;
    left: 20px;
    top: -20px;
    width: 25px;
    height: 25px;
    box-shadow: 6px 5px 9px -9px black;
    -webkit-transform: rotate(45deg);
    -ms-transform: rotate(45deg);
    transform: rotate(45deg);
  }
  .arrow.top:after {
    bottom: -20px;
    top: auto;
  }

 
    
    </style>
    <script src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery-ui2.js"></script>
    <script type="text/javascript" src="../js/filters.js"></script>
    <script type="text/javascript" src="../js/jquery.reveal.js"></script>
    <script type="text/javascript">

        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            //$("#pan1").attr("width", (((screen.width) * 50) / 100));
            //$("#pan1").attr("height", ((screen.height * 50) / 100));
            $("#pan1").css({
                "width": (((screen.width) * 85) / 100),
                "height": (((screen.height) * 74) / 100)
            });
            $(document).tooltip({
                position: {
                    my: "center bottom-20",
                    at: "center top",
                    using: function (position, feedback) {
                        $(this).css(position);
                        $("<div>")
              .addClass("arrow")
              .addClass(feedback.vertical)
              .addClass(feedback.horizontal)
              .appendTo(this);
                    }
                }
            });
            $("#box").keyup(function () {
                $.uiTableFilter($('#gv'), this.value);
            });
            $("#export1").click(expo);
            
            var i;

            otravez();
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $(".cabeza0").attr("style", "width:90px");
            $(".cabeza1").attr("style", "width:130px");
            $(".cabeza2").attr("style", "width:130px");            
            
            for (i = 0; i < $("#nopreg").val() ; i++) {
                $("[id^='gv_nek" + (i + 3) + "']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
                if (($("#boton2").val() == "false") && ($("#marca").val() == "CHEVROLET") && ($("#boton").val() == "false")) {
                    $(".cabeza" + i).attr("style", "width:120px");
                }
            }

            if (($("#boton2").val() == "false") && ($("#marca").val() == "CHEVROLET") && ($("#boton").val() == "false")) {
                while (i < 45) {
                    $("[id^='gv_nek" + (i + 3) + "']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
                    $(".cabeza" + i).attr("style", "width:150px");
                    i++;
                }
                
            }

            ////$("[id^='gv_nek" + (i + 3) + "']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");
            $(".cabeza" + (i + 3)).attr("style", "width:120px");
            $(".cabeza" + (i + 4)).attr("style", "width:120px");
            $(".cabeza" + (i + 5)).attr("style", "width:120px");
            $(".cabeza").attr("style", "width:126px");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("[class^='hor']").click(pasar1);
            $("#pan3").css({
                "width": $("#gv").width() + 20,
                "height": (((screen.height) * 68) / 100)
            });
            $('#clientdat').load(function () {
                $('#waiting').hide();
                $('#clientdat').show();
            });
            //$("#encab0").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#00FF00;");
            //$("#encab0").attr("style", "font-size:15px;background-color:#0C7FA8;color:#FFFFFF;-moz-border-radius-topleft: 5px;-webkit-border-top-left-radius: 5px;border-top-left-radius: 5px;           -moz-border-radius-topright: 5px;-webkit-border-top-right-radius: 5px;border-top-right-radius: 5px;-moz-border-radius-bottomright: 5px;-webkit-border-bottom-right-radius: 5px;border-bottom-right-radius: 5px;-moz-border-radius-bottomleft: 5px;-webkit-border-bottom-left-radius: 5px;border-bottom-left-radius: 5px;");
            ///$("#encab0").attr("style", "font-size:15px;background-color:#0C7FA8;color:#FFFFFF;");            
            //$("#encab0").addClass("bordo1");
        }

        function pasar1() {
            var invord,posi;
            $('#waiting').show();
            $('#clientdat').hide();
            $('#clientdat').attr('src', '');
            if (($("#marca").val() == "KIA") || ($("#marca").val() == "CHRYSLER") || ($("#marca").val() == "FIAT") || ($("#marca").val() == "MITSUBISHI") || ($("#marca").val() == "FORD") || ($("#marca").val() == "NISSAN")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "TLALPAN")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "LAS BOMBAS")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "RUIZ CORTINES")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "NOGALAR")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "CONCORDIA")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "LAS TORRES")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "ALLENDE")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else if (($("#marca").val() == "CHEVROLET") && ($("#agencia").val() == "UNIVERSIDAD")) {
                posi = parseInt($("#nopreg").val()) + 5;
                invord = $.trim($(this).children(":eq(" + posi + ")").text());
            }
            else invord = $.trim($(this).children(":eq(2)").text());
            var cad = "quien=" + $("#boton").val() + "&marca=" + $("#marca").val() + "&agencia=" + $("#agencia").val() + "&invord=" + invord;
            
            $('#clientdat').attr('src', 'modal.aspx?' + cad);
            $('#modal').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close'
            });
        }

        function expo() {
            $("#cmd").val($(this).attr("id"));
            document.forms[0].submit();
        }

        function otravez() {
            var i = 0;
            $("#gv tr").each(function () {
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
        }

        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div id='modal'><br /><br /><br /><br />    
    <div id='equis3' style="margin-left: 150px"><img class='close' src='../img/equis2.png' alt='' /></div>
    <img id="waiting" src="../img/circle3.gif" class="bordo2" alt="" border="0" />    
    <iframe id="clientdat" src="" width="800" height="400" frameborder="0" style="display:none;margin-left: 150px" class="bordo1"></iframe>
    </div>
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="rango" runat="server" />
        <asp:HiddenField ID="marca" runat="server" />
        <asp:HiddenField ID="agencia" runat="server" />
        <asp:HiddenField ID="iduser" runat="server" />
        <asp:HiddenField ID="boton" runat="server" />
        <asp:HiddenField ID="boton2" runat="server" />
        <asp:HiddenField ID="nopreg" runat="server" /> 
                    
             
             <asp:Panel  runat="server" ScrollBars="Horizontal" ID="pan1">
                 <asp:Panel  runat="server" ID="pan2" />                 
                 <asp:Panel  runat="server" ScrollBars="Vertical" ID="pan3">
                     <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
                 </asp:Panel>
                 
             </asp:Panel>
             <center>
                 <table>
                    <tr>
                       <td><div id="quick"><div id="caja"><input id="box" name="box" type="text" /></div></div></td>
                       <td><a href="#"><img id="export1" src="../img/export.png" alt="" /></a></td>
                    </tr>
                 </table>                          
             </center>            
             
                    
    </form>
</body>
</html>