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
    public partial class acuenta : System.Web.UI.Page
    {
        DataTable aux;
        int[] totales;
        String[] series, pedazos2, pedazos1;
        String sql1, lmar, lage, seccion, rango, marcas, marca, peleadores, depto, tabla = "";
        Boolean sindato, validar = false;
        ///String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "Ubicación", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S." };
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        Boolean filtro = false;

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

                if ((seccion == "trece"))
                {
                    if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        //Response.Write(Request.QueryString["rango"] + "      " + Request.QueryString["agencia"]);
                        pedazos1 = Request.QueryString["rango"].Split('!');
                        pedazos2 = Request.QueryString["agencia"].Split('!');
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
                int j, total;
                String cad = "", serie = "",sql2;
                if (seccion == "trece")
                {
                    pan2.Visible = true;
                    if (pedazos2[0] == "TOTAL CARONE")
                    {
                        sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by acuenta order by count(*) desc";
                        sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                    }
                    else if (pedazos2[1] == "TODAS")
                    {
                        sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by acuenta order by count(*) desc";
                        sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                    }
                    else
                    {
                        sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by acuenta order by count(*) desc";
                        sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                    }
                    series = new String[1];
                    totales = new int[1];
                    total = 0;
                    String anexo;
                    if (get_dato(sql1))
                    {
                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            cad = aux.Rows[j][1].ToString();
                            total += int.Parse(cad);
                            if (aux.Rows[j][0].ToString() == "") anexo = "";
                            else anexo = " Desean Dejar Su Auto<br/>A Cuenta";
                            if (j != 1) serie += "['" + aux.Rows[j][0].ToString() + anexo + " (" + cad + ")'," + cad + "],";
                            else serie += "{\n" +
                              "  name: '" + aux.Rows[j][0].ToString() + anexo + " (" + cad + ")',\n" +
                              "  y: " + cad + ",\n" +
                              "  sliced: true,\n" +
                              "  selected: true\n" +
                              "},";
                        }
                    }
                    
                    if (get_dato(sql2))
                    {
                        gv2.DataSource = aux;
                        gv2.DataBind();
                        aux.Dispose();
                    }

                    series[0] = serie.Substring(0, (serie.Length - 1));
                    totales[0] = total;
                    serie = "";
                    cadenas(1);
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
                cad += "<div id='container" + k + "' style='min-width: 310px; height: 400px; max-width: 600px; margin: 0 auto'></div><br/><br/>\n\n";

                if (filtro) adecuar = "            text: '" + pedazos2[k] + " " + lage + " (" + totales[k].ToString() + ")',\n";
                else adecuar = "            text: '" + pedazos2[k] + " (" + totales[k].ToString() + ")',\n";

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
    "                },\n" +


    "                events: {\n" +
    "                         click: function(event) {\n" +
    //"                            alert(this.name + ' ' + event.x + ' ' + event.y);\n" +
    "                            revelar();\n" +
    "                        }\n" +
    "                 }\n" +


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

            pan1.Controls.Add(new LiteralControl(cad + "<br/><br/><br/>"));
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

        protected void data_enlace2(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int i;
                Panel div;
                String ids;

                if (e.Row.DataItemIndex > -1)
                {
                    ids = e.Row.Cells[0].Text.ToString();

                    for (i = 0; i < e.Row.Cells.Count; i++)
                    {
                        div = new Panel();
                        div.ID = "nek" + i + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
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





 
    }
}