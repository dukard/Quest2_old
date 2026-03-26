using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using qlibrary7;

namespace Quest2.aspx
{
    public partial class razon : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "nuevo") nuevo();
                    if (cmd.Value == "editar") editar();
                    if (cmd.Value == "borrar") borrar();
                    if (!laberror.Visible)
                    {
                        cmd.Value = "";
                        llena_datos();
                    }
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                llena_datos();
            }

        }


        protected void llena_datos()
        {
            qfunciones7 obj = new qfunciones7();
            try
            {
                if (obj.show_info())
                {
                    gv3.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    gv3.DataBind();
                }
                else
                {
                    if (obj.error != "Sin Datos")
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                    }
                }

                if (obj.show_razon())
                {
                    gv.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    gv.DataBind();
                }
                else
                {
                    if (obj.error == "Sin Datos")
                    {
                        obj = null;
                        pan3.Visible = false;
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                    }
                    else
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void nuevo()
        {
            qfunciones7 obj = new qfunciones7();
            try
            {
                laberror.Text = "";
                laberror.Visible = false;
                if (!obj.insert_razon(t3.Text.Trim(),marca.Value, agencia.Value))
                {
                    Response.Write(obj.error);
                }

                pan3.Visible = true;
                obj = null;

            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void editar()
        {
            qfunciones7 obj = new qfunciones7();
            try
            {
                laberror.Visible = false;
                if (!obj.editar_razon(int.Parse(ids.Value), t3.Text.Trim()))
                {
                    Response.Write(obj.error);
                }

                pan3.Visible = true;
                obj = null;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void borrar()
        {
            qfunciones7 obj = new qfunciones7();
            try
            {
                laberror.Visible = false;
                if (!obj.borrar_razon(int.Parse(ids.Value)))
                {
                    Response.Write(obj.error);
                }

                pan3.Visible = true;
                obj = null;

            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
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
                        gv.HeaderRow.Cells[1].Text = "Marca";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Agencia";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Razon";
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
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void data_enlace3(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv3.HeaderRow.Cells[0].Text = "Id";
                        gv3.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[1].Text = "Marca";
                        gv3.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[2].Text = "Agencia";
                        gv3.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "wa0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa2_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[2].Text.Trim()));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }


    }
}