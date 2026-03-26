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
    public partial class matriz5 : System.Web.UI.Page
    {
        DataTable aux;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String lmar, lage, seccion, rango, marcas, marca, peleadores, valor, sql1, depto, tabla = "";
        String[] pedazos1, pedazos2;
        String[,] matrix;
        Boolean sindato, filtro = false;
        int[] lon;
        int totalfilas = 17, anchura = 13, incremento = 2, cabecera = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != ""))
            {
                int i, j, x, y;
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
                        if (Request.QueryString["datos"] != null)
                        {
                            pedazos1 = Request.QueryString["datos"].Split('!');
                            lmar = pedazos1[0];
                            lage = pedazos1[1];
                            pedazos1 = null;
                            filtro = true;
                        }
                        pedazos1 = rango.Split('!');
                        if (filtro) pedazos2 = lmar.Split('%');
                        else pedazos2 = marcas.Split('%');
                        String cad1 = "";

                        //if (filtro) sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                        //else sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103) group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                        if (filtro) sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                        else sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";

                        if (get_dato(sql1))
                        {
                            String cad = aux.Rows[0][0].ToString().ToString();
                            String[] ag = val5(cad).ToString().Split('%');
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                if (filtro)
                                {
                                    matrix[0, (j + 1)] = ag[j] + " " + lage;
                                    cabecera = ((ag[j].Length + lage.Length + 1) * anchura);
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + cabecera + "px;'>" + ag[j] + " " + lage + "</td>\n";
                                }
                                else
                                {
                                    matrix[0, (j + 1)] = ag[j];
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                                }
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas-1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                for (i = 8; i <= (totalfilas +6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    ////matrix[x, y] = "<div class='tooltip'>" + matrix[x, y] + "<span class='tooltiptext'>" + matrix[x, 1] + "</span></div>";
                                    x++;
                                }
                                x = 1;
                                y++;
                            }

                            DataTable dt = new DataTable();
                            for (j = 1; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                            for (i = 1; i < totalfilas; i++)
                            {
                                DataRow dr = dt.NewRow();
                                for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = matrix[i, j];
                                //for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = "<div class='tooltip'>" + matrix[i, j] + "<span class='tooltiptext'>" + matrix[i, 0] + "</span></div>";
                                dt.Rows.Add(dr);
                            }

                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }
                else if (seccion == "dos")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        pedazos1 = rango.Split('!');
                        String cad1 = "";
                        if (get_dato("select agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' group by agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by agencia,CAST(ltrim(substring(hora,0,3)) AS INT)"))
                        {
                            String cad = aux.Rows[0][0].ToString().ToString();
                            String[] ag = val5(cad).ToString().Split('%');
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                matrix[0, (j + 1)] = ag[j];
                                cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas-1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + " Hrs";
                                cad1 += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:80px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                for (i = 8; i <= (totalfilas+6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    ////matrix[x, y] = "<div class='tooltip'>" + matrix[x, y] + "<span class='tooltiptext'>" + matrix[x, 1] + "</span></div>";
                                    x++;
                                }
                                x = 1;
                                y++;
                            }

                            DataTable dt = new DataTable();
                            for (j = 1; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                            for (i = 1; i < totalfilas; i++)
                            {
                                DataRow dr = dt.NewRow();
                                for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = matrix[i, j];
                                //for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = "<div class='tooltip'>" + matrix[i, j] + "<span class='tooltiptext'>" + matrix[i, 0] + "</span></div>";
                                dt.Rows.Add(dr);
                            }

                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        pedazos1 = rango.Split('!');
                        pedazos2 = peleadores.Split('!');
                        String cad1 = "";

                        sql1 = "select marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca IN ('" + pedazos2[0] + "','" + pedazos2[2] + "') and agencia IN ('" + pedazos2[1] + "','" + pedazos2[3] + "') group by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT)";
                        if (get_dato(sql1))
                        {
                            matrix = new String[totalfilas, (2 + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            int z = 0;
                            for (j = 0; j < 4; j++)
                            {
                                matrix[0, (z + 1)] = pedazos2[j] + " " + pedazos2[(j + 1)];
                                cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + ((pedazos2[j].Length + pedazos2[(j + 1)].Length) * anchura) + "px;'>" + pedazos2[j] + " " + pedazos2[(j + 1)] + "</td>\n";
                                j++;
                                z++;
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas - 1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < 4; j++)
                            {
                                for (i = 8; i <= (totalfilas+6); i++)
                                {
                                    if (eval3(pedazos2[j], pedazos2[(j + 1)], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    ////matrix[x, y] = "<div class='tooltip'>" + matrix[x, y] + "<span class='tooltiptext'>" + matrix[x, 1] + "</span></div>";
                                    x++;
                                }
                                j++;
                                x = 1;
                                y++;
                            }

                            DataTable dt = new DataTable();
                            for (j = 1; j < (2 + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                            for (i = 1; i < totalfilas; i++)
                            {
                                DataRow dr = dt.NewRow();
                                for (j = 1; j < (2 + 1); j++) dr[(j - 1)] = matrix[i, j];
                                //for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = "<div class='tooltip'>" + matrix[i, j] + "<span class='tooltiptext'>" + matrix[i, 0] + "</span></div>";
                                dt.Rows.Add(dr);
                            }

                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }
                if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        pedazos1 = rango.Split('!');
                        pedazos2 = new String[1];
                        pedazos2[0] = "CARONE";
                        String cad1 = "";

                        sql1 = "select CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by CAST(ltrim(substring(hora,0,3)) AS INT) order by CAST(ltrim(substring(hora,0,3)) AS INT)";

                        if (get_dato(sql1))
                        {
                            //String cad = aux.Rows[0][0].ToString().ToString();
                            //String[] ag = val5(cad).ToString().Split('%');
                            String[] ag = new String[1];
                            ag[0] = "CARONE";
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                if (filtro)
                                {
                                    matrix[0, (j + 1)] = ag[j] + " " + lage;
                                    cabecera = ((ag[j].Length + lage.Length + 1) * anchura);
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + cabecera + "px;'>" + ag[j] + " " + lage + "</td>\n";
                                }
                                else
                                {
                                    matrix[0, (j + 1)] = ag[j];
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                                }
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas - 1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                for (i = 8; i <= (totalfilas+6); i++)
                                {
                                    if (eval1_1(i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    x++;
                                }
                                x = 1;
                                y++;
                            }

                            DataTable dt = new DataTable();
                            for (j = 1; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                            for (i = 1; i < totalfilas; i++)
                            {
                                DataRow dr = dt.NewRow();
                                for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = matrix[i, j];
                                dt.Rows.Add(dr);
                            }

                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        pedazos1 = rango.Split('!');
                        String cad1 = "";
                        if (get_dato("select agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and agencia <> 'TLALPAN' and agencia <> 'LAS BOMBAS' group by agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by agencia,CAST(ltrim(substring(hora,0,3)) AS INT)"))
                        {
                            String cad = aux.Rows[0][0].ToString().ToString();
                            String[] ag = val5(cad).ToString().Split('%');
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                matrix[0, (j + 1)] = ag[j];
                                cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas - 1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                for (i = 8; i <= (totalfilas +6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    ////matrix[x, y] = "<div class='tooltip'>" + matrix[x, y] + "<span class='tooltiptext'>" + matrix[x, 1] + "</span></div>";
                                    x++;
                                }
                                x = 1;
                                y++;
                            }

                            DataTable dt = new DataTable();
                            for (j = 1; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                            for (i = 1; i < totalfilas; i++)
                            {
                                DataRow dr = dt.NewRow();
                                for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = matrix[i, j];
                                //for (j = 1; j < (ag.Length + 1); j++) dr[(j - 1)] = "<div class='tooltip'>" + matrix[i, j] + "<span class='tooltiptext'>" + matrix[i, 0] + "</span></div>";
                                dt.Rows.Add(dr);
                            }

                            gv.DataSource = dt;
                            gv.DataBind();
                        }
                    }
                }


            }

        }

        private Boolean eval1_1(String hora)
        {
            int i;

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (hora == aux.Rows[i][0].ToString())
                {
                    valor = aux.Rows[i][1].ToString();
                    return true;
                }
            }

            return false;
        }

        private Boolean eval1(String marca, String hora)
        {
            int i;

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((marca == aux.Rows[i][0].ToString()) && (hora == aux.Rows[i][1].ToString()))
                {
                    valor = aux.Rows[i][2].ToString();
                    return true;
                }
            }

            return false;
        }

        private String eval2(int hora)
        {
            if (hora < 10) return "0" + hora.ToString();
            else return hora.ToString();
        }

        private Boolean eval3(String marca, String agencia, String hora)
        {
            int i;

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((marca == aux.Rows[i][0].ToString()) && (agencia == aux.Rows[i][1].ToString()) && (hora == aux.Rows[i][2].ToString()))
                {
                    valor = aux.Rows[i][3].ToString();
                    return true;
                }
            }

            return false;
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

        private String val5(String marca)
        {
            int i;
            String cad = marca + "%";

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (marca != aux.Rows[i][0].ToString())
                {
                    cad += aux.Rows[i][0].ToString() + "%";
                    marca = aux.Rows[i][0].ToString();
                }
            }

            cad = cad.Substring(0, (cad.Length - 1));
            return cad;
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

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            int i;

            if (e.Row.DataItemIndex > -1)
            {
                if (e.Row.DataItemIndex == 0)
                {
                    lon = new int[e.Row.Cells.Count];
                    for (i = 0; i < e.Row.Cells.Count; i++)
                    {
                        lon[i] = gv.HeaderRow.Cells[i].Text.Length;
                        gv.HeaderRow.Cells[i].Text = "";
                    }
                }

                Panel div;
                int val;
                for (i = 0; i < e.Row.Cells.Count; i++)
                {
                    div = new Panel();
                    if (i == 0)
                    {
                        if (filtro) div.Width = cabecera;
                        else div.Width = 90 + incremento;
                    }
                    else div.Width = (lon[i] * anchura) + incremento;

                    val = int.Parse(e.Row.Cells[i].Text.ToString());
                    if ((val > -1) && (val < 21)) div.CssClass = "grad2";         //0-20
                    else if ((val > 20) && (val < 41)) div.CssClass = "grad9";    //21-40
                    else if ((val > 40) && (val < 61)) div.CssClass = "grad1";    //41-60
                    else if ((val > 60) && (val < 81)) div.CssClass = "grad6";    //61-80
                    else if ((val > 80) && (val < 101)) div.CssClass = "grad4";   //81-100
                    else if ((val > 100) && (val < 121)) div.CssClass = "grad3";  //101-120
                    else if ((val > 120) && (val < 141)) div.CssClass = "grad5";  //121-140
                    else if ((val > 140) && (val < 161)) div.CssClass = "grad8";  //141-160
                    else if ((val > 160) && (val < 181)) div.CssClass = "grad7";  //161-180                    
                    else if (val > 180) div.CssClass = "grad10";  //>180
                    div.Controls.Add(new LiteralControl("<center>" + e.Row.Cells[i].Text.ToString() + "<span class='tooltiptext'>" + matrix[(e.Row.DataItemIndex + 1), 0] + "</span></center>"));
                    e.Row.Cells[i].Text = "";
                    e.Row.Cells[i].Controls.Add(div);
                    div = null;
                }
            }
        }



        
    }
}