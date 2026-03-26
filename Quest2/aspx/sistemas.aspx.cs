using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using qlibrary5;
using ClosedXML.Excel;
using System.IO;

namespace Quest2.aspx
{
    public partial class sistemas : System.Web.UI.Page
    {
        Boolean sindato = false,exportar=false;
        DataTable aux;
        String depto,tabla2="";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (cmd.Value == "export")
                {
                    exportar = true;
                    llena();
                }
            }
            else
            {
                if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
                {
                    rango.Value = Request.QueryString["rango"].ToString();
                    depto = Request.QueryString["depto"];

                    if (depto.Trim() != "")
                    {
                        if (depto.Trim() == "nuevos") tabla2 = "tfuentes";
                        else if (depto.Trim() == "seminuevos") tabla2 = "tfuentes3";
                        else if (depto.Trim() == "golfonuevos") tabla2 = "Tfuentesgolfo";
                    }

                    latabla2.Value = tabla2;

                    llena();
                }
            }
        }

        private void llena()
        {
            String[] pedazos1 = rango.Value.Split('!');

            int i = 0, j;
            String ini, fin, sql = "", mar, age, agencias;
            DateTime myDate;
            DataTable tabla = new DataTable();
            String[] ag;
            DataRow newRow;

            try
            {
                ini = pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2];
                fin = pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5];
                sql = "select marca,agencia,fecha,count(*) as prospectos,CONVERT(SmallDateTime, fecha, 103) from " + latabla2.Value + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + ini + "', 103) and CONVERT(SmallDateTime,'" + fin + "', 103) group by marca,agencia,CONVERT(SmallDateTime, fecha, 103),fecha order by marca,agencia,CONVERT(SmallDateTime, fecha, 103)";
                if (get_dato(sql))
                {
                    if (DateTime.TryParse(ini, out myDate))
                    {
                        tabla.Columns.Add("FILA", typeof(int));
                        tabla.Columns.Add("FECHA", typeof(string));
                        mar = aux.Rows[0][0].ToString();
                        age = aux.Rows[0][1].ToString();
                        agencias = mar + "%" + age + "#";
                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (!((mar == aux.Rows[i][0].ToString()) && (age == aux.Rows[i][1].ToString())))
                            {
                                tabla.Columns.Add(mar + "\n" + age, typeof(string));
                                mar = aux.Rows[i][0].ToString();
                                age = aux.Rows[i][1].ToString();
                                agencias += mar + "%" + age + "#";
                            }
                        }

                        agencias = agencias.Substring(0, (agencias.Length - 1));
                        ag = agencias.Split('#');
                        i = 1;
                        sql = myDate.ToString().Substring(0, 10);
                        while (sql != fin)
                        {
                            newRow = tabla.NewRow();
                            newRow[0] = i;
                            newRow[1] = sql;
                            for (j = 0; j < (ag.Length - 1); j++)
                            {
                                newRow[(j + 2)] = val1(sql, ag[j].ToString());
                            }
                            tabla.Rows.Add(newRow);
                            //tabla.Rows.Add(i, sql,val1(sql));
                            myDate = myDate.AddDays(1);
                            sql = myDate.ToString().Substring(0, 10);
                            i++;
                        }
                        newRow = tabla.NewRow();
                        newRow[0] = i;
                        newRow[1] = sql;
                        for (j = 0; j < (ag.Length - 1); j++)
                        {
                            newRow[(j + 2)] = val1(sql, ag[j].ToString());
                        }
                        tabla.Rows.Add(newRow);
                    }
                    else Response.Write("falló parseo de fecha");
                    
                    //tabla.Rows.Add(i, sql);
                    //aux.Columns.RemoveAt(4);
                    gv.DataSource = tabla;
                    gv.DataBind();
                    if (exportar)
                    {
                        var wb = new XLWorkbook();
                        wb.Worksheets.Add(tabla, "Reporte");
                        Response.Clear();
                        Response.ClearHeaders();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=Reporte.xlsx");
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
                        exportar = false;
                    }
                }//end get dato
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private String val1(String fecha, String agencia)
        {
            String[] pedazos = agencia.Split('%');
            int z;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((fecha == aux.Rows[z][2].ToString()) && (pedazos[0] == aux.Rows[z][0].ToString()) && (pedazos[1] == aux.Rows[z][1].ToString()))
                {
                    return aux.Rows[z][3].ToString();
                }
            }

            return "0";
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            int i;

            if (e.Row.DataItemIndex > -1)
            {
                if (e.Row.DataItemIndex == 0)
                {
                    for (i = 0; i < e.Row.Cells.Count; i++) gv.HeaderRow.Cells[i].CssClass = "estilo2";
                }

                for (i = 0; i < e.Row.Cells.Count; i++)
                {
                    if (e.Row.Cells[i].Text == "0") e.Row.Cells[i].CssClass = "estilo1";
                    else e.Row.Cells[i].Style.Add("text-align", "center");
                }

                //e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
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