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
    public partial class lista_alarmas : System.Web.UI.Page
    {
        DataTable aux,aux2;
        String sql1, seccion, rango, marca, depto, tabla = "", cadena,eltipo;
        Boolean sindato;
        String[] pedazos1;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];
                rango = Request.QueryString["rango"];
                marca = Request.QueryString["marca"];

                if (Request.QueryString["boton6"] == "true") eltipo = "venta";
                else eltipo = "postventa";

                /*if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                }*/

                //if (seccion == "diezynueve") tabla = "tencuestas";

                StringBuilder js = new StringBuilder();
                String cad="",imagen;
                int i;

                pedazos1 = rango.Split('!');

                sql1 = "select id,marca,agencia,tipoenc,idenc,invord,fecha,hora,asesor from Talarmas where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and tipoenc='" + eltipo + "' order by agencia,tipoenc,CONVERT(SmallDateTime, fecha, 103)";
                if (get_dato(sql1))
                {
                    aux2 = aux.Copy();
                    for (i = 0; i < aux2.Rows.Count; i++)
                    {
                        sql1 = "select conclusion from tconclusion where idenc='" + aux2.Rows[i][4] + "' and invord='" + aux2.Rows[i][5] + "'";

                        if (get_dato(sql1)) imagen = "<img src='../img/seguimiento.png' width='20' height='20' /> ";
                        else imagen = "<img src='../img/botonx.png' width='20' height='20' /> ";

                        cad += "<div id='caja" + i + "' tyle='width:400px;height:180px;padding:3px 3px 3px 3px;' class='bordo2'>";
                        cad += "<table border='0' width='400' height='180'><tr><td width='150' align='center' rowspan='7'>";
                        cad +=  aux2.Rows[i][1] + "<br/>";
                        cad += logo(aux2.Rows[i][1].ToString());
                        cad += aux2.Rows[i][2] + "<br/><br/>";

                        if (aux2.Rows[i][3].ToString() == "venta") cad += "<img src='../img/venta.png' height='30' width='100' /><br/>";
                        else cad += "<img src='../img/postventa.png' height='30' width='100' /><br/>";

                        cad += "</td><td width='20' rowspan='7'>";
                        cad += "</td><td></td><td align='right'>" + imagen + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Id:</b></td><td>" + aux2.Rows[i][0] + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Idenc:</b></td><td>" + aux2.Rows[i][4] + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Invord:</b></td><td>" + aux2.Rows[i][5] + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Fecha:</b></td><td>" + aux2.Rows[i][6] + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Hora:</b></td><td>" + aux2.Rows[i][7] + "</td></tr>";
                        cad += "<tr><td class='aplicar' align='right'><b>Asesor:</b></td><td>" + aux2.Rows[i][8] + "</td></tr>";

                        cad += "</table>";
                        cad += "</div><br/><br/>";                        
                    }

                    contenido.Controls.Add(new LiteralControl(cad));
                }

                
            }
        }

        private String logo(String marc)
        {
            String ima="",tamanio="";

            switch(marc)
            {
                case "VOLKSWAGEN": ima = "log1.png"; break;
                case "MERCEDES BENZ": ima = "log10.png"; break;
                case "SMART": ima = "log11.png"; break;
                case "SEAT": ima = "log2.png"; break;
                case "CHRYSLER": ima = "log3.png"; break;
                case "DODGE": ima = "log4.png"; break;
                case "JEEP": ima = "log5.png"; break;
                case "KIA": ima = "log50.png"; break;
                case "RAM": ima = "log6.png"; break;
                case "MITSUBISHI": ima = "log7.png"; break;
                case "FIAT": ima = "log8.png"; break;
                case "FORD": ima = "log9.png"; break;
                case "CHEVROLET": ima = "log12.png"; break;
                case "NISSAN": ima = "log51.png"; break;
            }

            if ((ima == "log1.png") || (ima == "log2.png") || (ima == "log7.png") || (ima == "log51.png")) tamanio = "height='80' width='80'";
            else tamanio="height='70' width='150'";

            return "<img src='../img/agencias/" + ima + "' " + tamanio + " /><br/>";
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