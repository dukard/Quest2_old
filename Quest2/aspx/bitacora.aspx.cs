using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class bitacora : System.Web.UI.Page
    {
        Boolean sindato = false;
        DataTable aux;
        String depto, tabla = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                //Response.Write(Request.QueryString["rango"]);
                String[] pedazos1 = Request.QueryString["rango"].ToString().Split('!');
                depto = Request.QueryString["depto"];

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "Tbitacora";
                    else if (depto.Trim() == "seminuevos") tabla = "Tbitacora2";
                    else if (depto.Trim() == "golfonuevos") tabla = "Tbitacora3";
                }

                String sql = "select * from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime,'" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) order by CONVERT(SmallDateTime, fecha, 103),id";
                if (get_dato(sql))
                {
                    gv.DataSource = aux;
                    gv.DataBind();
                }
            }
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

                /*for (i = 0; i < e.Row.Cells.Count; i++)
                {
                    if (e.Row.Cells[i].Text == "0") e.Row.Cells[i].CssClass = "estilo1";
                    else e.Row.Cells[i].Style.Add("text-align", "center");
                }*

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;*/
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