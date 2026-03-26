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
    public partial class modelos2 : System.Web.UI.Page
    {
        Boolean sindato = false, exportar = false;
        DataTable aux;
        int total = 0, j;
        String depto,tabla="";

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
                if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
                {
                    //Response.Write(Request.QueryString["rango"] + "      " + Request.QueryString["agencia"]);
                    rango.Value = Request.QueryString["rango"].ToString();
                    agencia.Value = Request.QueryString["agencia"].ToString();

                    depto = Request.QueryString["depto"];

                    if (depto.Trim() != "")
                    {
                        if (depto.Trim() == "nuevos") tabla = "tfuentes";
                        else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                        else if (depto.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";
                    }

                    quetabla.Value = tabla;

                    llena();
                }
            }
        }

        private void llena()
        {
            String[] pedazos1 = rango.Value.Split('!');
            String[] pedazos2 = agencia.Value.Split('!');
            int i;
            String sql = "";

            try
            {
                if (pedazos2[0] == "TOTAL CARONE") sql = "select row_number() over (order by count(*) desc) as Número,modelo,count(*) as Prospectos,modelo as promedio from " + quetabla.Value + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by modelo";
                else if (pedazos2[1] == "TODAS") sql = "select row_number() over (order by count(*) desc) as Número,modelo,count(*) as Prospectos,modelo as promedio from " + quetabla.Value + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' group by modelo";
                else sql = "select row_number() over (order by count(*) desc) as Número,modelo,count(*) as Prospectos,modelo as promedio from " + quetabla.Value + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by modelo";
                    
                if (get_dato(sql))
                {
                    //tabla.Rows.Add(i, sql);
                    //aux.Columns.RemoveAt(4);
                    for (i = 0; i < aux.Rows.Count; i++) total += int.Parse(aux.Rows[i][2].ToString());
                    gv.DataSource = aux;
                    gv.DataBind();
                    if (exportar)
                    {
                        var wb = new XLWorkbook();
                        wb.Worksheets.Add(aux, "Vendedores");
                        Response.Clear();
                        Response.ClearHeaders();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=Modelos.xlsx");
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
            if (e.Row.DataItemIndex > -1)
            {
                /*if (e.Row.DataItemIndex == 0)
                {
                    gv.HeaderRow.Cells[0].Text = "Id";
                    gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                    gv.HeaderRow.Cells[1].Text = "Marca";
                    gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                    gv.HeaderRow.Cells[2].Text = "Agencia";
                    gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                }*/

                //e.Row.Cells[j].Text = e.Row.Cells[j].ToString("00.00");
                e.Row.Cells[3].Text = ((float.Parse(e.Row.Cells[2].Text) / (float)total) * 100).ToString("00.00") + " %";
                e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Center;
                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;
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