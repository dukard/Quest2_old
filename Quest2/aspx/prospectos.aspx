<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="prospectos.aspx.cs" Inherits="Quest2.aspx.prospectos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
<link rel='stylesheet' type="text/css" href='../css/estilo1.css' />
<link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
<link rel="stylesheet" type="text/css" href='../css/jquery-ui.css' />
<!-- <link rel="stylesheet" type="text/css" href="../css/wickedpicker.min.css" /> -->
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
    }   

    #detalle{
display:none;
-webkit-border-radius:8px;
-moz-border-radius:8px;
border-radius:8px;
position:absolute !important;
z-index:101;
}

    #equis3{
display:inline-block;
position:relative;
left:835px;
bottom:540px;
margin-left: 120px;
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

    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>    
    <!--  <script type="text/javascript" src="../js/jquery-1.11.3.min.js"></script>
    <script src="../js/jquery-1.10.2.js"></script> -->
    <script type="text/javascript" src="../js/jquery.reveal.js"></script> 
    <script type="text/javascript" src="../js/plugin_popup.js"></script>
    <script type="text/javascript" src="../js/jquery-ui.js"></script>        
    <!-- <script type="text/javascript" src="../js/wickedpicker.min.js"></script> -->
    <script type="text/javascript">
        var x, z;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
            $("[id^='datepicker']").css({ "width": "75px" });
            //$('.timepicker-24-hr').wickedpicker({ twentyFour: true });
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:50px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:90px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:130px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:90px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:50px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("#pan3").width((((screen.width) * 83) / 100))
            $("#pan3").height((((screen.height) * 76) / 100));
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": /*$('#laventana').attr('src', 'alta_prosp.aspx?cmd=nuevo&marca=' + $("#marc").val() + '&agencia=' + $("#agen").val() + "&iduser=" + $("#iduser").val()); revelar();*/ alert("Función DesHabilitada:"); break;
                    case "Editar": editar(el); break;
                    case "Delete": /*borrado(el);*/ break;
                    case "quit": break;
                }
            }
		    );

        }

        function borrado(el) {
            var cadena = "", i, cad, hoy, fecha2, fecha1;


            try {
                fecha2 = new Date();
                fecha2.setDate(fecha2.getDate() - 30);  //hoy-30
                cad = $.trim($(el).children(":eq(6)").text());
                var fecha1 = new Date(cad.substr(3, 2) + "/" + cad.substr(0, 2) + "/" + cad.substr(6, 4));  //registro
                //fecha3 = val1(fecha2.getDate().toString()) + "/" + val2((fecha2.getUTCMonth()+1).toString()) + "/" + fecha2.getFullYear();

                if (fecha1.getTime() > fecha2.getTime()) {
                    //mod

                    for (i = 0; i < 10; i++) {
                        cadena += $.trim($(el).children(":eq(" + i + ")").text()) + "%&";
                    }

                    cadena = cadena.substring(0, (cadena.length - 2));
                    $("#ids").val($.trim($(el).children(":eq(0)").text()));
                    $("#cmd").val("borrar");
                    $("#borrado").val(cadena);
                    document.forms[0].submit();
                }
                else {
                    //no modificar
                    alert("No es Posible eliminar registros depués de un mes de su alta...");
                }

            }
            catch (err) {
                alert(err.message);
            }
        }

        function val1(dia) {
            if (dia.length < 2) return "0" + dia;
            else return dia;
        }

        function val2(mes) {
            if (mes.length < 2) return "0" + mes;
            else return mes;
        }

        function revelar() {
            $('#detalle').reveal({
                animation: 'fade',
                animationspeed: 600,
                closeonbackgroundclick: true,
                dismissmodalclass: 'close'
            });
        }
        
        function editar(el) {

            try
            {
                var cont, cadi = "";

                for (cont = 0; cont < 10; cont++) {
                    cadi += $.trim($(el).children(":eq(" + cont + ")").text()) + "%|";
                }

                cadi = cadi.substring(0, (cadi.length - 2));
                $('#laventana').attr('src', 'alta_prosp.aspx?cmd=editar&marca=' + $("#marc").val() + '&agencia=' + $("#agen").val() + "&iduser=" + $("#iduser").val() + "&data=" + cadi);
                revelar();
            }
            catch (err) {
                alert(err.message);
            }
        }

        function act_boton() {
            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }

        function chekeo(quien) {
            if (quien) {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("Clave y Nombre son requeridos."); return true; }
                if (chk_int($.trim($("#t1").val()))) { alert("Clave:sólo numero entero."); return true; }
                if ($.trim($("#t3").val()) != "") {
                    if (!email_val($.trim($("#t3").val()))) { alert("Correo no válido."); return true; }
                }
            }
            else {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("Clave y Nombre son requeridos."); return true; }
                if (chk_int($.trim($("#t1").val()))) { alert("Clave:sólo numero entero."); return true; }
                if ($.trim($("#t3").val()) != "") {
                    if (!email_val($.trim($("#t3").val()))) { alert("Correo no válido."); return true; }
                }
            }

            return false;
        }

        function email_val(correo) {
            var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(correo);
        }

        function chk_int(valor) {
            var n, num;
            for (n = 0; n < valor.length; n++) {
                num = valor.charCodeAt(n);
                if (!((num > 47) && (num < 58))) return true;
            }

            return false;
        }

        function otravez() {
            var i;

            i = 0;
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
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function po1() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3b.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7b.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3a.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7a.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4a.png"); break;
            }
            $("#" + id).animate({ opacity: 0.3 }, 500);
            $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
        }
</script>
</head>
<body>
    <form id="form1" runat="server">    
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ids" runat="server" />
    <asp:HiddenField ID="iduser" runat="server" />
    <asp:HiddenField ID="marca" runat="server" />
    <asp:HiddenField ID="agencia" runat="server" />
    <asp:HiddenField ID="marc" runat="server" />
    <asp:HiddenField ID="agen" runat="server" />   
    <asp:HiddenField ID="rango" runat="server" />
    <asp:HiddenField ID="borrado" runat="server" /> 
          <asp:Panel ID="pan3" ScrollBars="Auto"  runat="server">
          <center>
              <div id='detalle'>
             <div id='equis3'><img class='close' src='../img/equis2.png' alt='' /></div>             
             <div style="width:800px;height:570px;margin-left: 0px;padding:15px 15px 15px 15px;background-color: rgba(139,0,139,0.8)" class="bordo2">
                <center><iframe id="laventana" src="" width="770" height="550" frameborder="0" class="bordo1"></iframe></center>
            </div>
            </div>

          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="60">Id</th>
          <th align="left" width="305">Nombre</th>
          <th align="left" width="95">Teléfono</th>
          <th align="left" width="205">Email</th>
          <th align="left" width="305">Vendedor</th>
          <th align="left" width="135">Fuente</th>          
          <th align="left" width="95">Fecha</th>
          <th align="left" width="55">Hora</th>
          <th align="left" width="85">A Cuenta</th>
          <th align="left" width="100">Modelo</th>          
		  </tr>
          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
          </td>
          </tr>
          </table>
          </center>
          </asp:Panel>


        
         <!--
         <asp:Panel ID="snuevo" runat="server">
             <asp:Label ID="laberror" runat="server"></asp:Label>
             snuevo
         </asp:Panel>
        -->

        

       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>

