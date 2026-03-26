<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reporte.aspx.cs" Inherits="Quest2.aspx.reporte" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' type="text/css" href='../css/shell12.css' />
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui4.css' />     

 
  <script src="../js/jquery-1.11.3.min.js"></script>
   <script src="../js/jquery-ui4.js"></script>
        
<script type="text/javascript">
    var x, boton = true, boton2 = true, boton3 = true, boton4 = true, boton5 = true, boton6 = true, boton7 = true;
    var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];
    <% guion(); %>
    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        var i, cadi, anio = 2016, indexado;
        //llena reportes
        $("#Sreporte").append($('<option>', {
            value: "UNIDADES VENDIDAS - NUEVOS",
            text: "UNIDADES VENDIDAS - NUEVOS"
        }));
        $("#Sreporte").append($('<option>', {
            value: "UNIDADES VENDIDAS - SEMINUEVOS",
            text: "UNIDADES VENDIDAS - SEMINUEVOS"
        }));
        $("#Sreporte").append($('<option>', {
            value: "ORDENES FACTURADAS - SERVICIO",
            text: "ORDENES FACTURADAS - SERVICIO"
        }));
        $("#Sreporte").append($('<option>', {
            value: "ORDENES EN PROCESO - SERVICIO",
            text: "ORDENES EN PROCESO - SERVICIO"
        }));
        $("#Sreporte").append($('<option>', {
            value: "ORDENES FACTURADAS - HyP",
            text: "ORDENES FACTURADAS - HyP"
        }));
        $("#Sreporte").append($('<option>', {
            value: "ORDENES EN PROCESO - HyP",
            text: "ORDENES EN PROCESO - HyP"
        }));

        $("#Sreporte2").append($('<option>', {
            value: "UNIDADES VENDIDAS - NUEVOS",
            text: "UNIDADES VENDIDAS - NUEVOS"
        }));
        $("#Sreporte2").append($('<option>', {
            value: "UNIDADES VENDIDAS - SEMINUEVOS",
            text: "UNIDADES VENDIDAS - SEMINUEVOS"
        }));

        //llena marcas
        for (i = 0; i < combo.length; i++) {
            for (indexado = 2; indexado < 20; indexado++) {
                if (((indexado == 5) || (indexado == 6) || (indexado == 8) || (indexado == 10) || (indexado == 11) || (indexado == 12) || (indexado == 13) || (indexado == 14) || (indexado == 17) || (indexado == 19)) && (i == 0)) {
                    $("#Smarca" + indexado).append($('<option>', {
                        value: "TOTAL CARONE",
                        text: "TOTAL CARONE"
                    }));
                    if (indexado == 8) {
                        $("#Smarca" + indexado).append($('<option>', {
                            value: "TOTAL MARCAS",
                            text: "TOTAL MARCAS"
                        }));
                    }                    
                    /*if (indexado == 14) {
                        $("#Smarca" + indexado).append($('<option>', {
                            value: "TOTAL MARCAS",
                            text: "TOTAL MARCAS"
                        }));
                    }*/
                    $("#Smarca" + indexado).append($('<option>', {
                        value: combo[i],
                        text: combo[i]
                    }));
                }                
                else {
                    $("#Smarca" + indexado).append($('<option>', {
                        value: combo[i],
                        text: combo[i]
                    }));
                }
            }
        }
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

            $('#oper47').append($('<option>', {
                value: cadi,
                text: cadi
            }));
            $('#oper48').append($('<option>', {
                value: cadi,
                text: cadi
            }));
            /*$('#oper51').append($('<option>', {
                value: cadi,
                text: cadi
            }));
            $('#oper52').append($('<option>', {
                value: cadi,
                text: cadi
            }));*/

            /*$('#oper39').append($('<option>', {
                value: cadi,
                text: cadi
            }));
            $('#oper42').append($('<option>', {
                value: cadi,
                text: cadi
            }));*/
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
            $('#oper49').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));
            /*$('#oper53').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));*/
            /*$('#oper55').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));*/
            /*$('#oper40').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));
            $('#oper43').append($('<option>', {
                value: meses[i],
                text: meses[i]
            }));*/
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
            $('#oper46').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
            $('#oper50').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
            /*$('#oper54').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));*/
            /*$('#oper56').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));
            $('#oper44').append($('<option>', {
                value: (anio + i),
                text: (anio + i)
            }));*/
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
        $("#check4").button();
        $("#check5").button();
        $("#check6").button();
        $("#check7").button();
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
        $("#check4").change(function () {
            boto = $(this).next('label:first').html();
            if (boton4) {
                boton4 = false;
                boto = boto.replace("Si", "No");
            }
            else {
                boton4 = true;
                boto = boto.replace("No", "Si");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check5").change(function () {
            boto = $(this).next('label:first').html();
            if (boton5) {
                boton5 = false;
                boto = boto.replace("Si", "No");
            }
            else {
                boton5 = true;
                boto = boto.replace("No", "Si");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check6").change(function () {
            boto = $(this).next('label:first').html();
            if (boton6) {
                boton6 = false;
                boto = boto.replace("venta", "postventa");
            }
            else {
                boton6 = true;
                boto = boto.replace("postventa", "venta");
            }
            $(this).next('label:first').html(boto);
        });
        $("#check7").change(function () {
            boto = $(this).next('label:first').html();
            if (boton7) {
                boton7 = false;
                boto = boto.replace("venta", "postventa");
            }
            else {
                boton7 = true;
                boto = boto.replace("postventa", "venta");
            }
            $(this).next('label:first').html(boto);
        });
        $("#Smarca3").change(function () {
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
        });
        $("#Smarca7").change(function () {
            var marc = $("#Smarca7").val();
            $('#Sagencia6').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia6').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        /*$("#Smarca8").change(function () {
            var marc = $("#Smarca8").val();
            $('#Sagencia7').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia7').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });*/
        $("#Smarca8").change(function () {
            var marc = $("#Smarca8").val();
            $('#Sagencia7').empty();
            if (!((marc == "TOTAL CARONE") || (marc == "TOTAL MARCAS"))) {
                $('#Sagencia7').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia7').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca19").change(function () {
            var marc = $("#Smarca19").val();
            $('#Sagencia16').empty();
            if (!((marc == "TOTAL CARONE") || (marc == "TOTAL MARCAS"))) {
                $('#Sagencia16').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia16').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca9").change(function () {
            var marc = $("#Smarca9").val();
            $('#Sagencia8').empty();
            /*if (marc != "TOTAL CARONE") {
                $('#Sagencia8').append($('<option>', {
                value: "TODAS",
                text: "TODAS"
                }));
            }*/
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia8').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca10").change(function () {
            var marc = $("#Smarca10").val();
            $('#Sagencia9').empty();
            $('#Smodelo').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia9').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
                for (i = 0; i < modelitos.length; i++) {
                    if (marc == modelitos[i][0]) {
                        if ($.trim(modelitos[i][1]) != "") {
                            $('#Smodelo').append($('<option>', {
                                value: modelitos[i][1],
                                text: modelitos[i][1]
                            }));
                        }
                    }
                }
            }
            else {
                for (i = 0; i < modelitos.length; i++) {
                    if ($.trim(modelitos[i][1]) != "") {
                        $('#Smodelo').append($('<option>', {
                            value: modelitos[i][1],
                            text: modelitos[i][1]
                        }));
                    }
                }
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia9').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }            
        });


        $("#Smarca13").change(function () {
            var marc = $("#Smarca13").val();
            $('#Sagencia12').empty();
            $('#Smodelo2').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia12').append($('<option>', {
                    value: "POR MARCA",
                    text: "POR MARCA"
                }));
                $('#Sagencia12').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
                for (i = 0; i < modelitos.length; i++) {
                    if (marc == modelitos[i][0]) {
                        if ($.trim(modelitos[i][1]) != "") {
                            $('#Smodelo2').append($('<option>', {
                                value: modelitos[i][1],
                                text: modelitos[i][1]
                            }));
                        }
                    }
                }
            }
            else {
                for (i = 0; i < modelitos.length; i++) {
                    if ($.trim(modelitos[i][1]) != "") {
                        $('#Smodelo2').append($('<option>', {
                            value: modelitos[i][1],
                            text: modelitos[i][1]
                        }));
                    }
                }
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia12').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });


        $("#Smarca11").change(function () {
            var marc = $("#Smarca11").val();
            $('#Sagencia10').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia10').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia10').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        $("#Smarca12").change(function () {
            var marc = $("#Smarca12").val();
            $('#Sagencia11').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia11').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia11').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });

        $("#Smarca17").change(function () {
            var marc = $("#Smarca17").val();
            $('#Sagencia14').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia14').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia14').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });


        $("#Smarca18").change(function () {
            var marc = $("#Smarca18").val();
            $('#Sagencia15').empty();
            if (marc != "TOTAL CARONE") {
                $('#Sagencia15').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia15').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });

        
        /*$("#Smarca18").change(function () {
            var marc = $("#Smarca18").val();
            $('#Sagencia15').empty();
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia15').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });*/

        $("#Smarca14").change(function () {
            var marc = $("#Smarca14").val();
            $('#Sagencia13').empty();
            if (!((marc == "TOTAL CARONE") || (marc == "TOTAL MARCAS"))) {
                $('#Sagencia13').append($('<option>', {
                    value: "TODAS",
                    text: "TODAS"
                }));
            }
            for (i = 0; i < marcas.length; i++) {
                if (marc == marcas[i][0]) {
                    $('#Sagencia13').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        });
        
        $("#Smarca15").change(function () {
            var marc = $("#Smarca15").val();
            var tipoenc = $("#Stipo").val();            
            $('#preguntas1').empty();
            $('#respuestas1').empty();            
            for (i = 0; i < preguntas1.length; i++) {
                if ((marc == preguntas1[i][0]) && (tipoenc == preguntas1[i][1])) {
                    $('#preguntas1').append($('<option>', {
                        value: preguntas1[i][2],
                        text: preguntas1[i][2]
                    }));
                }
            }

            var no_preg = $("#preguntas1").val();
            var claveresp = clave(marc, tipoenc, no_preg);

            for (i = 0; i < respuestas1.length; i++) {
                if (claveresp == respuestas1[i][0]) {
                    $('#respuestas1').append($('<option>', {
                        value: respuestas1[i][1],
                        text: respuestas1[i][1]
                    }));
                }
            }
        });

        $("#Stipo").change(function () {
            var marc = $("#Smarca15").val();
            var tipoenc = $("#Stipo").val();
            $('#preguntas1').empty();
            $('#respuestas1').empty();
            for (i = 0; i < preguntas1.length; i++) {
                if ((marc == preguntas1[i][0]) && (tipoenc == preguntas1[i][1])) {
                    $('#preguntas1').append($('<option>', {
                        value: preguntas1[i][2],
                        text: preguntas1[i][2]
                    }));
                }
            }


           



            var no_preg = $("#preguntas1").val();
            var claveresp = clave(marc, tipoenc, no_preg);

            for (i = 0; i < respuestas1.length; i++) {
                if (claveresp == respuestas1[i][0]) {
                    $('#respuestas1').append($('<option>', {
                        value: respuestas1[i][1],
                        text: respuestas1[i][1]
                    }));
                }
            }
        });

        $("#preguntas1").change(function () {
            var marc = $("#Smarca15").val();
            var tipoenc = $("#Stipo").val();
            var no_preg = $("#preguntas1").val();

            $('#respuestas1').empty();
            var claveresp = clave(marc, tipoenc, no_preg);

            for (i = 0; i < respuestas1.length; i++) {
                if (claveresp == respuestas1[i][0]) {
                    $('#respuestas1').append($('<option>', {
                        value: respuestas1[i][1],
                        text: respuestas1[i][1]
                    }));
                }
            }
        });
        

        $("#nada").attr("width", (((screen.width) * 86) / 100));
        $("#nada").attr("height", ((screen.height * 90) / 100));
        $("#pan1").width((((screen.width) * 14) / 100));
        $("#pan1").height((((screen.height) * 90) / 100));
        $("#ventana1").attr("width", (((screen.width) * 84) / 100));
        $("#ventana1").attr("height", ((screen.height * 87) / 100));
        $("#ventana2").attr("width", (((screen.width) * 84) / 100));
        $("#ventana2").attr("height", ((screen.height * 87) / 100));
        $("#ventana3").attr("width", (((screen.width) * 84) / 100));
        $("#ventana3").attr("height", ((screen.height * 87) / 100));
        $("#ventana4").attr("width", (((screen.width) * 84) / 100));
        $("#ventana4").attr("height", ((screen.height * 87) / 100));
        $("#ventana5").attr("width", (((screen.width) * 84) / 100));
        $("#ventana5").attr("height", ((screen.height * 87) / 100));
        $("#ventana6").attr("width", (((screen.width) * 84) / 100));
        $("#ventana6").attr("height", ((screen.height * 87) / 100));
        ///$("#ventana7").attr("width", (((screen.width) * 80) / 100));
        ///$("#ventana7").attr("height", ((screen.height * 75) / 100));
        $("#accordion").accordion({
            heightStyle: "content",
            collapsible: true
        });
        $("#accordion2").accordion({
            heightStyle: "content",
            collapsible: true
        });
        $("#accordion").on("accordionactivate", function (event, ui) {
            switch ($("#accordion").accordion("option", "active")) {
                case 0: $("#secc").val("uno"); break;
                case 1: $("#secc").val("dos"); break;
                case 2: $("#secc").val("tres"); break;
                case 3: $("#secc").val("cuatro"); break;
                case 4: $("#secc").val("cinco"); break;
                case 5: $("#secc").val("seis"); break;
                case 6: $("#secc").val("siete"); break;
                case 7: $("#secc").val("ocho"); break;
                case 8: $("#secc").val("nueve"); break;
                case 9: $("#secc").val("diez"); break;
                case 10: $("#secc").val("once"); break;
                case 11: $("#secc").val("doce"); break;
                case 12: $("#secc").val("trece"); break;
                case 13: $("#secc").val("catorce"); break;
            }
        });
        $("#tabs").tabs();        
        $("#tabs").hide();
        $("#secc").val("uno");
        $("input[type=radio]").checkboxradio({
            icon: false,
        });
        
        iniciar();
        //$('input:radio[name=depto]:nth(0)').attr('checked', true);
        ///$('input:radio[name=depto]')[1].checked = true;
    }

    function iniciar() {
        var marc;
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
        marc = $("#Smarca6").val();
        $('#Sagencia5').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia5').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca7").val();
        $('#Sagencia6').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia6').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca8").val();
        $('#Sagencia7').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia7').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca9").val();
        $('#Sagencia8').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia8').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        marc = $("#Smarca10").val();
        $('#Sagencia9').empty();        
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia9').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }            
        }
        for (i = 0; i < modelitos.length; i++) {
            if ($.trim(modelitos[i][1]) != "") {
                $('#Smodelo').append($('<option>', {
                    value: modelitos[i][1],
                    text: modelitos[i][1]
                }));
            }
        }

        marc = $("#Smarca13").val();
        $('#Sagencia12').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia12').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        for (i = 0; i < modelitos.length; i++) {
            if ($.trim(modelitos[i][1]) != "") {
                $('#Smodelo2').append($('<option>', {
                    value: modelitos[i][1],
                    text: modelitos[i][1]
                }));
            }
        }


        marc = $("#Smarca11").val();
        $('#Sagencia10').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia10').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }

        marc = $("#Smarca12").val();
        $('#Sagencia11').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia11').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }

        marc = $("#Smarca19").val();
        $('#Sagencia16').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia16').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }

        marc = $("#Smarca18").val();
        $('#Sagencia15').empty();
        if (marc != "TOTAL CARONE") {
            $('#Sagencia15').append($('<option>', {
                value: "TODAS",
                text: "TODAS"
            }));
        }
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                $('#Sagencia15').append($('<option>', {
                    value: marcas[i][1],
                    text: marcas[i][1]
                }));
            }
        }
        
        var variable1 = $("#Smarca15").val();
        var variable2= $("#Stipo").val();
        $('#preguntas1').empty();
        $('#respuestas1').empty();
        for (i = 0; i < preguntas1.length; i++) {
            if ((variable1 == preguntas1[i][0]) && (variable2 == preguntas1[i][1])) {
                $('#preguntas1').append($('<option>', {
                    value: preguntas1[i][2],
                    text: preguntas1[i][2]
                }));
            }
        }

        var variable3 = $("#preguntas1").val();
        var variable4 = clave(variable1, variable2, variable3);

        for (i = 0; i < respuestas1.length; i++) {
            if (variable4 == respuestas1[i][0]) {
                $('#respuestas1').append($('<option>', {
                    value: respuestas1[i][1],
                    text: respuestas1[i][1]
                }));
            }
        }


    }

    function clave(marca, tipo, pregunta) {
        var j;
        for (j = 0; j < preguntas1.length; j++) {
            if ((marca == preguntas1[j][0]) && (tipo == preguntas1[j][1]) && (pregunta == preguntas1[j][2])) {
                return preguntas1[j][3];
            }
        }
    }

    function clave2(marca, tipo, pregunta) {
        var j;
        for (j = 0; j < preguntas1.length; j++) {
            if ((marca == preguntas1[j][0]) && (tipo == preguntas1[j][1]) && (pregunta == preguntas1[j][2])) {
                return preguntas1[j][4];
            }
        }
    }

    function losbotones() {
        var boton, cad = "",str;
        boton = $(this).attr("id");
        switch (boton) {
            case "b1": $("#Sseries").append($("<option></option>").val($("#oper35").val() + "/" + $("#oper36").val()).html($("#oper35").val() + "/" + $("#oper36").val())); break;
            case "b2": $("#Sseries option:selected").remove(); break;
                //case "b3": $("#Sseries2").append($("<option></option>").val($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val()).html($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val())); break;
            case "b3": $("#Sseries2").append($("<option></option>").val($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val()).html($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val())); break;
            case "b4": $("#Sseries2 option:selected").remove(); break;
                //case "b5": $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "-" + $("#oper46").val()).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "-" + $("#oper46").val())); break;
                //case "b5": $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $("#oper51").val() + "/" + $("#oper52").val() + "/" + $("#oper53").val() + "/" + $("#oper54").val() + "/" + $("#oper55").val() + "/" + $("#oper56").val()).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $("#oper51").val() + "/" + $("#oper52").val() + "/" + $("#oper53").val() + "/" + $("#oper54").val() + "/" + $("#oper55").val() + "/" + $("#oper56").val())); break;
            case "b5": if (($.trim($("#datepicker21").val()) == "") || ($.trim($("#datepicker22").val()) == "")) { return; } $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val())).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val()))); break;
            case "b6": $("#Sseries3 option:selected").remove(); break;
            case "b7": $("#Sseries4").append($("<option></option>").val($("#oper49").val() + "/" + $("#oper50").val()).html($("#oper49").val() + "/" + $("#oper50").val())); break;
            case "b8": $("#Sseries4 option:selected").remove(); break;
            case "b9": $("#Sseries5").append($("<option></option>").val($("#Smarca13").val() + "/" + $.trim($("#Sagencia12").val()) + "/" + $.trim($("#Smodelo2").val())).html($("#Smarca13").val() + "/" + $("#Sagencia12").val() + "/" + $.trim($("#Smodelo2").val()))); break;
            case "b10": $("#Sseries5 option:selected").remove(); break;            
            case "b11": $("#Sseries6 option:selected").remove(); break;
            case "b12": if (($.trim($("#datepicker25").val()) == "") || ($.trim($("#datepicker26").val()) == "")) { return; } $("#Sseries6").append($("<option></option>").val($("#Smarca14").val() + "/" + $("#Sagencia13").val() + "/" + $.trim($("#datepicker25").val()) + "/" + $.trim($("#datepicker26").val())).html($("#Smarca14").val() + "/" + $("#Sagencia13").val() + "/" + $.trim($("#datepicker25").val()) + "/" + $.trim($("#datepicker26").val()))); break;
            case "b13": $("#Sseries7 option:selected").remove(); break;
            case "b14": $("#Sseries7").append($("<option></option>").val($("#ddl1").val() + "/" + $("#ddl1 option:selected").text()).html($("#ddl1").val() + "/" + $("#ddl1 option:selected").text())); break;
            //case "b15": $("#Sseries8").append($("<option></option>").val($("#oper53").val() + "/" + $("#oper54").val()).html($("#oper53").val() + "/" + $("#oper54").val())); break;
            //case "b16": $("#Sseries8 option:selected").remove(); break;
        }
    }

    function cambio2() {
        //uno
        var str, cadena;
        if (($.trim($("#datepicker1").val())=="")||($.trim($("#datepicker2").val())=="")) return;
        str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
        cadena = "?seccion=uno&rango=" + str.replace(/\//g, "!") + "&marcas=" + $("#marcs").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        //////////$("#ventana7").attr("src", "sat.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active",0);

        /***$("#tabs").tabs("option", "disabled", false);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);***/
    }

    function cambio3() {
        //dos
        //var cadena = "?seccion=dos&rango=" + $("#oper21").val() + "!" + $("#oper22").val() + "!" + $("#oper23").val() + "!" + $("#oper24").val() + "!" + $("#oper25").val() + "!" + $("#oper26").val() + "&marca=" + $("#Smarca2").val();
        var str, cadena;
        if (($.trim($("#datepicker3").val()) == "") || ($.trim($("#datepicker4").val()) == "")) return;
        str = $("#datepicker3").val() + "!" + $("#datepicker4").val();
        cadena = "?seccion=dos&rango=" + str.replace(/\//g, "!") + "&marca=" + $("#Smarca2").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio4() {
        //tres
        ////var cadena = "?seccion=tres&rango=" + $("#oper27").val() + "!" + $("#oper28").val() + "!" + $("#oper29").val() + "!" + $("#oper30").val() + "!" + $("#oper31").val() + "!" + $("#oper32").val() + "&peleadores=" + $("#Smarca3").val() + "!" + $("#Sagencia2").val() + "!" + $("#Smarca4").val() + "!" + $("#Sagencia3").val();
        var str, cadena;
        if (($.trim($("#datepicker5").val()) == "") || ($.trim($("#datepicker6").val()) == "")) return;
        str = $("#datepicker5").val() + "!" + $("#datepicker6").val();
        cadena = "?seccion=tres&rango=" + str.replace(/\//g, "!") + "&peleadores=" + $("#Smarca3").val() + "!" + $("#Sagencia2").val() + "!" + $("#Smarca4").val() + "!" + $("#Sagencia3").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [3]);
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
        cadena = "?seccion=cuatro&datos=" + $("#Smarca5").val() + "!" + $("#Sagencia4").val() + "!" + $("#oper33").val() + "!" + $("#oper34").val() + "&series=" + cad + "&boton=" + boton2 + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
        /*$("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4,5]);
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
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
        /*$("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4,5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);*/
    }

    function cambio7() {
        //seis
        //var cadena = "?seccion=seis&rango=" + $("#oper39").val() + "!" + $("#oper40").val() + "!" + $("#oper41").val() + "!" + $("#oper42").val() + "!" + $("#oper43").val() + "!" + $("#oper44").val();
        var str, cadena;
        if (($.trim($("#datepicker7").val()) == "") || ($.trim($("#datepicker8").val()) == "")) return;
        str = $("#datepicker7").val() + "!" + $("#datepicker8").val();
        cadena = "?seccion=seis&rango=" + str.replace(/\//g, "!") + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "barras.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "matrices.aspx" + cadena);
        //////$("#ventana7").attr("src", "sat.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [3]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio8() {
        //siete
        var str, cadena;        
        if (($.trim($("#datepicker9").val()) == "") || ($.trim($("#datepicker10").val()) == "")) return;
        str = $("#datepicker9").val() + "!" + $("#datepicker10").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "sistemas.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0,1, 2, 3,4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 5);
    }

    function cambio9() {
        //ocho
        var str, cadena;
        if (($.trim($("#datepicker11").val()) == "") || ($.trim($("#datepicker12").val()) == "")) return;
        str = $("#datepicker11").val() + "!" + $("#datepicker12").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&boton=" + boton + "&agencia=" + $("#Smarca7").val() + "!" + $("#Sagencia6").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "pie3d.aspx" + cadena);
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 3);
    }

    function cambio10() {
        //nueve
        var str, cadena;
        if (($.trim($("#datepicker13").val()) == "") || ($.trim($("#datepicker14").val()) == "")) return;
        str = $("#datepicker13").val() + "!" + $("#datepicker14").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "bitacora.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 5);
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
        cadena = "?seccion=once&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#Smarca9").val() + "!" + $("#Sagencia8").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "vendedores2.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 5);
    }

    function cambio13() {
        //doce
        var str, cadena;
        if (($.trim($("#datepicker17").val()) == "") || ($.trim($("#datepicker18").val()) == "")) return;
        str = $("#datepicker17").val() + "!" + $("#datepicker18").val();
        cadena = "?seccion=doce&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#Smarca10").val() + "!" + $("#Sagencia9").val() + "&depto=" + $('input:radio[name=depto]:checked').val() + "&modelo=" + $("#Smodelo").val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "modelos2.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio14() {
        //trece
        var str, cadena;
        if (($.trim($("#datepicker19").val()) == "") || ($.trim($("#datepicker20").val()) == "")) return;
        str = $("#datepicker19").val() + "!" + $("#datepicker20").val();
        cadena = "?seccion=trece&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#Smarca11").val() + "!" + $("#Sagencia10").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "acuenta.aspx" + cadena);
        $("#ventana3").attr("src", "tablas.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 1);
    }

    function cambio15() {
        //catorce
        var cadena, i, cad = "";

        for (i = 0; i < $("#Sseries4 option").size() ; i++) {
            cad += $("#Sseries4 option").eq(i).text() + "!";
        }

        if (cad == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cadena = "?seccion=catorce&datos=" + $("#Smarca12").val() + "!" + $("#Sagencia11").val() + "!" + $("#oper47").val() + "!" + $("#oper48").val() + "&series=" + cad + "&boton=" + boton4 + "&depto=" + $('input:radio[name=depto]:checked').val() + "&reporte=" + $("#Sreporte").val();
        $("#ventana1").attr("src", "grafica.aspx" + cadena);
        $("#ventana2").attr("src", "" );
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function cambio20() {
        //
        var str,cadena, i;

        if (($.trim($("#datepicker31").val()) == "") || ($.trim($("#datepicker32").val()) == "")) return;
        str = $("#datepicker31").val() + "!" + $("#datepicker32").val();

        cadena = "?seccion=veinte&rango=" + str.replace(/\//g, "!") + "&datos=" + $("#Smarca17").val() + "!" + $("#Sagencia14").val() + "&depto=" + $('input:radio[name=depto]:checked').val() + "&reporte=" + $("#Sreporte2").val();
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

    function cambio16() {
        //
        var str,cadena, i, cad = "";

        if (($.trim($("#datepicker23").val()) == "") || ($.trim($("#datepicker24").val()) == "")) return;
        str = $("#datepicker23").val() + "!" + $("#datepicker24").val();

        for (i = 0; i < $("#Sseries5 option").size() ; i++) {
            cad += $("#Sseries5 option").eq(i).text() + "!";
        }

        if (cad == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cadena = "?seccion=diezyseis&rango=" + str.replace(/\//g, "!") + "&series=" + cad + "&depto=" + $('input:radio[name=depto]:checked').val();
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

    function cambio17() {
        //diezyseis
        var cadena, i, cad = "",cad2="";

        for (i = 0; i < $("#Sseries6 option").size() ; i++) {
            cad += $("#Sseries6 option").eq(i).text() + "!";
        }

        if (cad == "") return;

        for (i = 0; i < $("#Sseries7 option").size() ; i++) {
            cad2 += $("#Sseries7 option").eq(i).text() + "!";            
        }

        if (cad2 == "") return;

        cad = cad.substr(0, (cad.length - 1));
        cad2 = cad2.substr(0, (cad2.length - 1));
        cadena = "?seccion=diezysiete&series=" + cad + "&boton=" + boton5 + "&depto=" + $('input:radio[name=depto]:checked').val() + "&fuentes=" + cad2;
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

    function cambio18() {
        //diezysiete
        var str, cadena;
        if (($.trim($("#datepicker27").val()) == "") || ($.trim($("#datepicker28").val()) == "")) return;
        str = $("#datepicker27").val() + "!" + $("#datepicker28").val();
        cadena = "?seccion=diezyocho&rango=" + str.replace(/\//g, "!") + "&datos=" + $("#Smarca15").val() + "!" + $("#Stipo").val() + "!" + $("#preguntas1").val() + "!" + $("#respuestas1").val() + "!" + clave2($("#Smarca15").val(), $("#Stipo").val(), $("#preguntas1").val()) + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 1);
    }

    function cambio19() {
        //diezyocho
        var str, cadena;
        if (($.trim($("#datepicker29").val()) == "") || ($.trim($("#datepicker30").val()) == "")) return;
        str = $("#datepicker29").val() + "!" + $("#datepicker30").val();
        //cadena = "?seccion=diezynueve&rango=" + str.replace(/\//g, "!") + "&datos=" + $("#Smarca15").val() + "!" + $("#Stipo").val() + "!" + $("#preguntas1").val() + "!" + $("#respuestas1").val() + "!" + clave2($("#Smarca15").val(), $("#Stipo").val(), $("#preguntas1").val()) + "&depto=" + $('input:radio[name=depto]:checked').val();
        cadena = "?seccion=diezynueve&rango=" + str.replace(/\//g, "!") + "&depto=" + $('input:radio[name=depto]:checked').val() + "&marca=" + $("#Smarca16").val() + "&boton6=" + boton6;
        $("#ventana1").attr("src", "arbol.aspx" + cadena);
        $("#ventana2").attr("src", "pie.aspx" + cadena);
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "lista_alarmas.aspx" + cadena);
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [3, 4,5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }


    function cambio21() {
        //ocho
        var str, cadena;
        if (($.trim($("#datepicker33").val()) == "") || ($.trim($("#datepicker34").val()) == "")) return;
        str = $("#datepicker33").val() + "!" + $("#datepicker34").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&boton=" + boton7 + "&agencia=" + $("#Smarca18").val() + "!" + $("#Sagencia15").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        //$("#ventana5").attr("src", "pie3d.aspx" + cadena);
        $("#ventana5").attr("src", "stat.aspx" + cadena);
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 3);
    }

    function cambio22() {
        //veinteyuno

        var cadena,cad,str,pedazo1,pedazo2;

        if (($.trim($("#datepicker35").val()) == "") || ($.trim($("#datepicker36").val()) == "")) { return; }

        pedazo1 = $("#datepicker35").val().split("/");
        pedazo2 = $("#datepicker36").val().split("/");

        if (!(pedazo1[1] == pedazo2[1])) {
            alert("Seleccionar Mismo Mes");
            return;
        }

        str = $("#datepicker35").val() + "!" + $("#datepicker36").val();
        cad = $("#Smarca19").val() + "!" + $("#Sagencia16").val() + "!" + str.replace(/\//g, "!");
        cadena = "?seccion=veinteyuno&data=" + cad + "&depto=" + $('input:radio[name=depto]:checked').val();

        $("#ventana1").attr("src", "tabla1.aspx" + cadena);
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }


    function cambio999(nommarca, nomagencia) {
        var cadena;

        cadena = "?marca=" + nommarca + "&agencia=" + nomagencia;
        $("#ventana1").attr("src", "encreporte.aspx" + cadena);
        $("#ventana2").attr("src", "encreporte2.aspx" + cadena);
        $("#tabs").tabs("option", "disabled", [ 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }




    function exportar() {
        var str, cadena="";        
        if ($("#secc").val() == "uno") {
            //cadena = "?seccion=uno&rango=" + $("#oper15").val() + "!" + $("#oper16").val() + "!" + $("#oper17").val() + "!" + $("#oper18").val() + "!" + $("#oper19").val() + "!" + $("#oper20").val() + "&marcas=" + $("#marcs").val();
            if (($.trim($("#datepicker1").val()) == "") || ($.trim($("#datepicker2").val()) == "")) return;
            str = $("#datepicker1").val() + "!" + $("#datepicker2").val();
            cadena = "?seccion=uno&rango=" + str.replace(/\//g, "!") + "&marcas=" + $("#marcs").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "dos") {
            //var cadena = "?seccion=dos&rango=" + $("#oper21").val() + "!" + $("#oper22").val() + "!" + $("#oper23").val() + "!" + $("#oper24").val() + "!" + $("#oper25").val() + "!" + $("#oper26").val() + "&marca=" + $("#Smarca2").val();
            if (($.trim($("#datepicker3").val()) == "") || ($.trim($("#datepicker4").val()) == "")) return;
            str = $("#datepicker3").val() + "!" + $("#datepicker4").val();
            cadena = "?seccion=dos&rango=" + str.replace(/\//g, "!") + "&marca=" + $("#Smarca2").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "tres") {
            //var cadena = "?seccion=tres&rango=" + $("#oper27").val() + "!" + $("#oper28").val() + "!" + $("#oper29").val() + "!" + $("#oper30").val() + "!" + $("#oper31").val() + "!" + $("#oper32").val() + "&peleadores=" + $("#Smarca3").val() + "!" + $("#Sagencia2").val() + "!" + $("#Smarca4").val() + "!" + $("#Sagencia3").val();
            if (($.trim($("#datepicker5").val()) == "") || ($.trim($("#datepicker6").val()) == "")) return;
            str = $("#datepicker5").val() + "!" + $("#datepicker6").val();
            cadena = "?seccion=tres&rango=" + str.replace(/\//g, "!") + "&peleadores=" + $("#Smarca3").val() + "!" + $("#Sagencia2").val() + "!" + $("#Smarca4").val() + "!" + $("#Sagencia3").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "seis") {
            var cadena = "?seccion=seis&rango=" + $("#oper39").val() + "!" + $("#oper40").val() + "!" + $("#oper41").val() + "!" + $("#oper42").val() + "!" + $("#oper43").val() + "!" + $("#oper44").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "once") {
            if (($.trim($("#datepicker15").val()) == "") || ($.trim($("#datepicker16").val()) == "")) return;
            str = $("#datepicker15").val() + "!" + $("#datepicker16").val();
            cadena = "?seccion=once&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#Smarca9").val() + "!" + $("#Sagencia8").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
        else if ($("#secc").val() == "trece") {
            var str, cadena;
            if (($.trim($("#datepicker19").val()) == "") || ($.trim($("#datepicker20").val()) == "")) return;
            str = $("#datepicker19").val() + "!" + $("#datepicker20").val();
            cadena = "?seccion=trece&rango=" + str.replace(/\//g, "!") + "&agencia=" + $("#Smarca11").val() + "!" + $("#Sagencia10").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        }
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
 
    <center>    
    <table id="latabla" width="100%" border="0" cellpadding="0" cellspacing="0">
    <tr valign="top">
    <td>
    <asp:Panel ID="pan1" runat="server" ScrollBars="Auto">        
        <fieldset>
    <legend>Sección: </legend>
    <center>
    <label for="nuevos">Nuevos</label>
    <input type="radio" name="depto" value="nuevos" id="nuevos" checked="checked" />&nbsp;&nbsp;&nbsp;
    <label for="seminuevos">Seminuevos</label>
    <input type="radio" name="depto" value="seminuevos" id="seminuevos" />           
    </center>
  </fieldset>
             
     

    <div id="accordion">
	<h3>Concentrado Por Marcas</h3>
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
    <h3>Desglose Por Marcas</h3>
	<div><center>
		<div class='bordo3'>
          <font color="#FFFFFF">Marca:</font><br/>
          <select id="Smarca2" class="skin"></select><br /><br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker3" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker4" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio3()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
      </center>
	</div>
    <h3>Agencia Vs Agencia</h3>
	<div><center>
        <div class='bordo4'>
          <font color="#FFFFFF">Marca:<br/>
          <select id="Smarca3" class="skin"></select><br />
          Agencia:<br/>
          <select id="Sagencia2" class="skin"></select><br /><br />
          Vs<br /><br />
          Marca:<br/>
          <select id="Smarca4" class="skin"></select><br />
          Agencia:</font><br/>
          <select id="Sagencia3" class="skin"></select><br /><hr />
          <br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker5" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker6" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio4()"; /></td>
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
        Marca:<br/>
        <select id="Smarca5"class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia4"class="skin"></select><br /><hr /><br />      
        (Días)<br />
        De:<select id="oper33" class="skin"></select>
        Hasta:<select id="oper34" class="skin"></select>
        <br /><hr /><br />
        Etiqueta Días:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="checkbox" id="check2" checked><label for="check2">Si</label><br /><hr/>    
        <br />
        Series:<br />            
        <select id="oper35"class="skin"></select>
        <select id="oper36" class="skin"></select>&nbsp;
              <img id="b1" width="15" height="15" alt="Agregar Serie" title="Agregar Serie" src="../img/add.png" class="boton" />&nbsp;
              <img id="b2" width="15" height="15" alt="Quitar Serie" title="Quitar Serie" src="../img/remove.png" class="boton" /><br />
              <select id="Sseries" size="5" style="width:150px"></select>
        </font><br /><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <center><input type="button" value="Enviar" onclick="cambio5()"; /></center><br />
    </div>
    </center>
    </div>
    <h3>Comparativos II</h3>
	<div>
    <center>
      <div class='bordo6'>
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca6" class="skin"></select><br />
          Agencia:<br/>
          <select id="Sagencia5" class="skin"></select><br />
          <table><tr>
          <td align="right">Semana:</td>
          <td><select id="oper37" class="skin"></select></td></tr><tr>
              <td align="right">Mes:</td>
              <td>
                  <select id="oper45" class="skin">
                  </select></td>
              <tr>
                  <td align="right">Año:</td>
                  <td>
                      <select id="oper38" class="skin">
                      </select></td>
              </tr>
              <tr>
                  <td align="right">Fechas:</td>
                  <td>
                      <input id="check" checked type="checkbox"><label for="check">Si</label></input></td>
              </tr>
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
    <h3>Total CarOne</h3>
	<div><center>
	  <div class='bordo1'>
          <br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker7" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker8" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio7()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>

    <h3>Reporte Para Sistemas</h3>
	<div><center>
	  <div class='bordo7'>
          <br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker9" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker10" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio8()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>

    <h3>Encuestas de Salida</h3>
	<div><center>
	  <div class='bordo8'>
          <br />
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca7" class="skin"></select><br />
          Agencia:<br/>
          </font>
          <select id="Sagencia6" class="skin"></select><br /><br />
          <hr />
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



         <h3>Stat de encuestas</h3>
	<div>
    <center>
      <div>
          <br />

          <div id="accordion2">

<h3><img width="30" src="../img/marcalogos/chevrolet.png" />CHEVROLET</h3>
<div>
    <input type="button" value="UNIVERSIDAD" onclick="cambio999('CHEVROLET', 'UNIVERSIDAD')"; />
    <input type="button" value="LAS TORRES" onclick="cambio999('CHEVROLET', 'LAS TORRES')"; />
    <input type="button" value="RUIZ CORTINES" onclick="cambio999('CHEVROLET', 'RUIZ CORTINES')"; />
    <input type="button" value="NOGALAR" onclick="cambio999('CHEVROLET', 'NOGALAR')"; />
    <input type="button" value="ALLENDE" onclick="cambio999('CHEVROLET', 'ALLENDE')"; />
    <input type="button" value="CONCORDIA" onclick="cambio999('CHEVROLET', 'CONCORDIA')"; />
    <input type="button" value="TLALPAN" onclick="cambio999('CHEVROLET', 'TLALPAN')"; />
    <input type="button" value="LAS BOMBAS" onclick="cambio999('CHEVROLET', 'LAS BOMBAS')"; />
    <input type="button" value="CADEREYTA" onclick="cambio999('CHEVROLET', 'CADEREYTA')"; />
    <input type="button" value="TRASLAVISTA" onclick="cambio999('CHEVROLET', 'TRASLAVISTA')"; />
    <input type="button" value="FIDEL VELAZQUEZ" onclick="cambio999('CHEVROLET', 'FIDEL VELAZQUEZ')"; />    
</div>
<h3><img width="30" src="../img/marcalogos/kia.png" />KIA</h3>
<div>
    <input type="button" value="GONZALITOS" onclick="cambio999('KIA','GONZALITOS')"; />
    <input type="button" value="LINDA VISTA" onclick="cambio999('KIA', 'LINDA VISTA')"; />
    <input type="button" value="REYNOSA" onclick="cambio999('KIA', 'REYNOSA')"; />
    <input type="button" value="LAREDO" onclick="cambio999('KIA', 'LAREDO')"; />
</div>
<h3><img width="30" src="../img/marcalogos/chrysler.png" />CHRYSLER</h3>
<div>
    <input type="button" value="P.ABASTOS" onclick="cambio999('CHRYSLER', 'P.ABASTOS')"; />
    <input type="button" value="CUMBRES" onclick="cambio999('CHRYSLER', 'CUMBRES')"; />
    <input type="button" value="SANTA LUCIA" onclick="cambio999('CHRYSLER', 'SANTA LUCIA')"; />
    <input type="button" value="CONTRY" onclick="cambio999('CHRYSLER', 'CONTRY')"; />
</div>
<h3><img width="30" src="../img/marcalogos/mitsubishi.png" />MITSUBISHI</h3>
<div>
    <input type="button" value="SANTA LUCIA" onclick="cambio999('MITSUBISHI', 'SANTA LUCIA')"; />
</div>
<h3><img width="30" src="../img/marcalogos/alfa_romeo.png" />ALFA ROMEO</h3>
<div>
<input type="button" value="CONTRY" onclick="cambio999('ALFA ROMEO', 'CONTRY')"; />
</div>
<h3><img width="30" src="../img/marcalogos/ford.png" />FORD</h3>
<div>
    <input type="button" value="VALLE" onclick="cambio999('FORD', 'VALLE')"; />
    <input type="button" value="VASCONCELOS" onclick="cambio999('FORD', 'VASCONCELOS')"; />
</div>
<h3><img width="30" src="../img/marcalogos/seat.png" />SEAT</h3>
<div>
    <input type="button" value="CONTRY" onclick="cambio999('SEAT', 'CONTRY')"; />
    <input type="button" value="LINDA VISTA" onclick="cambio999('SEAT', 'LINDA VISTA')"; />
    <input type="button" value="CONCORDIA" onclick="cambio999('SEAT', 'CONCORDIA')"; />
</div>
<h3><img width="30" src="../img/marcalogos/mercedes.png" />MERCEDES BENZ</h3>
<div>
    <input type="button" value="GONZALITOS" onclick="cambio999('MERCEDES BENZ', 'GONZALITOS')"; />
    <input type="button" value="VALLE" onclick="cambio999('MERCEDES BENZ', 'VALLE')"; />
</div>
<h3><img width="30" src="../img/marcalogos/nissan.png" />NISSAN</h3>
<div>
    <input type="button" value="SAN JERONIMO" onclick="cambio999('NISSAN', 'SAN JERONIMO')"; />
</div>
<h3><img width="30" src="../img/marcalogos/volkswagen.png" />VOLKSWAGEN</h3>
<div>
    <input type="button" value="GONZALITOS" onclick="cambio999('VOLKSWAGEN', 'GONZALITOS')"; />
    <input type="button" value="REYNOSA" onclick="cambio999('VOLKSWAGEN', 'REYNOSA')"; />
    <input type="button" value="LAREDO" onclick="cambio999('VOLKSWAGEN', 'LAREDO')"; />
</div>




<h3><img width="30" src="../img/marcalogos/mg.png" />MG</h3>
<div>
    <input type="button" value="LOMAS VERDES" onclick="cambio999('MG', 'LOMAS VERDES')"; />
    <input type="button" value="JURIQUILLA" onclick="cambio999('MG', 'JURIQUILLA')"; />
    <input type="button" value="VALLE" onclick="cambio999('MG', 'VALLE')"; />
    <input type="button" value="LINDA VISTA" onclick="cambio999('MG', 'LINDA VISTA')"; />
    <input type="button" value="LAS TORRES" onclick="cambio999('MG', 'LAS TORRES')"; />
</div>





</div>
<br />
      </div>
	</center>    
    </div>


    <h3>Reporte de Encuestas</h3>
	<div>
    <center>
      <div class='bordo17'>
          <font color="#FFFFFF">
        Marca:<br/>
        <select id="Smarca15" class="skin"></select><br />
        Tipo:<br/>
        <select id="Stipo" class="skin">
            <option selected>venta</option>
            <option>postventa</option>
        </select><br />
        Pregunta:<br/>
        <select id="preguntas1" class="skin"></select><br /> 
        Respuesta:<br/>
        <select id="respuestas1" class="skin"></select><br />
        <hr />
              <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker27" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker28" /></td>
              </tr>              
          </table><br />
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio18()"; /></center><br />
      </div>
	</center>    
    </div>

        <h3>Reporte de Alarmas</h3>
	<div>
    <center>
      <div class='bordo18'>
          <font color="#FFFFFF">
        Marca:<br/>
        <select id="Smarca16" class="skin"></select><br />
        <hr />
              <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker29" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker30" /></td>
              </tr>
                  <tr>
                  <td align="right"><font color="#FFFFFF">Encuestas De:</font></td>
                  <td><input type="checkbox" id="check6" checked><label for="check6">venta</label><br /><br /></td>
              </tr>              
          </table><br />
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio19()"; /></center><br />
      </div>
	</center>    
    </div>


        <h3>Stats de Alarmas</h3>
	<div><center>
	  <div class='bordo20'>
          <br />
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca18" class="skin"></select><br />
          Agencia:<br/>
          </font>
          <select id="Sagencia15" class="skin"></select><br /><br />
          <hr />
          <br />          
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">Encuestas De:</font></td>
                  <td><input type="checkbox" id="check7" checked><label for="check7">venta</label><br /><br /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker33" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker34" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio21()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
     </center>
	</div>


    <h3>Bitácora</h3>
	<div><center>
	  <div class='bordo9'>
      <br />
          <table>
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker13" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker14" /></td>
              </tr>
              <tr>
                  <td colspan="2" align="center"><br /><input type="button" value="Enviar" onclick="cambio10()"; /></td>
              </tr>
          </table>   
          <br />
      </div>
    </center></div>
        
   <h3>Comparativos III</h3>
	<div>
    <center>
      <div class='bordo10'>
          <font color="#FFFFFF">
        Marca:<br/>
        <select id="Smarca8" class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia7" class="skin"></select><br /><hr />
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
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca9" class="skin"></select><br />
          Agencia:<br/>
          </font>
          <select id="Sagencia8" class="skin"></select><br /><br />
          <hr />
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
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca10" class="skin"></select><br />
          Agencia:<br/>
          <select id="Sagencia9" class="skin"></select><br /><br />
          Modelo:<br/>
          </font>
          <select id="Smodelo" class="skin"></select><br /><br />
          <hr />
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

        <h3>Modelos 2</h3>
	<div><center>
	  <div class='bordo15'>
          
          <br />
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca13" class="skin"></select><br />
          Agencia:<br/>
          <select id="Sagencia12" class="skin"></select><br /><br />
          Modelo:<br/>          
          <select id="Smodelo2" class="skin"></select><br /><br />
          <hr />
          <br />
          <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker23" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker24" /></td>
              </tr>              
          </table><br />
        Series:&nbsp;&nbsp;&nbsp;&nbsp;
              <img id="b9" width="15" height="15" alt="Agregar Serie" title="Agregar Serie" src="../img/add.png" class="boton" />&nbsp;&nbsp;&nbsp;
              <img id="b10" width="15" height="15" alt="Quitar Serie" title="Quitar Serie" src="../img/remove.png" class="boton" /><br />
              <select id="Sseries5" size="5" style="width:240px;font-size:10px"></select>  
          <br /><br />
              <center><input type="button" value="Enviar" onclick="cambio16()"; /></center>
         </font>
      </div>
     </center>
	</div>
       
    <h3>Autos A Cuenta</h3>
	<div><center>
	  <div class='bordo13'>
          
          <br />
          <font color="#FFFFFF">
           Marca:<br/>
          <select id="Smarca11" class="skin"></select><br />
          Agencia:<br/>
          </font>
          <select id="Sagencia10" class="skin"></select><br /><br />
          <hr />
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


    <h3>Reportes</h3>
    <div>
    <div class='bordo14'>
        <font color="#FFFFFF">
        Reporte:<br/>
       <select id="Sreporte"class="skin"></select><br />
        Marca:<br/>
        <select id="Smarca12"class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia11" class="skin"></select><br /><hr /><br />      
        (Días)<br />
        De:<select id="oper47" class="skin"></select>
        Hasta:<select id="oper48" class="skin"></select>
        <br /><hr /><br />
        Etiqueta Días:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="checkbox" id="check4" checked /><label for="check4">Si</label><br /><hr/>    
        <br />
        Series:<br />            
        <select id="oper49"class="skin"></select>
        <select id="oper50" class="skin"></select>&nbsp;
              <img id="b7" width="15" height="15" alt="Agregar Serie" title="Agregar Serie" src="../img/add.png" class="boton" />&nbsp;
              <img id="b8" width="15" height="15" alt="Quitar Serie" title="Quitar Serie" src="../img/remove.png" class="boton" /><br />
              <select id="Sseries4" size="5" style="width:130px"></select>
        </font><br /><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <center><input type="button" value="Enviar" onclick="cambio15()"; /></center><br />
    </div>
   
    </div>


    <h3>Reportes 2</h3>
    <div>
    <div class='bordo19'>
        <font color="#FFFFFF">
        Reporte:<br/>
       <select id="Sreporte2"class="skin"></select><br />
        Marca:<br/>
        <select id="Smarca17"class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia14" class="skin"></select><br /><br /><hr /><br /> 
        <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker31" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker32" /></td>
              </tr>              
          </table>
        <hr />
        </font><br />
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <center><input type="button" value="Enviar" onclick="cambio20()"; /></center><br />
    </div>
   
    </div>


    <h3>Comparativos IV</h3>
	<div>
    <center>
      <div class='bordo16'>
          <font color="#FFFFFF">
        Marca:<br/>
        <select id="Smarca14" class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia13" class="skin"></select><br />        
        <hr />
              <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker25" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker26" /></td>
              </tr>              
          </table><br />
        Porcentajes:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input type="checkbox" id="check5" checked /><label for="check5">Si</label><br /><hr/>    
        <br />
        Series:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <img id="b11" width="15" height="15" alt="Quitar Periodo" title="Quitar Periodo" src="../img/remove.png" class="boton" />&nbsp;&nbsp;&nbsp;&nbsp;
        <img id="b12" width="15" height="15" alt="Agregar Periodo" title="Agregar Periodo" src="../img/add.png" class="boton" />
        <br />
        <select id="Sseries6" size="5" style="width:240px;font-size:10px"></select><br />
        <hr /><br />
        Fuentes:<br/>
        <asp:DropDownList ID="ddl1" runat="server" AutoPostBack="false"></asp:DropDownList>
        <img id="b13" width="15" height="15" alt="Quitar Periodo" title="Quitar Periodo" src="../img/remove.png" class="boton" />&nbsp;&nbsp;&nbsp;&nbsp;
        <img id="b14" width="15" height="15" alt="Agregar Periodo" title="Agregar Periodo" src="../img/add.png" class="boton" /><br />
        <select id="Sseries7" size="5" style="width:240px;font-size:10px"></select>
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio17()"; /></center><br />
      </div>
	</center>    
    </div>


        <h3>Comparativos V</h3>
	<div>
    <center>
      <div class='bordo21'>
          <font color="#FFFFFF">
        Marca:<br/>
        <select id="Smarca19" class="skin"></select><br />
        Agencia:<br/>
        <select id="Sagencia16" class="skin"></select><br /><hr />
              <table>              
              <tr>
                  <td align="right"><font color="#FFFFFF">De:</font></td><td><input type="text" id="datepicker35" /></td>
              </tr>
              <tr>
                  <td align="right"><font color="#FFFFFF">Hasta:</font></td><td><input type="text" id="datepicker36" /></td>
              </tr>              
          </table><hr/>    
        </font><br /><br />
        <center><input type="button" value="Enviar" onclick="cambio22()"; /></center><br />
      </div>
	</center>    
    </div>


        

       

        




        	
    </div>

    
     </asp:Panel>
     </td>
    <td id="nada">
    <div id="tabs">

    <ul>
    <li><a href="#tabs-1">Gráfica Lineas</a></li>
    <li><a href="#tabs-2">Gráfica Pastel</a></li>
    <li><a href="#tabs-3">Gráfica Barras</a></li>
    <li><a href="#tabs-4">Pastel 3D</a></li>
    <li><a href="#tabs-5">Matriz De Horarios</a></li>
    <li><a href="#tabs-6">Tablas</a></li>
    <!-- <li><a href="#tabs-7">Satisfacción Del Cliente</a></li> -->
    </ul>

    <div id="tabs-1"><iframe id="ventana1" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-2"><iframe id="ventana2" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-3"><iframe id="ventana4" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-4"><iframe id="ventana5" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-5"><iframe id="ventana6" src="" scrolling="no" frameborder="0"></iframe></div>
    <div id="tabs-6">
        <div id="caja1"><img id="boton1" class="botones" src="../img/export.png" border="0" width="30" alt="" /></div>
        <iframe id="ventana3" src="" scrolling="no" frameborder="0"></iframe>
    </div>
    <!-- <div id="tabs-7"><iframe id="ventana7" src="" scrolling="auto" frameborder="0"></iframe></div> -->
    </div>
    </td>
    </tr>
    </table>
    </center>
    </form>
</body>
</html>

