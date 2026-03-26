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
    public partial class preguntas : System.Web.UI.Page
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
            String sql = "select distinct agencia from Tagencias2 with (nolock) order by agencia";
            if (get_dato(sql))
            {
                ddl1.DataSource = aux;
                aux.Dispose();
                ddl1.DataValueField = "agencia";
                ddl1.DataTextField = "agencia";
                ddl1.DataBind();

                sql = "select distinct clave from Ttiposresp with (nolock) order by clave";
                if (get_dato(sql))
                {
                    ddl3.DataSource = aux;
                    aux.Dispose();
                    ddl3.DataValueField = "clave";
                    ddl3.DataTextField = "clave";
                    ddl3.DataBind();
                    ddl2.Items.Clear();
                    ddl2.Items.Add("venta");
                    ddl2.Items.Add("postventa");

                    sql = "select * from Tpreguntas with (nolock) order by marca,tipo,posicion";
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
                            Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                        }
                    }
                }                                
            }
        }

        protected void nuevo()
        {
            laberror.Visible = false;
            if (!dato("insert", "", "'" + ddl1.Text + "','" + ddl2.Text + "'," + int.Parse(t4.Text.Trim()) + ",'" + t1.Text.Trim() + "','" + ddl3.Text + "','" + t2.Text.Trim() + "','" + t3.Text.Trim() + "'", "Tpreguntas", ""))
            {
                cmd.Value = "";
            }
            
        }

        protected void editar()
        {
            laberror.Visible = false;
            if (!dato("update", "", "marca='" + ddl1.Text + "',tipo='" + ddl2.Text + "',pregunta='" + t1.Text.Trim() + "',claveresp='" + ddl3.Text + "',condalarma='" + t2.Text.Trim() + "',posicion=" + int.Parse(t4.Text.Trim()) + ",condsalto='" + t3.Text.Trim() + "'", "Tpreguntas", "id=" + ids.Value))
            {
                cmd.Value = "";
            }
        }

        protected void borrar()
        {
            laberror.Visible = false;
            if (!dato("delete", "","", "Tpreguntas", "id=" + ids.Value))
            {
                cmd.Value = "";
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
                        gv.HeaderRow.Cells[2].Text = "Tipo";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Posición";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Pregunta";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "ClaveResp.";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "CondAlarm";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "CondSalto";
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

        private Boolean dato(String cmd,String columnas,String values,String tabla,String where)
        {
            qfunciones5 obj = new qfunciones5();
            try
            {                
                if (obj.data(cmd,columnas,values,tabla,where))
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