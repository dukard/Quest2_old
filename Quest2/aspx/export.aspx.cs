using System;
using System.IO;
using System.Data;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using qlibrary5;
using ClosedXML.Excel;
using System.IO;

namespace Quest2.aspx
{
    public partial class export : System.Web.UI.Page
    {
        DataTable aux;
        String lmar, lage, seccion, rango, marcas, marca, peleadores, valor, sql1, depto, tabla = "";
        String[] pedazos2, pedazos1;
        String[,] matrix;
        Boolean sindato, filtro = false;
        int totalfilas = 14;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Instagram", "Google" };

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["rango"] + "  " + Request.QueryString["marcas"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                    else if (depto.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";
                }

                int i, totales;
                String cad = "";
                var wb = new XLWorkbook();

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
                        try
                        {
                            String ini, fin;
                            String[] pedazos1 = rango.Split('!');
                            if (filtro) pedazos2 = lmar.Split('%');
                            else pedazos2 = marcas.Split('%');
                            ini = pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2];
                            fin = pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5];

                            for (i = 0; i < pedazos2.Length; i++)
                            {
                                if (filtro) sql1 = "select count(*) as total from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "'";
                                else sql1 = "select count(*) as total from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "'";
                                if (get_dato(sql1))
                                {
                                    totales = int.Parse(aux.Rows[0][0].ToString());
                                }
                                else totales = 0;

                                if (filtro) cad += "(select marca,fuente,count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + totales.ToString() + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by marca,fuente ) union ";
                                else cad += "(select marca,fuente,count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + totales.ToString() + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' group by marca,fuente ) union ";
                            }

