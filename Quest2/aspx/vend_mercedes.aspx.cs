using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using qlibrary8;

namespace Quest2.aspx
{
    public partial class vend_mercedes : System.Web.UI.Page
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
            else llena_datos();

        }


        protected void llena_datos()
        {
            qfunciones8 obj = new qfunciones8();
            try
            {
                if (obj.show_vendedores2())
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
            qfunciones8 obj = new qfunciones8();
            try
            {
                laberror.Text = "";
                laberror.Visible = false;
                if (!obj.insert_vendedores2(t1.Text.Trim().ToUpper(), t2.Text.Trim().ToUpper(), t3.Text.Trim().ToUpper(), t4.Text.Trim().ToUpper(), t5.Text.Trim().ToUpper(), t6.Text.Trim().ToUpper()))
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
            qfunciones8 obj = new qfunciones8();
            try
            {
                laberror.Visible = false;
                if (!obj.editar_vendedores2(int.Parse(ids.Value), t1.Text.Trim().ToUpper(), t2.Text.Trim().ToUpper(), t3.Text.Trim().ToUpper(), t4.Text.Trim().ToUpper(), t5.Text.Trim().ToUpper(), t6.Text.Trim().ToUpper()))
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
            qfunciones8 obj = new qfunciones8();
            try
            {
                laberror.Visible = false;
                if (!obj.borrar_vendedores2(int.Parse(ids.Value)))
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
                    /*if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Id";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Nombre";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Teléfono";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Email";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Vendedor";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Fuente";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Fecha";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "Hora";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[8].Text = "A Cuenta";
                        gv.HeaderRow.Cells[8].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[9].Text = "Modelo";
                        gv.HeaderRow.Cells[9].HorizontalAlign = HorizontalAlign.Left;
                    }*/


                    int j;
                    Panel div;
                    String ids;

                    for (j = 0; j < e.Row.Cells.Count; j++)
                    {
                        div = new Panel();
                        ids = e.Row.Cells[j].Text.ToString();
                        div.ID = "nek" + j + "_" + ids;
                        div.Controls.Add(new LiteralControl(ids));
                        e.Row.Cells[j].Text = "";
                        e.Row.Cells[j].Controls.Add(div);
                        div = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }







    }
}