using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using wlibrary1;
using quest_emailsender2;

namespace Quest2.aspx
{
    public partial class sender : System.Web.UI.Page
    {
        public String error;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (cmd.Value == "enviar") send_msg();                
            }
            else
            {
                if ((Request.QueryString["pregunta"] != null) || (Request.QueryString["pregunta"] != "") || (Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["hseries"] != null) || (Request.QueryString["hseries"] != "") || (Request.QueryString["totales"] != null) || (Request.QueryString["totales"] != ""))
                {
                    lapregunta.Value = Request.QueryString["pregunta"];
                    losdatos.Value = Request.QueryString["datos"];
                    hseries.Value = Request.QueryString["hseries"];
                    lostotales.Value = Request.QueryString["totales"];
                }
            }
        }

        protected void send_msg()
        {
            wfunciones1 obj = new wfunciones1();

            try
            {
                StringBuilder builder = new StringBuilder();
                String[] dats;
                String seg, min, hor, dia, mes, plan_txt, comen, sql,loscorreos="";
                int sec, minute, hour, day, month,year;
                sec = DateTime.Now.Second;
                minute = DateTime.Now.Minute;
                hour = DateTime.Now.Hour;
                day = DateTime.Now.Day;
                month = DateTime.Now.Month;
                year = DateTime.Now.Year;

                comen = comentario.Value.Replace("\n","#");
                //if (obj.data("insert", "","'" + lacad.Value + "','" + lacad1.Value + "','" + lapregunta.Value + "','" + losdatos.Value + "','" + lostotales.Value + "','" + comentario.Value + "','" + adecuar(day) + "-" + adecuar(month) + "-" + DateTime.Now.Year.ToString() + "&" + adecuar(hour) + ":" + adecuar(minute) + ":" + adecuar(sec) + "'", "Tticket", ""))
                if (obj.data("insert", "", "'" + hseries.Value + "','" + lostotales.Value + "','" + lapregunta.Value + "','" + losdatos.Value + "','" + comen + "','" + year.ToString() + "-" + adecuar2(day) + "-" + adecuar2(month) + "&" + adecuar2(hour) + ":" + adecuar2(minute) + ":" + adecuar2(sec) + "'", "Tticket", ""))
                {
                    seg = adecuar2(sec + 3);
                    min = adecuar2((minute * 3));
                    hor = adecuar2((hour + 4));
                    dia = adecuar2(day - 1);
                    mes = adecuar2(month + 8);
                    
                    ///msg_txt = pedazo1 + "op.caronesite.com/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + "\n" + pedazo2;
                    //msg_html = pedazo3 + "<a href='op.caronesite.com/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + "'>op.caronesite.com</a><br><br>Si el Vinculo no funciona, favor de ir a la siguiente dirección:<br>op.caronesite.com/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + "<br><br>" + pedazo4;

                    builder.Append("<html><head><title>Alarma</title></head><body>");
                    builder.Append("<br><br><br>");
                    builder.Append("<font face='arial' size='5'><pre>" + comentario.Value + "</pre></font><br><br><br><center>");                    
                    builder.Append("http://prospectos.carone.com.mx:8880/alerta/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + ":" + year + "<br><br>");
                    builder.Append("<a href='http://prospectos.carone.com.mx:8880/alerta/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + ":" + year + "'></a><br><br></center>");
                    builder.Append("</body>");
                    builder.Append("</html>");
                    plan_txt = comentario.Value + "\n\nhttp://prospectos.carone.com.mx:8880/alerta/index.aspx?ticket=" + seg + ":" + min + ":" + hor + ":" + dia + ":" + mes + ":" + year;
                    ///
                    dats = losdatos.Value.Split('!');
                    sql = "select * from Talarmasemail where marc='" + dats[0] + "' and agen='" + dats[1] + "'";
                    if (obj.show_sql(sql))
                    {
                        if (obj.dt.Rows.Count == 1)
                        {
                            int i;
                            for (i = 3; i < obj.dt.Columns.Count; i++)
                            {
                                if (obj.dt.Rows[0][i].ToString().Trim() != "")
                                {
                                    if (i == 4)
                                    {
                                        if (dats[0].ToString() == "venta") loscorreos += obj.dt.Rows[0][4].ToString() + ",";
                                        else loscorreos += obj.dt.Rows[0][5].ToString() + ",";
                                        i++;
                                    }
                                    else loscorreos += obj.dt.Rows[0][i].ToString() + ",";
                                }
                            }
                            loscorreos = loscorreos.Substring(0, (loscorreos.Length - 1));
                            emailsender2 obj2 = new emailsender2();
                            ///obj.sender("alarma@carone.com.mx", loscorreos, "", "caronesite@gmail.com", "Alarma: Marca=" + marca + " Agencia=" + agencia + " id=" + idenc + " tipo=" + tipoenc, "", builder.ToString());
                            if (obj2.sender("crobles@carone.com.mx", loscorreos, "", "caronesite@gmail.com", "ALERTA", plan_txt, builder.ToString(), pass.Value))
                            {
                                pan1.Visible = false;
                                Response.Write("<center><table class='bordo1' border='0'><tr><td><font face='arial' color='white' size='5'>Correo Enviado.</font></td></tr></table></center>");
                            }
                            else
                            {
                                pan1.Visible = false;
                                Response.Write("<center><table class='bordo1' border='0'><tr><td><font face='arial' color='white' size='5'>No Se Pudo Enviar Correo.</font></td></tr></table></center>");
                            }                            
                        }                        
                    }
                }
                else
                {
                    this.error = "Error: " + obj.error;
                    Response.Write(this.error);
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;                
            }

        }
        
        private String adecuar2(int valor)
        {
            if (valor.ToString().Length == 1) return "00" + valor.ToString();
            else if (valor.ToString().Length == 2) return "0" + valor.ToString();
            else return valor.ToString();
        }


    }
}