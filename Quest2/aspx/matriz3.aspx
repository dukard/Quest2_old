<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="matriz3.aspx.cs" Inherits="Quest2.aspx.matriz3" %>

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

  .tooltip {
    position: relative;
    display: inline-block;
}

.tooltip .tooltiptext {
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

.tooltip:hover .tooltiptext {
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
            $("#latabla").attr("style", "font-size:15px;background-color:#0C7FA8;color:#FFFFFF");
            $("[class^='fila']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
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

       <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">
            <center>
            <asp:Panel  runat="server" ID="pan2" />
            <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>           
            </center>
        </asp:Panel>

    </form>
</body>
</html>

