using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using qlibrary9;

namespace Quest2.aspx
{
    public partial class fondos : System.Web.UI.Page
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
            qfunciones9 obj = new qfunciones9();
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

                if (obj.show_gal1())
                {
                    counter.Value = obj.dt.Rows.Count.ToString();
                    gv.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    gv.DataBind();
                    pan3.Visible = true;
                }
                else
                {
                    if (obj.error == "Vacio")
                    {
                        obj = null;
                        pan3.Visible = false;
                        counter.Value = "0";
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
            qfunciones9 obj = new qfunciones9();
            try
            {
                laberror.Visible = false;
                String cad1,cad2;
                if (!fu1.HasFile || !fu2.HasFile)
                {
                    laberror.Text = "No Hay Archivo";
                    laberror.Visible = true;
                    return;
                }
                if (fu1.FileContent.Length < 1L || fu2.FileContent.Length < 1L)
                {
                    laberror.Text = "Tama\x00f1o De Archivo Vacio";
                    laberror.Visible = true;
                    return;
                }
                if ((fu1.FileName.IndexOf('(') != -1) || (fu1.FileName.IndexOf(')') != -1) || (fu2.FileName.IndexOf('(') != -1) || (fu2.FileName.IndexOf(')') != -1))
                {
                    laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                    laberror.Visible = true;
                    return;
                }
                if (!(Path.GetExtension(fu1.FileName) == ".gif") && !(Path.GetExtension(fu1.FileName) == ".png") && !(Path.GetExtension(fu1.FileName) == ".jpg") && !(Path.GetExtension(fu2.FileName) == ".gif") && !(Path.GetExtension(fu2.FileName) == ".png") && !(Path.GetExtension(fu2.FileName) == ".jpg"))
                {
                    laberror.Text = "Extensi\x00f3n De Archivo Diferente De .gif o .png";
                    laberror.Visible = true;
                    return;
                }

                if (!obj.insert_ubi1(ddl1.Text, fu1.FileName, fu2.FileName))
                {
                    Response.Write(obj.error);
                    obj = null;
                    return;
                }
                else
                {
                    if (fu1.FileName.Length > 30) cad1 = fu1.FileName.ToLower().Substring(0, 26).Trim() + Path.GetExtension(fu1.FileName.ToLower());
                    else cad1 = fu1.FileName.ToLower();
                    
                    if (fu1.FileName.Length > 30) cad2 = fu2.FileName.ToLower().Substring(0, 26).Trim() + Path.GetExtension(fu2.FileName.ToLower());
                    else cad2 = fu2.FileName.ToLower();

                    if (existe_archivo(cad1))
                    {
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        return;
                    }
                    else if (existe_archivo(cad2))
                    {
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        return;
                    }                    
                    
                    fu1.SaveAs(base.Server.MapPath(@".\..\img\fondos" + @"\" + cad1));
                    fu2.SaveAs(base.Server.MapPath(@".\..\img\fondos" + @"\" + cad2));
                }                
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
            return File.Exists(base.Server.MapPath("~/img/fondos/" + cad));
        }

        protected void delete_file()
        {
            qfunciones9 obj = new qfunciones9();
            laberror.Visible = false;
            if (!obj.delete_ubi1(int.Parse(ids.Value), fachada.Value, croquis.Value))
            {
                if (obj.error != "Vacio") Response.Write(obj.error);
                obj = null;
                return;
            }
            obj = null;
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
                        gv.HeaderRow.Cells[2].Text = "Fondo Venta";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Fondo Servicio";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                    }

                    String ids = e.Row.Cells[0].Text.ToString();
                    Panel div = new Panel();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[0].Text));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl("<img id='fac" + ids + "' alt='" + e.Row.Cells[2].Text.Trim() + "' height='200' width='300' src='../img/fondos/" + e.Row.Cells[2].Text.Trim() + "' />"));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl("<img id='cro" + ids + "' alt='" + e.Row.Cells[3].Text.Trim() + "' height='200' width='300' src='../img/fondos/" + e.Row.Cells[3].Text.Trim() + "' />"));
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