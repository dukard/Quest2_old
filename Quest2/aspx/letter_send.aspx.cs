using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;


namespace Quest2.aspx
{
    public partial class letter_send : System.Web.UI.Page
    {
        /******
        SqlConnection cnx;
        System.Timers.Timer mytimer = null;
        double intervalo = (60000 * 30);
        DataTable dt, auxiliar, auxiliar1, auxiliar2;
        Boolean sindato;
        public String error, cad_JSON, cns = "", error_sender;

        protected void Page_Load(object sender, EventArgs e)
        {
            int i, j, k, l = 0;
            string json_str, ligas_modelos = "", ligas_modelos2 = "";
            StringBuilder builder3 = new StringBuilder();
            string[] pedazos1, pedazos2;
            string[,] modelos = new string[300, 3];
            string[,] endpoints = {
                                   { "CHRYSLER", "http://www.carone.com.mx/?json=get_posts&post_type=chrysler_carone" },
                                   { "CHRYSLER", "http://www.carone.com.mx/?json=get_posts&post_type=dodge_carone" },
                                   { "CHRYSLER", "http://www.carone.com.mx/?json=get_posts&post_type=fiat_carone" },
                                   { "CHRYSLER", "http://www.carone.com.mx/?json=get_posts&post_type=jeep_carone" },
                                   { "CHRYSLER", "http://www.carone.com.mx/?json=get_posts&post_type=ram_carone" },
                                   { "ALFA ROMEO", "http://www.carone.com.mx/?json=get_posts&post_type=alfaromeo_carone" },
                                   { "FORD", "http://www.carone.com.mx/?json=get_posts&post_type=ford_carone" },
                                   { "KIA", "http://www.carone.com.mx/?json=get_posts&post_type=kia_carone" },
                                   { "MERCEDES BENZ", "http://www.carone.com.mx/?json=get_posts&post_type=mb_carone" },
                                   { "MERCEDES BENZ", "http://www.carone.com.mx/?json=get_posts&post_type=smart_carone" },
                                   { "MITSUBISHI", "http://www.carone.com.mx/?json=get_posts&post_type=mitsubishi_carone" },
                                   { "NISSAN", "http://www.carone.com.mx/?json=get_posts&post_type=nissan_carone" },
                                   { "SEAT", "http://www.carone.com.mx/?json=get_posts&post_type=seat_carone" },
                                   { "CHEVROLET", "http://www.carone.com.mx/?json=get_posts" },
                                   { "VOLKSWAGEN", "http://www.carone.com.mx/?json=get_posts&post_type=vw_carone" }
                                  };
            string[,] redes_links = {
                                     { "CHRYSLER","SANTA LUCIA", "https://www.facebook.com/ChryslerMonterreyCarOne/" },
                                     { "CHRYSLER","CUMBRES", "https://www.facebook.com/ChryslerMonterreyCumbresCarOne/" },
                                     { "CHRYSLER","P.ABASTOS" ,"https://www.facebook.com/ChryslerMonterreyCarOne/" },
                                     { "CHEVROLET","UNIVERSIDAD", "https://www.facebook.com/ChevroletUniversidadCarOne/" },
                                     { "CHEVROLET","RUIZ CORTINES", "https://www.facebook.com/CarOneChevroletRuizCortines/" },
                                     { "CHEVROLET","LAS TORRES", "https://www.facebook.com/chevroletlastorres/" },
                                     { "CHEVROLET","NOGALAR", "https://www.facebook.com/ChevroletNogalar/" },
                                     { "CHEVROLET","TLALPAN", "https://www.facebook.com/ChevroletTlalpanMX/" },
                                     { "CHEVROLET","LAS BOMBAS", "https://www.facebook.com/chevroletcaronelasbombas/" },
                                     { "CHEVROLET","CONCORDIA", "https://www.facebook.com/ChevroletNogalar/" },                                     
                                     { "FORD","VALLE", "https://www.facebook.com/CarOneFordAgencias/" },
                                     { "FORD","VASCONCELOS", "https://www.facebook.com/CarOneFordAgencias/" },
                                     { "KIA","LAREDO", "https://www.facebook.com/KiaNuevoLaredo/" },
                                     { "KIA","GONZALITOS", "https://www.facebook.com/KiaGonzalitos/" },
                                     { "KIA","REYNOSA", "https://www.facebook.com/KiaFrontera/" },
                                     { "KIA","LINDA VISTA", "https://www.facebook.com/KiaLindaVista/" },
                                     { "MERCEDES BENZ","GONZALITOS", "https://www.facebook.com/MercedesBenzCarOne/" },
                                     { "MERCEDES BENZ","VALLE", "https://www.facebook.com/MercedesBenzCarOne/" },
                                     { "MITSUBISHI","SANTA LUCIA", "https://www.facebook.com/MitsubishiMonterreyCarOne/" },
                                     { "SEAT","CONTRY", "https://www.facebook.com/SeatContryCarOne/" },
                                     { "SEAT","LINDA VISTA", "https://www.facebook.com/SeatLindaVistaCarone/ " },
                                     { "VOLKSWAGEN","GONZALITOS", "https://www.facebook.com/CarOneVolkswagen/" },
                                     { "VOLKSWAGEN","REYNOSA", "https://www.facebook.com/CarOneVWReynosaRioBravo/" },
                                    };

            String sql = "select * from carta_check where envio='' order by id";
            if (get_dato(sql))
            {
                auxiliar1 = auxiliar.Copy();
                sql = "select * from catalogo2 order by marca,modelo";

                if (get_dato(sql))
                {
                    auxiliar2 = auxiliar.Copy();

                    //////////////////////////////////////////////////////GET LINKS ENPOINTS
                    using (WebClient wc = new WebClient())
                    {
                        for (k = 0; k < endpoints.GetLength(0); k++)
                        {
                            json_str = wc.DownloadString(endpoints[k, 1]);
                            var json_obj2 = JsonConvert.DeserializeObject<dynamic>(json_str);
                            j = int.Parse(json_obj2["count"].ToString());
                            var aux = json_obj2["posts"];
                            var aux2 = json_obj2["posts"];

                            for (i = 0; i < j; i++)
                            {
                                aux2 = aux[i];
                                modelos[l, 0] = endpoints[k, 0];
                                modelos[l, 1] = aux2["title"].ToString().Replace("\"", "");
                                modelos[l, 2] = aux2["url"].ToString().Replace("\"", "");
                                l++;
                            }
                        } //end for enpoints
                    } //end webclient


                    //////////////////////////////////////////////////////SEARCH MODELS
                    for (i = 0; i < auxiliar1.Rows.Count; i++)
                    {
                        ligas_modelos = "";
                        ligas_modelos2 = "";

                        for (j = 0; j < l; j++)
                        {
                            auxiliar1.Rows[i][4].ToString().Replace("sedan", "sedán");

                            if ((auxiliar1.Rows[i][1].ToString().ToLower().Trim() == modelos[j, 0].ToLower().Trim()) && (modelos[j, 1].ToLower().Trim().IndexOf(auxiliar1.Rows[i][4].ToString().ToLower().Trim()) != -1))
                            {
                                ligas_modelos += modelos[j, 1] + "%#" + modelos[j, 2] + "%&";
                            }
                        }


                        //ligas pepe
                        for (j = 0; j < auxiliar2.Rows.Count; j++)
                        {
                            if ((auxiliar1.Rows[i][1].ToString().ToLower().Trim() == auxiliar2.Rows[j][1].ToString().ToLower().Trim()) && (auxiliar2.Rows[j][2].ToString().ToLower().Trim().IndexOf(auxiliar1.Rows[i][4].ToString().ToLower().Trim()) != -1))
                            {
                                ligas_modelos2 += auxiliar2.Rows[j][2].ToString() + "%#" + auxiliar2.Rows[j][3].ToString() + "%&";
                            }
                        }


                        String elfondo = auxiliar1.Rows[i][1].ToString().ToLower().Trim();
                        if (elfondo == "mercedes benz") elfondo = "mercedes";
                        String elmarca, elagencia;
                        elmarca = auxiliar1.Rows[i][1].ToString().Trim();
                        elagencia = auxiliar1.Rows[i][2].ToString().Trim();

                        builder3.Clear();
                        builder3.Append("<center>");
                        builder3.Append("<table background='http://prospectos.carone.com.mx:8880/quest2/img/plantillas/" + elfondo + ".jpg' border='0' width='700' height='1075'>");
                        builder3.Append("<tr>");
                        builder3.Append("<td valign='top'>");
                        builder3.Append("<br /><br /><br /><br />");
                        builder3.Append("<font face='arial' color='#DDDDDD'><h2>Estimado: " + auxiliar1.Rows[i][5].ToString().Trim() + "</h2></font>");
                        builder3.Append("<font face='arial' color='#BBBBBB'><b>Muchas gracias por visitarnos en " + auxiliar1.Rows[i][1].ToString().Trim() + " " + auxiliar1.Rows[i][2].ToString().Trim() + ".<br /><br />");
                        builder3.Append("En CAR ONE, tenemos como compromiso brindarte la mejor asesoría para que tú puedas estrenar un auto.<br /><br />");
                        builder3.Append("Vivimos con el único propósito de ayudarte a tomar las mejores decisiones, para que tú, llegues a tu destino!<br /><br />");
                        builder3.Append("Te invitamos a que explores todas nuestras unidades y conozcas más de ellas, a través de nuestra APP <br />");
                        builder3.Append("<a href='https://play.google.com/store/apps/details?id=com.desoft.carone.app'><img src='http://prospectos.carone.com.mx:8880/quest2/img/plantillas/android.png' alt='' width='50' height='50' border='0' /></a>&nbsp;&nbsp;&nbsp;&nbsp;");
                        builder3.Append("<a href='https://itunes.apple.com/mx/app/carone/id1246475141?mt=8'><img src='http://prospectos.carone.com.mx:8880/quest2/img/plantillas/ios.png' alt='' width='75' height='50' border='0' /></a> ");
                        builder3.Append("&nbsp;&nbsp; o bien en <a href='https://www.youtube.com/channel/UCN5O3eZmwkBwiMO8fUjMDeA' style='color: rgb(255,255,255)'>CarOne TV</a> en canal 71 de Izzi.");
                        builder3.Append("</b><br/><br/><br/>");

                        if (ligas_modelos != "")
                        {
                            ligas_modelos = ligas_modelos.Substring(0, (ligas_modelos.Length - 2));
                            pedazos1 = Regex.Split(ligas_modelos, "%&");

                            for (j = 0; j < pedazos1.Length; j++)
                            {
                                pedazos2 = Regex.Split(pedazos1[j].ToString(), "%#");
                                builder3.Append("<a href='" + pedazos2[1] + "' style='color: rgb(255,255,255)'>");
                                if (pedazos2.Length > 1) builder3.Append(pedazos2[0] + "</a>" + "<br />");
                            }
                        }

                        if (ligas_modelos2 != "")
                        {
                            ligas_modelos2 = ligas_modelos2.Substring(0, (ligas_modelos2.Length - 2));
                            pedazos1 = Regex.Split(ligas_modelos2, "%&");

                            for (j = 0; j < pedazos1.Length; j++)
                            {
                                pedazos2 = Regex.Split(pedazos1[j].ToString(), "%#");
                                builder3.Append("<a href='" + pedazos2[1] + "' style='color: rgb(255,255,255)'>");
                                if (pedazos2.Length > 1) builder3.Append(pedazos2[0] + "</a>" + "<br />");
                            }
                        }

                        builder3.Append("<br /><br /><br /><br /><br /><br /><br /><br /><br /><br />");

                        for (j = 0; j < redes_links.GetLength(0); j++)
                        {
                            if ((redes_links[j, 0] == auxiliar1.Rows[i][1].ToString().Trim()) && (redes_links[j, 1] == auxiliar1.Rows[i][2].ToString().Trim()))
                            {
                                builder3.Append("<a href='" + redes_links[j, 2] + "' style='color: rgb(255,255,255)'><img src='http://prospectos.carone.com.mx:8880/quest2/img/plantillas/facebook_icon.png' alt='' width='75' height='50' border='0' /></a>&nbsp;&nbsp;&nbsp;&nbsp;");
                            }
                        }

                        builder3.Append("</font>");
                        builder3.Append("</td>");
                        builder3.Append("</tr>");
                        builder3.Append("</table>");
                        builder3.Append("</center>");

                        if (elmarca == "CHRYSLER")
                        {
                            if (elagencia == "CUMBRES")
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com,avillanueva@carone.com.mx,rcaballero@carone.com.mx", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                            else if (elagencia == "SANTA LUCIA")
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com,avillanueva@carone.com.mx,ngutierrez@carone.com.mx", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                            else if (elagencia == "P.ABASTOS")
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com,avillanueva@carone.com.mx", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                            else
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                        }
                        else if (elmarca == "SEAT")
                        {
                            if (elagencia == "CONTRY")
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com,fsepulveda@carone.com.mx", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                            else if (elagencia == "LINDA VISTA")
                            {
                                if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com,jgonzalez@carone.com.mx,byanez@carone.com.mx", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                                {
                                    data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                                else
                                {
                                    data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                                }
                            }
                        }
                        else
                        {
                            if (sender("caronemsg@carone.com.mx", auxiliar1.Rows[i][3].ToString().Trim(), "", "caronesite@gmail.com", "carta: agradecimiento", "", builder3.ToString(), "ansinaes"))
                            {
                                data("update", "", "envio='si'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                            }
                            else
                            {
                                data("update", "", "envio='no'", "carta_check", "id=" + auxiliar1.Rows[i][0].ToString().Trim());
                            }
                        }


                        System.Threading.Thread.Sleep(5000);

                    }  //end for

                }  //end get_datos2
            } //end get_datos 1
        }




        public bool data(String cmd, String columnas, String values, String tabla, String where)
        {
            String sql = "";

            if (cmd == "insert") sql = "insert into " + tabla + " values(" + values + ")";
            if (cmd == "update") sql = "update " + tabla + " set " + values;
            if (cmd == "delete") sql = "delete from " + tabla;
            if (where != "") sql += " where " + where;

            if (conexion("mod", sql)) return true;
            else
            {
                return false;
            }
        }

        private bool sender(String from, String to, String cc, String bcc, String subject, String text, String html, String pass)
        {
            try
            {
                int i;
                MailMessage correo1 = new MailMessage();
                SmtpClient smtp1 = new SmtpClient();
                if (from == "") return false;
                else correo1.From = new MailAddress(from);
                if (to == "") return false;
                else
                {
                    string[] para = Regex.Split(to, ",");
                    for (i = 0; i < para.Length; i++)
                    {
                        if (para[i].ToString() != "") correo1.To.Add(para[i]);
                    }
                }
                if (cc != "")
                {
                    string[] copias = Regex.Split(cc, ",");
                    for (i = 0; i < copias.Length; i++)
                    {
                        if (copias[i] != "") correo1.CC.Add(copias[i]);
                    }
                }
                if (bcc != "")
                {
                    string[] hiden_copias = Regex.Split(bcc, ",");
                    for (i = 0; i < hiden_copias.Length; i++)
                    {
                        if (hiden_copias[i] != "") correo1.Bcc.Add(hiden_copias[i]);
                    }
                }
                correo1.Subject = subject;
                AlternateView item = AlternateView.CreateAlternateViewFromString(text, null, "text/plain");
                AlternateView view2 = AlternateView.CreateAlternateViewFromString(html, null, "text/html");
                correo1.Body = "";
                correo1.IsBodyHtml = true;
                correo1.AlternateViews.Add(item);
                correo1.AlternateViews.Add(view2);
                correo1.Priority = MailPriority.Normal;

                smtp1.Host = "192.168.11.97";
                smtp1.Port = 25;

                smtp1.Credentials = new NetworkCredential(from, pass);
                smtp1.Send(correo1);
                correo1 = null;
                smtp1 = null;
                item = null;
                view2 = null;
                return true;
            }
            catch (Exception er)
            {
                error_sender = er.ToString();
                return false;
            }
        }

        private Boolean get_dato(String cad)
        {
            try
            {
                if (show_sql(cad))
                {
                    if (dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        dt.Dispose();
                        dt = null;
                        return false;
                    }
                    else
                    {
                        auxiliar = null;
                        auxiliar = dt.Copy();
                        dt.Dispose();
                        dt = null;
                        return true;
                    }
                }
                else
                {
                    dt.Dispose();
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                return false;
            }
        }

        public bool show_sql(String sql)
        {
            try
            {
                if (conexion("cons", sql))
                {
                    if (dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        dt.Dispose();
                        dt = null;
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    dt.Dispose();
                    error = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                return false;
            }
        }

        public bool conexion(String tipo, String sql)
        {
            if (tipo == "cons")
            {
                if (!conectar()) return false;
                try
                {
                    SqlCommand sqlCmd = new SqlCommand(sql, cnx);
                    SqlDataAdapter sqlDa = new SqlDataAdapter(sqlCmd);
                    dt = new DataTable();
                    sqlDa.Fill(dt);
                    cnx.Close();
                    cnx.Dispose();
                    cnx = null;
                    sqlCmd.Dispose();
                    sqlCmd = null;
                    sqlDa.Dispose();
                    sqlDa = null;
                    return true;
                }
                catch (Exception ex)
                {
                    error = ex.ToString();
                    cnx.Close();
                    cnx.Dispose();
                    cnx = null;
                    return false;
                }

            }
            if (tipo == "mod")
            {
                if (!conectar()) return false;
                try
                {
                    SqlCommand cmd;
                    cmd = new SqlCommand(sql, cnx);
                    cmd.ExecuteNonQuery();
                    cnx.Close();
                    cnx = null;
                    cmd.Dispose();
                    cmd = null;
                    return true;
                }
                catch (Exception ex)
                {
                    error = ex.ToString();
                    cnx.Close();
                    cnx = null;
                    return false;
                }
            }
            return false;
        }

        private bool conectar()
        {
            try
            {
                cns = "Server=IMPUESTOS;Database=dukard_db;User Id=dukard_user; Password=ansinas8;";
                cnx = new SqlConnection(cns);
                cnx.Open();
                return (cnx.State == ConnectionState.Open);
            }
            catch (Exception ex)
            {
                error = ex.ToString();
                if (cnx.State == ConnectionState.Open) cnx.Close();
                cnx.Dispose();
                cnx = null;
                return false;
            }
        }
        *******/


    }
}