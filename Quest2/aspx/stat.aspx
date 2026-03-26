<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="stat.aspx.cs" Inherits="Quest2.aspx.stat" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <!-- <link rel="stylesheet" href="../css/jquery-ui2.css" /> -->
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui4.css' />
    <style type="text/css">

    #todo {
        /*background-color:#00FF00;*/
        overflow:auto;
    }

    body
    {
	font-family: "Trebuchet MS", "Helvetica", "Arial",  "Verdana", "sans-serif";
	font-size: 62.5%;
    }
        
    .quick
    {
    position:relative;
    background-image: url('../img/wally5.png');
    background-size: cover;
    background-size: 100% 100%;    
    width:40px;
    height:40px;
    /*background-attachment: fixed;*/
    cursor:pointer;
    }


    .quick2
    {
    position:relative;
    background-image: url('../img/wally5.png');
    background-size: cover;
    background-size: 100% 100%;    
    width:60px;
    height:40px;
    /*background-attachment: fixed;*/
    cursor:pointer;
    }

    .caja
    {
        position:absolute;
        color:White;
        font-size:small;
        top:12px;
        left:12px;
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
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery-1.10.2.js"></script>
    <script type="text/javascript" src="../js/jquery-ui2.js"></script> 
    <script type="text/javascript">
        var x, boton = true,boto;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            var quien,asesor;
            $("#ven1").width((((screen.width) * 78) / 100));
            $("#ven1").height((((screen.height) * 75) / 100));
            $("#todo").width((((screen.width) * 85) / 100));
            $("#todo").height((((screen.height) * 100) / 100));
            //$("#radios").buttonset();
            $(".quick").click(pregunta);
            $(".quick2").click(pregunta2);
            //$("#radios").change(radi);
            $("#check100").button();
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

            boton = false;

            $("#check100").change(function () {
                boto = $(this).next('label:first').html();
                if (boton) {
                    boton = false;
                    boto = boto.replace("Activado", "Desactivado");
                }
                else {
                    boton = true;                    
                    boto = boto.replace("Desactivado", "Activado");
                }
                $(this).next('label:first').html(boto);
            });


            if (boton) asesor = $("#ddl1").val();
            else asesor = "";

            //$("#ven1").attr("src", "resumen.aspx?pregunta=" + $("#preg").val() + "&titulo=" + $("#tit").val() + "&boton=" + $('input[name="radio"]:checked').next('label:first').text() + "&datos=" + $("#datos").val() + "&tipopreg=" + $("#tipopreg").val() + "&cond=" + res[(parseInt($("#preg").val()) - 1)]);
            $("#ven1").attr("src", "total.aspx?datos=" + $("#datos").val() + "&asesor=" + asesor);

            
        }

        function pregunta() {

            var res,asesor

            $("#preg").val($(this).text());
            $("#tit").val($(this).data("title"));
            $("#tipopreg").val($(this).attr("alt"));
            res = $("#cond").val().split("%");

            if (boton) asesor = $("#ddl1").val();
            else asesor = "";


            $("#ven1").attr("src", "ventana2.aspx?pregunta=" + $("#preg").val() + "&titulo=" + $("#tit").val() + "&boton=" + $('input[name="radio"]:checked').next('label:first').text() + "&datos=" + $("#datos").val() + "&tipopreg=" + $("#tipopreg").val() + "&cond=" + res[(parseInt($("#preg").val()) - 1)] + "&asesor=" + asesor);
        }

        function pregunta2() {
            
            var asesor;
                
            if (boton) asesor = $("#ddl1").val();
            else asesor = "";

            $("#ven1").attr("src", "total.aspx?datos=" + $("#datos").val() + "&asesor=" + asesor);
        }

        /*
        function radi() {
            if ($("#preg").val() == "") alert("Seleccionar Pregunta.");
            else {
                var res = $("#cond").val().split("%");

                $("#ven1").attr("src", "ventana.aspx?pregunta=" + $("#preg").val() + "&titulo=" + $("#tit").val() + "&boton=" + $('input[name="radio"]:checked').next('label:first').text() + "&datos=" + $("#datos").val() + "&tipopreg=" + $("#tipopreg").val() + "&cond=" + res[(parseInt($("#preg").val()) - 1)]);
            }
        }
        */
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="datos" runat="server" />
    <asp:HiddenField ID="preg" runat="server" />
    <asp:HiddenField ID="tit" runat="server" />
    <asp:HiddenField ID="tipopreg" runat="server" />
    <asp:HiddenField ID="cond" runat="server" />
    <div id="todo">
    <center>
        <table border="0">
            <tr align="center">
                <td><asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList>&nbsp;&nbsp;<input type="checkbox" id="check100" /><label for="check100">Desactivado</label></td>
                <td><asp:Panel  runat="server" ID="pan1" /></td>                
            </tr>
            <tr>
                <td colspan="2"><iframe id="ven1" src="" style="overflow-x: hidden; overflow-y: scroll" frameborder="0"></iframe></td>
            </tr>
        </table>
    </center>
    </div>
    </form>
</body>
</html>