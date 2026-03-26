using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary4;
using qlibrary5;
using wlibrary;

namespace Quest2.aspx
{
    public partial class stat : System.Web.UI.Page
    {
        String sql, tipo, depto, tabla = "",fecha1,fecha2;
        DataTable aux;
        Boolean sindato;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                ///Response.Write(Request.QueryString["rango"] + "   " + Request.QueryString["boton"] + "   " + Request.QueryString["agencia"]);
                String[] pedazos1 = Request.QueryString["rango"].Split('!');
                String[] pedazos2 = Request.QueryString["agencia"].Split('!');

                if ((pedazos2[0] == "MERCEDES BENZ") || (pedazos2[0] == "SEAT") || (pedazos2[0] == "VOLKSWAGEN"))
                {
                    return;
                }


                depto = Request.QueryString["depto"];

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                }

                if (Request.QueryString["boton"] == "true") tipo = "venta";
                else tipo = "postventa";

                datos.Value = pedazos2[0] + "!" + pedazos2[1] + "!" + tipo + "!" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "!" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5];

                fecha1= pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2];
                fecha2=pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5];

                //////////////////////////////////////llena combo
                /*qfunciones4 obj2 = new qfunciones4();

                if (obj2.info_combo3("asesor", "talarmas", pedazos2[0], pedazos2[1], tipo, fecha1, fecha2))
                {
                    ddl1.Visible = true;
                    ddl1.DataSource = obj2.dt;
                    obj2.dt.Dispose();
                    obj2.dt = null;
                    ddl1.DataValueField = "asesor";
                    ddl1.DataTextField = "asesor";
                    ddl1.DataBind();
                }
                else
                {
                    Response.Write(obj2.error);
                    //obj2.dt.Dispose();
                    obj2.dt = null;
                    obj2.error = null;
                    ddl1.Visible = false;
                    return;
                }*/
                /////////////////////////////////////////////////
                
                //////////////////////////////////////llena combo2
                wfunciones obj2 = new wfunciones();

                if (pedazos2[1] == "TODAS")
                {
                    int jk;
                    if (obj2.info_combo_sistemas2(pedazos2[0], pedazos2[1], tipo, fecha1, fecha2))
                    {
                        string[] pedaz = obj2.invords3.Split(',');
                        for (jk = 0; jk < pedaz.Length; jk++)
                        {                            
                            ddl1.Items.Add(pedaz[jk]);
                            ddl1.Items[jk].Value = pedaz[jk];
                        }
                        ddl1.Visible = true;
                    }
                }
                else
                {
                    if (obj2.info_combo_sistemas(pedazos2[0], pedazos2[1], tipo, fecha1, fecha2))
                    {
                        ddl1.Visible = true;
                        ddl1.DataSource = obj2.dt;
                        obj2.dt.Dispose();
                        obj2.dt = null;
                        ddl1.DataValueField = "NOMBRE";
                        ddl1.DataTextField = "NOMBRE";
                        ddl1.DataBind();
                    }
                    else
                    {
                        Response.Write(obj2.error);
                        //obj2.dt.Dispose();
                        obj2.dt = null;
                        obj2.error = null;
                        ddl1.Visible = false;
                        return;
                    }
                }

                /////////////////////////////////////////////////


                int i;

                if (pedazos2[1] == "TODAS") sql = "select id from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and tipoenc='" + tipo + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)";
                else sql = "select id from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + tipo + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)";
                
                sindato = false;
                if (get_dato(sql))
                {
                    sql = "select * from tpreguntas with (nolock) where marca='" + pedazos2[0] + "' and tipo='" + tipo + "' order by posicion";
                    if (get_dato(sql))
                    {
                        String cad = "<table border='0'>\n<tr>\n";
                        String cad2 = "", cad3;

                        cad += "<td><div id='resumenid' alt='Total' title='Total' data-title='Total' class='quick2'><div class='caja'>Total</div></div></td>\n";

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            cad += "<td><div id='link" + i + "' alt='" + aux.Rows[i][5] + "' title='" + aux.Rows[i][4] + "' data-title='" + aux.Rows[i][4] + "' class='quick'><div class='caja'>" + val1(i + 1) + "</div></div></td>\n";
                            cad3 = aux.Rows[i][6].ToString().Replace("\n", "").Replace("\r", "") + "%";
                            cad2 += cad3;
                        }
                        cad += "</tr>\n</table>";
                        cond.Value = cad2.Substring(0, (cad2.Length - 1));
                        pan1.Controls.Add(new LiteralControl(cad));
                    }
                }
                else
                {
                    if (sindato) Response.Write("<center>Sin Datos</center>");
                    ////pan2.Visible = false;
                }
            }
        }

        private String val1(int num)
        {
            if (num < 10) return "0" + num.ToString();
            else return num.ToString();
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