using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class ventana2 : System.Web.UI.Page
    {
        String anterior, sql, tipo, subtit, xtitle, valor, pedacitos = "", series = "", losids = "", tamanio, tit, arreglo, asesor_var;
        String[] pedazos1, pedazos2, pedazos3;
        DataTable aux, aux1;
        Boolean sindato, cambio;
        int var_total = 0, counter = 0, grantotal = 0, max = 0, elminimo = 0,nodias;
        int[] totales, max1, min1;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String[] color = { "#898308", "#566b28", "#FF4A0D", "#7059B0", "#61728e", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };

        
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["pregunta"] != null) || (Request.QueryString["pregunta"] != "") || (Request.QueryString["titulo"] != null) || (Request.QueryString["titulo"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["tipopreg"] != null) || (Request.QueryString["tipopreg"] != "") || (Request.QueryString["cond"] != null) || (Request.QueryString["cond"] != ""))
            {
                //Response.Write(Request.QueryString["pregunta"] + "   " + Request.QueryString["titulo"] + "   " + Request.QueryString["boton"] + "   " + Request.QueryString["datos"] + "   " + Request.QueryString["tipopreg"]);
                //datos1.Value = Request.QueryString["pregunta"] + "!" + Request.QueryString["titulo"] + "!" + Request.QueryString["boton"] + "!" + Request.QueryString["tipopreg"];
                //datos.Value = Request.QueryString["datos"];

                String pregunta = Request.QueryString["pregunta"];
                losdatos.Value = Request.QueryString["datos"];
                asesor.Value = Request.QueryString["asesor"].ToString();
                pedazos2 = losdatos.Value.Split('!');
                marca.Value = pedazos2[0];
                agencia.Value = pedazos2[1];
                quien.Value = pedazos2[2];
                fech1.Value = pedazos2[3];
                fech2.Value = pedazos2[4];

                //titulo.Text = pregunta + ".- " + Request.QueryString["titulo"];
                lapregunta.Value = pregunta + ".- " + Request.QueryString["titulo"];
                boton.Value = Request.QueryString["boton"];
                tipopreg.Value = Request.QueryString["tipopreg"];
                question.Value = pregunta;
                tit = lapregunta.Value;
                cond.Value = Request.QueryString["cond"];
            }
        }

        protected void pedazo1()
        {
            String dia1, dia2, mes1, mes2, anio1, anio2, actual, monton, input, mes_act, mientras, adecuar;
            DateTime fecha_ini;
            Boolean vuelta, entro;
            int i, j, zo, no_meses = 0, mesini, anioini, vant;
            float porcent;
            //pedazos1 = var_series.Split('!');
            arreglo = "var porcentajes = [\n";
            max1 = new int[1];

            for (i = 0; i < 1; i++)
            {
                vuelta = true;
                entro = false;
                pedazos1 = fech1.Value.Split('/');
                dia1 = pedazos1[0];
                mes1 = pedazos1[1];
                mesini = int.Parse(mes1);
                anio1 = pedazos1[2];
                anioini = int.Parse(anio1);
                pedazos1 = fech2.Value.Split('/');
                dia2 = pedazos1[0];
                mes2 = pedazos1[1];
                anio2 = pedazos1[2];
                vant = -1;

                if (i == 0) subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;

                input = anio1 + "-" + mes1 + "-" + dia1;
                if (DateTime.TryParse(input, out fecha_ini))
                {
                    while (vuelta)
                    {
                        xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                        no_meses++;
                        fecha_ini = fecha_ini.AddMonths(1);
                        mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                        if (mes_act == mes2 + "/" + anio2)
                        {
                            xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                            no_meses++;
                            vuelta = false;
                        }
                    }
                }
                else
                {
                    Response.Write("No se pudo convertir fecha...");
                    return;
                }

                mientras = xtitle.Substring(0, (xtitle.Length - 1));
                pedazos3 = mientras.Split(',');

                if (asesor.Value == "") asesor_var = "";
                else asesor_var = "and asesor='" + asesor.Value + "' ";

                if (agencia.Value == "TODAS") sql = "select * from Talarmas with (nolock) where marca='" + marca.Value + "' and tipoenc='" + quien.Value + "' " + asesor_var + "and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fech1.Value + "', 103) and CONVERT(SmallDateTime, '" + fech2.Value + "', 103) order by CONVERT(SmallDateTime, fecha, 103)";
                else sql = "select * from Talarmas with (nolock) where marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + quien.Value + "' " + asesor_var + "and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fech1.Value + "', 103) and CONVERT(SmallDateTime, '" + fech2.Value + "', 103) order by CONVERT(SmallDateTime, fecha, 103)";
                entro = true;
                sindato = false;

                if (get_dato(sql))
                {
                    int pregunta_abuscar = int.Parse(question.Value);

                    for(i=0;i<aux.Rows.Count;i++)
                    {
                        pedazos1=Regex.Split(aux.Rows[i][7].ToString(), @"%&");
                        pedazos2=pedazos1[(pregunta_abuscar-1)].Split('+');

                        if(pedazos2[0]=="#FF0000")
                        {
                            losids+=aux.Rows[i][0].ToString() + ",";
                        }

                    }

                    if (losids.Length != 0)
                    {
                        losids = losids.Substring(0, (losids.Length - 1));

                        sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as alarmas from Talarmas with (nolock) where id in (" + losids + ") group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        if (get_dato(sql))
                        {
                            max = int.Parse(aux.Rows[0][2].ToString());
                            for (j = 0; j < no_meses; j++)
                            {
                                valor = val92(mesini.ToString(), anioini.ToString());
                                pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                if (int.Parse(valor) > max) max = int.Parse(valor);

                                if (vant <= 0) porcent = 0;
                                else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                else adecuar = porcent.ToString("0.##"); ;

                                vant = int.Parse(valor);

                                arreglo += "['" + marca.Value + "','" + agencia.Value + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";
                                var_total += int.Parse(valor);
                                mesini++;
                                if (mesini == 13)
                                {
                                    mesini = 1;
                                    anioini++;
                                }
                            }

                            if (pedacitos != "")
                            {
                                pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                if (entro) series += "{name: '" + agencia.Value + " (" + var_total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                else series += "{name: '" + marca.Value + " (" + var_total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";

                                grantotal += var_total;
                                var_total = 0;
                                pedacitos = "";
                                counter++;
                            }
                        }  //end get2

                        max1[0] = max;

                    }                    
                } //end get1
            } //end for


            if (series != "")
            {
                arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                arreglo += "\n];\n\n";
                series = series.Substring(0, (series.Length - 1));
                xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                max = max1[0];
                for (i = 0; i < 1; i++) if (max1[i] > max) max = max1[i];
                max += 10;
                tamanio = "14";
                pan1.Visible = true;
                tit += " (" + grantotal + ")";
                cadenas2();
            }

            
            
        }





        private void cadenas2()
        {
            StringBuilder js = new StringBuilder();
            int xi;
            String elboton, condicion = "";

            /*if (boton == "true")
            {
                if (seccion == "diezyseis") elboton = "return this.y + ' (' + hola2(this.series.name,this.x) + '%)';";
                else if (seccion == "diezysiete") elboton = "return this.y + ' (' + hola3(this.series.name,this.x) + '%)';";
                else elboton = "return this.y + ' (' + hola(this.series.name,this.x) + '%)';";
            }
            else elboton = "return this.y;";*/

            elboton = "return this.y;";

            condicion += "if (porcentajes[i][0] == marcaagencia) {" +
                         "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +
                         "}\n";

            /*for (xi = 0; xi < arreglodelasfuentes.Length; xi++)
            {
                condicion += "if (porcentajes[i][0] == '" + arreglodelasfuentes[xi] + " TOTAL CARONE') {" +
                             "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +                    
                             "}\n";
            }*/

            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart;\n" +
        "        $(document).ready(function () {\n" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
                /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + elminimo + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    "formatter: function() {" +
                                    elboton +
                                    "}," +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, .7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#202020',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold',\n" +
                                        "fontSize: '13px'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +

                    "function hola(marcaagencia, fecha){\n" +
                //"alert('hola= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    arreglo +
                    "for (i = 0; i < porcentajes.length; i++) {\n" +
                    "if (porcentajes[i][0] == 'TOTAL CARONE') {" +
                    "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TOTAL MARCAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TODAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else{" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    "function hola2(marcaagencia, fecha){\n" +
                ///"alert('hola2= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i,modelito,laagencia,agency;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    "modelito = marcaagencia.substring((marcaagencia.indexOf('/')+1));\n" +
                    "modelito = modelito.trim();\n" +
                    "marcaagencia = marcaagencia.substring(0,marcaagencia.indexOf('/'));\n" +
                    "laagencia = marcaagencia.substring(0,marcaagencia.indexOf('-'));\n" +
                    "agency = marcaagencia.substring((marcaagencia.indexOf('-')+1));\n" +
                    arreglo +
                //"alert(marcaagencia + ' --  ' + modelito);\n" +   
                    "for (i = 0; i < porcentajes2.length; i++) {\n" +
                /////"alert(porcentajes2[i][0] + ' --  ' + porcentajes2[i][3] + '___' + modelito);\n" +   
                    "if ((porcentajes2[i][0] == 'TOTAL CARONE')&&(porcentajes2[i][3] == modelito)) {" +
                    "if (porcentajes2[i][2] == fecha) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else if (porcentajes2[i][1] == 'POR MARCA') {" +
                    "if ((porcentajes2[i][0]==marcaagencia)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else if (porcentajes2[i][0] == 'TODAS') {" +
                    "if ((porcentajes2[i][1]==marcaagencia)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else{" +
                //"alert('--' + laagencia + '--' + agency + '--' + modelito + '--' + fecha + '--');\n" + 
                    "if ((porcentajes2[i][1]==agency)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][0] == laagencia)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    "function hola3(marcaagencia, fecha){\n" +
                ///"alert('hola3= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    arreglo +
                    "for (i = 0; i < porcentajes.length; i++) {\n" +
                    condicion +
                    "else if (porcentajes[i][0] == 'TOTAL MARCAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TODAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else{" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    /*"function eval1(mes) {\n" +
                       "var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];\n" +
                       "var i;\n" +
                       "for (i = 0; i < 12; i++) {\n" +
                          "if (mes == meses[i]) {\n" +
                             "if (i < 10) return '0' + i;\n" +
                             "else return i;\n" +
                          "}\n" +
                       "}\n\n" +
                       "return 0;\n" +
                    "}\n" +*/
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }





        private String val92(String mes, String anio)
        {
            int z;
            //if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((mes == aux.Rows[z][0].ToString()) && (anio == aux.Rows[z][1].ToString())) return aux.Rows[z][2].ToString();
            }

            return "0";
        }

        private Boolean get_dato(String cad)
        {
            qfunciones5 obj = new qfunciones5();
            try
            {
                sindato = false;
                if (obj.show_sql(cad))
                {
                    aux = null;
                    aux = obj.dt;
                    obj.dt.Dispose();
                    obj = null;
                    return true;
                }
                else
                {
                    if (obj.error == "Sin Datos") sindato = true;
                    else Response.Write("<center>" + obj.error + "</center>");
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
                return false;
            }
        }







    }
}