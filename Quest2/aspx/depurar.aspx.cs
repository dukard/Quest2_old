using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Data;
using qlibrary5;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class depurar : System.Web.UI.Page
    {
        DataTable vendedores, aux;
        Boolean sindato;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                /*String sql = "select id,nombre from Tvendedor where id > 1352 and marc=''";
                if (get_dato(sql))
                {
                    int i, j = 0;
                    wfunciones1 obj2 = new wfunciones1();
                    vendedores = aux.Copy();
                    for (i = 0; i < vendedores.Rows.Count; i++)
                    {
                        sql = "select marca,agencia from Tfuentes with (nolock) where vendedor='" + vendedores.Rows[i][1] + "'";
                        if (get_dato(sql))
                        {
                            //Response.Write(i + ".- " + aux.Rows[0][0] + "  " + aux.Rows[0][1] + "<br />");
                            if (obj2.data("update", "", "marc = '" + aux.Rows[0][0] + "', agen = '" + aux.Rows[0][1] + "'", "Tvendedor", " id=" + vendedores.Rows[i][0]))
                            {
                                //
                            }
                        }
                    }
                }*/

                /*String sql = "select distinct vendedor from tfuentes where id > 67619";
                if (get_dato(sql))
                {
                    //gv.DataSource = aux;
                    //gv.DataBind();

                    int i, j = 0;
                    wfunciones1 obj2 = new wfunciones1();
                    vendedores = aux.Copy();
                    for (i = 0; i < vendedores.Rows.Count; i++)
                    {
                        sql = "select nombre from Tvendedor with (nolock) where nombre='" + vendedores.Rows[i][0] + "'";
                        if (!get_dato(sql))
                        {
                            if (sindato)
                            {
                                if (obj2.data("insert", "", "'','',0,'" + vendedores.Rows[i][0] + "',''", "Tvendedor", ""))
                                {
                                    j++;
                                }
                            }
                        }
                    }

                    Response.Write(j + " registros ingresados, de " + i);
                }*/
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }

        }


        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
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