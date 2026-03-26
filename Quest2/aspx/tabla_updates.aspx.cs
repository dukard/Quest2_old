using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class tabla_updates : System.Web.UI.Page
    {
        DataTable aux;
        Boolean sindato;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    laberror.Text = "";
                    if (cmd.Value == "nuevo") nuevo();
                    if (cmd.Value == "editar") editar();
                    if (cmd.Value == "borrar") borrar();
                    
                    if (laberror.Text=="") llena_datos();
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else llena_datos();

        }


        protected void llena_datos()
        {
            String sql = "select * from tabla_updates with (nolock) order by id";
            if (get_dato(sql))
            {
                gv.DataSource = aux;
                aux.Dispose();
                gv.DataBind();
            }
            else
            {
                if (sindato)
                {
                    cmd.Value = "sin datos";
                    Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                }
            }
        }

        protected void nuevo()
        {
            laberror.Visible = false;
            if (dato("insert", "", "'" + t1.Text.Trim() + "','" + t2.Text.Trim() + "','" + t3.Text.Trim() + "','" + t4.Text.Trim() + "'", "tabla_updates", ""))
            {
                
            }
        }

        protected void editar()
        {
            laberror.Visible = false;
            if (dato("update", "", "clave='" + t1.Text.Trim() + "',version='" + t2.Text.Trim() + "',metodowebserv='" + t3.Text.Trim() + "',parametros='" + t4.Text.Trim() + "'", "tabla_updates", "id=" + ids.Value))
            {
                
            }
        }

        protected void borrar()
        {
            laberror.Visible = false;
            if (dato("delete", "", "", "tabla_updates", "id=" + ids.Value))
            {
                
            }
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Id";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Clave";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Versión";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Método";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Parámetros";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[2].Text.Trim()));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text.Trim()));
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[3].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek4_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[4].Text.Trim()));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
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

        private Boolean dato(String cmd, String columnas, String values, String tabla, String where)
        {
            qfunciones5 obj = new qfunciones5();
            try
            {
                if (obj.data(cmd, columnas, values, tabla, where))
                {
                    obj = null;
                    return true;
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    laberror.Text = obj.error;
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