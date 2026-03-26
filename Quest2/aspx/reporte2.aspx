<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reporte2.aspx.cs" Inherits="Quest2.aspx.reporte2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' href='../css/shell4.css' />
    <link rel="stylesheet" href='../css/jquery-ui4.css' />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui3.js"></script>    
<script type="text/javascript">
    var x, boton = true, boton2 = true, boton3 = true;
    var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];
    <% guion2(); %>
    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        var i, cadi, anio = 2016, indexado;
        //llena marcas
        /*for (i = 0; i < combo.length; i++) {
            for (indexado = 2; indexado < 7; indexado++) {
                $("#Smarca" + indexado).append($('<option>', {
                    value: combo[i],
                    text: combo[i]
                }));
            }
        }*/
        //semanas
        for (i = 1; i < 7; i++) {
            $('#oper37').append($('<option>', {
                value: i,
                text: i
            }));
        }
        /*for (i = 1; i < 53; i++) {
            if (i < 10) cadi = "0" + i;
            else cadi = i;
            $('#oper37').append($('<option>', {
                value: cadi,
                text: cadi
            }));
        }*/
        //dias
        for (i = 1; i < 32; i++) {
            if (i < 10) cadi = "0" + i;
            else cadi = i;
            /*for (indexado = 15; indexado < 34; indexado++) {
                $("#oper" + indexado).append($('<option>', {
                    value: cadi,
                    text: cadi
                }));
                indexado += 2;
            }*/

            $('#oper33').append($('<option>', {
                value: cadi,
                text: cadi
            }));
            $('#oper34').append($('<option>', {
                value: cadi,
                text: cadi
            }));
        }
        //meses
        for (i = 0; i < 12; i++) {
            /*for (indexado = 16; indexado < 32; indexado++) {
                $("#oper" + indexado).append($('<option>', {
                    value: meses[i],
                    text: meses[i]
                }));
                indexado += 2;
            }*/

            $('#oper35').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));
            $('#oper45').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));
            $('#oper46').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
        }
        //anios
        for (i = 0; i < 10; i++) {
            /*for (indexado = 17; indexado < 33; indexado++) {
                $("#oper" + indexado).append($('<option>', {
                    value: (anio + i),
                    text: (anio + i)
                }));
                indexado += 2;
            }*/

            $('#oper36').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
            $('#oper38').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
        }
        $("#ocult1").hide();
        $("#ocult2").hide();
        $("#ocult3").hide();
        $(".menu3").click(cambiar4);
        $("#caja1").click(exportar);
        $("[id^='rbc']").click(cambiar4);
        $(".boton").click(losbotones);
        //$(".skin").selectmenu();
        $("[id^='datepicker']").datepicker({ dateFormat: 'dd/mm/yy', showAnim: "drop", showButtonPanel: true, currentText: "Fecha de Hoy", closeText: "Cerrar" });
        $("[id^='datepicker']").css({ "width": "75px" });
        $("#check").button();
        $("#check1").button();
        $("#check2").button();
        $("#check3").button();
        $("input[type=button]").button();
        $("#check").change(function () {
            boto = $(this).next('label:first').html();
            if (boton) {
                boton = false;
                boto = boto.replace("Si", "No");
            }
            else {
                boton = true;
                boto = boto.replace("No", "Si");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check2").change(function () {
            boto = $(this).next('label:first').html();
            if (boton2) {
                boton2 = false;
                boto = boto.replace("Si", "No");
            }
            else {
                boton2 = true;
                boto = boto.replace("No", "Si");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check1").change(function () {
            boto = $(this).next('label:first').html();
            if (boton3) {
                boton3 = false;
                boto = boto.replace("venta", "postventa");
            }
            else {
                boton3 = true;
                boto = boto.replace("postventa", "venta");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check3").change(function () {
            boto = $(this).next('label:first').html();
            if (boton3) {
                boton3 = false;
                boto = boto.replace("Si", "No");
            }
            else {
                boton3 = true;
                boto = boto.replace("No", "Si");
            }
            $(this).next('label:first').html(boto);
        });
        /*$("#Smarca3").change(function () {
            var marc = $("#Smarca3").val();
            $('#Sagencia2').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia2').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca4").change(function () {
            var marc = $("#Smarca4").val();
            $('#Sagencia3').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia3').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca5").change(function () {
            var marc = $("#Smarca5").val();
            $('#Sagencia4').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia4').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca6").change(function () {
            var marc = $("#Smarca6").val();
            $('#Sagencia5').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia5').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });*/
        $("#nada").attr("width", (((screen.width) * 83) / 100));
        $("#nada").attr("height", ((screen.height * 78) / 100));
        $("#ventana1").attr("width", (((screen.width) * 80) / 100));
        $("#ventana1").attr("height", ((screen.height * 75) / 100));
        $("#ventana2").attr("width", (((screen.width) * 80) / 100));
        $("#ventana2").attr("height", ((screen.height * 75) / 100));
        $("#ventana3").attr("width", (((screen.width) * 80) / 100));
        $("#ventana3").attr("height", ((screen.height * 75) / 100));
        $("#ventana4").attr("width", (((screen.width) * 80) / 100));
        $("#ventana4").attr("height", ((screen.height * 75) / 100));
        ///$("#ventana5").attr("width", (((screen.width) * 80) / 100));
        ///$("#ventana5").attr("height", ((screen.height * 75) / 100));
        $("#ventana6").attr("width", (((screen.width) * 80) / 100));
        $("#ventana6").attr("height", ((screen.height * 75) / 100));
        $("#accordion").accordion({
            heightStyle: "content"
        });
        $("#accordion").on("accordionactivate", function (event, ui) {
            switch ($("#accordion").accordion("option", "active")) {
                case 0: $("#secc").val("uno"); break;
                case 1: $("#secc").val("cuatro"); break;
                case 2: $("#secc").val("cinco"); break;
                case 7: $("#secc").val("trece"); break;
            }
        });
        $("#tabs").tabs();
        $("#tabs").hide();
        $("#secc").val("uno");
        $("input[type=radio]").checkboxradio({
            icon: false,

        });
        iniciar();
    }

    function iniciar() {
        /*var marc;
        marc = $("#Smarca3").val();
        $('#Sagencia2').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia2').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca4").val();
        $('#Sagencia3').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia3').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca5").val();
        $('#Sagencia4').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia4').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        var marc = $("#Smarca6").val();
        $('#Sagencia5').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia5').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }*/
    }

    function losbotones() {
        var boton, cad = "";
        boton = $(this).attr("id");
        switch (boton) {
            case "b1": $("#Sseries").append($("<option></option>").val($("#oper35").val() + "/" + $("#oper36").val()).html($("#oper35").val() + "/" + $("#oper36").val())); break;
            case "b2": $("#Sseries option:selected").remove(); break;
                //case "b3": $("#Sseries2").append($("<option></option>").val($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val()).html($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val())); break;
            case "b3": $("#Sseries2").append($("<option></option>").val($("#lmar").val() + "/" + $("#lage").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val()).html($("#lmar").val() + "/" + $("#lage").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val())); break;
            case "b4": $("#Sseries2 option:selected").remove(); break;
                ///case "b5": $("#Sseries3").append($("<option></option>").val($("#lmar").val() + "/" + $("#lage").val() + "-" + $("#oper46").val()).html($("#lmar").val() + "/" + $("#lage").val() + "-" + $("#oper46").val())); break;
            case "b5": $("#Sseries3").append($("<option></option>").val($("#lmar").val() + "/" + $("#lage").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val())).html($("#lmar").val() + "/" + $("#lage").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val()))); break;
            case "b6": $("#Sseries3 option:selected").remove(); break;
        }
    }

    function cambio2() {
        //uno
        ///var cadena = "?seccion=uno&rango=" + $("#oper15").val() + "!" + $("#oper16").val() + "!" + $("#oper17").val() + "!" + $("#oper18").val() + "!" + $("#oper19").val() + "!" + $("#oper20").val() + "&marcas=" + $("#marcs").val() + "&datos=" + $("#lmar").val() + "!" + $("#lage").val();
        var str, cadena;
        if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
        str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
        cadena = "?seccion=uno&rango=" + str.replace(/\//g, "!") + "&marcas=" + $("#marcs").val() + "&datos=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        //////$("#ventana5").attr("src", "3dbars.aspx" + cadena);
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", false);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio5() {
        //cuatro
        var cadena, i, cad = "";

        for (i = 0; i < $("#Sseries option").size() ; i++) {
            cad += $("#Sseries option").eq(i).text() + "!";
        }

        if (cad == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cadena = "?seccion=cuatro&datos=" + $("#lmar").val() + "!" + $("#lage").val() + "!" + $("#oper33").val() + "!" + $("#oper34").val() + "&series=" + cad + "&boton=" + boton2 + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");        
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
        /*$("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        ////$("#ventana5").attr("src", "3dbars.aspx" + cadena);
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);*/
    }

    function cambio6() {
        //cinco
        var cadena, i, cad = "";

        for (i = 0; i < $("#Sseries2 option").size() ; i++) {
            cad += $("#Sseries2 option").eq(i).text() + "!";
        }

        if (cad == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cadena = "?seccion=cinco&series=" + cad + "&boton=" + boton + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");        
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
        /*$("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        /////$("#ventana5").attr("src", "3dbars.aspx" + cadena);
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);*/
    }

    function cambio9() {
        var str, cadena,agenci;
        if (($.trim($("#datepicker11").val()) == "") || ($.trim($("#datepicker12").val()) == "")) return;
        str = $("#datepicker11").val() + "!" + $("#datepicker12").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&boton=" + boton3 + "&agencia=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();

        $("#ventana1").attr("src", "pie3d.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio11() {
        //diez
        var cadena, i, cad = "";

        for (i = 0; i < $("#Sseries3 option").size() ; i++) {
            cad += $("#Sseries3 option").eq(i).text() + "!";
        }

        if (cad == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cadena = "?seccion=diez&series=" + cad + "&boton=" + boton3 + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio12() {
        //once
        var str, cadena;
        if (($.trim($("#datepicker15").val()) == "") || ($.trim($("#datepicker16").val()) == "")) return;
        str = $("#datepicker15").val() + "!" + $("#datepicker16").val();
        cadena = "?seccion=once&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "vendedores2.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0,1, 2, 3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 4);
    }

    function cambio13() {
        //doce
        var str, cadena;
        if (($.trim($("#datepicker17").val()) == "") || ($.trim($("#datepicker18").val()) == "")) return;
        str = $("#datepicker17").val() + "!" + $("#datepicker18").val();
        cadena = "?seccion=doce&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "modelos2.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 4);
    }

    function cambio14() {
        //trece
        var str, cadena;
        if (($.trim($("#datepicker19").val()) == "") || ($.trim($("#datepicker20").val()) == "")) return;
        str = $("#datepicker19").val() + "!" + $("#datepicker20").val();
        cadena = "?seccion=trece&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "acuenta.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 2,3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 1);
    }

    function exportar() {
        var cadena = "";
        if ($("#secc").val() == "uno") {
            ////cadena = "?seccion=uno&rango=" + $("#oper15").val() + "!" + $("#oper16").val() + "!" + $("#oper17").val() + "!" + $("#oper18").val() + "!" + $("#oper19").val() + "!" + $("#oper20").val() + "&marcas=" + $("#marcs").val();
            //////////var cadena = "?seccion=uno&rango=" + $("#oper15").val() + "!" + $("#oper16").val() + "!" + $("#oper17").val() + "!" + $("#oper18").val() + "!" + $("#oper19").val() + "!" + $("#oper20").val() + "&marcas=" + $("#marcs").val() + "&datos=" + $("#lmar").val() + "!" + $("#lage").val();
            var str, cadena;
            if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
            str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
            cadena = "?seccion=uno&rango=" + str.replace(/\//g, "!") + "&marcas=" + $("#marcs").val() + "&datos=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "trece") {
            var str, cadena;
            if (($.trim($("#datepicker19").val()) == "") || ($.trim($("#datepicker20").val()) == "")) return;
            str = $("#datepicker19").val() + "!" + $("#datepicker20").val();
            cadena = "?seccion=trece&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#lmar").val() + "!" + $("#lage").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        /*else if ($("#secc").val() == "tres") {
            var cadena = "?seccion=tres&rango=" + $("#oper27").val() + "!" + $("#oper28").val() + "!" + $("#oper29").val() + "!" + $("#oper30").val() + "!" + $("#oper31").val() + "!" + $("#oper32").val() + "&peleadores=" + $("#Smarca3").val() + "!" + $("#Sagencia2").val() + "!" + $("#Smarca4").val() + "!" + $("#Sagencia3").val();
        }*/
        $("#ventana3").attr("src", "export.aspx" + cadena);
    }

    function cambio() {
        var cad;
        if ($.trim($("#sel2").val()) == "") {
            alert("Seleccione Periodo.");
            return;
        }
        if ($("#sel2").val() == "rbc1") cad = $("#oper10").val() + "!" + $("#oper11").val();
        if ($("#sel2").val() == "rbc2") cad = $("#oper12").val();
        if ($("#sel2").val() == "rbc3") cad = $("#oper13").val() + "!" + $("#oper14").val();
        $("#ventana").attr("src", "grafica.aspx?seccion=muchos&marca=" + $("#Smarca1").val() + "&agencia=" + $("#Sagencia1").val() + "&periodo=" + $("#sel2").val() + "&data=" + cad);
    }

    function cambiar4() {
        $("#ocult1").hide();
        $("#ocult2").hide();
        $("#ocult3").hide();
        switch ($(this).attr("id")) {
            case "200": $("#rbc1").prop("checked", true); $("#sel2").val("rbc1"); $("#ocult1").show(); break;
            case "rbc1": $("#sel2").val("rbc1"); $("#ocult1").show(); break;
            case "201": $("#rbc2").prop("checked", true); $("#sel2").val("rbc2"); $("#ocult2").show(); break;
            case "rbc2": $("#sel2").val("rbc2"); $("#ocult2").show(); break;
            case "202": $("#rbc3").prop("checked", true); $("#sel2").val("rbc3"); $("#ocult3").show(); break;
            case "rbc3": $("#sel2").val("rbc3"); $("#ocult3").show(); break;
            default: break;
        }
    }

</script>    
</head>
<body>
    <form id="form1" runat="server"> 
        <asp:HiddenField ID="secc" runat="server" />
        <asp:HiddenField ID="marcs" runat="server" />
        <asp:HiddenField ID="sel2" runat="server" /> 
        <asp:HiddenField ID="lmar" runat="server" />  
        <asp:HiddenField ID="lage" runat="server" />  
         
    <center>    
    <table id="latabla" width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr valign="top">
    <td>

        <fieldset>
    <legend>Sección: </legend>
    <center>
    <label for="nuevos">Nuevos</label>
    <input type="radio" name="depto" value="nuevos" id="nuevos" checked="checked" />&nbsp;&nbsp;&nbsp;
    <label for="seminuevos">Seminuevos</label>
    <input type="radio" name="depto" value="seminuevos" id="seminuevos" />           
    </center>
  </fieldset>
             
        <br /><br />


    <div id="accordion">
	<h3>Concentrado</h3>
	<div><center>
	  <div class='bordo2'>
          <br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker1" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker2" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio2()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div> 
    <h3>Comparativos I</h3>
    <div><center>
    <div class='bordo5'>
        <font color="#FFFFFF">
            <br /><br />        
        De:<select id="oper33" class="skin"></select>&nbsp;&nbsp;&nbsp;
        Hasta:<select id="oper34" class="skin"></select><br /><br />
        Etiqueta Días:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="checkbox" id="check2" checked><label for="check2">Si</label><br />
        <br /><hr /><br />
        Series:<br />            
        <select id="oper35"class="skin"></select>
        <select id="oper36" class="skin"></select>&nbsp;
              <img id="b1" width="15" height="15" alt="Agregar Serie" title="Agregar Serie" src="../img/add.png" class="boton" />&nbsp;
              <img id="b2" width="15" height="15" alt="Quitar Serie" title="Quitar Serie" src="../img/remove.png" class="boton" /><br />
              <select id="Sseries" size="5" style="width:150px"></select>
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio5()"; /></center><br />
    </div>
    </center>
    </div>
    <h3>Comparativos II</h3>
	<div>
    <center>
      <div class='bordo6'>
          <font color="#FFFFFF">           
          <table><tr>
          <td align="right">Semana:</td>
          <td><select id="oper37" class="skin"></select></td></tr><tr>
          <tr>
          <td align="right">Mes:</td>
          <td><select id="oper45"class="skin"></select></td></tr><tr>
          <td align="right">Año:</td>
          <td><select id="oper38" class="skin"></select></td></tr><tr>
                  <td align="right">Fechas:</td>
                  <td><input type="checkbox" id="check" checked><label for="check">Si</label></td></tr>
              </table>           
              <hr /><br />
              <center>
              <img id="b4" width="15" height="15" alt="Quitar Periodo" title="Quitar Periodo" src="../img/remove.png" class="boton" />&nbsp;&nbsp;&nbsp;&nbsp;
              <img id="b3" width="15" height="15" alt="Agregar Periodo" title="Agregar Periodo" src="../img/add.png" class="boton" /></center>
              <select id="Sseries2" size="5" style="width:200px;font-size:10px"></select>
          </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio6()"; /></center><br />
      </div>
	</center>    
    </div>
    <h3>Encuestas de Salida</h3>
	<div><center>
	  <div class='bordo8'>
          <br />          
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">Encuestas De:</font></td>
                  <td><input type="checkbox" id="check1" checked><label for="check1">venta</label><br /><br /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker11" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker12" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio9()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>

    <h3>Comparativos III</h3>
	<div>
    <center>
      <div class='bordo10'>
          <font color="#FFFFFF">
         <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker21" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker22" /></td>
              </tr>              
          </table><br />
        Porcentajes:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="checkbox" id="check3" checked /><label for="check3">Si</label><br /><hr/>    
        <br />
        Series:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <img id="b6" width="15" height="15" alt="Quitar Periodo" title="Quitar Periodo" src="../img/remove.png" class="boton" />&nbsp;&nbsp;&nbsp;&nbsp;
        <img id="b5" width="15" height="15" alt="Agregar Periodo" title="Agregar Periodo" src="../img/add.png" class="boton" />
        <br />
        <select id="Sseries3" size="5" style="width:240px;font-size:10px"></select>
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio11()"; /></center><br />
      </div>
	</center>    
    </div>
    
    <h3>Vendedores</h3>
	<div><center>
	  <div class='bordo11'>
          
          <br />          
          <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker15" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker16" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio12()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>

    <h3>Modelos</h3>
	<div><center>
	  <div class='bordo12'>
          
          <br />          
          <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker17" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker18" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio13()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>

        <h3>Autos A Cuenta</h3>
	<div><center>
	  <div class='bordo13'>
          
          <br />          
          <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker19" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker20" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio14()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>
	
	
    </div>
  
     </td>
    <td id="nada">
    <div id="tabs">
    <ul>
    <li><a href="#tabs-1">Gráfica Lineas</a></li>
    <li><a href="#tabs-2">Gráfica Pastel</a></li>
    <li><a href="#tabs-3">Gráfica Barras</a></li>
    <!-- <li><a href="#tabs-4">Gráfica Barras 3D</a></li> -->
    <li><a href="#tabs-5">Matriz De Horarios</a></li>
    <li><a href="#tabs-6">Tablas</a></li>
    </ul>
    <div id="tabs-1"><iframe id="ventana1" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-2"><iframe id="ventana2" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-3"><iframe id="ventana4" src="" scrolling="no" frameborder="0"></iframe></div>
    <!-- <div id="tabs-4"><iframe id="ventana5" src="" scrolling="no" frameborder="0"></iframe></div> -->
    <div id="tabs-5"><iframe id="ventana6" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-6">
        <div id="caja1"><img id="boton1" class="botones" src="../img/export.png" border="0" width="30" alt="" /></div>
        <iframe id="ventana3" src="" scrolling="no" frameborder="0"></iframe>
    </div>
    </div>
    </td>
    </tr>
    </table>
    </center>
    </form>
</body>
</html>
