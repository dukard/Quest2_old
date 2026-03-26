using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using qlibrary4;

namespace Quest2.aspx
{
    public partial class agenandroid : System.Web.UI.Page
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
            qfunciones4 obj = new qfunciones4();
            try
            {
                if (obj.info_combo("agencia", "tagencias2"))
                {
                    ddl1.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    ddl1.DataValueField = "agencia";
                    ddl1.DataTextField = "agencia";
                    ddl1.DataBind();
                }
                else
                {
                    Response.Write(obj.error);
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj.error = null;
                    return;
                }

                if (obj.show_tipos())
                {
                    counter.Value = obj.dt.Rows.Count.ToString();
                    gv.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    gv.DataBind();
                }
                else
                {
                    counter.Value = "0";
                    if (obj.error == "Sin Datos")
                    {
                        pan3.Visible = false;
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                    }
                    else
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                        obj.dt = null;
                    }
                }
                if (obj.show_fotos())
                {
                    int i;
                    string cad = "";
                    Panel div;
                    for (i = 0; i < obj.dt.Rows.Count; i++)
                    {
                        cad += "<img id='" + obj.dt.Rows[i][0].ToString() + "' alt='' class='pict' src='../img/ubi1/" + obj.dt.Rows[i][0].ToString() + "' width='150' height='150' />&nbsp;";
                        cad += "<img id='" + obj.dt.Rows[i][1].ToString() + "' alt='' class='pict' src='../img/ubi1/" + obj.dt.Rows[i][1].ToString() + "' width='150' height='150' />&nbsp;";
                    }

                    div = new Panel();
                    div.Controls.Add(new LiteralControl(cad));
                    fotos.Controls.Add(div);
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                }
                else obj = null;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void nuevo()
        {
            qfunciones4 obj = new qfunciones4();
            try
            {
                laberror.Visible = false;
                if (!obj.insert_tipo(ddl1.Text, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), t4.Text.Trim(), fot1.Value, fot2.Value, t7.Text.Trim(), t8.Text.Trim()))
                {
                    Response.Write(obj.error);
                }

                pan3.Visible = true;
                obj = null;
                cmd.Value = "";

            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void editar()
        {
            qfunciones4 obj = new qfunciones4();
            try
            {
                laberror.Visible = false;
                if (!obj.editar_tipo(int.Parse(ids.Value), ddl1.Text, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), t4.Text.Trim(), t7.Text.Trim(), t8.Text.Trim()))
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
            qfunciones4 obj = new qfunciones4();
            try
            {
                laberror.Visible = false;
                if (!obj.borrar_tipo(int.Parse(ids.Value)))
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
                        gv.HeaderRow.Cells[2].Text = "Lugar";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Coord1";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Coord2";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Tel";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Fac";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "Croq";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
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

                    div = new Panel();
                    div.ID = "nek5_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[5].Text.Trim()));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek6_" + ids;
                    div.Controls.Add(new LiteralControl("<img id='foto1" + ids + "' alt='" + e.Row.Cells[6].Text.Trim() + "' width='100' height='100' src='../img/ubi1/" + e.Row.Cells[6].Text.Trim() + "' />"));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek7_" + ids;
                    div.Controls.Add(new LiteralControl("<img id='foto2" + ids + "' alt='" + e.Row.Cells[7].Text.Trim() + "' width='100' height='100' src='../img/ubi1/" + e.Row.Cells[7].Text.Trim() + "' />"));
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[7].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek8_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[8].Text.Trim()));
                    e.Row.Cells[8].Text = "";
                    e.Row.Cells[8].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek9_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[9].Text.Trim()));
                    e.Row.Cells[9].Text = "";
                    e.Row.Cells[9].Controls.Add(div);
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