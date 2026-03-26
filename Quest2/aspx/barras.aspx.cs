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
    public partial class barras : System.Web.UI.Page
    {
        DataTable aux;
        String[] semana = { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" };
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String lmar, lage, sql1, seccion, rango, marcas, marca, tit, subtit, valor, Brands = "", pedacitos = "", series = "", lostotales = "", peleadores, lospeliadores, var1, var2, depto, tabla = "";
        Boolean sindato, validar = false, filtro = false;
        int diassemana = 7, max;
        int[] max1, totales;
        String[] pedazos1, pedazos2, pedazos3;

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
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "TOTALES POR DÍA Y MARCA";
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
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "TOTALES POR DÍA Y DESGLOSE DE MARCA";
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR COMPARACIÓN DE AGENCIAS Y FUENTES";
                    }
                }
                if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "TOTALES POR DÍA";                        
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "TOTALES POR DÍA Y DESGLOSE DE MARCA";
                    }
                }
            }

        }

        protected void pedazo1()
        {
            if (!validar) return;
            try
            {
                int i, j, total = 0,grantotal=0;

                if (seccion == "uno")
                {
                    pedazos1 = rango.Split('!');
                    if (filtro) pedazos2 = lmar.Split('%');
                    else pedazos2 = marcas.Split('%');
                    //max1 = new int[pedazos2.Length];

                    for (i = 0; i < pedazos2.Length; i++)
                    {
                        /*if (filtro) sql1 = "select count(*) as Prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";
                        else sql1 = "select count(*) as Prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[i] + "' group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";*/
                        if (filtro) sql1 = "select count(*) as Prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";
                        else sql1 = "select count(*) as Prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[i] + "' group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";
                        if (get_dato(sql1))
                        {
                            ///max1[i] = int.Parse(aux.Rows[0][0].ToString());
                            for (j = 0; j < aux.Rows.Count; j++)
                            {
                                //if (int.Parse(aux.Rows[j][0].ToString()) > max1[i]) max1[i] = int.Parse(aux.Rows[j][0].ToString());
                                total += int.Parse(aux.Rows[j][0].ToString());
                            }

                            if (filtro) Brands += "{\n" +
                                         "name: '" + pedazos2[i] + " " + lage + "',\n" +
                                         "y: " + total.ToString() + ",\n" +
                                         "drilldown: '" + pedazos2[i] + " " + lage + "'\n" +
                                       "},";
                            else Brands += "{\n" +
                                        "name: '" + pedazos2[i] + "',\n" +
                                        "y: " + total.ToString() + ",\n" +
                                        "drilldown: '" + pedazos2[i] + "'\n" +
                                      "},";
                            grantotal += total;
                            total = 0;

                            for (j = 0; j < diassemana; j++)
                            {
                                if (val2(semana[j])) pedacitos += "['" + semana[j] + "'," + valor + "],";
                                else pedacitos += "['" + semana[j] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            if (filtro) series += "{\n" +
                                            "name: '" + pedazos2[i] + " " + lage + "',\n" +
                                            "id: '" + pedazos2[i] + " " + lage + "',\n" +
                                            "data: [" + pedacitos + "]" +
                                          "},";
                            else series += "{\n" +
                                           "name: '" + pedazos2[i] + "',\n" +
                                           "id: '" + pedazos2[i] + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";

                            pedacitos = "";
                        }  //end get_dato              
                    } //end for

                    if (Brands != "") Brands = Brands.Substring(0, (Brands.Length - 1));
                    if (series != "") series = series.Substring(0, (series.Length - 1));
                    /*max = max1[0];
                    for (i = 0; i < pedazos2.Length; i++)
                    {
                        if (max1[i] > max) max = max1[i];
                    }*/
                    pan1.Visible = true;
                    tit += " (" + grantotal +")";
                    cadenas();
                }
                else if (seccion == "dos")
                {
                    pedazos1 = rango.Split('!');
                    sql1 = "select agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                              "WHEN 1 THEN 'Domingo'" +
                              "WHEN 2 THEN 'Lunes'" +
                              "WHEN 3 THEN 'Martes'" +
                              "WHEN 4 THEN 'Miercoles'" +
                              "WHEN 5 THEN 'Jueves'" +
                              "WHEN 6 THEN 'Viernes'" +
                              "WHEN 7 THEN 'Sabado'" +
                              "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' group by agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                              "WHEN 1 THEN 'Domingo'" +
                              "WHEN 2 THEN 'Lunes'" +
                              "WHEN 3 THEN 'Martes'" +
                              "WHEN 4 THEN 'Miercoles'" +
                              "WHEN 5 THEN 'Jueves'" +
                              "WHEN 6 THEN 'Viernes'" +
                              "WHEN 7 THEN 'Sabado'" +
                              "END) order by agencia";
                    if (get_dato(sql1))
                    {
                        String[] ag = val5(aux.Rows[0][0].ToString()).ToString().Split('%');
                        pedazos2 = lostotales.Split('%');

                        for (j = 0; j < ag.Length; j++)
                        {
                            Brands += "{\n" +
                                       "name: '" + ag[j] + "',\n" +
                                       "y: " + pedazos2[j] + ",\n" +
                                       "drilldown: '" + ag[j] + "'\n" +
                                     "},";

                            grantotal += int.Parse(pedazos2[j]);

                            for (i = 0; i < diassemana; i++)
                            {
                                if (val4(ag[j], semana[i])) pedacitos += "['" + semana[i] + "'," + valor + "],";
                                else pedacitos += "['" + semana[i] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            series += "{\n" +
                                           "name: '" + ag[j] + "',\n" +
                                           "id: '" + ag[j] + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";

                            pedacitos = "";
                        } //end for

                        if (Brands != "") Brands = Brands.Substring(0, (Brands.Length - 1));
                        if (series != "") series = series.Substring(0, (series.Length - 1));
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();
                    }
                }
                else if (seccion == "tres")
                {
                    pedazos1 = rango.Split('!');
                    pedazos2 = peleadores.Split('!');
                    sql1 = "(select marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)) union ";
                    sql1 += "(select marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "' group by marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)) order by agencia";
                    if (get_dato(sql1))
                    {
                        sql1 = aux.Rows[0][0].ToString();
                        lospeliadores = sql1 + " " + aux.Rows[0][1].ToString();
                        rango = aux.Rows[0][1].ToString();
                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if ((sql1 == aux.Rows[i][0].ToString()) && (rango == aux.Rows[i][1].ToString())) total += int.Parse(aux.Rows[i][3].ToString());
                            else
                            {
                                lostotales += total + "%";
                                total = 0;
                                sql1 = aux.Rows[i][0].ToString();
                                lospeliadores += "!" + sql1 + " " + aux.Rows[i][1].ToString();
                                rango = aux.Rows[i][1].ToString();
                                i--;
                            }
                        }//end for

                        lostotales += total;
                        pedazos3 = lostotales.Split('%');
                        String[] peda = lospeliadores.Split('!');
                        int z = 0;
                        for (j = 0; j < 4; j++)
                        {
                            Brands += "{\n" +
                                        "name: '" + peda[z] + "',\n" +
                                        "y: " + pedazos3[z] + ",\n" +
                                        "drilldown: '" + peda[z] + "'\n" +
                                      "},";

                            grantotal += int.Parse(pedazos3[z]);

                            for (i = 0; i < diassemana; i++)
                            {
                                if (peda[z] == pedazos2[0] + " " + pedazos2[1])
                                {
                                    var1 = pedazos2[0];
                                    var2 = pedazos2[1];
                                }
                                else
                                {
                                    var1 = pedazos2[2];
                                    var2 = pedazos2[3];
                                }

                                if (val6(var1, var2, semana[i])) pedacitos += "['" + semana[i] + "'," + valor + "],";
                                else pedacitos += "['" + semana[i] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            series += "{\n" +
                                           "name: '" + var1 + " " + var2 + "',\n" +
                                           "id: '" + var1 + " " + var2 + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";
                            z++;
                            j++;
                            pedacitos = "";
                        }//end for
                        /*{
                            Brands += "{\n" +
                                        "name: '" + pedazos2[j] + " " + pedazos2[(j + 1)] + "',\n" +
                                        "y: " + pedazos3[z] + ",\n" +
                                        "drilldown: '" + pedazos2[j] + " " + pedazos2[(j + 1)] + "'\n" +
                                      "},";

                            grantotal += int.Parse(pedazos3[z]);

                            for (i = 0; i < diassemana; i++)
                            {
                                if (val6(pedazos2[j], pedazos2[(j + 1)], semana[i])) pedacitos += "['" + semana[i] + "'," + valor + "],";
                                else pedacitos += "['" + semana[i] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            series += "{\n" +
                                           "name: '" + pedazos2[j] + " " + pedazos2[(j + 1)] + "',\n" +
                                           "id: '" + pedazos2[j] + " " + pedazos2[(j + 1)] + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";
                            z++;
                            j++;
                            pedacitos = "";
                        }//end for*/

                        if (Brands != "") Brands = Brands.Substring(0, (Brands.Length - 1));
                        if (series != "") series = series.Substring(0, (series.Length - 1));
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();
                    }
                }
                if (seccion == "seis")
                {
                    pedazos1 = rango.Split('!');
                    pedazos2 = new String[1];
                    pedazos2[0] = "CARONE";

                    for (i = 0; i < pedazos2.Length; i++)
                    {
                        sql1 = "select count(*) as Prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";
                        if (get_dato(sql1))
                        {
                            for (j = 0; j < aux.Rows.Count; j++) total += int.Parse(aux.Rows[j][0].ToString());
                            if (filtro) Brands += "{\n" +
                                         "name: '" + pedazos2[i] + " " + lage + "',\n" +
                                         "y: " + total.ToString() + ",\n" +
                                         "drilldown: '" + pedazos2[i] + " " + lage + "'\n" +
                                       "},";
                            else Brands += "{\n" +
                                        "name: '" + pedazos2[i] + "',\n" +
                                        "y: " + total.ToString() + ",\n" +
                                        "drilldown: '" + pedazos2[i] + "'\n" +
                                      "},";
                            total = 0;

                            for (j = 0; j < diassemana; j++)
                            {
                                if (val2(semana[j])) pedacitos += "['" + semana[j] + "'," + valor + "],";
                                else pedacitos += "['" + semana[j] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            if (filtro) series += "{\n" +
                                            "name: '" + pedazos2[i] + " " + lage + "',\n" +
                                            "id: '" + pedazos2[i] + " " + lage + "',\n" +
                                            "data: [" + pedacitos + "]" +
                                          "},";
                            else series += "{\n" +
                                           "name: '" + pedazos2[i] + "',\n" +
                                           "id: '" + pedazos2[i] + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";

                            pedacitos = "";
                        }  //end get_dato              
                    } //end for

                    if (Brands != "") Brands = Brands.Substring(0, (Brands.Length - 1));
                    if (series != "") series = series.Substring(0, (series.Length - 1));
                    
                    pan1.Visible = true;
                    cadenas();
                }
                else if (seccion == "quince")
                {
                    pedazos1 = rango.Split('!');
                    sql1 = "select agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                              "WHEN 1 THEN 'Domingo'" +
                              "WHEN 2 THEN 'Lunes'" +
                              "WHEN 3 THEN 'Martes'" +
                              "WHEN 4 THEN 'Miercoles'" +
                              "WHEN 5 THEN 'Jueves'" +
                              "WHEN 6 THEN 'Viernes'" +
                              "WHEN 7 THEN 'Sabado'" +
                              "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and agencia <> 'TLALPAN' and agencia <> 'LAS BOMBAS' group by agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                              "WHEN 1 THEN 'Domingo'" +
                              "WHEN 2 THEN 'Lunes'" +
                              "WHEN 3 THEN 'Martes'" +
                              "WHEN 4 THEN 'Miercoles'" +
                              "WHEN 5 THEN 'Jueves'" +
                              "WHEN 6 THEN 'Viernes'" +
                              "WHEN 7 THEN 'Sabado'" +
                              "END) order by agencia";
                    if (get_dato(sql1))
                    {
                        String[] ag = val5(aux.Rows[0][0].ToString()).ToString().Split('%');
                        pedazos2 = lostotales.Split('%');

                        for (j = 0; j < ag.Length; j++)
                        {
                            Brands += "{\n" +
                                       "name: '" + ag[j] + "',\n" +
                                       "y: " + pedazos2[j] + ",\n" +
                                       "drilldown: '" + ag[j] + "'\n" +
                                     "},";

                            grantotal += int.Parse(pedazos2[j]);

                            for (i = 0; i < diassemana; i++)
                            {
                                if (val4(ag[j], semana[i])) pedacitos += "['" + semana[i] + "'," + valor + "],";
                                else pedacitos += "['" + semana[i] + "',0],";
                            }

                            if (pedacitos != "") pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                            series += "{\n" +
                                           "name: '" + ag[j] + "',\n" +
                                           "id: '" + ag[j] + "',\n" +
                                           "data: [" + pedacitos + "]" +
                                         "},";

                            pedacitos = "";
                        } //end for

                        if (Brands != "") Brands = Brands.Substring(0, (Brands.Length - 1));
                        if (series != "") series = series.Substring(0, (series.Length - 1));
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void cadenas()
        {
            StringBuilder js = new StringBuilder();
            String cad = "<script type='text/javascript'>" +
"$(function () {\n" +

"Highcharts.setOptions({\n" +
        "lang: {\n" +
            "drillUpText: 'Regresar'\n" +
                //"drillUpText: 'Regresar a {series.name}'\n" +
        "}\n" +
    "});\n" +

    "$('#container').highcharts({\n" +
        "chart: {\n" +
            "type: 'column'\n" +
        "},\n" +
        "title: {\n" +
            "text: '" + tit + "'\n" +
        "},\n" +
        "subtitle: {\n" +
            "text: '" + subtit + "'\n" +
        "},\n" +
        "xAxis: {\n" +
            "type: 'category'\n" +
        "},\n" +
        "yAxis: {\n" +
            "title: {\n" +
                "text: ''\n" +
            "}\n" +
        "},\n" +
        "legend: {\n" +
            "enabled: false\n" +
        "},\n" +
        "plotOptions: {\n" +
            "series: {\n" +
                "borderWidth: 0,\n" +
                "dataLabels: {\n" +
                    "enabled: true,\n" +
                    "format: '{point.y}'\n" +
                "}\n" +
            "}\n" +
        "},\n" +
        "tooltip: {\n" +
            "headerFormat: '<span style=#font-size:11px#>{series.name}</span><br>',\n".Replace('#', '"') +
            "pointFormat: '<span style=#color:{point.color}#>{point.name}</span>: <b>{point.y}</b><br/>'\n".Replace('#', '"') +
        "},\n" +
        "series: [{\n" +
            "name: 'Marca',\n" +
            "colorByPoint: true,\n" +
            "data: [" + Brands + "]\n" +
        "}],\n" +
        "drilldown: {\n" +

                "drillUpButton: {\n" +
                "relativeTo: 'spacingBox',\n" +
                "position: {\n" +
                    "y: 0,\n" +
                    "x: 0\n" +
                "},\n" +
                "theme: {\n" +
                    "fill: 'white',\n" +
                    "'stroke-width': 1,\n" +
                    "stroke: 'silver',\n" +
                    "r: 0,\n" +
                    "states: {\n" +
                        "hover: {\n" +
                            "fill: '#b7b4a8'\n" +
                        "},\n" +
                        "select: {\n" +
                            "stroke: '#000',\n" +
                            "fill: '#b7b4a8'\n" +
                        "}\n" +
                    "}\n" +
                "}\n" +
            "}," +

            "series: [" + series + "]\n" +
        "}\n" +
    "});\n" +
"});\n" +
"</script>\n";
            js.Append(cad);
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

        private Boolean val2(String dia)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (dia == aux.Rows[i][1].ToString())
                {
                    valor = aux.Rows[i][0].ToString();
                    return true;
                }
            }

            return false;
        }

        private Boolean val4(String agen, String dia)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((agen == aux.Rows[i][0].ToString()) && (dia == aux.Rows[i][1].ToString()))
                {
                    valor = aux.Rows[i][2].ToString();
                    return true;
                }
            }

            return false;
        }

        private String val5(String ant)
        {
            int i, total = 0;
            String cad = ant + "%";

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (ant != aux.Rows[i][0].ToString())
                {
                    lostotales += total + "%";
                    total = 0;
                    cad += aux.Rows[i][0].ToString() + "%";
                    ant = aux.Rows[i][0].ToString();
                    i--;
                }
                else total += int.Parse(aux.Rows[i][2].ToString());
            }

            if (cad != "") cad = cad.Substring(0, (cad.Length - 1));
            lostotales += total;

            return cad;
        }

        private Boolean val6(String marca, String agen, String dia)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((marca == aux.Rows[i][0].ToString()) && (agen == aux.Rows[i][1].ToString()) && (dia == aux.Rows[i][2].ToString()))
                {
                    valor = aux.Rows[i][3].ToString();
                    return true;
                }
            }

            return false;
        }



        
    }
}