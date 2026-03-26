using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using sms_library;

namespace Quest2.aspx
{
    public partial class send_sms : System.Web.UI.Page
    {
        private String cns, error = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            int i;
            String serialport="",cellnumber="",msg="";

            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "enviar")
                    {
                        SMS_referencia.servicioSoapClient cliente = new SMS_referencia.servicioSoapClient();

                        serialport = t3.Text.Trim();
                        if (serialport == "") return;
                        serialport = serialport.ToUpper();
                        cellnumber = t1.Text.Trim();
                        if (cellnumber == "") return;
                        msg = t2.Text.Trim();
                        if (msg == "") return;

                        Response.Write(cliente.mandar_SMS(serialport, cellnumber, msg));
                                               
                    }                    
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                //
            }
        }

        

        

    }
}