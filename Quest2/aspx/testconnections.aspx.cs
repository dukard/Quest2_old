using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Oracle.ManagedDataAccess.Client;


namespace Quest2.aspx
{
    public partial class testconnections : System.Web.UI.Page
    {
        private OracleConnection cnx;
        private String cns,error = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (conectar2())
                {                    
                    try
                    {
                        DataTable dt;
                        
                        OracleCommand cmd = new OracleCommand(t1.Text.Trim(), cnx);
                        OracleDataAdapter Da = new OracleDataAdapter(cmd);
                        dt = new DataTable();
                        Da.Fill(dt);
                        gv.DataSource = dt;
                        gv.DataBind();
                        cnx.Close();
                        cnx.Dispose();
                        cnx = null;
                        cmd.Dispose();
                        cmd = null;
                        Da.Dispose();
                        Da = null;
                        return;
                    }
                    catch (Exception ex)
                    {
                        Response.Write("<center>Excepción1 " + ex.ToString() + "</center>");
                        error = ex.ToString();
                        cnx.Close();
                        cnx.Dispose();
                        cnx = null;
                        return;
                    }
                }
                else Response.Write("<center>No Abrió</center>");
                
            }
        }

        private bool conectar2()
        {
            try
            {
                cns = "Data Source=192.168.11." + t2.Text.Trim() + ":1521/SISTEMAS;User Id=CARONE;password=CARONE";
                cnx = new OracleConnection(cns);
                cnx.Open();
                return (cnx.State == ConnectionState.Open);
            }
            catch (Exception ex)
            {
                error = ex.ToString();
                Response.Write("<center>Excepción2 " + error + "</center>");
                if (cnx.State == ConnectionState.Open) cnx.Close();
                cnx.Dispose();
                cnx = null;
                return false;
            }
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            int i;

            if (e.Row.DataItemIndex > -1)
            {
                if (e.Row.DataItemIndex == 0)
                {
                    //for (i = 0; i < e.Row.Cells.Count; i++) gv.HeaderRow.Cells[i].CssClass = "estilo2";
                }

                /*for (i = 0; i < e.Row.Cells.Count; i++)
                {
                    if (e.Row.Cells[i].Text == "0") e.Row.Cells[i].CssClass = "estilo1";
                    else e.Row.Cells[i].Style.Add("text-align", "center");
                }*

                e.Row.Cells[3].HorizontalAlign = HorizontalAlign.Center;*/
            }
        }

        

    }
}