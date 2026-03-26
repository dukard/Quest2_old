using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using qlibrary5;
using qlibrary7;

namespace Quest2.aspx
{
    public partial class alta_redes : System.Web.UI.Page
    {
        DataTable aux;
        Boolean sindato;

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
                    }
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }

            llena_datos();

        }


        protected void llena_datos()
        {
            qfunciones7 obj2 = new qfunciones7();

            if (obj2.show_info())
            {
                gv3.DataSource = obj2.dt;
                obj2.dt.Dispose();
                obj2.dt = null;
                gv3.DataBind();
            }
            else
            {
                if (obj2.error != "Sin Datos")
                {
                    Response.Write(obj2.error);
                    obj2.dt.Dispose();
                }
            }

            string sql = "select * from catalogo3 with (nolock) order by marca,agencia";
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
                    pan3.Visible = false;
                    if (press.Value != "ok") Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                }
            }

        }

        protected void nuevo()
        {
            laberror.Visible = false;

            try
            {
                pan3.Visible = true;

                if (!dato("insert", "", "'" + hmarca .Value + "','" + hagencia.Value + "','" + trs1.Text.Trim() + "','" + trs2.Text.Trim() + "','" + trs3.Text.Trim() + "','" + trs4.Text.Trim() + "','" + trs5.Text.Trim() + "','" + trs6.Text.Trim() + "','" + trs7.Text.Trim() + "','" + trs8.Text.Trim() + "'", "catalogo3", ""))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                return;
            }
        }

        protected void editar()
        {
            laberror.Visible = false;

            try
            {
                pan3.Visible = true;

                if (!dato("update", "", "marca='" + hmarca.Value + "',agencia='" + hagencia.Value + "',rs1='" + trs1.Text.Trim() + "',rs2='" + trs2.Text.Trim() + "',rs3='" + trs3.Text.Trim() + "',rs4='" + trs4.Text.Trim() + "',rs5='" + trs5.Text.Trim() + "',rs6='" + trs6.Text.Trim() + "',rs7='" + trs7.Text.Trim() + "',rs8='" + trs8.Text.Trim() + "'", "catalogo3", "id=" + ids.Value))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                return;
            }

        }

        protected void borrar()
        {
            laberror.Visible = false;
            pan3.Visible = true;

            try
            {
                if (!dato("delete", "", "", "catalogo3", "id=" + ids.Value))
                {
                    cmd.Value = "";
                }
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                pan3.Visible = false;
                return;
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
                        gv.HeaderRow.Cells[3].Text = "RS1";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "RS2";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "RS3";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "RS4";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "RS5";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[8].Text = "RS6";
                        gv.HeaderRow.Cells[8].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[9].Text = "RS7";
                        gv.HeaderRow.Cells[9].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[10].Text = "RS8";
                        gv.HeaderRow.Cells[10].HorizontalAlign = HorizontalAlign.Left;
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
                    div.Controls.Add(new LiteralControl(e.Row.Cells[6].Text.Trim()));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek7_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[7].Text.Trim()));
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

                    div = new Panel();
                    div.ID = "nek10_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[10].Text.Trim()));
                    e.Row.Cells[10].Text = "";
                    e.Row.Cells[10].Controls.Add(div);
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