using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using library2;
using intra_library;

namespace Quest2.aspx
{
    public partial class impprosp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";


            if (Page.IsPostBack)
            {
                if (cmd.Value == "upload") importar();                
            }
        }

        protected void importar()
        {
            try
            {
                funciones2 obj = new funciones2();
                funciones obj2 = new funciones();
                int i;
                if (obj.conexion("cons", "select * from tfuentes2 order by id"))
                {
                    for (i = 0; i < obj.dt.Rows.Count; i++)
                    {
                        if (!obj2.conexion("mod", "insert into Tfuentes values('" + obj.dt.Rows[i][1] + "' ,'" + obj.dt.Rows[i][2] + "','" + obj.dt.Rows[i][3] + "' ,'" + obj.dt.Rows[i][4] + "','" + obj.dt.Rows[i][5] + "','" + obj.dt.Rows[i][6] + "','" + obj.dt.Rows[i][7] + "','" + obj.dt.Rows[i][8] + "','" + obj.dt.Rows[i][9] + "','" + obj.dt.Rows[i][10] + "')"))
                        {
                            Response.Write(i + ".-  " + obj2.error);
                            return;
                        }
                    }

                    obj.dt.Dispose();

                    if (obj2.conexion("cons", "select * from tfuentes order by id"))
                    {
                        gv1.DataSource = obj2.dt;
                        gv1.DataBind();
                        obj2.dt.Dispose();
                    }
                    else
                    {
                        Response.Write(obj2.error);
                        return;
                    }
                }
                else
                {
                    Response.Write(obj.error);
                    obj = null;
                    return;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }            
        }

        



    }
}