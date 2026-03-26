using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Data;
using System.Data.SqlClient;
using qlibrary4;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class alta_prosp_permiso : System.Web.UI.Page
    {
        String lasclaves = "", losemails = "";
        String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Instagram", "Google" };
        String[] claves, emails;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "nuevo") if (nuevo()) Response.Write("Cambio Realizado");
                    if (cmd.Value == "editar") if (editar()) Response.Write("Cambio Realizado");
                    pan1.Visible = false;
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                if ((Request.QueryString["cmd"] != null) || (Request.QueryString["cmd"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["iduser"] != null) || (Request.QueryString["iduser"] != ""))
                {
                    //Response.Write(Request.QueryString["cmd"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"]);
                    cmd.Value = Request.QueryString["cmd"];
                    marc.Value = Request.QueryString["marca"];
                    agen.Value = Request.QueryString["agencia"];
                    iduser.Value = Request.QueryString["iduser"];
                    if (cmd.Value == "editar")
                    {
                        if ((Request.QueryString["data"] != null) || (Request.QueryString["data"] != ""))
                        {
                            data.Value = Request.QueryString["data"];
                            String[] datos = Request.QueryString["data"].Split(new[] { "%|" }, StringSplitOptions.None);
                            idquest.Value = datos[0];
                            t1.Text = datos[1];
                            t2.Text = datos[2];
                            t3.Text = datos[3];
                            tfecha.Visible = true;
                            tfecha.Text = datos[6];
                            thora.Visible = true;
                            thora.Text = datos[7];
                            /*ddl1.Visible = false;
                            tvendedor.Visible = true;
                            tvendedor.Text = datos[4];*/
                            int j;
                            for (j = 0; j < lasfuentes.Length; j++)
                            {
                                if (datos[5] == lasfuentes[j]) break;
                            }

                            tfuente.Text = j.ToString();
                            radiocuenta.Value = datos[8];
                            ddl2.Visible = false;
                            tmodelo.Visible = true;
                            tmodelo.Text = datos[9];
                        }
                    }

                    llena_datos();
                }
            }
        }

        protected void llena_datos()
        {
            wfunciones1 obj = new wfunciones1();
            try
            {
                int vuelta;
                ///vendedores
                if (obj.conexion5(marc.Value, agen.Value))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //
                    }
                    else
                    {

                        if (marc.Value == "NISSAN")
                        {
                            /*if (obj.lacadena.Trim() != "")
                            {
                                cad_JSON = obj.lacadena.Trim();
                                cad_JSON = cad_JSON.Substring(0, (cad_JSON.Length - 2));
                                return cad_JSON;
                            }*/

                        }
                        else if (marc.Value == "MERCEDES BENZ")
                        {

                            /*for (int i = 0; i < obj.dt.Rows.Count; i++)
                            {
                                if (obj.dt.Rows[i][4].ToString().Trim() != "")
                                {
                                    cad_JSON += obj.dt.Rows[i][3].ToString() + "+" + obj.dt.Rows[i][4].ToString() + "+" + obj.dt.Rows[i][5].ToString() + "%&";
                                }
                            }*/
                        }
                        else if ((marc.Value == "VOLKSWAGEN") || (marc.Value == "SEAT"))
                        {
                            for (vuelta = 0; vuelta < obj.dt.Rows.Count; vuelta++)
                            {
                                lasclaves += obj.dt.Rows[vuelta][16].ToString() + ",";
                                //claves[vuelta] = obj.dt.Rows[vuelta][0].ToString();
                                ddl1.Items.Add(obj.dt.Rows[vuelta][1].ToString());
                                //emails[vuelta] = obj.dt.Rows[vuelta][2].ToString();
                                losemails += obj.dt.Rows[vuelta][11].ToString() + ",";
                            }
                        }
                        else
                        {
                            for (vuelta = 0; vuelta < obj.dt.Rows.Count; vuelta++)
                            {
                                lasclaves += obj.dt.Rows[vuelta][0].ToString() + ",";
                                //claves[vuelta] = obj.dt.Rows[vuelta][0].ToString();
                                ddl1.Items.Add(obj.dt.Rows[vuelta][1].ToString());
                                //emails[vuelta] = obj.dt.Rows[vuelta][2].ToString();
                                losemails += obj.dt.Rows[vuelta][2].ToString() + ",";
                            }
                        }





                        lasclaves1.Value = lasclaves;
                        losemails1.Value = losemails;
                        obj.dt.Dispose();
                    }
                }
                else
                {
                    //
                }
                ////modelos
                if (obj.show_sql("select * from Tmodelos2 with (nolock) where marca='" + marc.Value + "'"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        return;
                    }
                    else
                    {
                        for (vuelta = 0; vuelta < obj.dt.Rows.Count; vuelta++)
                        {
                            ddl2.Items.Add(obj.dt.Rows[vuelta][2].ToString());
                        }

                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return;
                    }
                }
                else
                {
                    Response.Write(obj.error);
                    obj.error = null;
                    obj = null;
                    return;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
                return;
            }
        }

        protected Boolean nuevo()
        {
            qfunciones4 obj = new qfunciones4();
            try
            {
                laberror.Text = "";
                laberror.Visible = false;
                String horita = Regex.Replace(hora.Value, @"\s+", "");

                if ((int.Parse(tfuente.Text)) > 19) tfuente.Text = "19";
                claves = lasclaves1.Value.Split(',');
                emails = losemails1.Value.Split(',');
                if (!obj.insert_fuente(marc.Value, agen.Value, iduser.Value, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), ddl1.Text, tfuente.Text.Trim(), fecha.Value, horita, radiocuenta.Value, ddl2.Text, claves[ddl1.SelectedIndex].ToString(), emails[ddl1.SelectedIndex].ToString()))
                {
                    Response.Write(obj.error);
                    return false;
                }

                t1.Text = "";
                t2.Text = "";
                t3.Text = "";
                tfuente.Text = "";
                obj = null;
                return true;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
                return false;
            }
        }

        protected Boolean editar()
        {
            qfunciones4 obj = new qfunciones4();
            try
            {
                laberror.Visible = false;
                if ((int.Parse(tfuente.Text)) > 19) tfuente.Text = "19";

                claves = lasclaves1.Value.Split(',');
                emails = losemails1.Value.Split(',');

                //if (!obj.editar_fuente(idquest.Value,marc.Value, agen.Value, iduser.Value, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), tvendedor.Text, tfuente.Text.Trim(), tfecha.Text, thora.Text, radiocuenta.Value, tmodelo.Text,data.Value))
                if (!obj.editar_fuente(idquest.Value, marc.Value, agen.Value, iduser.Value, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), ddl1.Text, tfuente.Text.Trim(), tfecha.Text, thora.Text, radiocuenta.Value, tmodelo.Text, data.Value, claves[ddl1.SelectedIndex].ToString(), emails[ddl1.SelectedIndex].ToString()))
                {
                    Response.Write(obj.error);
                    return false;
                }

                obj = null;
                return true;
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