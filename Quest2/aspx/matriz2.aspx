<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="matriz2.aspx.cs" Inherits="Quest2.aspx.matriz2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style>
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
    border:1px solid #078DA4;
    }

        .grad1 {
    background: red; /* For browsers that do not support gradients */    
    background: -webkit-linear-gradient(left top, #0C7FA8, LightSkyBlue); /* For Safari 5.1 to 6.0 */
    background: -o-linear-gradient(bottom right, #0C7FA8, LightSkyBlue); /* For Opera 11.1 to 12.0 */
    background: -moz-linear-gradient(bottom right, #0C7FA8, LightSkyBlue); /* For Firefox 3.6 to 15 */
    background: linear-gradient(to bottom right, #0C7FA8, LightSkyBlue); /* Standard syntax (must be last) */
    position: relative;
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
}

   /*     .tooltip {
    position: relative;
    display: inline-block;
    border-bottom: 1px dotted black;
}*/

.grad1 .tooltiptext {
    visibility: hidden;
    width: 80px;
    background-color: #078DA4;
    color: #fff;
    text-align: center;
    border-radius: 6px;
    padding: 5px 0;
    border:1px solid #FFFFFF;

    /* Position the tooltip */
    position: absolute;
    z-index: 1;
}

.grad1:hover .tooltiptext {
    visibility: visible;
}

    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script> 
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            $("#pan1").width((((screen.width) * 78) / 100));
            $("#pan1").height((((screen.height) * 74) / 100));
            otravez();
            $("#latabla").attr("style", "font-size:17px;background-color:#0C7FA8;color:#FFFFFF");
            $("#latabla1").attr("style", "font-size:17px;background-color:#0C7FA8;color:#FFFFFF");
            $("#gv").attr("style", "font-size:17px;");
            //////$("#gv").attr("style", "border-collapse:collapse;");
            //$("[class^='fila']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            //$("[id^='celda_']").hover(estilo1, estilo2);
            ///$("[class^='columna']").hover(estilo3, estilo4);
            ///$("[class^='columna']").click(pasar1);
            ///$("[class^='hor']").click(pasar1);
        }

        function estilo1() {
            var l = $(this).attr("id").split("_");
            $("[class^='columna" + l[2] + "']").attr("style", "font-size:15px;font-weight: bold;background-color:#CFEFFB;cursor:pointer;");
            $(".fila" + l[1]).attr("style", "font-size:15px;font-weight: bold;background-color:#CFEFFB;cursor:pointer;");
        }

        function estilo2() {
            var l = $(this).attr("id").split("_");
            $("[class^='columna" + l[2] + "']").attr("style", "font-size:15px;background-color:#FFFFFF;");
            ///$(".fila" + l[1]).attr("style", "font-size:15px;background-color:#FFFFFF;");
        }

        function estilo3() {
            ////$(this).attr("class").attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#00FF00;cursor:pointer;");
            //$("#" + $(this).attr("class")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");
            $(this).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#CFEFFB;cursor:pointer;");

        }

        function estilo4() {
            ////alert($(this).attr("class"));
            ///$("#" + $(this).attr("class")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
            $(this).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function pasar1() {
            //$.trim($(this).children(":eq(3)").text());
            alert($(this).attr("class"));
        }

        function otravez() {
            $("#gv tr").each(function (index1) {
                if (index1 != 0) $(this).attr("class", "fila" + index1);
                $(this).children("td").each(function (index2) {
                    $(this).attr("class", "columna" + index2);
                    $(this).attr("id", "celda_" + index1 + "_" + index2);
                });
            });
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">

        <center>
       <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">
            <center>            
                <table border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td colspan="2"><asp:Panel  runat="server" ID="pan2" /></td>
                    </tr>
                    <tr valing="top">
                        <td><asp:Panel  runat="server" ID="pan3" /></td>
                        <td valing="top"><asp:GridView ID="gv" GridLines="None" ShowHeader="False" runat="server" onrowdatabound="data_enlace"></asp:GridView></td>
                    </tr>
                </table>                       
            </center>
        </asp:Panel>
        </center>
    </form>
</body>
</html>

