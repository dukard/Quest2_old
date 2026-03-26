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
    public partial class alta_catalogo : System.Web.UI.Page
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
            String sql = "select distinct agencia from tagencias2 with (nolock) order by agencia";

            if (get_dato(sql))
            {
                ddl1.DataSource = aux;                
                ddl1.DataValueField = "agencia";
                ddl1.DataTextField = "agencia";
                ddl1.DataBind();

                sql = "select * from catalogo2 with (nolock) order by marca,modelo";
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
                        if(press.Value!="ok") Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                    }
                }
            }    
        

        }

        protected void nuevo()
        {
            laberror.Visible = false;
            String file1 = "", file2 = "", file3 = "", file4 = "", file5 = "";

            try
            {
                pan3.Visible = true;

                //archivo1
                if (fu1.HasFile)
                {
                    if (fu1.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 100 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu1.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu1.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu1.FileName.IndexOf('(') != -1) || (fu1.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu1.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu1.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu1.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu1.FileName.ToLower()));
                        file1 = fu1.FileName.ToLower();
                    }
                }

                //archivo2
                if (fu2.HasFile)
                {
                    if (fu2.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu2.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu2.FileContent.Length > 10485760)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu2.FileName.IndexOf('(') != -1) || (fu2.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu2.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu2.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu2.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu2.FileName.ToLower()));
                        file2 = fu2.FileName.ToLower();
                    }
                }

                //archivo3
                if (fu3.HasFile)
                {
                    if (fu3.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu3.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu3.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu3.FileName.IndexOf('(') != -1) || (fu3.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu3.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu3.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu3.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu3.FileName.ToLower()));
                        file3 = fu3.FileName.ToLower();
                    }
                }

                //archivo4
                if (fu4.HasFile)
                {
                    if (fu4.FileName.Length>104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu4.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        pan3.Visible = false;
                        laberror.Visible = true;
                        return;
                    }
                    if (fu4.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu4.FileName.IndexOf('(') != -1) || (fu4.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu4.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu4.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu4.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu4.FileName.ToLower()));
                        file4 = fu4.FileName.ToLower();
                    }
                }

                //archivo5
                if (fu5.HasFile)
                {
                    if (fu5.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu5.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu5.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu5.FileName.IndexOf('(') != -1) || (fu5.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu5.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu5.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu5.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu5.FileName.ToLower()));
                        file5 = fu5.FileName.ToLower();
                    }
                }

                if (!dato("insert", "", "'" + ddl1.Text + "','" + t1.Text.Trim() + "','" + t2.Text.Trim() + "','" + file1 + "','" + file2 + "','" + file3 + "','" + file4 + "','" + file5 + "'", "catalogo2", ""))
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


        private bool existe_archivo(String cad)
        {
            return File.Exists(base.Server.MapPath("~/eventosfiles/" + cad));
        }

        protected void editar()
        {
            laberror.Visible = false;
            String file1 = "", file2 = "", file3 = "", file4 = "", file5 = "";

            try
            {
                //borrar archivos
                if (existe_archivo(arch1.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch1.Value));
                    if (!dato("update", "", "file1=''", "catalogo2", "id=" + ids.Value)){}
                }

                if (existe_archivo(arch2.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch2.Value));
                    if (!dato("update", "", "file2=''", "catalogo2", "id=" + ids.Value)){}
                }

                if (existe_archivo(arch3.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch3.Value));
                    if (!dato("update", "", "file3=''", "catalogo2", "id=" + ids.Value)){}
                }

                if (existe_archivo(arch4.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch4.Value));
                    if (!dato("update", "", "file4=''", "catalogo2", "id=" + ids.Value)){}
                }

                if (existe_archivo(arch5.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch5.Value));
                    if (!dato("update", "", "file5=''", "catalogo2", "id=" + ids.Value)){}
                }

                //guardar archivos

                pan3.Visible = true;

                //archivo1
                if (fu1.HasFile)
                {
                    if (fu1.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu1.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu1.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu1.FileName.IndexOf('(') != -1) || (fu1.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu1.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu1.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu1.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu1.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu1.FileName.ToLower()));
                        file1 = fu1.FileName.ToLower();
                        if (!dato("update", "", "file1='" + file1 + "'", "catalogo2", "id=" + ids.Value)) { }
                    }
                }

                //archivo2
                if (fu2.HasFile)
                {
                    if (fu2.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu2.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu2.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu2.FileName.IndexOf('(') != -1) || (fu2.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu2.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu2.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu2.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu2.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu2.FileName.ToLower()));
                        file2 = fu2.FileName.ToLower();
                        if (!dato("update", "", "file2='" + file2 + "'", "catalogo2", "id=" + ids.Value)) { }
                    }
                }

                //archivo3
                if (fu3.HasFile)
                {
                    if (fu3.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu3.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu3.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu3.FileName.IndexOf('(') != -1) || (fu3.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu3.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu3.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu3.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu3.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu3.FileName.ToLower()));
                        file3 = fu3.FileName.ToLower();
                        if (!dato("update", "", "file3='" + file3 + "'", "catalogo2", "id=" + ids.Value)) { }
                    }
                }

                //archivo4
                if (fu4.HasFile)
                {
                    if (fu4.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu4.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu4.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu4.FileName.IndexOf('(') != -1) || (fu4.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu4.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu4.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu4.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu4.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu4.FileName.ToLower()));
                        file4 = fu4.FileName.ToLower();
                        if (!dato("update", "", "file4='" + file4 + "'", "catalogo2", "id=" + ids.Value)) { }
                    }
                }

                //archivo5
                if (fu5.HasFile)
                {
                    if (fu5.FileName.Length > 104)
                    {
                        laberror.Text = "Nombre de Archivo debe ser menor o gual a 20 caracteres.";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu5.FileContent.Length < 1L)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Vacio";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (fu5.FileContent.Length > 20971520)
                    {
                        laberror.Text = "Tama\x00f1o De Archivo Demasiado Grande";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if ((fu5.FileName.IndexOf('(') != -1) || (fu5.FileName.IndexOf(')') != -1))
                    {
                        laberror.Text = "No Se Permite Parentesis en Los Nombres De Archivo De Las Fotos";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    if (!(Path.GetExtension(fu5.FileName.ToLower()) == ".jpg") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".jpeg") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".gif") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".png") && !(Path.GetExtension(fu5.FileName.ToLower()) == ".pdf"))
                    {
                        laberror.Text = "Sólo Archivos jpg, gif, png y pdf";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }

                    if (existe_archivo(fu5.FileName.ToLower()))
                    {//si existe
                        laberror.Text = "Nombre De Archivo Repetido";
                        laberror.Visible = true;
                        pan3.Visible = false;
                        return;
                    }
                    else
                    {//no existe
                        fu5.SaveAs(base.Server.MapPath(@".\..\eventosfiles\" + fu5.FileName.ToLower()));
                        file5 = fu5.FileName.ToLower();
                        if (!dato("update", "", "file5='" + file5 + "'", "catalogo2", "id=" + ids.Value)) { }
                    }
                }

                if (!dato("update", "", "marca='" + ddl1.Text + "',modelo='" + t1.Text.Trim() + "',liga='" + t2.Text.Trim() + "'", "catalogo2", "id=" + ids.Value))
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
                if (existe_archivo(arch1.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch1.Value));
                }

                if (existe_archivo(arch2.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch2.Value));
                }

                if (existe_archivo(arch3.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch3.Value));
                }

                if (existe_archivo(arch4.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch4.Value));
                }

                if (existe_archivo(arch5.Value))
                {//si existe
                    File.Delete(base.Server.MapPath(@".\..\eventosfiles\" + arch5.Value));
                }

                if (!dato("delete", "", "", "catalogo2", "id=" + ids.Value))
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
                        gv.HeaderRow.Cells[2].Text = "Modelo";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Link";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Archivo1";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Archivo2";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Archivo3";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "Archivo4";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[8].Text = "Archivo5";
                        gv.HeaderRow.Cells[8].HorizontalAlign = HorizontalAlign.Left;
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
                    div.Controls.Add(new LiteralControl("<a target='_blank' href='http://prospectos.carone.com.mx:8880/quest2/eventosfiles/" + e.Row.Cells[4].Text.Trim() + "'>" + e.Row.Cells[4].Text.Trim() + "</a>"));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek5_" + ids;
                    div.Controls.Add(new LiteralControl("<a target='_blank' href='http://prospectos.carone.com.mx:8880/quest2/eventosfiles/" + e.Row.Cells[5].Text.Trim() + "'>" + e.Row.Cells[5].Text.Trim() + "</a>"));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek6_" + ids;
                    div.Controls.Add(new LiteralControl("<a target='_blank' href='http://prospectos.carone.com.mx:8880/quest2/eventosfiles/" + e.Row.Cells[6].Text.Trim() + "'>" + e.Row.Cells[6].Text.Trim() + "</a>"));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek7_" + ids;
                    div.Controls.Add(new LiteralControl("<a target='_blank' href='http://prospectos.carone.com.mx:8880/quest2/eventosfiles/" + e.Row.Cells[7].Text.Trim() + "'>" + e.Row.Cells[7].Text.Trim() + "</a>"));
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