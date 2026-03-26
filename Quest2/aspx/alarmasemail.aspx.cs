using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using qlibrary11;

namespace Quest2.aspx
{
    public partial class alarmasemail : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "ok") editar();
                    cmd.Value = "";
                    llena_datos();
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                if ((Request.QueryString["iduser"] != null) || (Request.QueryString["iduser"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != ""))
                {
                    iduser.Value = Request.QueryString["iduser"];
                    marc.Value = Request.QueryString["marca"];
                    agen.Value = Request.QueryString["agencia"];
                    llena_datos();
                }
            }

        }


        protected void llena_datos()
        {
            qfunciones11 obj = new qfunciones11();
            try
            {               
                if (obj.show_facebook(marc.Value, agen.Value))
                {
                    if (obj.dt.Rows.Count == 1)
                    {
                        ids.Value = obj.dt.Rows[0][0].ToString();
                        t1.Text = obj.dt.Rows[0][3].ToString();
                        t2.Text = obj.dt.Rows[0][4].ToString();
                        t3.Text = obj.dt.Rows[0][5].ToString();
                        t4.Text = obj.dt.Rows[0][6].ToString();
                        t5.Text = obj.dt.Rows[0][7].ToString();
                        t6.Text = obj.dt.Rows[0][8].ToString();
                    }
                }                
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }       

        protected void editar()
        {
            qfunciones11 obj = new qfunciones11();
            try
            {
                if (!obj.editar_facebook(int.Parse(ids.Value), t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), t4.Text.Trim(), t5.Text.Trim(), t6.Text.Trim()))
                {
                    Response.Write(obj.error);
                }
                
                obj = null;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

              
        




    }
}