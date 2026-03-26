using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class reporte2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["ident"] + "  " + Request.QueryString["marc"] + "  " + Request.QueryString["agen"]);
            lmar.Value = Request.QueryString["marc"];
            lage.Value = Request.QueryString["agen"];
        }

        protected void guion2()
        {
            qfunciones5 obj = new qfunciones5();
            try
            {
                int i;
                if (obj.show_sql("select distinct marca from tfuentes with (nolock) order by marca"))
                {
                    StringBuilder js = new StringBuilder();
                    String cad = "var combo = [", marcas = "";

                    for (i = 0; i < obj.dt.Rows.Count; i++)
                    {
                        cad += "'" + obj.dt.Rows[i][0] + "',";
                        marcas += obj.dt.Rows[i][0] + "%";
                    }

                    cad = cad.Substring(0, (cad.Length - 1));
                    marcs.Value = marcas.Substring(0, (marcas.Length - 1));
                    cad += "];\n";
                    if (obj.show_sql("select marca,agencia from tfuentes with (nolock) group by marca,agencia order by marca,agencia"))
                    {
                        cad += "var marcas = [\n";

                        for (i = 0; i < obj.dt.Rows.Count; i++) cad += "['" + obj.dt.Rows[i][0] + "', '" + obj.dt.Rows[i][1] + "'],";

                        cad = cad.Substring(0, (cad.Length - 1));
                        cad += "];\n";
                        js.Append(cad);
                        Response.Write(js);
                    }
                    else Response.Write("<center>" + obj.error + "</center>");
                }
                else Response.Write("<center>" + obj.error + "</center>");
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }



        
    }
}