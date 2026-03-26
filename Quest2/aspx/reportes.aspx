<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reportes.aspx.cs" Inherits="Quest2.aspx.reportes" %>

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
      
    
    </style>
    <script src="../js/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="../js/jquery-ui2.js"></script>
    <script type="text/javascript">

        var x, boton = true;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {           

            $("#check1").button();
            $("#check1").change(function () {
                boto = $(this).next('label:first').html();
                if (boton) {
                    boton = false;
                    boto = boto.replace("venta", "postventa");
                }
                else {
                    boton = true;
                    boto = boto.replace("postventa", "venta");
                }
                $(this).next('label:first').html(boto);
            });
            $("#ventana1").css({
                "width": (screen.width - 20),
                "height": (((screen.height) * 75) / 100)
            });

            $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
            $("[id^='datepicker']").css({ "width": "75px" });
                                   
        }

        function cambio() {
            var str, cadena;
            if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
            str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
            cadena = "?rango=" + str.replace(/\//g, "!");
            $("#ventana1").attr("src", "report.aspx" + cadena + "&boton=" + boton);            
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">    
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="fecha1" runat="server" />
        <asp:HiddenField ID="fecha2" runat="server" />
               
         <center>
              
            
                     <iframe id="ventana1" src="" scrolling="auto" frameborder="1"></iframe>
            

                            <table>
                            <tr>
                            <td align="right">Tipo:</td><td><input type="checkbox" id="check1" checked><label for="check1">venta</label></td><td width="20"></td>  <td align="right">De:</td><td><input type="text" id="datepicker1" /></td><td width="20"></td><td align="right">Hasta:</td><td><input type="text" id="datepicker2" /></td>
                            <td colspan="8" align="center"><input type="button" value="Enviar" onclick="cambio()"; /></td>
                            </tr>
                            </table>
            
                                           
             </center>            
             
                    
    </form>
</body>
</html>