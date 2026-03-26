using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class matriz6 : System.Web.UI.Page
    {
        DataTable aux;
        int[] totales;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Instagram", "Google" };
        String lmar, lage, seccion, rango, marcas, marca, peleadores, valor, sql1, depto, tabla = "";
        String[] series, pedazos2, pedazos1;
        Boolean sindato, validar = false, filtro = false;
        String[] mont;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                    else if (depto.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";
                }

                if (seccion == "uno")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marcas = Request.QueryString["marcas"];
                        validar = true;
                        if (Request.QueryString["datos"] != null)
                        {
                            pedazos1 = Request.QueryString["datos"].Split('!');
                            lmar = pedazos1[0];
                            lage = pedazos1[1];
                            pedazos1 = null;
                            filtro = true;
                        }
                    }
                }
                else if (seccion == "dos")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        validar = true;
                    }
                }
                if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        validar = true;                        
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                    }
                }
            }
        }

        protected void pedazo1()
        {
            if (!validar) return;
            try
            {
                int i, j, k, total;
                String cad = "", serie = "";
                if (seccion == "uno")
                {
                    pedazos1 = rango.Split('!');
                    if (filtro) pedazos2 = lmar.Split('%');
                    else pedazos2 = marcas.Split('%');
                    series = new String[pedazos2.Length];
                    totales = new int[pedazos2.Length];

                    //if (filtro) sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                    //else sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                    if (filtro) sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                    else sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";

                    if (get_dato(sql1))
                    {
                        String ant,monton;
                        j = 0;
                        k = 0;
                        total = 0;
                        ant = aux.Rows[0][0].ToString();
                        monton = ant + ",";
                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (ant == aux.Rows[i][0].ToString())
                            {
                                if (j != 1) serie += "['" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")'," + int.Parse(aux.Rows[i][2].ToString()) + "],";
                                else serie += "{\n" +
                                  "  name: '" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")',\n" +
                                  "  y: " + int.Parse(aux.Rows[i][2].ToString()) + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[i][2].ToString());
                                j++;
                            }
                            else
                            {
                                monton += aux.Rows[i][0].ToString() + ",";
                                ant = aux.Rows[i][0].ToString();
                                series[k] = serie.Substring(0, (serie.Length - 1));
                                totales[k++] = total;
                                serie = "";
                                total = 0;
                                j = 0;
                                i--;
                            }
                        }

                        series[k] = serie.Substring(0, (serie.Length - 1));
                        monton = monton.Substring(0, (monton.Length - 1));
                        totales[k] = total;
                        mont = monton.Split(',');
                        //cadenas(pedazos2.Length);
                        cadenas(mont.Length);
                    }
                }
                else if (seccion == "dos")
                {
                    String ant, monton;
                    pedazos1 = rango.Split('!');

                    if (get_dato("select agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' group by agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by agencia,CAST(ltrim(substring(hora,0,3)) AS INT)"))
                    {
                        pedazos2 = val5(aux.Rows[0][0].ToString()).ToString().Split('%');
                        series = new String[pedazos2.Length];
                        totales = new int[pedazos2.Length];

                        j = 0;
                        k = 0;
                        total = 0;
                        ant = aux.Rows[0][0].ToString();
                        monton = ant + ",";

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (ant == aux.Rows[i][0].ToString())
                            {
                                if (j != 1) serie += "['" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")'," + int.Parse(aux.Rows[i][2].ToString()) + "],";
                                else serie += "{\n" +
                                  "  name: '" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")',\n" +
                                  "  y: " + int.Parse(aux.Rows[i][2].ToString()) + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[i][2].ToString());
                                j++;
                            }
                            else
                            {
                                monton += aux.Rows[i][0].ToString() + ",";
                                ant = aux.Rows[i][0].ToString();
                                series[k] = serie.Substring(0, (serie.Length - 1));
                                totales[k++] = total;
                                serie = "";
                                total = 0;
                                j = 0;
                                i--;
                            }
                        }

                        series[k] = serie.Substring(0, (serie.Length - 1));
                        totales[k] = total;
                        //cadenas(pedazos2.Length);
                        monton = monton.Substring(0, (monton.Length - 1));
                        mont = monton.Split(',');
                        cadenas(mont.Length);
                    }
                }
                else if (seccion == "tres")
                {
                    pedazos1 = rango.Split('!');
                    pedazos2 = peleadores.Split('!');
                    series = new String[2];
                    totales = new int[2];

                    sql1 = "select marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca IN ('" + pedazos2[0] + "','" + pedazos2[2] + "') and agencia IN ('" + pedazos2[1] + "','" + pedazos2[3] + "') group by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT)";
                    if (get_dato(sql1))
                    {
                        j = 0;
                        k = 0;
                        total = 0;
                        String ant = aux.Rows[0][0].ToString();
                        String ant2 = aux.Rows[0][1].ToString();
                        String lospeleadores = ant + " " + ant2;
                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if ((ant == aux.Rows[i][0].ToString()) && (ant2 == aux.Rows[i][1].ToString()))
                            {
                                if (j != 1) serie += "['" + eval2(int.Parse(aux.Rows[i][2].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][3].ToString()) + ")'," + int.Parse(aux.Rows[i][3].ToString()) + "],";
                                else serie += "{\n" +
                                  "  name: '" + eval2(int.Parse(aux.Rows[i][2].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][3].ToString()) + ")',\n" +
                                  "  y: " + int.Parse(aux.Rows[i][3].ToString()) + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[i][3].ToString());
                                j++;
                            }
                            else
                            {
                                ant = aux.Rows[i][0].ToString();
                                ant2 = aux.Rows[i][1].ToString();
                                lospeleadores += "!" + ant + " " + ant2;
                                series[k] = serie.Substring(0, (serie.Length - 1));
                                totales[k++] = total;
                                serie = "";
                                total = 0;
                                j = 0;
                                i--;
                            }
                        }

                        series[k] = serie.Substring(0, (serie.Length - 1));
                        totales[k] = total;
                        /*pedazos2[0] = pedazos2[0] + " " + pedazos2[1];
                        pedazos2[1] = pedazos2[2] + " " + pedazos2[3];*/
                        pedazos2 = lospeleadores.Split('!');
                        mont = lospeleadores.Split('!');
                        cadenas(2);
                    }
                }
                if (seccion == "seis")
                {
                    pedazos1 = rango.Split('!');
                    pedazos2 = new String[1];
                    pedazos2[0] = "CARONE";
                    series = new String[pedazos2.Length];
                    totales = new int[pedazos2.Length];

                    sql1 = "select CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by CAST(ltrim(substring(hora,0,3)) AS INT) order by CAST(ltrim(substring(hora,0,3)) AS INT)";

                    if (get_dato(sql1))
                    {
                        j = 0;
                        k = 0;
                        total = 0;
                        
                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (j != 1) serie += "['" + eval2(int.Parse(aux.Rows[i][0].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][1].ToString()) + ")'," + int.Parse(aux.Rows[i][1].ToString()) + "],";
                            else serie += "{\n" +
                              "  name: '" + eval2(int.Parse(aux.Rows[i][0].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][1].ToString()) + ")',\n" +
                              "  y: " + int.Parse(aux.Rows[i][1].ToString()) + ",\n" +
                              "  sliced: true,\n" +
                              "  selected: true\n" +
                              "},";
                            total += int.Parse(aux.Rows[i][1].ToString());
                            j++;                            
                        }

                        series[k] = serie.Substring(0, (serie.Length - 1));
                        totales[k] = total;
                        mont = new String[1];
                        mont[0] = "CARONE";
                        cadenas(pedazos2.Length);
                    }
                }
                else if (seccion == "quince")
                {
                    String ant, monton;
                    pedazos1 = rango.Split('!');

                    if (get_dato("select agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and agencia <> 'TLALPAN' and agencia <> 'LAS BOMBAS' group by agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by agencia,CAST(ltrim(substring(hora,0,3)) AS INT)"))
                    {
                        pedazos2 = val5(aux.Rows[0][0].ToString()).ToString().Split('%');
                        series = new String[pedazos2.Length];
                        totales = new int[pedazos2.Length];

                        j = 0;
                        k = 0;
                        total = 0;
                        ant = aux.Rows[0][0].ToString();
                        monton = ant + ",";

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (ant == aux.Rows[i][0].ToString())
                            {
                                if (j != 1) serie += "['" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")'," + int.Parse(aux.Rows[i][2].ToString()) + "],";
                                else serie += "{\n" +
                                  "  name: '" + eval2(int.Parse(aux.Rows[i][1].ToString())) + ":00 Hrs. (" + int.Parse(aux.Rows[i][2].ToString()) + ")',\n" +
                                  "  y: " + int.Parse(aux.Rows[i][2].ToString()) + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[i][2].ToString());
                                j++;
                            }
                            else
                            {
                                monton += aux.Rows[i][0].ToString() + ",";
                                ant = aux.Rows[i][0].ToString();
                                series[k] = serie.Substring(0, (serie.Length - 1));
                                totales[k++] = total;
                                serie = "";
                                total = 0;
                                j = 0;
                                i--;
                            }
                        }

                        series[k] = serie.Substring(0, (serie.Length - 1));
                        totales[k] = total;
                        //cadenas(pedazos2.Length);
                        cadenas(monton.Length);
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void cadenas(int j)
        {
            StringBuilder js = new StringBuilder();
            String cad = "", cad1 = "", head = "", adecuar;
            int k;

            for (k = 0; k < j; k++)
            {
                cad += "<div id='container" + k + "' style='min-width: 760px; height: 550px; max-width: 850px; margin: 0 auto'></div><br/><br/>\n\n";

                if (filtro) adecuar = "            text: '" + mont[k] + " " + lage + " (" + totales[k].ToString() + ")',\n";
                else adecuar = "            text: '" + mont[k] + " (" + totales[k].ToString() + ")',\n";

                head = "$(function () {\n" +
    "    Highcharts.getOptions().colors = Highcharts.map(Highcharts.getOptions().colors, function (color) {\n " +
    "        return {\n" +
    "            radialGradient: { cx: 0.5, cy: 0.3, r: 0.7 },\n" +
    "            stops: [\n" +
    "                [0, color],\n" +
    "                [1, Highcharts.Color(color).brighten(-0.3).get('rgb')] // darken\n" +
    "            ]\n" +
    "        };\n" +
    "    });\n";

                cad1 += "    $('#container" + k + "').highcharts({\n" +
    "        chart: {\n" +
    "            plotBackgroundColor: null,\n" +
    "            plotBorderWidth: null,\n" +
    "            plotShadow: false\n" +
    "        },\n" +
    "        title: {\n" +


    adecuar +


    "            style: {\n" +
    "                     color: '#000000',\n" +
    "                     fontWeight: 'bold'\n" +
    "            }\n" +
    "        },\n" +
    "        tooltip: {\n" +
    "            pointFormat: '{series.name}: <b>{point.percentage:.2f}%</b>'\n" +
    "        },\n" +
    "        plotOptions: {\n" +
    "            pie: {\n" +
    "                allowPointSelect: true,\n" +
    "                cursor: 'pointer',\n" +
    "                dataLabels: {\n" +
    "                    enabled: true,\n" +
    "                    format: '<b>{point.name}</b>: {point.percentage:.2f} %',\n" +
    "                    style: {\n" +
    "                        color: (Highcharts.theme && Highcharts.theme.contrastTextColor) || 'Black'\n" +
    "                    },\n" +
    "                    connectorColor: 'Black'\n" +
    "                }\n" +
    "            }\n" +
    "        },\n" +
    "        series: [{\n" +
    "            type: 'pie',\n" +
    "            name: '',\n" +
    "            data: [\n" + series[k] +
    "            ]\n" +
    "            }]\n" +

    "        });\n";
            }

            pan1.Controls.Add(new LiteralControl(cad + "<br/><br/><br/><br/><br/><br/><br/><br/><br/>"));
            js.Append("\n<script>\n" + head + cad1 + "     });\n</script>\n\n");
            Response.Write(js);
        }

        private void cadenas2(int j)
        {
            StringBuilder js = new StringBuilder();
            String cad = "", cad1 = "", head = "";
            int k, l = 0;

            for (k = 0; k < j; k++)
            {
                cad += "<div id='container" + k + "' style='min-width: 760px; height: 550px; max-width: 850px; margin: 0 auto'></div><br/><br/>\n\n";


                head = "$(function () {\n" +
    "    Highcharts.getOptions().colors = Highcharts.map(Highcharts.getOptions().colors, function (color) {\n " +
    "        return {\n" +
    "            radialGradient: { cx: 0.5, cy: 0.3, r: 0.7 },\n" +
    "            stops: [\n" +
    "                [0, color],\n" +
    "                [1, Highcharts.Color(color).brighten(-0.3).get('rgb')] // darken\n" +
    "            ]\n" +
    "        };\n" +
    "    });\n";

                cad1 += "    $('#container" + k + "').highcharts({\n" +
    "        chart: {\n" +
    "            plotBackgroundColor: null,\n" +
    "            plotBorderWidth: null,\n" +
    "            plotShadow: false\n" +
    "        },\n" +
    "        title: {\n" +
    "            text: '" + pedazos2[l] + " " + pedazos2[l + 1] + " (" + totales[k].ToString() + ")',\n" +
    "            style: {\n" +
    "                     color: '#000000',\n" +
    "                     fontWeight: 'bold'\n" +
    "            }\n" +
    "        },\n" +
    "        tooltip: {\n" +
    "            pointFormat: '{series.name}: <b>{point.percentage:.2f}%</b>'\n" +
    "        },\n" +
    "        plotOptions: {\n" +
    "            pie: {\n" +
    "                allowPointSelect: true,\n" +
    "                cursor: 'pointer',\n" +
    "                dataLabels: {\n" +
    "                    enabled: true,\n" +
    "                    format: '<b>{point.name}</b>: {point.percentage:.2f} %',\n" +
    "                    style: {\n" +
    "                        color: (Highcharts.theme && Highcharts.theme.contrastTextColor) || 'Black'\n" +
    "                    },\n" +
    "                    connectorColor: 'Black'\n" +
    "                }\n" +
    "            }\n" +
    "        },\n" +
    "        series: [{\n" +
    "            type: 'pie',\n" +
    "            name: '',\n" +
    "            data: [\n" + series[k] +
    "            ]\n" +
    "            }]\n" +

    "        });\n";

                l += 2;

            }

            pan1.Controls.Add(new LiteralControl(cad + "<br/><br/><br/><br/><br/><br/><br/><br/><br/>"));
            js.Append("\n<script>\n" + head + cad1 + "     });\n</script>\n\n");
            Response.Write(js);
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

        private String eval2(int hora)
        {
            if (hora < 10) return "0" + hora.ToString();
            else return hora.ToString();
        }

        /*private String val1(String mes)
        {
            int i;
            for (i = 1; i < 13; i++)
            {
                if (meses[i] == mes)
                {
                    if (i < 10) return "0" + i.ToString();
                    else return i.ToString();
                }
            }

            return "";
        }*/

        private String val5(String agencia)
        {
            int i;
            String cad = agencia + "%";

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (agencia != aux.Rows[i][0].ToString())
                {
                    cad += aux.Rows[i][0].ToString() + "%";
                    agencia = aux.Rows[i][0].ToString();
                }
            }

            cad = cad.Substring(0, (cad.Length - 1));
            return cad;
        }








        
    }
}