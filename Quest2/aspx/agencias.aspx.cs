using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wlibrary;

namespace Quest2.aspx
{
    public partial class agencias : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            wfunciones obj = new wfunciones();
            try
            {
                if (obj.las_agencias())
                {
                    gv.DataSource = obj.dt;
                    gv.DataBind();
                    obj.dt.Dispose();
                    obj = null;
                }                
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                if (e.Row.DataItemIndex == 0)
                {
                    gv.HeaderRow.Cells[0].Text = "MARCA";
                    gv.HeaderRow.Cells[1].Text = "AGENCIA";
                }
            }
        }




    }
}