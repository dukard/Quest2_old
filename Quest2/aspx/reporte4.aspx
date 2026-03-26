<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reporte4.aspx.cs" Inherits="Quest2.aspx.reporte4" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>    
    <link rel='stylesheet' type="text/css" href='../css/shell5.css' />
    <link rel="stylesheet" type="text/css" href='../css/jquery-ui4.css' />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui3.js"></script>    
<script type="text/javascript">
    var x, boton = true, boton2 = true, boton3 = true, boton4 = true;
    var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];
    <% guion(); %>
    x = $(document);
    x.ready(def_eventos);

    function def_eventos() {
        var i, cadi, anio = 2016, indexado;
        
        //llena marcas
        for (i = 0; i < combo.length; i++) {
            for (indexado = 12; indexado < 13; indexado++) {
                if (((indexado == 12)) && (i == 0)) {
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
        
        //dias
        for (i = 1; i < 32; i++) {
            if (i < 10) cadi = "0" + i;
            else cadi = i;
           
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
           
        }
        //meses
        for (i = 0; i < 12; i++) {
           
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
           
        }
        //anios
        for (i = 0; i < 5; i++) {
           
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
            $('#oper54').append($('<option>', {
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
        $("#check4").button();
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
        $("#nada").attr("width", (((screen.width) * 83) / 100));
        $("#nada").attr("height", ((screen.height * 78) / 100));
        $("#pan1").width((((screen.width) * 17) / 100));
        $("#pan1").height((((screen.height) * 78) / 100));
        $("#ventana1").attr("width", (((screen.width) * 80) / 100));
        $("#ventana1").attr("height", ((screen.height * 75) / 100));
        $("#ventana2").attr("width", (((screen.width) * 80) / 100));
        $("#ventana2").attr("height", ((screen.height * 75) / 100));
        $("#ventana3").attr("width", (((screen.width) * 80) / 100));
        $("#ventana3").attr("height", ((screen.height * 75) / 100));
        $("#ventana4").attr("width", (((screen.width) * 80) / 100));
        $("#ventana4").attr("height", ((screen.height * 75) / 100));
        $("#ventana5").attr("width", (((screen.width) * 80) / 100));
        $("#ventana5").attr("height", ((screen.height * 75) / 100));
        $("#ventana6").attr("width", (((screen.width) * 80) / 100));
        $("#ventana6").attr("height", ((screen.height * 75) / 100));
        ///$("#ventana7").attr("width", (((screen.width) * 80) / 100));
        ///$("#ventana7").attr("height", ((screen.height * 75) / 100));
        $("#accordion").accordion({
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
       
        marc = "CHEVROLET";
        $('#Sagencia4').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {                
                if(!((marcas[i][1]=="LAS BOMBAS")||(marcas[i][1]=="TLALPAN"))){
                    $('#Sagencia4').append($('<option>', {
                       value: marcas[i][1],
                       text: marcas[i][1]
                    }));
                }                                    
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia5').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia5').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia6').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia6').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia7').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia7').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia8').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia8').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia9').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia9').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
            }
        }
        marc = "CHEVROLET";
        $('#Sagencia10').empty();
        for (i = 0; i < marcas.length; i++) {
            if (marc == marcas[i][0]) {
                if (!((marcas[i][1] == "LAS BOMBAS") || (marcas[i][1] == "TLALPAN"))) {
                    $('#Sagencia10').append($('<option>', {
                        value: marcas[i][1],
                        text: marcas[i][1]
                    }));
                }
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
    }

    function losbotones() {
        var boton, cad = "", str;
        boton = $(this).attr("id");
        switch (boton) {
            case "b1": $("#Sseries").append($("<option></option>").val($("#oper35").val() + "/" + $("#oper36").val()).html($("#oper35").val() + "/" + $("#oper36").val())); break;
            case "b2": $("#Sseries option:selected").remove(); break;
                //case "b3": $("#Sseries2").append($("<option></option>").val($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val()).html($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper38").val() + "/" + $("#oper39").val())); break;
                ////case "b3": $("#Sseries2").append($("<option></option>").val($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val()).html($("#Smarca6").val() + "/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val())); break;
            case "b3": $("#Sseries2").append($("<option></option>").val("CHEVROLET/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val()).html("CHEVROLET/" + $("#Sagencia5").val() + "-" + $("#oper37").val() + "/" + $("#oper45").val() + "/" + $("#oper38").val())); break;
            case "b4": $("#Sseries2 option:selected").remove(); break;
                //case "b5": $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "-" + $("#oper46").val()).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "-" + $("#oper46").val())); break;
                //case "b5": $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $("#oper51").val() + "/" + $("#oper52").val() + "/" + $("#oper53").val() + "/" + $("#oper54").val() + "/" + $("#oper55").val() + "/" + $("#oper56").val()).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $("#oper51").val() + "/" + $("#oper52").val() + "/" + $("#oper53").val() + "/" + $("#oper54").val() + "/" + $("#oper55").val() + "/" + $("#oper56").val())); break;
                ///case "b5": if (($.trim($("#datepicker21").val()) == "") || ($.trim($("#datepicker22").val()) == "")) { return; } $("#Sseries3").append($("<option></option>").val($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val())).html($("#Smarca8").val() + "/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val()))); break;
            case "b5": if (($.trim($("#datepicker21").val()) == "") || ($.trim($("#datepicker22").val()) == "")) { return; } $("#Sseries3").append($("<option></option>").val("CHEVROLET/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val())).html("CHEVROLET/" + $("#Sagencia7").val() + "/" + $.trim($("#datepicker21").val()) + "/" + $.trim($("#datepicker22").val()))); break;
            case "b6": $("#Sseries3 option:selected").remove(); break;
            case "b7": $("#Sseries4").append($("<option></option>").val($("#oper49").val() + "/" + $("#oper50").val()).html($("#oper49").val() + "/" + $("#oper50").val())); break;
            case "b8": $("#Sseries4 option:selected").remove(); break;
        }
    }

    
    function cambio3() {
        //dos
        //var cadena = "?seccion=dos&rango=" + $("#oper21").val() + "!" + $("#oper22").val() + "!" + $("#oper23").val() + "!" + $("#oper24").val() + "!" + $("#oper25").val() + "!" + $("#oper26").val() + "&marca=" + $("#Smarca2").val();
        var str, cadena;
        if (($.trim($("#datepicker3").val()) == "") || ($.trim($("#datepicker4").val()) == "")) return;
        str = $("#datepicker3").val() + "!" + $("#datepicker4").val();
        cadena = "?seccion=quince&rango=" + str.replace(/\//g, "!") + "&marca=CHEVROLET&depto=" + $('input:radio[name=depto]:checked').val();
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
        cadena = "?seccion=cuatro&datos=CHEVROLET!" + $("#Sagencia4").val() + "!" + $("#oper33").val() + "!" + $("#oper34").val() + "&series=" + cad + "&boton=" + boton2 + "&depto=" + $('input:radio[name=depto]:checked').val();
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

    
    function cambio9() {
        //ocho
        var str, cadena;
        if (($.trim($("#datepicker11").val()) == "") || ($.trim($("#datepicker12").val()) == "")) return;
        str = $("#datepicker11").val() + "!" + $("#datepicker12").val();
        cadena = "?rango=" + str.replace(/\//g, "!") + "&boton=" + boton + "&agencia=CHEVROLET!" + $("#Sagencia6").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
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
        cadena = "?seccion=once&rango=" + str.replace(/\//g, "!") + "&agencia=CHEVROLET!" + $("#Sagencia8").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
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
        cadena = "?seccion=doce&rango=" + str.replace(/\//g, "!") + "&agencia=CHEVROLET!" + $("#Sagencia9").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
        $("#ventana1").attr("src", "");
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "modelos2.aspx" + cadena);
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [0, 1, 2, 3, 4]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 5);
    }

    function cambio14() {
        //trece
        var str, cadena;
        if (($.trim($("#datepicker19").val()) == "") || ($.trim($("#datepicker20").val()) == "")) return;
        str = $("#datepicker19").val() + "!" + $("#datepicker20").val();
        cadena = "?seccion=trece&rango=" + str.replace(/\//g, "!") + "&agencia=CHEVROLET!" + $("#Sagencia10").val() + "&depto=" + $('input:radio[name=depto]:checked').val();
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
        $("#ventana2").attr("src", "");
        $("#ventana3").attr("src", "");
        $("#ventana4").attr("src", "");
        $("#ventana5").attr("src", "");
        $("#ventana6").attr("src", "");
        $("#tabs").tabs("option", "disabled", [1, 2, 3, 4, 5]);
        $("#tabs").show();
        $("#tabs").tabs("option", "active", 0);
    }

    function exportar() {
        var str, cadena = "";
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
    <h3>Desglose Por Agencias</h3>
	<div><center>
		<div class='bordo3'>          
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
    <h3>Comparativos I</h3>
    <div><center>
    <div class='bordo5'>
        <font color="#FFFFFF">
        <br />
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
           <br />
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
  
    <h3>Encuestas de Salida</h3>
	<div><center>
	  <div class='bordo8'>
          <br />
          <font color="#FFFFFF">
           <br />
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
 
   <h3>Comparativos III</h3>
	<div>
    <center>
      <div class='bordo10'>
          <font color="#FFFFFF">
        <br />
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
          <br />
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
           <br />
          Agencia:<br/>
          </font>
          <select id="Sagencia9" class="skin"></select><br /><br />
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
       
    <h3>Autos A Cuenta</h3>
	<div><center>
	  <div class='bordo13'>
          
          <br />
          <font color="#FFFFFF">
           <br />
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

