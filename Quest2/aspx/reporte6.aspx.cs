using System;
using System.IO;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using ClosedXML.Excel;
using qlibrary5;
using wlibrary;

namespace Quest2.aspx
{
    public partial class reporte6 : System.Web.UI.Page
    {
        DataTable aux;
        Boolean sindato;
        String sql;
        String[] pedazos1;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["rango"] + "  " + Request.QueryString["marca"]);
            if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
            {
                rango.Value = Request.QueryString["rango"];
                pedazos1 = rango.Value.Split('!');

                sql = "select * from Tprospectoseventos with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) order by eventonombre,usermarca,useragencia,CONVERT(SmallDateTime, fecha, 103),id";
                if (get_dato(sql))
                {
                    gv.DataSource = aux;
                    gv.DataBind();

                        //////////   start export
                        if (cmd.Value == "export1")
                        {
                            var wb = new XLWorkbook();
                            wb.Worksheets.Add(aux, "Prospectos");
                                
                                Response.Clear();
                                Response.ClearHeaders();
                                Response.Buffer = true;
                                Response.Charset = "";
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.AddHeader("content-disposition", "attachment;filename=prospectos.xlsx");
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

                        ///////////////////////////  end export
                }
            }
       

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int i;
                Panel div;
                String ids;

                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {

                        for (i = 0; i < gv.HeaderRow.Cells.Count; i++)
                        {
                            //gv.HeaderRow.Cells[i].Text = "";
                            gv.HeaderRow.Cells[i].HorizontalAlign = HorizontalAlign.Left;
                        }

                    }

                    ids = e.Row.Cells[0].Text.ToString();

                    for (i = 0; i < gv.HeaderRow.Cells.Count; i++)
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