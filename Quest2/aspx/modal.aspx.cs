using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using wlibrary;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class modal : System.Web.UI.Page
    {
        DataTable aux;
        Boolean sindato;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["quien"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["invord"]);
            if ((Request.QueryString["quien"] != null) || (Request.QueryString["quien"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["invord"] != null) || (Request.QueryString["invord"] != ""))
            {
                String cad_JSON="",tipo,sql,quien,marca,agencia,invord;
                String[] datos_client,enc_datcli;
                StringBuilder builder = new StringBuilder();
                try
                {                    
                    wfunciones obj = new wfunciones();
                    quien = Request.QueryString["quien"];
                    marca = Request.QueryString["marca"];
                    agencia = Request.QueryString["agencia"];
                    invord = Request.QueryString["invord"];
                    
                    if (quien == "true") tipo = "venta";
                    else tipo = "postventa";
                    
                    if (obj.datos_cliente(tipo, marca, agencia, invord))
                    {
                        int i;
                        /////cad_JSON = JsonConvert.SerializeObject(obj.dt);

                        if (marca == "NISSAN")
                        {
                            if (agencia == "SAN JERONIMO")
                            {
                                for (i = 0; i < (obj.dt.Columns.Count - 1); i++)
                                {
                                    cad_JSON += obj.dt.Rows[0][i] + "%&";
                                }

                                cad_JSON += obj.dt.Rows[0][i];
                                obj.dt.Dispose();
                                obj.dt = null;
                                obj = null;
                            }
                            else cad_JSON = obj.lanissan;
                        }
                        else
                        {
                            for (i = 0; i < (obj.dt.Columns.Count - 1); i++)
                            {
                                cad_JSON += obj.dt.Rows[0][i] + "%&";
                            }

                            cad_JSON += obj.dt.Rows[0][i];
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                        }
                                                
                        cad_JSON = cad_JSON.Replace("\\", "").Replace("\"", "");
                        datos_client = Regex.Split(cad_JSON, "%&");
                        

                        String marcados;

                        if ((marca == "CHEVROLET") && (agencia == "TLALPAN")) marcados = "KIA";
                        else if ((marca == "CHEVROLET") && (agencia == "LAS BOMBAS")) marcados = "KIA";
                        else if ((marca == "CHEVROLET") && (agencia == "RUIZ CORTINES")) marcados = "KIA";
                        else if ((marca == "CHEVROLET") && (agencia == "NOGALAR")) marcados = "KIA";
                        else if ((marca == "CHEVROLET") && (agencia == "CONCORDIA")) marcados = "KIA";
                        else if ((marca == "CHEVROLET") && (agencia == "UNIVERSIDAD")) marcados = "KIA";
                        else marcados = marca;


                        sql = "select * from Tmodelos with (nolock) where marca='" + marcados + "'";
                        if (get_dato(sql))
                        {
                            if(aux.Rows.Count==1)
                            {
                                if(tipo=="venta") enc_datcli=aux.Rows[0][2].ToString().Split(',');
                                else enc_datcli = aux.Rows[0][3].ToString().Split(',');

                                builder.Append("<br><br><center>");
                                builder.Append("<table cellpadding='5' cellspacing='0' border='0'>");
                                builder.Append("<tr><td colspan='2' style='font-size:15px;background-color:#0C7FA8;color:#FFFFFF'>DATOS DEL CLIENTE:</td></tr>");
                                for (i = 0; i < enc_datcli.Length; i++)
                                {
                                    if (i < datos_client.Length)
                                    {
                                        builder.Append("<tr><td bgcolor='#990099' align='right' style='font-family: Arial; font-weight: bold; color: #FFFFFF' width='300'>" + enc_datcli[i] + ":</td>");
                                        builder.Append("<td bgcolor='#669999' align='left' style='font-family: Arial; color: #CCCCFF'  width='300'>" + datos_client[i] + "</td></tr>");
                                    }
                                    else
                                    {
                                        builder.Append("<tr><td bgcolor='#990099' align='right' style='font-family: Arial; font-weight: bold; color: #FFFFFF' width='300'>" + enc_datcli[i] + ":</td>");
                                        builder.Append("<td bgcolor='#669999' align='left' style='font-family: Arial; color: #CCCCFF'  width='300'></td></tr>");
                                    }
                                }
                                builder.Append("</center>");
                                Response.Write(builder);
                            }                            
                        }

                        //////return cad_JSON;
                    }
                    else
                    {
                        cad_JSON = "Error: " + obj.error;
                        obj.error = null;
                        obj = null;
                        Response.Write(cad_JSON);
                        ///////return cad_JSON;
                    }
                }
                catch (Exception er)
                {
                    cad_JSON = "Error: " + er.ToString();
                    Response.Write(cad_JSON);
                    //////return cad_JSON;
                }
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