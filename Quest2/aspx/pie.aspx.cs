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
    public partial class pie : System.Web.UI.Page
    {
        DataTable aux,aux2;
        int[] totales;
        String[] series, pedazos2, pedazos1;
        String sql1, lmar, lage, seccion, rango, marcas, marca, peleadores, lospeleadores, depto, tabla = "",losdatos,eltipo;
        Boolean sindato, validar = false;
        String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Instagram", "Google" };
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        Boolean filtro = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                    else if (depto.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";
                }

                if (seccion == "diezyocho") tabla = "tencuestas";


                if (seccion == "uno")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marcas = Request.QueryString["marcas"];
                        validar = true;
                        if (Request.QueryString["datos"] != null)
                        {
                            pedazos1 = Request.QueryString["datos"].Split('!');
                            lmar = pedazos1[0];
                            lage = pedazos1[1];
                            pedazos1 = null;
                            filtro = true;
                        }
                    }
                }
                else if (seccion == "dos")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        validar = true;
                    }
                }
                else if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        validar = true;
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                    }
                }
                else if (seccion == "diezyocho")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        losdatos = Request.QueryString["datos"];
                        ///Response.Write(rango + "     " + losdatos);
                        validar = true;
                    }
                }
                else if (seccion == "diezynueve")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != ""))
                    {
                        if (Request.QueryString["boton6"] == "true") eltipo = "venta";
                        else eltipo = "postventa";

                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;                        
                    }
                }




            }
        }

        protected void pedazo1()
        {
            if (!validar) return;
            try
            {
                int i, j, total,grantotal=0;
                String cad = "", serie = "";
                if (seccion == "uno")
                {
                    /*pedazos2 = marcas.Split('%');
                    serie += "['juan carlos',100.00]";
                    series = new String[1];
                    series[0] = serie;
                    cadenas(1);*/
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    if (filtro) pedazos2 = lmar.Split('%');
                    else pedazos2 = marcas.Split('%');
                    series = new String[pedazos2.Length];
                    totales = new int[pedazos2.Length];

                    for (i = 0; i < pedazos2.Length; i++)
                    {                        
                        /*if (get_dato("select count(*) as total from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "'"))
                        {
                            totales[i] = int.Parse(aux.Rows[0][0].ToString());
                        }
                        else totales[i] = 0;*/

                        total = 0;
                        //if (filtro) sql1 = "select fuente,count(*) as Prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by fuente order by CONVERT(INT, fuente)";
                        //else sql1 = "select fuente,count(*) as Prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' group by fuente order by CONVERT(INT, fuente)";
                        if (filtro) sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by fuente order by CONVERT(INT, fuente)";
                        else sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' group by fuente order by CONVERT(INT, fuente)";
                        if (get_dato(sql1))
                        {
                            for (j = 0; j < aux.Rows.Count; j++)
                            {                               
                                cad = aux.Rows[j][1].ToString();
                                total += int.Parse(cad);
                                //cad = aux.Rows[j][2].ToString();
                                //if ((cad.IndexOf('.') != -1) && ((cad.IndexOf('.')+3)<=cad.Length))
                                //{
                                //cad = cad.Substring(0, (cad.IndexOf('.') + 3));
                                if (j != 1) serie += "['" + lasfuentes[int.Parse(aux.Rows[j][0].ToString())] + " (" + cad + ")'," + cad + "],";
                                else serie += "{\n" +
                                  "  name: '" + lasfuentes[int.Parse(aux.Rows[j][0].ToString())] + " (" + cad + ")',\n" +
                                  "  y: " + cad + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                //}                                
                            }
                        }

                        if (serie != "")
                        {
                            series[i] = serie.Substring(0, (serie.Length - 1));
                            totales[i] = total;
                            grantotal += total;
                            serie = "";
                        }                        
                    }

                    grantot.Text = "NÚMERO DE PROSPECTOS  (" + grantotal.ToString() + ")";
                    cadenas(pedazos2.Length);
                }
                else if (seccion == "dos")
                {
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    String lasseries = "", lostotales = "", lasagencias = "";

                    if (get_dato("select agencia,fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' group by agencia,fuente order by agencia,CONVERT(INT, fuente)"))
                    {
                        String ant = aux.Rows[0][0].ToString();
                        lasagencias = ant + "%";
                        i = 0;
                        total = 0;

                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            if (ant == aux.Rows[j][0].ToString())
                            {
                                if (i != 1) serie += "['" + lasfuentes[int.Parse(aux.Rows[j][1].ToString())] + " (" + aux.Rows[j][2].ToString() + ")'," + aux.Rows[j][2].ToString() + "],";
                                else serie += "{\n" +
                                  "  name: '" + lasfuentes[int.Parse(aux.Rows[j][1].ToString())] + " (" + aux.Rows[j][2].ToString() + ")',\n" +
                                  "  y: " + aux.Rows[j][2].ToString() + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[j][2].ToString());
                                i++;
                            }
                            else
                            {
                                ant = aux.Rows[j][0].ToString();
                                lasagencias += ant + "%";
                                i = 0;
                                lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                                lostotales += total.ToString() + "%";
                                grantotal += total;
                                total = 0;
                                serie = "";
                                j--;
                            }
                        }

                        lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                        lostotales += total.ToString() + "%";
                        grantotal += total;
                        lasagencias = lasagencias.Substring(0, (lasagencias.Length - 1));
                        pedazos2 = lasagencias.Split('%');
                        lasseries = lasseries.Substring(0, (lasseries.Length - 1));
                        series = lasseries.Split('%');
                        lostotales = lostotales.Substring(0, (lostotales.Length - 1));
                        String[] totalitos = lostotales.Split('%');
                        totales = new int[totalitos.Length];
                        for (i = 0; i < totalitos.Length; i++) totales[i] = int.Parse(totalitos[i]);
                        grantot.Text = "  (" + grantotal.ToString() + ")";
                        cadenas(totales.Length);
                    }
                }
                else if (seccion == "tres")
                {
                    pan2.Visible = true;
                    String sql1, lasseries = "", lostotales = "",lospeleadores="";
                    pedazos1 = rango.Split('!');
                    pedazos2 = peleadores.Split('!');

                    sql1 = "(select marca,agencia,CONVERT(INT, fuente) as fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by marca,agencia,fuente) union ";
                    sql1 += "(select marca,agencia,CONVERT(INT, fuente) as fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "' group by marca,agencia,fuente) order by marca,agencia,CONVERT(INT, fuente)";

                    if (get_dato(sql1))
                    {
                        total = 0;
                        cad = aux.Rows[0][0] + " " + aux.Rows[0][1];
                        lospeleadores = cad;

                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            if (cad == aux.Rows[j][0] + " " + aux.Rows[j][1])
                            {
                                if (j != 1) serie += "['" + lasfuentes[int.Parse(aux.Rows[j][2].ToString())] + " (" + aux.Rows[j][3] + ")'," + aux.Rows[j][3] + "],";
                                else serie += "{\n" +
                                  "  name: '" + lasfuentes[int.Parse(aux.Rows[j][2].ToString())] + " (" + aux.Rows[j][3] + ")',\n" +
                                  "  y: " + aux.Rows[j][3] + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[j][3].ToString());
                            }
                            else
                            {                                
                                cad = aux.Rows[j][0] + " " + aux.Rows[j][1];
                                lospeleadores += "!" + cad;
                                j--;
                                lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                                lostotales += total.ToString() + "%";
                                grantotal += total;
                                serie = "";
                                total = 0;
                            }
                        }

                        lasseries += serie.Substring(0, (serie.Length - 1));
                        lostotales += total.ToString();
                        grantotal += total;
                        series = lasseries.Split('%');
                        String[] totalitos = lostotales.Split('%');
                        totales = new int[totalitos.Length];
                        for (i = 0; i < totalitos.Length; i++) totales[i] = int.Parse(totalitos[i]);
                        grantot.Text = "  (" + grantotal.ToString() + ")";
                        memoria.Value = lospeleadores;
                        cadenas2(totales.Length);
                    }
                }
                else if (seccion == "seis")
                {                    
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    pedazos2 = new String[1];
                    pedazos2[0] = "CARONE";
                    series = new String[1];
                    totales = new int[1];
                    total = 0;
                    sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  group by fuente order by CONVERT(INT, fuente)";
                    if (get_dato(sql1))
                    {
                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            cad = aux.Rows[j][1].ToString();
                            total += int.Parse(cad);
                            if (j != 1) serie += "['" + lasfuentes[int.Parse(aux.Rows[j][0].ToString())] + " (" + cad + ")'," + cad + "],";
                            else serie += "{\n" +
                              "  name: '" + lasfuentes[int.Parse(aux.Rows[j][0].ToString())] + " (" + cad + ")',\n" +
                              "  y: " + cad + ",\n" +
                              "  sliced: true,\n" +
                              "  selected: true\n" +
                              "},";           
                        }
                    }

                    series[0] = serie.Substring(0, (serie.Length - 1));
                    totales[0] = total;
                    serie = "";
                    cadenas(1);
                }
                else if (seccion == "quince")
                {
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    String lasseries = "", lostotales = "", lasagencias = "";

                    if (get_dato("select agencia,fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' and agencia <> 'TLALPAN' and agencia <> 'LAS BOMBAS' group by agencia,fuente order by agencia,CONVERT(INT, fuente)"))
                    {
                        String ant = aux.Rows[0][0].ToString();
                        lasagencias = ant + "%";
                        i = 0;
                        total = 0;

                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            if (ant == aux.Rows[j][0].ToString())
                            {
                                if (i != 1) serie += "['" + lasfuentes[int.Parse(aux.Rows[j][1].ToString())] + " (" + aux.Rows[j][2].ToString() + ")'," + aux.Rows[j][2].ToString() + "],";
                                else serie += "{\n" +
                                  "  name: '" + lasfuentes[int.Parse(aux.Rows[j][1].ToString())] + " (" + aux.Rows[j][2].ToString() + ")',\n" +
                                  "  y: " + aux.Rows[j][2].ToString() + ",\n" +
                                  "  sliced: true,\n" +
                                  "  selected: true\n" +
                                  "},";
                                total += int.Parse(aux.Rows[j][2].ToString());
                                i++;
                            }
                            else
                            {
                                ant = aux.Rows[j][0].ToString();
                                lasagencias += ant + "%";
                                i = 0;
                                lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                                lostotales += total.ToString() + "%";
                                grantotal += total;
                                total = 0;
                                serie = "";
                                j--;
                            }
                        }

                        lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                        lostotales += total.ToString() + "%";
                        grantotal += total;
                        lasagencias = lasagencias.Substring(0, (lasagencias.Length - 1));
                        pedazos2 = lasagencias.Split('%');
                        lasseries = lasseries.Substring(0, (lasseries.Length - 1));
                        series = lasseries.Split('%');
                        lostotales = lostotales.Substring(0, (lostotales.Length - 1));
                        String[] totalitos = lostotales.Split('%');
                        totales = new int[totalitos.Length];
                        for (i = 0; i < totalitos.Length; i++) totales[i] = int.Parse(totalitos[i]);
                        grantot.Text = "  (" + grantotal.ToString() + ")";
                        cadenas(totales.Length);                        
                    }
                }
                else if (seccion == "diezyocho")
                {
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    pedazos2 = losdatos.Split('!');
                    series = new String[1];
                    totales = new int[1];
                    total = 0;
                    pan20.Visible = false;

                    sql1 = "select agencia,COUNT(*) encuestas from " + tabla + " where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and tipoenc='" + pedazos2[1] + "' and R" + val3(int.Parse(pedazos2[2].ToString())) + "='" + pedazos2[3] + "' group by agencia order by agencia";

                    if (get_dato(sql1))
                    {
                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            cad = aux.Rows[j][1].ToString();
                            total += int.Parse(cad);
                            if (j != 1) serie += "['" + aux.Rows[j][0] + " (" + cad + ")'," + cad + "],";
                            else serie += "{\n" +
                              "  name: '" + aux.Rows[j][0] + " (" + cad + ")',\n" +
                              "  y: " + cad + ",\n" +
                              "  sliced: true,\n" +
                              "  selected: true\n" +
                              "},";
                        }

                        series[0] = serie.Substring(0, (serie.Length - 1));
                        totales[0] = total;
                        serie = "";                        
                        ///etiqueta.Text = pedazos2[2] + ".- " + pedazos2[4];
                        grantot.Text = pedazos2[2] + ".- " + pedazos2[4];
                        cadenas(1);
                    }
                }
                else if (seccion == "diezynueve")
                {
                    pan20.Visible = false;
                    pan2.Visible = true;
                    pedazos1 = rango.Split('!');
                    String lasseries = "", lostotales = "", lasagencias = "",var_valor;

                    sql1 = "select agencia,count(*) as encuestas from Talarmas where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and tipoenc='" + eltipo + "' group by agencia order by agencia,count(*) desc";

                    if (get_dato(sql1))
                    {
                        aux2 = aux.Copy();
                        sql1 = "select agencia,count(*) as encuestas from Tencuestas where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' and tipoenc='" + eltipo + "' group by agencia order by agencia,count(*) desc";

                        if (get_dato(sql1))
                        {
                            String ant = aux.Rows[0][0].ToString();
                            lasagencias = ant + "%";
                            i = 0;
                            total = 0;
                            var_valor="";

                            for (j = 0; j < aux.Rows.Count; j++)
                            {
                                if (ant == aux.Rows[j][0].ToString())
                                {
                                    var_valor = busca(aux.Rows[j][0].ToString());
                                    if (var_valor == "")
                                    {
                                        serie += "{\n" +
                                      "  name: 'Sin Alarmas (" + aux.Rows[j][1].ToString() + ")',\n" +
                                      "  y: " + aux.Rows[j][1].ToString() + ",\n" +
                                      "  sliced: true,\n" +
                                      "  selected: true\n" +
                                      "},";
                                    }
                                    else
                                    {
                                        serie += "{\n" +
                                      "  name: 'Sin Alarmas (" + (int.Parse(aux.Rows[j][1].ToString()) - int.Parse(var_valor)) + ")',\n" +
                                      "  y: " + (int.Parse(aux.Rows[j][1].ToString()) - int.Parse(var_valor)) + ",\n" +
                                      "  sliced: true,\n" +
                                      "  selected: true\n" +
                                      "},";
                                        serie += "['Alarmas (" + var_valor + ")'," + var_valor + "],";
                                    }

                                    var_valor = "";
                                    total += int.Parse(aux.Rows[j][1].ToString());
                                    i++;
                                }
                                else
                                {
                                    ant = aux.Rows[j][0].ToString();
                                    lasagencias += ant + "%";
                                    i = 0;
                                    lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                                    lostotales += total.ToString() + "%";
                                    grantotal += total;
                                    total = 0;
                                    serie = "";                                    
                                    j--;
                                }
                            }

                            lasseries += serie.Substring(0, (serie.Length - 1)) + "%";
                            lostotales += total.ToString() + "%";
                            grantotal += total;
                            lasagencias = lasagencias.Substring(0, (lasagencias.Length - 1));
                            pedazos2 = lasagencias.Split('%');
                            lasseries = lasseries.Substring(0, (lasseries.Length - 1));
                            series = lasseries.Split('%');
                            lostotales = lostotales.Substring(0, (lostotales.Length - 1));
                            String[] totalitos = lostotales.Split('%');
                            totales = new int[totalitos.Length];
                            for (i = 0; i < totalitos.Length; i++) totales[i] = int.Parse(totalitos[i]);                            
                            //etiqueta.Text = "TOTAL ENCUESTAS ";
                            grantot.Text = "TOTAL ENCUESTAS (" + grantotal.ToString() + ") <br/><br/>";
                            cadenas(totales.Length);
                        }
                    }
                }





            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void cadenas(int j)
        {
            StringBuilder js = new StringBuilder();
            String cad = "", cad1 = "", head = "", adecuar;
            int k;


            for (k = 0; k < j; k++)
            {
                cad += "<div id='container" + k + "' style='min-width: 760px; height: 550px; max-width: 850px; margin: 0 auto'></div><br/><br/>\n\n";

                if (filtro) adecuar = "            text: '" + pedazos2[k] + " " + lage + " (" + totales[k].ToString() + ")',\n";
                else
                {
                    if (seccion == "diezynueve") adecuar = "            text: '" + pedazos2[k] + " (" + totales[k].ToString() + " Encuestas)',\n";
                    else adecuar = "            text: '" + pedazos2[k] + " (" + totales[k].ToString() + ")',\n";
                }

                if ((j == 1) && (seccion == "diezyocho")) adecuar = "            text: '" + pedazos2[k] + "==> Total(" + totales[k].ToString() + "),  Respuesta[" + pedazos2[3] + "]',\n";

                head = "$(function () {\n" +
    "    Highcharts.getOptions().colors = Highcharts.map(Highcharts.getOptions().colors, function (color) {\n " +
    "        return {\n" +
    "            radialGradient: { cx: 0.5, cy: 0.3, r: 0.7 },\n" +
    "            stops: [\n" +
    "                [0, color],\n" +
    "                [1, Highcharts.Color(color).brighten(-0.3).get('rgb')] // darken\n" +
    "            ]\n" +
    "        };\n" +
    "    });\n";

                cad1 += "    $('#container" + k + "').highcharts({\n" +
    "        chart: {\n" +
    "            plotBackgroundColor: null,\n" +
    "            plotBorderWidth: null,\n" +
    "            plotShadow: false\n" +
    "        },\n" +
    "        title: {\n" +


    adecuar +




    "            style: {\n" +
    "                     color: '#000000',\n" +
    "                     fontWeight: 'bold'\n" +
    "            }\n" +
    "        },\n" +
    "        tooltip: {\n" +
    "            pointFormat: '{series.name}: <b>{point.percentage:.2f}%</b>'\n" +
    "        },\n" +
    "        plotOptions: {\n" +
    "            pie: {\n" +
    "                allowPointSelect: true,\n" +
    "                cursor: 'pointer',\n" +
    "                dataLabels: {\n" +
    "                    enabled: true,\n" +
    "                    format: '<b>{point.name}</b>: {point.percentage:.2f} %',\n" +
    "                    style: {\n" +
    "                        color: (Highcharts.theme && Highcharts.theme.contrastTextColor) || 'Black'\n" +
    "                    },\n" +
    "                    connectorColor: 'Black'\n" +
    "                }\n" +
    "            }\n" +
    "        },\n" +
    "        series: [{\n" +
    "            type: 'pie',\n" +
    "            name: '',\n" +
    "            data: [\n" + series[k] +
    "            ]\n" +
    "            }]\n" +

    "        });\n";
            }

            pan1.Controls.Add(new LiteralControl(cad + "<br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/>"));
            js.Append("\n<script>\n" + head + cad1 + "     });\n</script>\n\n");
            Response.Write(js);
        }

        private void cadenas2(int j)
        {
            StringBuilder js = new StringBuilder();
            String cad = "", cad1 = "", head = "";
            int k, l = 0;

            for (k = 0; k < j; k++)
            {
                cad += "<div id='container" + k + "' style='min-width: 760px; height: 550px; max-width: 850px; margin: 0 auto'></div><br/><br/>\n\n";


                head = "$(function () {\n" +
    "    Highcharts.getOptions().colors = Highcharts.map(Highcharts.getOptions().colors, function (color) {\n " +
    "        return {\n" +
    "            radialGradient: { cx: 0.5, cy: 0.3, r: 0.7 },\n" +
    "            stops: [\n" +
    "                [0, color],\n" +
    "                [1, Highcharts.Color(color).brighten(-0.3).get('rgb')] // darken\n" +
    "            ]\n" +
    "        };\n" +
    "    });\n";

                cad1 += "    $('#container" + k + "').highcharts({\n" +
    "        chart: {\n" +
    "            plotBackgroundColor: null,\n" +
    "            plotBorderWidth: null,\n" +
    "            plotShadow: false\n" +
    "        },\n" +
    "        title: {\n";

    if (seccion == "tres")
    {
        String[] lospedazos = memoria.Value.Split('!');
        cad1 += "            text: '" + lospedazos[k] + " (" + totales[k].ToString() + ")',\n";
    }
    else cad1 += "            text: '" + pedazos2[l] + " " + pedazos2[l + 1] + " (" + totales[k].ToString() + ")',\n";

    cad1+="            style: {\n" +
    "                     color: '#000000',\n" +
    "                     fontWeight: 'bold'\n" +
    "            }\n" +
    "        },\n" +
    "        tooltip: {\n" +
    "            pointFormat: '{series.name}: <b>{point.percentage:.2f}%</b>'\n" +
    "        },\n" +
    "        plotOptions: {\n" +
    "            pie: {\n" +
    "                allowPointSelect: true,\n" +
    "                cursor: 'pointer',\n" +
    "                dataLabels: {\n" +
    "                    enabled: true,\n" +
    "                    format: '<b>{point.name}</b>: {point.percentage:.2f} %',\n" +
    "                    style: {\n" +
    "                        color: (Highcharts.theme && Highcharts.theme.contrastTextColor) || 'Black'\n" +
    "                    },\n" +
    "                    connectorColor: 'Black'\n" +
    "                }\n" +
    "            }\n" +
    "        },\n" +
    "        series: [{\n" +
    "            type: 'pie',\n" +
    "            name: '',\n" +
    "            data: [\n" + series[k] +
    "            ]\n" +
    "            }]\n" +

    "        });\n";

                l += 2;

            }

            pan1.Controls.Add(new LiteralControl(cad + "<br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/><br/>"));
            js.Append("\n<script>\n" + head + cad1 + "     });\n</script>\n\n");
            Response.Write(js);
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

        private String val3(int i)
        {
            if (i < 10) return "0" + i.ToString();
            else return i.ToString();
        }

        private String busca(String agenc)
        {
            int i;

            for (i = 0; i < aux2.Rows.Count; i++)
            {
                if (agenc == aux2.Rows[i][0].ToString())
                {
                    return aux2.Rows[i][1].ToString();
                }
            }
            
            return "";
        }

        /*private String val1(String mes)
        {
            int i;
            for (i = 1; i < 13; i++)
            {
                if (meses[i] == mes)
                {
                    if (i < 10) return "0" + i.ToString();
                    else return i.ToString();
                }
            }

            return "";
        }*/





        
    }
}