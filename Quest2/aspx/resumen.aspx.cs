using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class resumen : System.Web.UI.Page
    {
        String sql, marca,agencia,tipo,fecha1,fecha2;
        String[] pedazos2;
        DataTable aux, encuestas,preguntas;
        Boolean sindato;        
        int[] totales;


        protected void Page_Load(object sender, EventArgs e)
        {
            int i;

            if ((Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != ""))
            {
                //Response.Write(Request.QueryString["datos"]);
                pedazos2 = Request.QueryString["datos"].ToString().Split('!');
                marca = pedazos2[0].ToString();
                agencia = pedazos2[1];
                tipo = pedazos2[2];
                fecha1 = pedazos2[3];
                fecha2 = pedazos2[4];

                sql = "select * from tencuestas with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) order by CONVERT(SmallDateTime, fecha, 103)";
                sindato = false;
                
                if (get_dato(sql))
                {
                    encuestas = aux.Copy();
                    sql = "select pregunta,claveresp from Tpreguntas with (nolock) where marca='" + marca + "' and tipo='" + tipo + "' order by posicion";
                    sindato = false;

                    if (get_dato(sql))
                    {
                        preguntas = aux.Copy();
                        Response.Write("<table border='1' width='100%'>");

                        for (i = 0; i < preguntas.Rows.Count; i++)
                        {
                            if ((preguntas.Rows[i][1].ToString() != "comen") && (preguntas.Rows[i][1].ToString() != "entrega") && (preguntas.Rows[i][1].ToString() != "terminar"))
                            {
                                Response.Write("<tr><td>" + preguntas.Rows[i][0].ToString() + "</td><td>" + buscar(i,preguntas.Rows[i][1].ToString()) + "</td></tr>");
                            }                            
                        }

                        Response.Write("</table>");

                    }

                }


            }
        }

        private String buscar(int no_preg, String tiporesp)
        {
            int i,total=0,resta=0;

            /*if (no_preg == 3)
            {
                String lo = "";
            }*/

            for (i = 0; i < encuestas.Rows.Count; i++)
            {
                //Response.Write(encuestas.Rows[i][(no_preg + 6)].ToString() + " " + extra(tiporesp, encuestas.Rows[i][(no_preg + 6)].ToString()) + "<br>");

                if (encuestas.Rows[i][(no_preg + 6)].ToString() == "No Aplica") resta++;
                else total += extra(tiporesp, encuestas.Rows[i][(no_preg + 6)].ToString());
            }

            //Response.Write("i= " + encuestas.Rows.Count.ToString() + "<br>");

            return ((float) total/(float) (encuestas.Rows.Count-resta)).ToString("0.##");
        }

        private int extra(String tipo, String respuesta)
        {
            if (tipo == "5b")
            {
                switch (respuesta)
                {
                    case "Totalmente Satisfecho": return 100;
                    case "Muy Satisfecho": return 80;
                    case "Satisfecho": return 60;
                    case "Poco Satisfecho": return 40;
                    case "Nada Satisfecho": return 20;
                    default: return 0;
                }
            }
            else if (tipo == "5v")
            {
                switch (respuesta)
                {
                    case "Completamente Satisfecho": return 100;
                    case "Muy Satisfecho": return 80;
                    case "Algo Satisfecho": return 60;
                    case "Un Poco Satisfecho": return 40;
                    case "Nada Satisfecho": return 20;
                    default: return 0;
                }
            }
            else if (tipo == "5s")
            {
                switch (respuesta)
                {
                    case "cinco": return 100;
                    case "cuatro": return 80;
                    case "tres": return 60;
                    case "dos": return 40;
                    case "uno": return 20;
                    default: return 0;
                }
            }
            else if (tipo == "5t")
            {
                switch (respuesta)
                {
                    case "Excelente": return 100;
                    case "Muy Buena": return 80;
                    case "Buena": return 60;
                    case "Regular": return 40;
                    case "Mala": return 20;
                    default: return 0;
                }
            }
            else if (tipo == "3op")
            {
                switch (respuesta)
                {
                    case "Excede mis Expectativas": return 100;
                    case "Cubre mis Expectativas": return 60;
                    case "No cubre mis Expectativas": return 30;
                    default: return 0;
                }
            }
            else if (tipo == "10b")
            {
                if (respuesta != "") return (int.Parse(respuesta) * 10); 
                return 0;
            }
            else if (tipo == "11b")
            {
                if (respuesta != "") return (int.Parse(respuesta) * 10);
                return 0;
            }
            else if (tipo == "5o")
            {
                switch (respuesta)
                {
                    case "Excelente": return 100;
                    case "Muy Bueno": return 80;
                    case "Bueno": return 60;
                    case "Regular": return 40;
                    case "Malo": return 20;
                    default: return 0;
                }
            }
            else if (tipo == "sc10")
            {
                if (respuesta != "") return (int.Parse(respuesta) * 10); 
                return 0;
            }
            else if (tipo == "sc5")
            {
                if (respuesta != "") return (int.Parse(respuesta) * 20); 
                return 0;
            }
            else if (tipo == "5stars")
            {
                if (respuesta != "") return (int.Parse(respuesta) * 20);
                return 0;
            }
            else if (tipo == "y/n")
            {
                if (respuesta == "Si") return 100;
                else if (respuesta == "No") return 0;
                else return 0;
            }
            else if (tipo == "tcontacto")
            {
                if (respuesta == "Email") return 100;
                else if (respuesta == "Teléfono") return 0;
                else return 0;
            }
            else if (tipo == "y/n/na")
            {
                if (respuesta == "Si") return 100;
                else if (respuesta == "No") return 50;
                else if (respuesta == "No Aplica") return 0;
                else return 0;
            }
            else if (tipo == "4op")
            {
                switch (respuesta)
                {
                    case "Sí y la hice.": return 100;
                    case "Sí, pero no quise/no necesitaba hacer una prueba de manejo.": return 100;
                    case "Sí, pero no pude hacerla ya que el vehículo no estaba disponible.": return 50;
                    case "No me ofrecieron hacer una prueba de manejo.": return 0;
                    default: return 0;
                }
            }
            else if (tipo == "3ele")
            {
                switch (respuesta)
                {
                    case "Si.": return 100;
                    case "No.": return 0;
                    case "No fué necesario,el vehículo ya estaba disponible para la entrega.": return 50;
                    default: return 0;
                }
            }
            else if (tipo == "4ele")
            {
                switch (respuesta)
                {
                    case "Si.": return 100;
                    case "No, me lo entregaron antes.": return 100;
                    case "No, me lo entregaron después.": return 50;
                    case "No me dieron una fecha de entrega específica.": return 0;
                    default: return 0;
                }
            }
            else if (tipo == "6b")
            {
                switch (respuesta)
                {
                    case "Nada Satisfecho": return 0;
                    case "Un Poco Satisfecho": return 40;
                    case "Algo Satisfecho": return 60;
                    case "Muy Satisfecho": return 80;
                    case "Completamente Satisfecho": return 100;
                    case "No necesité una explicación.": return 100;
                    default: return 0;
                }
            }

            return 0;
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