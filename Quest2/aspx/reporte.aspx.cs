using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using intra_library;

namespace Quest2.aspx
{
    public partial class reporte : System.Web.UI.Page
    {
        DataTable dt1,dt2;

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void guion()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from lasfuentes with (nolock) order by clave"))
                {
                    ddl1.DataSource = obj.dt;
                    obj.dt.Dispose();
                    obj.dt = null;
                    ddl1.DataValueField = "clave";
                    ddl1.DataTextField = "fuente";
                    ddl1.DataBind();
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                }

                if (obj.conexion("cons", "select distinct marca from tfuentes with (nolock) order by marca"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        dt1 = obj.dt.Copy();
                        obj.dt.Dispose();
                        int i;
                        StringBuilder js = new StringBuilder();
                        String cad = "var combo = [", marcas = "";

                        for (i = 0; i < dt1.Rows.Count; i++)
                        {
                            cad += "'" + dt1.Rows[i][0] + "',";
                            marcas += dt1.Rows[i][0] + "%";
                        }

                        cad = cad.Substring(0, (cad.Length - 1));
                        marcs.Value = marcas.Substring(0, (marcas.Length - 1));
                        cad += "];\n";
                        if (obj.conexion("cons", "select marca,agencia from tfuentes with (nolock) group by marca,agencia order by marca,agencia"))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos</center>");
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else
                            {
                                dt2 = obj.dt.Copy();
                                obj.dt.Dispose();
                                //obj.dt = null;
                                //obj = null;
                                cad += "var marcas = [\n";

                                for (i = 0; i < dt2.Rows.Count; i++) cad += "['" + dt2.Rows[i][0] + "', '" + dt2.Rows[i][1] + "'],";

                                cad = cad.Substring(0, (cad.Length - 1));
                                cad += "];\n";
                                js.Append(cad);
                                Response.Write(js);
                                js.Clear();
                                cad = "";
                            }
                        }
                        else
                        {
                            Response.Write("<center>" + obj.error + "</center>");
                            obj.dt.Dispose();
                            obj.error = null;
                            obj = null;
                        }
                        //ME KEDE
                        /////   agregar array preguntas
                        if (obj.conexion("cons", "select marca,tipo,posicion,claveresp,pregunta from Tpreguntas order by marca,tipo,posicion"))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos</center>");
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else
                            {
                                dt2 = obj.dt.Copy();
                                obj.dt.Dispose();
                                //obj.dt = null;
                                //obj = null;
                                cad += "var preguntas1 = [\n";

                                for (i = 0; i < dt2.Rows.Count; i++) cad += "['" + dt2.Rows[i][0] + "','" + dt2.Rows[i][1]  + "','" + dt2.Rows[i][2]  + "','" + dt2.Rows[i][3] + "','" + dt2.Rows[i][4] + "'],";

                                cad = cad.Substring(0, (cad.Length - 1));
                                cad += "];\n";
                                js.Append(cad);
                                Response.Write(js);
                                js.Clear();
                                cad = "";
                            }
                        }
                        else
                        {
                            Response.Write("<center>" + obj.error + "</center>");
                            obj.dt.Dispose();
                            obj.error = null;
                            obj = null;
                        }

                        //ME KEDE
                        /////   agregar array respuestas
                        if (obj.conexion("cons", "select clave,respuesta from Ttiposresp order by clave,posicion"))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos</center>");
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else
                            {
                                dt2 = obj.dt.Copy();
                                obj.dt.Dispose();
                                //obj.dt = null;
                                //obj = null;
                                cad += "var respuestas1 = [\n";

                                for (i = 0; i < dt2.Rows.Count; i++) cad += "['" + dt2.Rows[i][0] + "', '" + dt2.Rows[i][1] + "'],";

                                cad = cad.Substring(0, (cad.Length - 1));
                                cad += "];\n";
                                js.Append(cad);
                                Response.Write(js);
                                js.Clear();
                                cad = "";
                            }
                        }
                        else
                        {
                            Response.Write("<center>" + obj.error + "</center>");
                            obj.dt.Dispose();
                            obj.error = null;
                            obj = null;
                        }

                        
                        /////   agregar array de modelos de autos
                        if (obj.conexion("cons", "select marca,modelo from tfuentes with (nolock) group by marca,modelo order by marca,modelo"))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos</center>");
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else
                            {
                                dt2 = obj.dt.Copy();
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                                cad = "var modelitos = [\n";

                                for (i = 0; i < dt2.Rows.Count; i++)
                                {
                                    //if (dt2.Rows[i][0].ToString() == "MERCEDES BENZ")
                                    //{
                                        cad += "['" + dt2.Rows[i][0].ToString().Trim() + "', '" + dt2.Rows[i][1].ToString().Trim() + "'],";
                                    //}                                    
                                }

                                cad = cad.Substring(0, (cad.Length - 1));
                                cad += "];\n\n";
                                js.Append(cad);
                                Response.Write(js);
                                js.Clear();
                                cad = "";
                            }
                        }
                        else
                        {
                            Response.Write("<center>" + obj.error + "</center>");
                            obj.dt.Dispose();
                            obj.error = null;
                            obj = null;
                        }
                        

                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected String data_select(String cad, String iden, int cuantos)
        {           
            return "";
        }



        
    }
}