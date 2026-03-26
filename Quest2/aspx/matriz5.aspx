<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="matriz5.aspx.cs" Inherits="Quest2.aspx.matriz5" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel='stylesheet' href='../css/degradado.css' />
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
                <table id="leg" border="0">
                    <tr>
                        <td>0-20<br /> <div style="width:60px;height:20px" class="grad2"></div></td>
                        <td>21-40<br /> <div style="width:60px;height:20px" class="grad9"></div></td>
                        <td>41-60<br /> <div style="width:60px;height:20px" class="grad1"></div></td>
                        <td>61-80<br /> <div style="width:60px;height:20px" class="grad6"></div></td>
                        <td>81-100<br /> <div style="width:60px;height:20px" class="grad4"></div></td>
                        <td>101-120<br /> <div style="width:60px;height:20px" class="grad3"></div></td>
                        <td>121-140<br /> <div style="width:60px;height:20px" class="grad5"></div></td>
                        <td>141-160<br /> <div style="width:60px;height:20px" class="grad8"></div></td>
                        <td>161-180<br /> <div style="width:60px;height:20px" class="grad7"></div></td>
                        <td>>180<br /> <div style="width:60px;height:20px" class="grad10"></div></td>
                    </tr>
                </table>                      
            </center>
        </asp:Panel>
        </center>
    </form>
</body>
</html>

