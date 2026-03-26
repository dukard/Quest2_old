using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class ios_notifications : System.Web.UI.Page
    {
        DataTable aux;
        Boolean sindato;
        private String cns, error = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            int i;
            String serialport = "", cellnumber = "", msg = "";

            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "enviar")
                    {
                        if (t3.Text.Trim() == "ios")
                        {
                            //Remote_notification.servicioSoapClient cliente2 = new Remote_notification.servicioSoapClient();
                            SMS_referencia.servicioSoapClient cliente2 = new SMS_referencia.servicioSoapClient();
                            cliente2.rnotification(t1.Text.Trim(), t2.Text.Trim());
                            String sql = "select nombres,apellidos,tel,tokendevice,os from Tloginalarmas order by os,nombres,apellidos";
                            if (get_dato(sql))
                            {
                                gv3.DataSource = aux;
                                gv3.DataBind();
                            }
                        }
                        else if (t3.Text.Trim() == "android")
                        {
                            //Remote_notification.servicioSoapClient cliente2 = new Remote_notification.servicioSoapClient();
                            SMS_referencia.servicioSoapClient cliente2 = new SMS_referencia.servicioSoapClient();
                            cliente2.androidnotification(t1.Text.Trim(), t2.Text.Trim());
                            String sql = "select nombres,apellidos,tel,tokendevice,os from Tloginalarmas order by os,nombres,apellidos";
                            if (get_dato(sql))
                            {
                                gv3.DataSource = aux;
                                gv3.DataBind();
                            }
                        }
                        
                    }
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                String sql = "select nombres,apellidos,tel,tokendevice,os from Tloginalarmas order by os,nombres,apellidos";
                 if (get_dato(sql))
                 {
                     gv3.DataSource = aux;
                     gv3.DataBind();
                 }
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
                        gv3.HeaderRow.Cells[0].Text = "Nombres";
                        gv3.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[1].Text = "MApellidos";
                        gv3.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[2].Text = "Teléfono";
                        gv3.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[3].Text = "TokenDevice";
                        gv3.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[4].Text = "OS";
                        gv3.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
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

        

        


        
    }
}