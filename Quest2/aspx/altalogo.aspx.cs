using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using qlibrary3;

namespace Quest2.aspx
{
    public partial class altalogo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1d);
            Response.Expires = -1500;
            Response.CacheControl = "no-cache";


            if (Page.IsPostBack)
            {
                if (cmd.Value == "upload") upload_file();
                if (cmd.Value == "delete") delete_file();
                if (cmd.Value == "actualizar") update_file();
                if (!laberror.Visible)
                {
                    cmd.Value = "";
                    llena_datos();
                }
            }
            else
            {
                llena_datos();
            }
        }

        protected void llena_datos()
        {
            qfunciones3 obj = new qfunciones3();
            try
            {
                if (obj.show_marcas())
                {
                    gv.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    gv.DataBind();
                    pan3.Visible = true;
                    t2.Text = "";
                }
                else
                {
                    if (obj.error == "Vacio")
                    {
                        obj = null;
                        pan3.Visible = false;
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


        private void upload_file()
        {
            qfunciones3 obj = new qfunciones3();
            try
            {
                String cad = "";
                laberror.Visible = false;
                if (!fu1.HasFile)
                {
                    laberror.Text = "No Hay Archivo";
                    laberror.Visible = true;
                    return;
                }
                if (fu1.FileContent.Length < 1L)
                {
                    laberror.Text = "Tama\x00f1o De Archivo Vacio";
                    laberror.Visible = true;
                    return;
                }
                if ((fu1.FileName.IndexOf('(') != -1) || (fu1.FileName.IndexOf(')') != -1))
                {
                    laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                    laberror.Visible = true;
                    return;
                }
                if (!(Path.GetExtension(fu1.FileName) == ".gif") && !(Path.GetExtension(fu1.FileName) == ".png") && !(Path.GetExtension(fu1.FileName) == ".jpg"))
                {
                    laberror.Text = "Extensi\x00f3n De Archivo Diferente De .gif o .png";
                    laberror.Visible = true;
                    return;
                }

                if (fu1.FileName.Length > 30) cad = fu1.FileName.ToLower().Substring(0, 26).Trim() + Path.GetExtension(fu1.FileName.ToLower());
                else cad = fu1.FileName.ToLower();

                if (existe_archivo(cad))
                {
                    laberror.Text = "Nombre De Archivo Repetido";
                    laberror.Visible = true;
                    return;
                }

                if (!obj.insert_marca(t2.Text.Trim(), cad, rb1.Checked))
                {
                    Response.Write(obj.error);
                    obj = null;
                    return;
                }

                t2.Text = "";
                fu1.SaveAs(base.Server.MapPath(@".\..\img\agencias" + @"\" + cad));
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                obj = null;
                return;
            }
        }


        private bool existe_archivo(String cad)
        {
            return File.Exists(base.Server.MapPath("~/img/agencias/" + cad));
        }

        protected void delete_file()
        {
            qfunciones3 obj = new qfunciones3();
            laberror.Visible = false;
            if (!obj.delete_marca(int.Parse(ids.Value), ima.Value))
            {
                if (obj.error != "Vacio") Response.Write(obj.error);
                obj = null;
                return;
            }
            obj = null;
        }

        private void update_file()
        {
            qfunciones3 obj = new qfunciones3();
            try
            {
                laberror.Visible = false;

                if (!obj.update_marca(t2.Text.Trim(), rb1.Checked, int.Parse(ids.Value)))
                {
                    Response.Write(obj.error);
                    obj = null;
                    return;
                }

                t2.Text = "";
            }
            catch (Exception er)
            {
                laberror.Text = er.ToString();
                laberror.Visible = true;
                obj = null;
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
                        gv.HeaderRow.Cells[2].Text = "Logo";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Tipo";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                    }

                    String ids = e.Row.Cells[0].Text.ToString();
                    Panel div = new Panel();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[0].Text.Trim()));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    int w, h;
                    if (e.Row.Cells[3].Text == "p") { w = 50; h = 50; }
                    else { w = 70; h = 50; }

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl("<img id='marka" + ids + "' width='" + w + "' height='" + h + "' alt='" + e.Row.Cells[2].Text.Trim() + "' src='../img/agencias/" + e.Row.Cells[2].Text.Trim() + "' />"));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text));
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
    }
}