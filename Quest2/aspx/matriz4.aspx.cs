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
    public partial class matriz4 : System.Web.UI.Page
    {
        DataTable aux;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String lmar, lage, seccion, rango, marcas, marca, peleadores, valor, sql1, depto, tabla = "";
        String[] pedazos1, pedazos2;
        String[,] matrix;
        Boolean sindato, filtro = false;
        int[] lon;
        int totalfilas = 17, anchura = 13, anchura2 = 10, incremento = 2,cabecera=0;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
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
                            lon = new int[ag.Length];
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                if (filtro)
                                {
                                    matrix[0, (j + 1)] = ag[j] + " " + lage;
                                    lon[j] = ag[j].Length + lage.Length + 1;
                                    cabecera = lon[j] * anchura;
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;text-align:center;overflow:hidden;width:" + cabecera + "px;'>" + ag[j] + " " + lage + "</td>\n";
                                }
                                else
                                {
                                    matrix[0, (j + 1)] = ag[j];
                                    lon[j] = ag[j].Length;
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;text-align:center;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                                }                                
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas-1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;                            

                            for (j = 0; j < ag.Length; j++)
                            {
                                cad1 = "";
                                for (i = 8; i <= (totalfilas+6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";                                    
                                    x++;
                                }
                                
                                x = 1;
                                y++;
                            }

                            cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= ag.Length; i++)
                                {                                    
                                    cad1 += "<div class='losdiv' style='width:" + ((lon[(i - 1)] * anchura)) + "px;text-align:center;'><div class='tooltip'>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></div></div>\n";
                                }

                                if ((j % 2) == 0) cad += "<div  class='grad1'>\n" + cad1 + "</div>\n";
                                else cad += "<div  class='grad2'>\n" + cad1 + "</div>\n";
                            }

                            pan4.Controls.Add(new LiteralControl(cad));

                            /*cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= ag.Length; i++)
                                {
                                    cad1 += "<td align='center' class='tooltip' style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + ((lon[(i - 1)] * anchura)) + "px;font-size:15px;color:#FFFFFF';font-weight: bold>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></td>\n";                                    
                                }
                                if((j%2)==0) cad += "<tr class='grad1'>\n" + cad1 + "</tr>\n";
                                else cad += "<tr class='grad2'>\n" + cad1 + "</tr>\n";
                            }

                            cad = "<table id='tablon' border='0'>\n" + cad + "</table>\n\n";
                            pan4.Controls.Add(new LiteralControl(cad));*/

                            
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
                            lon = new int[ag.Length];
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                matrix[0, (j + 1)] = ag[j];
                                lon[j] = ag[j].Length;
                                cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;text-align:center;'>" + ag[j] + "</td>\n";
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas-1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td width='90'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                cad1 = "";
                                for (i = 8; i <= (totalfilas + 6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    x++;
                                }

                                x = 1;
                                y++;
                            }

                            cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= ag.Length; i++)
                                {
                                    ///cad1 += "<td align='center' class='tooltip' style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + ((lon[(i - 1)] * anchura)) + "px;font-size:15px;color:#FFFFFF';font-weight: bold>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></td>\n";
                                    cad1 += "<div class='losdiv' style='width:" + ((lon[(i - 1)] * anchura)) + "px;text-align:center;'><div class='tooltip'>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></div></div>\n";
                                }
                                
                                /*if ((j % 2) == 0) cad += "<tr class='grad1'>\n" + cad1 + "</tr>\n";
                                else cad += "<tr class='grad2'>\n" + cad1 + "</tr>\n";*/
                                if ((j % 2) == 0) cad += "<div  class='grad1'>\n" + cad1 + "</div>\n";
                                else cad += "<div  class='grad2'>\n" + cad1 + "</div>\n";
                            }

                            ///////cad = "<table id='tablon' border='1'>\n" + cad + "</table>\n\n";


                            ///cad += "<table id='tablita" + j + "' class='grad1' border='1'><tr>\n" + cad1 + "</tr></table>\n";
                            //cad += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'><center>\n" + cad1 + "\n</center></td></tr>\n";
                            //cad = "<table id='tablon' border='1'>\n" + cad + "</table>\n\n";
                            pan4.Controls.Add(new LiteralControl(cad));
                        }
                        
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        pedazos1 = rango.Split('!');
                        pedazos2 = peleadores.Split('!');
                        String cad1 = "";

                        sql1 = "select marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca IN ('" + pedazos2[0] + "','" + pedazos2[2] + "') and agencia IN ('" + pedazos2[1] + "','" + pedazos2[3] + "') group by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT)";
                        if (get_dato(sql1))
                        {                            
                            lon = new int[2];
                            int z = 0;
                            matrix = new String[totalfilas, (2 + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < 4; j++)
                            {
                                matrix[0, (z + 1)] = pedazos2[j] + " " + pedazos2[(j + 1)];
                                lon[z] = (pedazos2[j].Length + pedazos2[(j + 1)].Length);
                                cad1 += "<td style='padding: 0px 0px 0px 0px;text-align:center;overflow:hidden;width:" + ((pedazos2[j].Length + pedazos2[(j + 1)].Length) * anchura) + "px;'>" + pedazos2[j] + " " + pedazos2[(j + 1)] + "</td>\n";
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
                                cad1 += "<tr><td style='width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;
                            String cad = "";

                            for (j = 0; j < 4; j++)
                            {
                                for (i = 8; i <= (totalfilas +6); i++)
                                {
                                    if (eval3(pedazos2[j],pedazos2[(j + 1)], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    x++;
                                }

                                j++;
                                x = 1;
                                y++;
                            }

                            cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= 2; i++)
                                {
                                    cad1 += "<div class='losdiv' style='width:" + ((lon[(i - 1)] * anchura)) + "px;text-align:center;'><div class='tooltip'>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></div></div>\n";
                                }

                                if ((j % 2) == 0) cad += "<div  class='grad1'>\n" + cad1 + "</div>\n";
                                else cad += "<div  class='grad2'>\n" + cad1 + "</div>\n";
                            }

                            pan4.Controls.Add(new LiteralControl(cad));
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
                        String cad1 = "",cad="";

                        sql1 = "select CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by CAST(ltrim(substring(hora,0,3)) AS INT) order by CAST(ltrim(substring(hora,0,3)) AS INT)";

                        if (get_dato(sql1))
                        {
                            //String cad = aux.Rows[0][0].ToString().ToString();
                            //String[] ag = val5(cad).ToString().Split('%');
                            String[] ag = new String[1];
                            ag[0] = "CARONE";
                            lon = new int[ag.Length];
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                if (filtro)
                                {
                                    matrix[0, (j + 1)] = ag[j] + " " + lage;
                                    lon[j] = ag[j].Length + lage.Length + 1;
                                    cabecera = lon[j] * anchura;
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;text-align:center;overflow:hidden;width:" + cabecera + "px;'>" + ag[j] + " " + lage + "</td>\n";
                                }
                                else
                                {
                                    matrix[0, (j + 1)] = ag[j];
                                    lon[j] = ag[j].Length;
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;text-align:center;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'>" + ag[j] + "</td>\n";
                                }
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas - 1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td style='width:90px;'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                cad1 = "";
                                for (i = 8; i <= (totalfilas +6); i++)
                                {
                                    if (eval1_1(i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    x++;
                                }

                                x = 1;
                                y++;
                            }

                            cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= ag.Length; i++)
                                {
                                    cad1 += "<div class='losdiv' style='width:" + ((lon[(i - 1)] * anchura)) + "px;text-align:center;'><div class='tooltip'>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></div></div>\n";
                                }

                                if ((j % 2) == 0) cad += "<div  class='grad1'>\n" + cad1 + "</div>\n";
                                else cad += "<div  class='grad2'>\n" + cad1 + "</div>\n";
                            }

                            pan4.Controls.Add(new LiteralControl(cad));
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
                            lon = new int[ag.Length];
                            matrix = new String[totalfilas, (ag.Length + 1)];
                            matrix[0, 0] = "HORA";
                            cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                            for (j = 0; j < ag.Length; j++)
                            {
                                matrix[0, (j + 1)] = ag[j];
                                lon[j] = ag[j].Length;
                                cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;text-align:center;'>" + ag[j] + "</td>\n";
                            }

                            cad1 = "<table id='latabla' border='0'><tr>" + cad1 + "</tr></table>";
                            pan2.CssClass = "bordo1";
                            pan2.Controls.Add(new LiteralControl(cad1));

                            cad1 = "";
                            for (j = 0; j < (totalfilas - 1); j++)
                            {
                                matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";
                                cad1 += "<tr><td width='90'>" + matrix[(j + 1), 0] + "</td></tr>";
                            }

                            cad1 = "<table id='latabla1' border='0'>" + cad1 + "</table>";
                            pan3.CssClass = "bordo1";
                            pan3.Controls.Add(new LiteralControl(cad1));

                            x = 1;
                            y = 1;

                            for (j = 0; j < ag.Length; j++)
                            {
                                cad1 = "";
                                for (i = 8; i <= (totalfilas +6); i++)
                                {
                                    if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                    else matrix[x, y] = "0";
                                    x++;
                                }

                                x = 1;
                                y++;
                            }

                            cad = "";
                            for (j = 1; j < totalfilas; j++)
                            {
                                cad1 = "";
                                for (i = 1; i <= ag.Length; i++)
                                {
                                    ///cad1 += "<td align='center' class='tooltip' style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + ((lon[(i - 1)] * anchura)) + "px;font-size:15px;color:#FFFFFF';font-weight: bold>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></td>\n";
                                    cad1 += "<div class='losdiv' style='width:" + ((lon[(i - 1)] * anchura)) + "px;text-align:center;'><div class='tooltip'>" + matrix[j, i] + "<span class='tooltiptext'>" + matrix[j, 0] + "</span></div></div>\n";
                                }

                                /*if ((j % 2) == 0) cad += "<tr class='grad1'>\n" + cad1 + "</tr>\n";
                                else cad += "<tr class='grad2'>\n" + cad1 + "</tr>\n";*/
                                if ((j % 2) == 0) cad += "<div  class='grad1'>\n" + cad1 + "</div>\n";
                                else cad += "<div  class='grad2'>\n" + cad1 + "</div>\n";
                            }

                            ///////cad = "<table id='tablon' border='1'>\n" + cad + "</table>\n\n";


                            ///cad += "<table id='tablita" + j + "' class='grad1' border='1'><tr>\n" + cad1 + "</tr></table>\n";
                            //cad += "<tr><td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + (ag[j].Length * anchura) + "px;'><center>\n" + cad1 + "\n</center></td></tr>\n";
                            //cad = "<table id='tablon' border='1'>\n" + cad + "</table>\n\n";
                            pan4.Controls.Add(new LiteralControl(cad));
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





        
    }
}