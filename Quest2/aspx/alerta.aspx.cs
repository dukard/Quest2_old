using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Quest2.aspx
{
    public partial class alerta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["pregunta"] != null) || (Request.QueryString["pregunta"] != "") || (Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["hseries"] != null) || (Request.QueryString["hseries"] != "") || (Request.QueryString["totales"] != null) || (Request.QueryString["totales"] != ""))
            {
                lapregunta.Value = Request.QueryString["pregunta"];
                losdatos.Value = Request.QueryString["datos"];
                hseries.Value = Request.QueryString["hseries"];
                lostotales.Value = Request.QueryString["totales"];
            }
        }
    }
}