                            cad = cad.Substring(0, (cad.Length - 6));
                            cad += "order by marca";
                            if (get_dato(cad))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    aux.Rows[i][1] = lasfuentes[int.Parse(aux.Rows[i][1].ToString())];
                                }
                                wb.Worksheets.Add(aux, "Porcentajes");
                            }

                            if (filtro) cad = "select marca,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                                "WHEN 1 THEN 'Domingo'" +
                                "WHEN 2 THEN 'Lunes'" +
                                "WHEN 3 THEN 'Martes'" +
                                "WHEN 4 THEN 'Miercoles'" +
                                "WHEN 5 THEN 'Jueves'" +
                                "WHEN 6 THEN 'Viernes'" +
                                "WHEN 7 THEN 'Sabado'" +
                                "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                                "WHEN 1 THEN 'Domingo'" +
                                "WHEN 2 THEN 'Lunes'" +
                                "WHEN 3 THEN 'Martes'" +
                                "WHEN 4 THEN 'Miercoles'" +
                                "WHEN 5 THEN 'Jueves'" +
                                "WHEN 6 THEN 'Viernes'" +
                                "WHEN 7 THEN 'Sabado'" +
                                "END) order by marca";
                            else cad = "select marca,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  group by marca,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) order by marca";
                            if (get_dato(cad))
                            {
                                wb.Worksheets.Add(aux, "Días");
                            }
                            //================================================================================================================
                            int j, x, y;

                            if (filtro) sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";
                            else sql1 = "select marca,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by marca,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,CAST(ltrim(substring(hora,0,3)) AS INT)";

                            if (get_dato(sql1))
                            {
                                cad = aux.Rows[0][0].ToString();
                                String[] ag = val5(cad).ToString().Split('%');
                                matrix = new String[totalfilas, (ag.Length + 1)];
                                matrix[0, 0] = "HORA";
                                for (j = 0; j < ag.Length; j++) matrix[0, (j + 1)] = ag[j];
                                for (j = 0; j < 13; j++) matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";

                                x = 1;
                                y = 1;

                                for (j = 0; j < ag.Length; j++)
                                {
                                    for (i = 8; i <= 20; i++)
                                    {
                                        if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                        else matrix[x, y] = "0";
                                        x++;
                                    }
                                    x = 1;
                                    y++;
                                }

                                DataTable dt = new DataTable();
                                for (j = 0; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                                for (i = 1; i < totalfilas; i++)
                                {
                                    DataRow dr = dt.NewRow();
                                    for (j = 0; j < (ag.Length + 1); j++) dr[j] = matrix[i, j];
                                    dt.Rows.Add(dr);
                                }

                                wb.Worksheets.Add(dt, "Matriz De Horarios");
                            }
                            //===============================================================================================================

                            if (filtro) cad = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + ini + "', 103) and CONVERT (SmallDateTime, '" + fin + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' order by marca,agencia,id";
                            else cad = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + ini + "', 103) and CONVERT (SmallDateTime, '" + fin + "', 103) order by marca,agencia,id";

                            if (get_dato(cad))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    aux.Rows[i][8] = lasfuentes[int.Parse(aux.Rows[i][8].ToString())];
                                }
                                wb.Worksheets.Add(aux, "Datos");
                            }

                            Response.Clear();
                            Response.ClearHeaders();
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;filename=Prospectos.xlsx");
                            //Response.ContentEncoding = Encoding.UTF8;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                memoryStream.Capacity = (int)memoryStream.Length;
                                wb.SaveAs(memoryStream);
                                memoryStream.WriteTo(Response.OutputStream);
                                Response.Flush();
                                //Response.End();
                                Response.SuppressContent = true;
                            }
                        }
                        catch (Exception er)
                        {
                            Response.Write(er.ToString());
                        }
                    }
                }
                else if (seccion == "dos")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];

                        try
                        {
                            String[] pedazos1 = rango.Split('!');

                            if (get_dato("select agencia,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' group by agencia order by agencia"))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    cad += "(select agencia,CONVERT(INT, fuente) as fuente,fuente as [fuentes],count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + aux.Rows[i][1] + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' and agencia='" + aux.Rows[i][0] + "' group by agencia,CONVERT(INT, fuente),fuente) union ";
                                }

                                cad = cad.Substring(0, (cad.Length - 6));
                                cad += "order by agencia,fuente";

                                if (get_dato(cad))
                                {
                                    for (i = 0; i < aux.Rows.Count; i++)
                                    {
                                        aux.Rows[i][2] = lasfuentes[int.Parse(aux.Rows[i][2].ToString())];
                                    }

                                    aux.Columns.Remove(aux.Columns[1].Caption);
                                    wb.Worksheets.Add(aux, "Porcentajes");
                                }

                                cad = "select marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "'  group by marca,agencia,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) order by marca,agencia";
                                if (get_dato(cad))
                                {
                                    wb.Worksheets.Add(aux, "Dias");
                                }
                                int j, x, y;
                                if (get_dato("select agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' group by agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by agencia,CAST(ltrim(substring(hora,0,3)) AS INT)"))
                                {
                                    cad = aux.Rows[0][0].ToString();
                                    String[] ag = val5(cad).ToString().Split('%');
                                    matrix = new String[totalfilas, (ag.Length + 1)];
                                    matrix[0, 0] = "HORA";
                                    for (j = 0; j < ag.Length; j++) matrix[0, (j + 1)] = ag[j];
                                    for (j = 0; j < 13; j++) matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";

                                    x = 1;
                                    y = 1;

                                    for (j = 0; j < ag.Length; j++)
                                    {
                                        for (i = 8; i <= 20; i++)
                                        {
                                            if (eval1(ag[j], i.ToString())) matrix[x, y] = valor;
                                            else matrix[x, y] = "0";
                                            x++;
                                        }
                                        x = 1;
                                        y++;
                                    }

                                    DataTable dt = new DataTable();
                                    for (j = 0; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                                    for (i = 1; i < totalfilas; i++)
                                    {
                                        DataRow dr = dt.NewRow();
                                        for (j = 0; j < (ag.Length + 1); j++) dr[j] = matrix[i, j];
                                        dt.Rows.Add(dr);
                                    }

                                    wb.Worksheets.Add(dt, "Matriz De Horarios");
                                }
                                //===============================================================================================================
                                cad = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' order by marca,agencia,id";
                                if (get_dato(cad))
                                {
                                    for (i = 0; i < aux.Rows.Count; i++)
                                    {
                                        aux.Rows[i][8] = lasfuentes[int.Parse(aux.Rows[i][8].ToString())];
                                    }
                                    wb.Worksheets.Add(aux, "Datos");
                                }

                                Response.Clear();
                                Response.ClearHeaders();
                                Response.Buffer = true;
                                Response.Charset = "";
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.AddHeader("content-disposition", "attachment;filename=Prospectos.xlsx");
                                //Response.ContentEncoding = Encoding.UTF8;
                                using (MemoryStream memoryStream = new MemoryStream())
                                {
                                    memoryStream.Capacity = (int)memoryStream.Length;
                                    wb.SaveAs(memoryStream);
                                    memoryStream.WriteTo(Response.OutputStream);
                                    Response.Flush();
                                    //Response.End();
                                    Response.SuppressContent = true;
                                }
                            }
                        }
                        catch (Exception er)
                        {
                            Response.Write(er.ToString());
                        }
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        String[] pedazos1 = rango.Split('!');
                        pedazos2 = peleadores.Split('!');

                        try
                        {
                            String sql1 = "(select count(*) as total from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "') union all ";
                            sql1 += "(select count(*) as total from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "' )";
                            if (get_dato(sql1))
                            {
                                sql1 = "(select marca,agencia,CONVERT(INT, fuente) as fuente,fuente as [fuentes],count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + aux.Rows[0][0] + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by marca,agencia,fuente) union ";
                                sql1 += "(select marca,agencia,CONVERT(INT, fuente) as fuente,fuente as [fuentes],count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + aux.Rows[1][0] + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "' group by marca,agencia,fuente) order by marca,agencia,CONVERT(INT, fuente)";
                                if (get_dato(sql1))
                                {
                                    for (i = 0; i < aux.Rows.Count; i++)
                                    {
                                        aux.Rows[i][3] = lasfuentes[int.Parse(aux.Rows[i][3].ToString())];
                                    }

                                    aux.Columns.Remove(aux.Columns[2].Caption);
                                    wb.Worksheets.Add(aux, "Porcentajes");
                                }
                            }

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
                                wb.Worksheets.Add(aux, "Dias");
                            }

                            sql1 = "select marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca IN ('" + pedazos2[0] + "','" + pedazos2[2] + "') and agencia IN ('" + pedazos2[1] + "','" + pedazos2[3] + "') group by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT) order by marca,agencia,CAST(ltrim(substring(hora,0,3)) AS INT)";
                            if (get_dato(sql1))
                            {
                                int z = 0, j, x, y, anchura = 11;
                                String cad1;
                                matrix = new String[totalfilas, (2 + 1)];
                                matrix[0, 0] = "HORA";
                                cad1 = "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:90px;'>HORA</td>";
                                for (j = 0; j < 2; j++)
                                {
                                    matrix[0, (j + 1)] = pedazos2[z] + " " + pedazos2[(z + 1)];
                                    cad1 += "<td style='padding: 0px 0px 0px 0px;overflow:hidden;width:" + ((pedazos2[z].Length + pedazos2[(z + 1)].Length) * anchura) + "px;'>" + pedazos2[z] + " " + pedazos2[(z + 1)] + "</td>\n";
                                    z += 2;
                                }

                                cad1 = "<div class='bordo1'><table id='latabla' border='0'><tr>" + cad1 + "</tr></table></div>";
                                /////pan2.Controls.Add(new LiteralControl(cad1));

                                for (j = 0; j < 13; j++) matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";

                                x = 1;
                                y = 1;

                                for (j = 0; j < 4; j++)
                                {
                                    for (i = 8; i <= 20; i++)
                                    {
                                        if (eval3(pedazos2[j], pedazos2[(j + 1)], i.ToString())) matrix[x, y] = valor;
                                        else matrix[x, y] = "0";
                                        x++;
                                    }
                                    j++;
                                    x = 1;
                                    y++;
                                }

                                DataTable dt = new DataTable();
                                for (j = 0; j < (2 + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                                for (i = 1; i < totalfilas; i++)
                                {
                                    DataRow dr = dt.NewRow();
                                    for (j = 0; j < (2 + 1); j++) dr[j] = matrix[i, j];
                                    dt.Rows.Add(dr);
                                }

                                wb.Worksheets.Add(aux, "Matriz De Horarios");
                            }

                            sql1 = "(select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "') union ";
                            sql1 += "(select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "') order by marca,agencia";
                            if (get_dato(sql1))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    aux.Rows[i][8] = lasfuentes[int.Parse(aux.Rows[i][8].ToString())];
                                }
                                wb.Worksheets.Add(aux, "Datos");
                            }

                            Response.Clear();
                            Response.ClearHeaders();
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;filename=Prospectos.xlsx");
                            //Response.ContentEncoding = Encoding.UTF8;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                memoryStream.Capacity = (int)memoryStream.Length;
                                wb.SaveAs(memoryStream);
                                memoryStream.WriteTo(Response.OutputStream);
                                Response.Flush();
                                //Response.End();
                                Response.SuppressContent = true;
                            }
                        }
                        catch (Exception er)
                        {
                            Response.Write(er.ToString());
                        }
                    }
                }
                else if (seccion == "seis")
                {
                    ////if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        try
                        {
                            String ini, fin;
                            String[] pedazos1 = rango.Split('!');
                            pedazos2 = new String[1];
                            pedazos2[0] = "CARONE";
                            ini = pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2];
                            fin = pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5];

                            for (i = 0; i < pedazos2.Length; i++)
                            {
                                sql1 = "select count(*) as total from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)";
                                if (get_dato(sql1))
                                {
                                    totales = int.Parse(aux.Rows[0][0].ToString());
                                }
                                else totales = 0;

                                cad += "(select fuente,count(*) as Prospectos,CONVERT(varchar, ((count(*)*100)/" + totales + ".0),1) as Porcentaje from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  group by fuente ) union ";
                            }

                            cad = cad.Substring(0, (cad.Length - 6));
                            //cad += "order by marca";
                            if (get_dato(cad))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    aux.Rows[i][0] = lasfuentes[int.Parse(aux.Rows[i][0].ToString())];
                                }
                                wb.Worksheets.Add(aux, "Porcentajes");
                            }

                            cad = "select (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  group by (CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END)";
                            if (get_dato(cad))
                            {
                                wb.Worksheets.Add(aux, "Días");
                            }
                            //================================================================================================================
                            int j, x, y;

                            sql1 = "select CAST(ltrim(substring(hora,0,3)) AS INT) as hora,count(*) as prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by CAST(ltrim(substring(hora,0,3)) AS INT) order by CAST(ltrim(substring(hora,0,3)) AS INT)";
                            
                            if (get_dato(sql1))
                            {
                                //cad = aux.Rows[0][0].ToString();
                                //String[] ag = val5(cad).ToString().Split('%');
                                String[] ag = new String[1];
                                ag[0] = "CARONE";
                                matrix = new String[totalfilas, (ag.Length + 1)];
                                matrix[0, 0] = "HORA";
                                for (j = 0; j < ag.Length; j++) matrix[0, (j + 1)] = ag[j];
                                for (j = 0; j < 13; j++) matrix[(j + 1), 0] = eval2((j + 8)) + ":00 Hrs";

                                x = 1;
                                y = 1;

                                for (j = 0; j < ag.Length; j++)
                                {
                                    for (i = 8; i <= 20; i++)
                                    {
                                        if (eval1_1(i.ToString())) matrix[x, y] = valor;
                                        else matrix[x, y] = "0";
                                        x++;
                                    }
                                    x = 1;
                                    y++;
                                }

                                DataTable dt = new DataTable();
                                for (j = 0; j < (ag.Length + 1); j++) dt.Columns.Add(matrix[0, j], typeof(string));

                                for (i = 1; i < totalfilas; i++)
                                {
                                    DataRow dr = dt.NewRow();
                                    for (j = 0; j < (ag.Length + 1); j++) dr[j] = matrix[i, j];
                                    dt.Rows.Add(dr);
                                }

                                wb.Worksheets.Add(dt, "Matriz De Horarios");
                            }
                            //===============================================================================================================

                            if (filtro) cad = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + ini + "', 103) and CONVERT (SmallDateTime, '" + fin + "', 103) and marca='" + lmar + "' and agencia='" + lage + "' order by marca,agencia,id";
                            else cad = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + ini + "', 103) and CONVERT (SmallDateTime, '" + fin + "', 103) order by marca,agencia,id";

                            if (get_dato(cad))
                            {
                                for (i = 0; i < aux.Rows.Count; i++)
                                {
                                    aux.Rows[i][8] = lasfuentes[int.Parse(aux.Rows[i][8].ToString())];
                                }
                                wb.Worksheets.Add(aux, "Datos");
                            }

                            Response.Clear();
                            Response.ClearHeaders();
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;filename=Prospectos.xlsx");
                            //Response.ContentEncoding = Encoding.UTF8;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                memoryStream.Capacity = (int)memoryStream.Length;
                                wb.SaveAs(memoryStream);
                                memoryStream.WriteTo(Response.OutputStream);
                                Response.Flush();
                                //Response.End();
                                Response.SuppressContent = true;
                            }
                        }
                        catch (Exception er)
                        {
                            Response.Write(er.ToString());
                        }
                    }
                }
                else if (seccion == "once")
                {
                    if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        //Response.Write(Request.QueryString["rango"] + "      " + Request.QueryString["agencia"]);
                        pedazos1 = Request.QueryString["rango"].Split('!');
                        pedazos2 = Request.QueryString["agencia"].Split('!');
                        String sql = "";
                        if (pedazos2[0] == "TOTAL CARONE") sql = "select marca,agencia,vendedor,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by marca,agencia,vendedor order by marca,agencia,count(*) desc";
                        else if (pedazos2[1] == "TODAS") sql = "select agencia,vendedor,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by agencia,vendedor order by agencia,count(*) desc";
                        else sql = "select vendedor,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by vendedor order by count(*) desc";
                        if (get_dato(sql))
                        {
                            wb = new XLWorkbook();
                            wb.Worksheets.Add(aux, "Vendedores");
                            Response.Clear();
                            Response.ClearHeaders();
                            Response.Buffer = true;
                            Response.Charset = "";
                            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                            Response.AddHeader("content-disposition", "attachment;filename=Vendedores.xlsx");
                            //Response.ContentEncoding = Encoding.UTF8;
                            using (MemoryStream memoryStream = new MemoryStream())
                            {
                                memoryStream.Capacity = (int)memoryStream.Length;
                                wb.SaveAs(memoryStream);
                                memoryStream.WriteTo(Response.OutputStream);
                                Response.Flush();
                                //Response.End();
                                Response.SuppressContent = true;
                            }                            
                        }//end get dato
                    }
                }
                else if (seccion == "trece")
                {
                    if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        String sql2 = "", sql3 = "";
                        //Response.Write(Request.QueryString["rango"] + "      " + Request.QueryString["agencia"]);
                        pedazos1 = Request.QueryString["rango"].Split('!');
                        pedazos2 = Request.QueryString["agencia"].Split('!');
                        if (pedazos2[0] == "TOTAL CARONE")
                        {
                            sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by acuenta order by count(*) desc";
                            sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                            sql3 = "select vendedor,acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by marca,agencia,vendedor,acuenta order by count(*) desc";
                        }
                        else if (pedazos2[1] == "TODAS")
                        {
                            sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by acuenta order by count(*) desc";
                            sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                            sql3 = "select vendedor,acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by vendedor,acuenta order by count(*) desc";
                        }
                        else
                        {
                            sql1 = "select acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by acuenta order by count(*) desc";
                            sql2 = "select id,nombre,telefono,email,vendedor,fecha,hora from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and acuenta='Si' order by CONVERT(SmallDateTime, fecha, 103),vendedor";
                            sql3 = "select vendedor,acuenta,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by vendedor,acuenta order by count(*) desc";
                        }

                        if (get_dato(sql2))
                        {
                            wb.Worksheets.Add(aux, "acuenta_si");
                            if (get_dato(sql1))
                            {
                                wb.Worksheets.Add(aux, "sumatoria");
                                if (get_dato(sql3))
                                {
                                    wb.Worksheets.Add(aux, "vendedores");
                                    Response.Clear();
                                    Response.ClearHeaders();
                                    Response.Buffer = true;
                                    Response.Charset = "";
                                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                    Response.AddHeader("content-disposition", "attachment;filename=Prospectos_acuenta.xlsx");
                                    //Response.ContentEncoding = Encoding.UTF8;
                                    using (MemoryStream memoryStream = new MemoryStream())
                                    {
                                        memoryStream.Capacity = (int)memoryStream.Length;
                                        wb.SaveAs(memoryStream);
                                        memoryStream.WriteTo(Response.OutputStream);
                                        Response.Flush();
                                        //Response.End();
                                        Response.SuppressContent = true;
                                    }
                                }
                            }
                        }


                    }
                }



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



    }
}