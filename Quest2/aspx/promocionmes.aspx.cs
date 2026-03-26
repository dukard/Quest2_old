using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using qlibrary9;

namespace Quest2.aspx
{
    public partial class promocionmes : System.Web.UI.Page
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

                if (obj.show_gal2())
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
                String cad1;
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
                    laberror.Text = "Extensi\x00f3n De Archivo Diferente De .gif , .png  , .jpg";
                    laberror.Visible = true;
                    return;
                }

                var date = DateTime.Now;
                cad1 = eval1(date.Day.ToString()) + "_" + eval1(date.Month.ToString()) + "_" + date.Year.ToString() + "_" + eval1(date.Hour.ToString()) + "_" + eval1(date.Minute.ToString()) + Path.GetExtension(fu1.FileName);

                if (!obj.insert_promo(ddl1.Text, cad1))
                {
                    Response.Write(obj.error);
                    obj = null;
                    return;
                }
                else
                {
                    //if (fu1.FileName.Length > 30) cad1 = fu1.FileName.ToLower().Substring(0, 26).Trim() + Path.GetExtension(fu1.FileName.ToLower());
                    //else cad1 = fu1.FileName.ToLower();

                    if (existe_archivo(cad1))
                    {
                        laberror.Text = "Nombre De Archivo Repetido, esperar un minuto para intentarlo de nuevo.";
                        laberror.Visible = true;
                        return;
                    }                    

                    fu1.SaveAs(base.Server.MapPath(@".\..\img\promos" + @"\" + cad1));
                    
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

        private String eval1(String cad)
        {
            if (cad.Length < 2) return "0" + cad;
            else return cad;
        }

        private bool existe_archivo(String cad)
        {
            return File.Exists(base.Server.MapPath("~/img/promos/" + cad));
        }

        protected void delete_file()
        {
            qfunciones9 obj = new qfunciones9();
            laberror.Visible = false;
            if (!obj.delete_promo(int.Parse(ids.Value), promo.Value))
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
                        gv.HeaderRow.Cells[2].Text = "Promoción";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;                        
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
                    div.Controls.Add(new LiteralControl("<img id='fac" + ids + "' alt='" + e.Row.Cells[2].Text.Trim() + "' height='250' width='500' src='../img/promos/" + e.Row.Cells[2].Text.Trim() + "' />"));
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