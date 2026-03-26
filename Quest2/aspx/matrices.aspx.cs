using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Quest2.aspx
{
    public partial class matrices : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                String rango, marcas, marca, peleadores,depto;
                String seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];

                if (seccion == "uno")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marcas = Request.QueryString["marcas"];
                        url.Value = "?seccion=" + seccion + "&rango=" + rango + "&marcas=" + marcas + "&depto=" + depto;
                        if (Request.QueryString["datos"] != null)
                        {
                            url.Value = "?seccion=" + seccion + "&rango=" + rango + "&marcas=" + marcas + "&datos=" + Request.QueryString["datos"] + "&depto=" + depto;
                        }
                    }
                }
                else if (seccion == "dos")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        url.Value = "?seccion=" + seccion + "&rango=" + rango + "&marca=" + marca + "&depto=" + depto;
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        url.Value = "?seccion=" + seccion + "&rango=" + rango + "&peleadores=" + peleadores + "&depto=" + depto;
                    }
                }
                else if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        url.Value = "?seccion=" + seccion + "&rango=" + rango + "&depto=" + depto;                    
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        url.Value = "?seccion=" + seccion + "&rango=" + rango + "&marca=" + marca + "&depto=" + depto;
                    }
                }
            }
        }







    }
}