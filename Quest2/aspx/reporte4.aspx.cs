using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using intra_library;

namespace Quest2.aspx
{
    public partial class reporte4 : System.Web.UI.Page
    {
        DataTable dt1, dt2;

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void guion()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select distinct marca from tfuentes with (nolock) order by marca"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        dt1 = obj.dt.Copy();
                        obj.dt.Dispose();
                        int i;
                        StringBuilder js = new StringBuilder();
                        String cad = "var combo = [", marcas = "";

                        for (i = 0; i < dt1.Rows.Count; i++)
                        {
                            cad += "'" + dt1.Rows[i][0] + "',";
                            marcas += dt1.Rows[i][0] + "%";
                        }

                        cad = cad.Substring(0, (cad.Length - 1));
                        marcs.Value = marcas.Substring(0, (marcas.Length - 1));
                        cad += "];\n";
                        if (obj.conexion("cons", "select marca,agencia from tfuentes with (nolock) group by marca,agencia order by marca,agencia"))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos</center>");
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else
                            {
                                dt2 = obj.dt.Copy();
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                                cad += "var marcas = [\n";

                                for (i = 0; i < dt2.Rows.Count; i++) cad += "['" + dt2.Rows[i][0] + "', '" + dt2.Rows[i][1] + "'],";

                                cad = cad.Substring(0, (cad.Length - 1));
                                cad += "];\n";
                                js.Append(cad);
                                Response.Write(js);
                            }
                        }
                        else
                        {
                            Response.Write("<center>" + obj.error + "</center>");
                            obj.dt.Dispose();
                            obj.error = null;
                            obj = null;
                        }
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected String data_select(String cad, String iden, int cuantos)
        {
            return "";
        }



 
    }
}