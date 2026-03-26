using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class pedidoglobal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "editar") editar();
                    cmd.Value = "";
                    llena_datos();
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                if ((Request.QueryString["idquest"] != null) || (Request.QueryString["idquest"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != ""))
                {
                    //Response.Write(Request.QueryString["rango"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["iduser"]);
                    idquest.Value = Request.QueryString["idquest"];
                    marca.Value = Request.QueryString["marca"];
                    agencia.Value = Request.QueryString["agencia"];
                    llena_datos();
                }
            }
        }

        protected void llena_datos()
        {
            wfunciones1 obj = new wfunciones1();
            try
            {
                char prefijo;
                 String folio,tablin="";

                prefijo = char.Parse(idquest.Value.Substring(0,1).ToUpper());
                folio = idquest.Value.Substring(1);
                hprefijo.Value = prefijo.ToString();
                hfolio.Value = folio.ToString();

                if (char.IsLetter(prefijo))
                {
                    if (prefijo == 'N') tablin = "tfuentes";
                    else if (prefijo == 'U') tablin = "tfuentes3";
                    else
                    {
                        Response.Write("Sin prefijo N o U");
                        return;
                    }

                    if (obj.show_sql("select * from " + tablin + " where id=" + folio))
                    {
                        if (obj.dt.Rows.Count < 1)
                        {
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                            Response.Write("Sin Datos");
                        }
                        else
                        {
                            if (marca.Value == obj.dt.Rows[0][1].ToString() && agencia.Value == obj.dt.Rows[0][2].ToString())
                            {
                                c1.Text = obj.dt.Rows[0][0].ToString();
                                c2.Text = obj.dt.Rows[0][4].ToString();
                                c3.Text = obj.dt.Rows[0][5].ToString();
                                c4.Text = obj.dt.Rows[0][6].ToString();
                                c5.Text = obj.dt.Rows[0][7].ToString();
                                c6.Text = obj.dt.Rows[0][11].ToString();
                                c7.Text = obj.dt.Rows[0][12].ToString();
                                c8.Text = obj.dt.Rows[0][9].ToString();
                                c9.Text = obj.dt.Rows[0][10].ToString();

                                // editar

                                if (obj.show_sql("select * from Tpedidoglobal where prefijo='" + prefijo + "' and idquest=" + folio))
                                {
                                    if (obj.dt.Rows.Count < 1)
                                    {
                                        obj.dt.Dispose();
                                        obj.dt = null;
                                        obj = null;
                                    }
                                    else
                                    {
                                        t1.Text = obj.dt.Rows[0][3].ToString();
                                        t2.Text = obj.dt.Rows[0][4].ToString();
                                        t3.Text = obj.dt.Rows[0][5].ToString();                                        
                                    }
                                }
                            }
                            else
                            {
                                Response.Write("<center>idquest no pertenece a la agencia</center>");
                                tabla1.Visible = false;
                                tabla2.Visible = false;
                            }
                            
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                        }
                    }
                    else Response.Write(obj.error);

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
                return;
            }
        }

        private void editar()
        {
            wfunciones1 obj = new wfunciones1();
            try
            {
                if (obj.show_sql("select * from Tpedidoglobal where prefijo='" + hprefijo.Value + "' and idquest=" + hfolio.Value))
                {
                    if (obj.show_sql("update Tpedidoglobal set prefijo='" + hprefijo.Value + "',idquest=" + hfolio.Value + ",nombre='" + t1.Text.Trim() + "',telefono='" + t2.Text.Trim() + "',email='" + t3.Text.Trim() + "'"))
                    {
                        
                    }
                    Response.Write("<center>Datos actualizados</center>");
                    obj.dt.Dispose();
                    obj.dt = null;
                }
                else
                {
                    if (obj.error == "Sin Datos")
                    {
                        if (obj.show_sql("insert into Tpedidoglobal values('" + hprefijo.Value + "'," + hfolio.Value + ",'" + t1.Text.Trim() + "','" + t2.Text.Trim() + "','" + t3.Text.Trim() + "')"))
                        {
                            
                        }
                        Response.Write("<center>Datos insertados</center>");
                    }
                    else Response.Write(obj.error);
                }
                
                obj = null;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
                return;
            }
        }




    }
}