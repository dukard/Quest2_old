using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;
using System.Globalization;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class tabla1 : System.Web.UI.Page
    {
        String var_data,departamento="",sql="",tabla2="",tabla="",dia1,mes1,anio1,dia2,mes2,anio2,mes3,anio3,mes4,anio4,signo="",signo2="",antes;
        string input;
        int total1 = 0, total2 = 0, total3 = 0, gran_total1 = 0, gran_total2 = 0, gran_total3 = 0;
        float porcent, porcent2, porcent_total1, porcent_total2;
        Boolean sindato;
        string[] pedazos1;
        DataTable aux,aux1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["data"] != null) || (Request.QueryString["data"] != ""))
            {
                DateTime hoy, mes_ant, mes_anio_ant;
                int i;

                var_data = Request.QueryString["data"];
                departamento = Request.QueryString["depto"];
                pedazos1 = var_data.Split('!');
                dia1 = pedazos1[2];
                mes1 = pedazos1[3];
                anio1 = pedazos1[4];
                dia2 = pedazos1[5];
                mes2 = pedazos1[6];
                anio2 = pedazos1[7];
                //Response.Write(var_data + "<br/>" + departamento);

                if (pedazos1[1].Trim() == "null") pedazos1[1] = "";

                if (departamento.Trim() != "")
                {
                    if (departamento.Trim() == "nuevos") tabla = "tfuentes";
                    else if (departamento.Trim() == "seminuevos") tabla = "tfuentes3";
                    else if (departamento.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";

                    tabla2 = tabla;
                }

                /*if (pedazos1[0] == "TOTAL CARONE") sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                else if (pedazos1[1] == "TOTAL MARCAS") sql = "select marca,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                else if (pedazos1[1] == "TODAS") sql = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT),agencia";
                else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + pedazos1[1] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";*/


                Response.Write("<center>PROSPECTOS DE " + pedazos1[0] + "&nbsp;&nbsp;&nbsp;" + pedazos1[1] + "<br/>(de los días " + dia1 + " al " + dia2 + ")</center><br/><br/>");

                if (pedazos1[0] == "TOTAL CARONE")
                {
                    sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                    if (get_dato(sql))
                    {
                        tit1.Text = "MES ACTUAL";
                        total1 = int.Parse(aux.Rows[0][2].ToString());
                        gv1.DataSource = aux;
                        gv1.DataBind();
                    }

                    string input = anio1 + "-" + mes1 + "-" + dia1;
                    if (DateTime.TryParse(input, out hoy))
                    {
                        mes_ant = hoy.AddMonths(-1);
                        mes_anio_ant = hoy.AddYears(-1);

                        //dia3 = mes_ant.ToString("dd/MM/yyyy").Substring(0, 2);
                        mes3 = mes_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                        anio3 = mes_ant.ToString("dd/MM/yyyy").Substring(6, 4);
                        //dia4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(0, 2);
                        mes4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                        anio4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(6, 4);
                        //Response.Write(ayer.ToString("dd/MM/yyyy") + " <br/><br/> " + hoy.ToString("dd/MM/yyyy") + " <br/><br/> " + maniana.ToString("dd/MM/yyyy"));
                    }

                    sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes3 + "/" + anio3 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes3 + "/" + anio3 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                    if (get_dato(sql))
                    {
                        tit2.Text = "MES ANTERIOR";
                        total2 = int.Parse(aux.Rows[0][2].ToString());

                        if (total2 != 0) porcent = ((((float)(total1) / (float)(total2))-1)*100);
                        else porcent = 0;

                        //if (total2 > total1) signo = "- ";
                        //else signo = "+ ";

                        porcentaje1.Text = signo + porcent.ToString("0.##") + " %";
                        gv2.DataSource = aux;
                        gv2.DataBind();
                    }

                    sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes4 + "/" + anio4 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes4 + "/" + anio4 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                    if (get_dato(sql))
                    {
                        tit3.Text = "MES DEL AÑO ANTERIOR";
                        total3 = int.Parse(aux.Rows[0][2].ToString());

                        if (total3 != 0) porcent = ((((float)(total1) / (float)(total3)) - 1) * 100);                        
                        else porcent = 0;

                        //if (total3 > total1) signo = "- ";
                        //else signo = "+ ";

                        porcentaje2.Text = signo + porcent.ToString("0.##") + " %";
                        gv3.DataSource = aux;
                        gv3.DataBind();
                    }
                }
                else if (pedazos1[1] == "TODAS")
                {
                    StringBuilder html_code = new StringBuilder();

                    sql = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT),agencia";
                    if (get_dato(sql))
                    {
                        aux1 = aux.Copy();

                        input = anio1 + "-" + mes1 + "-" + dia1;
                        if (DateTime.TryParse(input, out hoy))
                        {
                            mes_ant = hoy.AddMonths(-1);
                            mes_anio_ant = hoy.AddYears(-1);
                            mes3 = mes_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                            anio3 = mes_ant.ToString("dd/MM/yyyy").Substring(6, 4);
                            mes4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                            anio4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(6, 4);

                            html_code.Append("<center><table border='1'><tr><th>AGENCIA</th><th>MES ACTUAL<br/>[" + mes1 + "/" + anio1 + "]</th><th colspan='2'>MES DEL AÑO ANTERIOR<br/>[" + mes4 + "/" + anio4 + "]</th><th colspan='2' width='200'><center>MES ANTERIOR<br/>[" + mes3 + "/" + anio3 + "]</center></th></tr>");

                            for (i = 0; i < aux1.Rows.Count; i++)
                            {
                                sql = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + aux1.Rows[i][0] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes3 + "/" + anio3 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes3 + "/" + anio3 + "', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                                if (get_dato(sql))
                                {
                                    antes = aux.Rows[0][3].ToString();
                                    
                                    sql = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + aux1.Rows[i][0] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes4 + "/" + anio4 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes4 + "/" + anio4 + "', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                                    if (get_dato(sql))
                                    {
                                        total1=int.Parse(aux1.Rows[i][3].ToString());
                                        total2=int.Parse(antes);
                                        total3 = int.Parse(aux.Rows[0][3].ToString());

                                        gran_total1 += total1;
                                        gran_total2 += total2;
                                        gran_total3 += total3;

                                        
                                        if (total2 != 0) porcent = ((((float)(total1) / (float)(total2)) - 1) * 100);
                                        else porcent = 0;

                                        //if (total2 > total1) signo = "- ";
                                        //else signo = "+ ";
                                        /////porcentaje1.Text = signo + porcent.ToString("0.##") + " %";

                                        if (total3 != 0) porcent2 = ((((float)(total1) / (float)(total3)) - 1) * 100);
                                        else porcent2 = 0;

                                        //if (total3 > total1) signo2 = "- ";
                                        //else signo2 = "+ ";
                                        ////porcentaje2.Text = signo2 + porcent2.ToString("0.##") + " %";

                                        html_code.Append("<tr><td>" + aux1.Rows[i][0] + "</td><td align='right'>" + aux1.Rows[i][3] + "</td><td align='right'>" + aux.Rows[0][3] + "</td><td align='right'>" + signo2 + porcent2.ToString("0.##") + " %</td><td align='right'>" + antes + "</td></td><td align='right'>" + signo + porcent.ToString("0.##") + " %</td></tr>");
                                    }                                    
                                }
                            } //end for

                            if (gran_total3 != 0) porcent_total1 = ((((float)(gran_total1) / (float)(gran_total3)) - 1) * 100);
                            else porcent_total1 = 0;

                            if (gran_total2 != 0) porcent_total2 = ((((float)(gran_total1) / (float)(gran_total2)) - 1) * 100);
                            else porcent_total2 = 0;

                            html_code.Append("<tr align='right'><td><b>Totales:</b></td><td align='right'><b>" + gran_total1 + "</b></td><td align='right'><b>" + gran_total3 + "</b></td><td><b>" + porcent_total1.ToString("0.##") + " %</b></td><td align='right'><b>" + gran_total2 + "</b></td><td><b>" + porcent_total2.ToString("0.##") + " %</b></td></tr>");
                            //html_code.Append("<tr align='right'><td colspan='6'><b>Gran Total: " + (gran_total1 + gran_total2 + gran_total3) + "</b></td></tr>");
                            html_code.Append("</table></center>");
                            Response.Write(html_code);

                        } //end parse                        
                    } //end get_dato
                }
                else
                {
                    sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + pedazos1[1] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";                   
                    if (get_dato(sql))
                    {
                        tit1.Text = "MES ACTUAL";
                        total1 = int.Parse(aux.Rows[0][2].ToString());
                        gv1.DataSource = aux;
                        gv1.DataBind();

                        string input = anio1 + "-" + mes1 + "-" + dia1;
                        if (DateTime.TryParse(input, out hoy))
                        {
                            mes_ant = hoy.AddMonths(-1);
                            mes_anio_ant = hoy.AddYears(-1);
                            mes3 = mes_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                            anio3 = mes_ant.ToString("dd/MM/yyyy").Substring(6, 4);
                            mes4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(3, 2);
                            anio4 = mes_anio_ant.ToString("dd/MM/yyyy").Substring(6, 4);                            
                        }

                        sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + pedazos1[1] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes3 + "/" + anio3 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes3 + "/" + anio3 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                        if (get_dato(sql))
                        {
                            tit2.Text = "MES ANTERIOR";
                            total2 = int.Parse(aux.Rows[0][2].ToString());

                            if (total2 != 0) porcent = (((float)(total2) * 100) / (float)(total1));
                            else porcent = 0;

                            if (total2 > total1) signo = "- ";
                            else signo = "+ ";

                            porcentaje1.Text = signo + porcent.ToString("0.##") + " %";
                            gv2.DataSource = aux;
                            gv2.DataBind();
                        }

                        sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + pedazos1[0] + "' and agencia='" + pedazos1[1] + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes4 + "/" + anio4 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes4 + "/" + anio4 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                        if (get_dato(sql))
                        {
                            tit3.Text = "MES DEL AÑO ANTERIOR";
                            total3 = int.Parse(aux.Rows[0][2].ToString());

                            if (total3 != 0) porcent = (((float)(total3) * 100) / (float)(total1));
                            else porcent = 0;

                            if (total3 > total1) signo = "- ";
                            else signo = "+ ";

                            porcentaje2.Text = signo + porcent.ToString("0.##") + " %";
                            gv3.DataSource = aux;
                            gv3.DataBind();
                        }
                    }
                }



            }
        }

        protected void data_enlace1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                //
            }
        }

        protected void data_enlace2(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                //
            }
        }

        protected void data_enlace3(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                //
            }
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