using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Profile;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using qlibrary2;

namespace Quest2
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!ClientScript.IsStartupScriptRegistered("hora"))
            {
                Page.ClientScript.RegisterStartupScript(this.GetType(), "hora", "ponerhora();", true);
            }
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            qfunciones2 obj = new qfunciones2();
            try
            {
                if(Page.IsValid)
                {
                    if (obj.login_me(tblogin.Text.Trim(), tbpass.Text.Trim(),fecha.Value,hora.Value))
                    {
                        FormsAuthentication.RedirectFromLoginPage(tblogin.Text, false);
                        if (obj.ident == 1) Response.Redirect("~/aspx/" + obj.url,true);
                        else if (obj.url == "reporte.aspx") Response.Redirect("~/aspx/" + obj.url,true);
                        else Response.Redirect("~/aspx/" + obj.url + "?ident=" + obj.ident.ToString() + "&marc=" + obj.marc + "&agen=" + obj.agen,true);
                    }
                    else
                    {
                        laberror.Text = obj.error;
                        obj.error = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }

        }
    }
}