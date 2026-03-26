using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class detalle : System.Web.UI.Page
    {
        DataTable aux;
        String sql1;
        Boolean sindato;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["id"] != null) || (Request.QueryString["id"] != "") || (Request.QueryString["idenc"] != null) || (Request.QueryString["idenc"] != ""))
            {
                String cad,idenc,invord="";
                String[] pedazos1,pedazos2;
                int i;

                idenc = Request.QueryString["idenc"];

                sql1 = "select tbl_cliente,tbl_encuesta from talarmas where id=" + Request.QueryString["id"];
                if (get_dato(sql1))
                {
                    cad = "<center><table cellpadding='5' cellspacing='0' border='0'><tr><td colspan='2' style='font-size:15px;background-color:#0C7FA8;color:#FFFFFF'>DATOS DEL CLIENTE:</td></tr>";
                    pedazos1=Regex.Split(aux.Rows[0][0].ToString(), "%&");                    

                    for(i=0;i<pedazos1.Length;i++)
                    {
                        pedazos2 = pedazos1[i].ToString().Split('+');
                        if (pedazos2.Length > 1)
                        {
                            if (i == 0) invord = pedazos2[1];
                            cad += "<tr><td bgcolor='#990099' align='right' style='font-family: Arial; font-weight: bold; color: #FFFFFF' width='250'>" + pedazos2[0] + ":</td>";
                            cad += "<td bgcolor='#669999' align='left' style='font-family: Arial; color: #CCCCFF'  width='250'>" + pedazos2[1] + "</td></tr>";
                        }                        
                    }

                    cad += "</table><br><br><br><font color='#000000'><b>ENCUESTA ID: " + idenc + "</b></font><br><table cellpadding='5' cellspacing='0' border='0'>";
                    pedazos1 = Regex.Split(aux.Rows[0][1].ToString(), "%&");

                    for (i = 0; i < pedazos1.Length; i++)
                    {
                        pedazos2 = pedazos1[i].ToString().Split('+');
                        if (pedazos2.Length > 3)
                        {
                            cad += "<tr><td bgcolor='" + pedazos2[0] + "' align='left' style='font-family: Arial; font-weight: bold; color: #FFFFFF' width='400'>" + pedazos2[1] + "</td>";
                            cad += "<td bgcolor='#669999' align='left' style='font-family: Arial; color: #CCCCFF'  width='200'>" + pedazos2[2] + extra(pedazos2[3].ToString(),pedazos2[2].ToString()) + "</td></tr>";
                            cad += "<tr colspan='2' bgcolor='#555555' height='1'></tr>";
                        }
                    }

                    cad += "</table></center><br><br><br><font color='#000000'>SEGUIMIENTO:</font><br>";

                    sql1 = "select conclusion from tconclusion where idenc='" + idenc + "' and invord='" + invord + "'";
                    if (get_dato(sql1))
                    {
                        cad += "<div class='bordo2'><b>" + aux.Rows[0][0] + "</b></div><br><br><br>";
                    }

                    pan1.Controls.Add(new LiteralControl(cad));

                }
            }
        }

        private String extra(String tipo, String respuesta)
        {
            String extra = "";

            if (tipo == "5b")
            {
                switch (respuesta)
                {
                    case "Totalmente Satisfecho": extra = "1"; break;
                    case "Muy Satisfecho": extra = "2"; break;
                    case "Satisfecho": extra = "3"; break;
                    case "Poco Satisfecho": extra = "4"; break;
                    case "Nada Satisfecho": extra = "5"; break;
                    default: extra = ""; break;
                }

                if (extra != "") extra = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face" + extra + ".png' width='50' height='50' alt='' border='' />";
                return extra;
            }
            else if (tipo == "5v")
            {
                switch (respuesta)
                {
                    case "Completamente Satisfecho": extra = "1"; break;
                    case "Muy Satisfecho": extra = "5"; break;
                    case "Algo Satisfecho": extra = "5"; break;
                    case "Un Poco Satisfecho": extra = "5"; break;
                    case "Nada Satisfecho": extra = "5"; break;
                    default: extra = ""; break;
                }

                if (extra != "") extra = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face" + extra + ".png' width='50' height='50' alt='' border='' />";
                return extra;
            }
            else if (tipo == "5t")
            {
                switch (respuesta)
                {
                    case "Excelente": extra = "1"; break;
                    case "Muy Buena": extra = "2"; break;
                    case "Buena": extra = "3"; break;
                    case "Regular": extra = "4"; break;
                    case "Mala": extra = "5"; break;
                    default: extra = ""; break;
                }

                if (extra != "") extra = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face" + extra + ".png' width='50' height='50' alt='' border='' />";
                return extra;
            }
            else if (tipo == "3op")
            {
                switch (respuesta)
                {
                    case "Excede mis Expectativas": extra = "1"; break;
                    case "Cubre mis Expectativas": extra = "3"; break;
                    case "No cubre mis Expectativas": extra = "5"; break;
                    default: extra = ""; break;
                }

                if (extra != "") extra = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face" + extra + ".png' width='50' height='50' alt='' border='' />";
                return extra;
            }
            else if (tipo == "10b")
            {
                if (respuesta != "") respuesta = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/b" + respuesta + ".png' width='50' height='50' alt='' border='' />";
                return respuesta;
            }
            else if (tipo == "5o")
            {
                switch (respuesta)
                {
                    case "Excelente": extra = "1"; break;
                    case "Muy Bueno": extra = "2"; break;
                    case "Bueno": extra = "3"; break;
                    case "Regular": extra = "4"; break;
                    case "Malo": extra = "5"; break;
                    default: extra = ""; break;
                }

                if (extra != "") extra = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face" + extra + ".png' width='50' height='50' alt='' border='' />";
                return extra;
            }
            else if ((tipo == "sc10") || (tipo == "sc5"))
            {
                if (respuesta != "") respuesta = "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/n" + respuesta + ".png' width='50' height='50' alt='' border='' />";
                return respuesta;
            }
            else if (tipo == "y/n")
            {
                if (respuesta == "Si") return "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face6.png' width='50' height='50' alt='' border='' />";
                else if (respuesta == "No") return "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face7.png' width='50' height='50' alt='' border='' />";
                else return "";
            }
            else if (tipo == "y/n/na")
            {
                if (respuesta == "Si") return "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face6.png' width='50' height='50' alt='' border='' />";
                else if (respuesta == "No") return "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face7.png' width='50' height='50' alt='' border='' />";
                else if (respuesta == "No Aplica") return "<br /><img src='http://prospectos.carone.com.mx:8880/quest2/img/resp/face8.png' width='50' height='50' alt='' border='' />";
                else return "";
            }

            return "";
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