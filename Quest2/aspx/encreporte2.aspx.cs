using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class encreporte2 : System.Web.UI.Page
    {
        DataTable aux;
        DataTable[] tablas;
        DataRow[] tfila;
        Boolean sindato;
        String sql1, lamarca, laagencia, pedacitos = "", series = "", xtitle = "", tamanio, tit, subtit;
        wfunciones1 obj6 = new wfunciones1();
        String[] color = { "#898308", "#566b28", "#FF4A0D", "#7059B0", "#61728e", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };
        int counter = 0, max, total = 0;
        int[] max1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != ""))
            {
                lamarca = Request.QueryString["marca"];
                laagencia = Request.QueryString["agencia"];
                lmarca.Value = lamarca;
                lagencia.Value = laagencia;

                //Response.Write(lamarca + "<br/>" +laagencia );

            }
        }


        ////protected void pedazo1(object sender, EventArgs e)
        protected void pedazo1()
        {
            int i, j;

            //pan2.Visible = true;
            tablas = new DataTable[2];
            tablas[0] = new DataTable();
            tablas[0].Clear();
            tablas[0].Columns.Add("MES", typeof(string));
            tablas[0].Columns.Add("ANIO", typeof(string));
            tablas[0].Columns.Add("TOTALFACTURADAS/POSTVENTA", typeof(string));
            tablas[0].Columns.Add("TOTALENCUESTADAS/POSTVENTA", typeof(string));
            tablas[0].Columns.Add("TOTALALARMADAS/POSTVENTA", typeof(string));

            //ORDENES FACTURADAS POSTVENTA   columna 2
            if (obj6.conexion10("postventa", lmarca.Value, lagencia.Value, DateTime.Now.ToString("yyyy").ToString() + "0101", DateTime.Now.ToString("yyyy").ToString() + "1231", "", DateTime.Now.ToString("yyyy").ToString()))
            {
                if (obj6.dt.Rows.Count < 1)
                {
                    tfila = new DataRow[13];
                    for (i = 1; i < 13; i++)
                    {
                        tfila[i] = tablas[0].NewRow();
                        tfila[i]["MES"] = i.ToString();
                        tfila[i]["ANIO"] = DateTime.Now.ToString("yyyy").ToString();
                        tfila[i]["TOTALFACTURADAS/POSTVENTA"] = "0";
                    }
                }
                else
                {
                    tfila = new DataRow[13];
                    for (i = 1; i < 13; i++)
                    {
                        tfila[i] = tablas[0].NewRow();
                        tfila[i]["MES"] = i.ToString();
                        tfila[i]["ANIO"] = DateTime.Now.ToString("yyyy").ToString();
                        tfila[i]["TOTALFACTURADAS/POSTVENTA"] = buscafacturadas(i.ToString());
                    }
                }
            }
            else
            {
                tfila = new DataRow[13];
                for (i = 1; i < 13; i++)
                {
                    tfila[i] = tablas[0].NewRow();
                    tfila[i]["MES"] = i.ToString();
                    tfila[i]["ANIO"] = DateTime.Now.ToString("yyyy").ToString();
                    tfila[i]["TOTALFACTURADAS/POSTVENTA"] = "0";
                }
            }

            //ENCUESTADAS POSTVENTAS   columna 3
            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + lmarca.Value + "' and agencia='" + lagencia.Value + "' and tipoenc='postventa' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) and CONVERT(SmallDateTime, '31/12/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

            if (get_dato(sql1))
            {
                for (i = 1; i < 13; i++)
                {
                    tfila[i]["TOTALENCUESTADAS/POSTVENTA"] = buscaencuestada(i.ToString());
                }
            }
            else
            {
                for (i = 1; i < 13; i++)
                {
                    tfila[i]["TOTALENCUESTADAS/POSTVENTA"] = "0";
                }
            }
            
            //ALARMADAS POSTVENTAS   columna 4
            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as alarmas from talarmas with (nolock) where marca='" + lmarca.Value + "' and agencia='" + lagencia.Value + "' and tipoenc='postventa' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) and CONVERT(SmallDateTime, '31/12/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

            if (get_dato(sql1))
            {
                for (i = 1; i < 13; i++)
                {
                    tfila[i]["TOTALALARMADAS/POSTVENTA"] = buscaencuestada(i.ToString());
                }
            }
            else
            {
                for (i = 1; i < 13; i++)
                {
                    tfila[i]["TOTALALARMADAS/POSTVENTA"] = "0";
                }
            }
                
            for (i = 1; i < 13; i++) tablas[0].Rows.Add(tfila[i]);

            //gv1.DataSource = tablas[0];
            //gv1.DataBind();
            string[] nomseries = new string[3] { "FACTURADAS", "ENCUESTADAS", "ALARMADAS" };
            max1 = new int[3];
            int columna = 2;
                
            for (j = 0; j < 3; j++)
            {
                max1[j] = int.Parse(tablas[0].Rows[0][columna].ToString());

                for (i = 0; i < 12; i++)
                {
                    if (int.Parse(tablas[0].Rows[i][2].ToString()) > max1[j]) max1[j] = int.Parse(tablas[0].Rows[i][columna].ToString());
                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + tablas[0].Rows[i][columna] + " },";
                    total += int.Parse(tablas[0].Rows[i][columna].ToString());
                }

                if (pedacitos != "")
                {
                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                    series += "{name: '" + nomseries[j] + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                    pedacitos = "";
                    counter++;
                    total = 0;
                }

                columna++;
           }

           if (series != "")
           {
               series = series.Substring(0, (series.Length - 1));
               xtitle += "'ENE','FEB','MAR','ABR','MAY','JUN','JUL','AGO','SEP','OCT','NOV','DIC'";
               max = max1[0];

               for (i = 0; i < max1.Length; i++)
               {
                   if (max1[i] > max) max = max1[i];
               }

               tit = lmarca.Value + " " + lagencia.Value;
               subtit = "POSTVENTA";
               max += 10;
               tamanio = "11";
               pan1.Visible = true;
               //tit += " (" + grantotal + ")";
               cadenas();
          }            
        }

        private string buscafacturadas(string mes)
        {
            int j;
            for (j = 0; j < obj6.dt.Rows.Count; j++)
            {
                if (mes.ToString() == obj6.dt.Rows[j][0].ToString())
                {
                    return obj6.dt.Rows[j][2].ToString();
                }
            }

            return "0";

        }

        private string buscaencuestada(string mes)
        {
            int j;
            for (j = 0; j < aux.Rows.Count; j++)
            {
                if (mes.ToString() == aux.Rows[j][0].ToString())
                {
                    return aux.Rows[j][2].ToString();
                }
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

        protected void data_enlace1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                //
            }
        }

        private void cadenas()
        {
            StringBuilder js = new StringBuilder();

            /* else
           {
               for (i = 0; i < (numero_dias - 1); i++) xtitle += "'" + val3(i + 1) + "',";
               xtitle += "'" + val3(i + 1) + "'";
           }  */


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
                            "min: " + (0) + ",\n" +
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
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, 0.7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#FFF',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }

        








    }
}