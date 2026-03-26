using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using qlibrary5;
using wlibrary1;
using quest_emailsender4;
using System.Text;
using System.Text.RegularExpressions;
using sms_library;


namespace Quest2.aspx
{
    public partial class evento : System.Web.UI.Page
    {
        DataTable aux,tvendedor,tmodelo,teventos;
        Boolean sindato;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "nuevo") nuevo();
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
            else
            {
                if ((Request.QueryString["ident"] != null) || (Request.QueryString["ident"] != "") || (Request.QueryString["marc"] != null) || (Request.QueryString["marc"] != "") || (Request.QueryString["agen"] != null) || (Request.QueryString["agen"] != ""))
                {
                    ////Response.Write(Request.QueryString["ident"] + "      " + Request.QueryString["marc"] + "      " + Request.QueryString["agen"]);
                    id_user.Value = Request.QueryString["ident"];
                    marca.Value = Request.QueryString["marc"];
                    agencia.Value = Request.QueryString["agen"];
                }

                llena_datos();
            }

        }


        protected void llena_datos()
        {
            String sql = "select * from catalogo2 with (nolock) where marca='" + marca.Value + "' order by marca,modelo";

            if (get_dato(sql))
            {
                tmodelo = aux.Copy();
                gv3.DataSource = tmodelo;                
                gv3.DataBind();

                sql = "select * from eventos with (nolock) order by nomevento";
                if (get_dato(sql))
                {
                    teventos = aux.Copy();
                    ddl1.DataSource = teventos;
                    ddl1.DataValueField = "nomevento";
                    ddl1.DataTextField = "nomevento";
                    ddl1.DataBind();

                    wfunciones1 obj2 = new wfunciones1();
                    if (obj2.conexion5(marca.Value, agencia.Value))
                    {
                        if (obj2.dt.Rows.Count < 1)
                        {
                            obj2.dt.Dispose();
                            obj2.dt = null;
                            obj2 = null;
                        }
                        else
                        {
                            tvendedor = obj2.dt.Copy();
                            obj2.dt.Dispose();
                            obj2.dt = null;
                            obj2 = null;

                            gv4.DataSource = tvendedor;
                            gv4.DataBind();
                        }
                    }

                }
            }


        }

        protected void nuevo()
        {
            try
            {
                SMS_referencia.servicioSoapClient cliente = new SMS_referencia.servicioSoapClient();
                String sql, evento_id, el_mensaje,mensaje2,losarchivos="";
                DateTime hoy;
                string[] pedazos;
                StringBuilder builder = new StringBuilder();
                int i,j;
                
                llena_datos();
                hoy = DateTime.Now;

                evento_id = teventos.Rows[ddl1.SelectedIndex][0].ToString();

                sql = "insert into Tprospectoseventos values('" + id_user.Value + "','" + marca.Value + "','" + agencia.Value + "','" + t1.Text.Trim() + "','" + t2.Text.Trim() + "','" + t3.Text.Trim() + "','" + t4.Text.Trim() + "','" + t5.Text.Trim() + "','" + id_vendedor.Value + "','" + t8.Text.Trim() + "','" + evento_id + "','" + ddl1.Text + "','" + hoy.ToString("dd/MM/yyyy") + "','" + hoy.ToString("HH:mm") + "')";

                if (!get_dato(sql))
                {
                    
                    el_mensaje = "Gracias " + t1.Text.Trim() + " " + t2.Text.Trim() + " por elegir CARONE " + marca.Value + " como opción de compra, a continuación te hago llegar una liga donde podrás ver características, promociones y precios de tu próximo auto. ¡Saludos cordiales! ";
                    mensaje2 = "Gracias por elegir CARONE. \n\n";
                    
                    pedazos = Regex.Split(t5.Text.Trim(), ",");
                    //String lo;

                    for(i=0;i<pedazos.Length;i++)
                    {
                        for(j=0;j<tmodelo.Rows.Count;j++)
                        {
                            //lo = tmodelo.Rows[j][2].ToString();
                            if(tmodelo.Rows[j][2].ToString()==pedazos[i].ToString())
                            {
                                el_mensaje += "<a href='" + tmodelo.Rows[j][3].ToString() + "'>" + tmodelo.Rows[j][2].ToString() + "</a>&nbsp;&nbsp;&nbsp;";
                                mensaje2 += tmodelo.Rows[j][3].ToString().Replace("https://", "www.") + " \n\n";
                                losarchivos += tmodelo.Rows[j][4].ToString() + "," + tmodelo.Rows[j][5].ToString() + "," + tmodelo.Rows[j][6].ToString() + "," + tmodelo.Rows[j][7].ToString() + "," + tmodelo.Rows[j][8].ToString() + ",";
                            }
                        }
                    }

                    losarchivos = losarchivos.Substring(0, (losarchivos.Length - 1));
                    builder.Append(el_mensaje);                                        

                    if (t4.Text.Trim() != "")
                    {
                        emailsender4 obj4 = new emailsender4();

                        String cadenita="Información";
                        for (i = 0; i < teventos.Rows.Count; i++)
                        {
                            if (teventos.Rows[i][1].ToString().Trim() == ddl1.Text)
                            {
                                cadenita = teventos.Rows[i][2].ToString().Trim();
                            }
                        }

                        if (!obj4.sender("tv@carone.com.mx", t4.Text.Trim(), "", "mpruneda@carone.com.mx", cadenita, "", builder.ToString(), "Corporativo2016", losarchivos))
                        {
                            Response.Write("falló envio de correo");
                        }

                        /*if (!obj4.sender("tv@carone.com.mx","caronesite@gmail.com", "", "", cadenita, "", builder.ToString(), "Corporativo2016",losarchivos))
                        {
                            Response.Write("falló envio de correo");
                        }*/
                    }

                    if (t3.Text.Trim() != "")
                    {                        
                        Response.Write(cliente.mandar_SMS("COM4", t3.Text.Trim(),mensaje2));
                        //Response.Write(cliente.mandar_SMS(serialport, cellnumber, msg));
                    }

                    t1.Text = "";
                    t2.Text = "";
                    t3.Text = "";
                    t4.Text = "";
                    t5.Text = "";
                    t6.Text = "";
                    t8.Text = "";
                    id_vendedor.Value = "";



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
                        gv3.HeaderRow.Cells[0].Text = "";
                        gv3.HeaderRow.Cells[1].Text = "";
                        gv3.HeaderRow.Cells[2].Text = "Modelo";
                        gv3.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[3].Text = "";
                        gv3.HeaderRow.Cells[4].Text = "";
                        gv3.HeaderRow.Cells[5].Text = "";
                        gv3.HeaderRow.Cells[6].Text = "";
                        gv3.HeaderRow.Cells[7].Text = "";
                        gv3.HeaderRow.Cells[8].Text = "";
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
                    
                    div = new Panel();
                    div.ID = "wa3_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text.Trim()));
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[3].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa4_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[4].Text.Trim()));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa5_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[5].Text.Trim()));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa6_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[6].Text.Trim()));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa7_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[7].Text.Trim()));
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[7].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa8_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[8].Text.Trim()));
                    e.Row.Cells[8].Text = "";
                    e.Row.Cells[8].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void data_enlace4(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv4.HeaderRow.Cells[0].Text = "Id";
                        gv4.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv4.HeaderRow.Cells[1].Text = "Vendedor";
                        gv4.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv4.HeaderRow.Cells[2].Text = "";
                        gv4.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "wi0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wi1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wi2_" + ids;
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