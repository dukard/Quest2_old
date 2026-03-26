using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;
using System.Globalization;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class grafica : System.Web.UI.Page
    {
        DataTable aux, aux2, dt;
        String[] weekdays = { "Domingo", "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado" };
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        //String[] color = { "yellow", "#89A54E", "#FF4A0D", "#7059B0", "#92A8CD", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };
        String[] color = { "#898308", "#566b28", "#FF4A0D", "#7059B0", "#61728e", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };
        String[] lasfuentes = { "Call Center", "Cliente Anterior", "Evento", "FaceBook", "Mailing", "Web Planta", "Web CarOne", "Panoramico", "app carone", "Prensa", "Radio", "Referencia", "Revista", "Televisión", "Volante", "Citas R.R.S.S.", "Flotillas", "Punto de Venta", "Instagram", "Google" };
        //int[] no_dias = { 0,31,28,31,30,31,30,31,31,30,31,30,31 };
        String lmar, lage, boton, var_datos, var_series, tit, subtit, sql1 = "", pedacitos = "", seccion, rango, marcas, marca, peleadores, agencia, data, series = "", valor, xtitle = "", tamanio, depto, tabla = "", tabla2 = "", sreporte, error, quien, arreglo, modelo, nprimero, nultimo, fuentesitas, arreglo_fuentes = "", var_data="";
        int max, minimo, elminimo, counter = 0, noseries = 20;
        int[] max1, min1;
        Boolean sindato, validar = false, filtro = false;
        String[] pedazos1, pedazos2, pedazos3, pedazos4, pedazos5, arreglodelasfuentes;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["seccion"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["periodo"] + "  " + Request.QueryString["data"]);
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];
                elminimo = 0;

                if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                    else if (depto.Trim() == "golfonuevos") tabla = "Tfuentesgolfo";

                    tabla2 = tabla;
                }

                if (seccion == "uno")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marcas"] != null) || (Request.QueryString["marcas"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marcas = Request.QueryString["marcas"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR MARCAS Y FUENTES";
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
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR DESGLOSE DE MARCA Y FUENTES";
                    }
                }
                else if (seccion == "tres")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["peleadores"] != null) || (Request.QueryString["peleadores"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        peleadores = Request.QueryString["peleadores"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR COMPARACIÓN DE AGENCIAS Y FUENTES";
                    }
                }
                else if (seccion == "cuatro")
                {
                    if ((Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != ""))
                    {
                        var_datos = Request.QueryString["datos"];
                        var_series = Request.QueryString["series"];
                        boton = Request.QueryString["boton"];
                        //Response.Write(var_datos + "  " + var_series);                        
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR SERIES DE PERIODOS";
                    }
                }
                else if (seccion == "cinco")
                {
                    if ((Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != ""))
                    {
                        var_series = Request.QueryString["series"];
                        boton = Request.QueryString["boton"];
                        ///Response.Write(boton);
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR SERIES DE PERIODOS";
                    }
                }
                else if (seccion == "seis")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR FUENTES";
                    }
                }
                else if (seccion == "diez")
                {
                    if ((Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != ""))
                    {
                        var_series = Request.QueryString["series"];
                        boton = Request.QueryString["boton"];
                        //Response.Write(var_series);
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        //subtit = "POR SERIES DE MESES";
                    }
                }
                else if (seccion == "doce")
                {
                    if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != "") || (Request.QueryString["modelo"] != null) || (Request.QueryString["modelo"] != ""))
                    {
                        rango = Request.QueryString["rango"].ToString();
                        agencia = Request.QueryString["agencia"].ToString();
                        modelo = Request.QueryString["modelo"].ToString();
                        depto = Request.QueryString["depto"];
                        tit = "NÚMERO DE PROSPECTOS";
                        boton = "true";
                        validar = true;
                    }
                }
                else if (seccion == "catorce")
                {
                    if ((Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != "") || (Request.QueryString["reporte"] != null) || (Request.QueryString["reporte"] != ""))
                    {
                        var_datos = Request.QueryString["datos"];
                        var_series = Request.QueryString["series"];
                        boton = Request.QueryString["boton"];
                        depto = Request.QueryString["depto"];
                        sreporte = Request.QueryString["reporte"];
                        if (sreporte == "UNIDADES VENDIDAS - NUEVOS") quien = "venta";
                        else if (sreporte == "UNIDADES VENDIDAS - SEMINUEVOS") quien = "seminuevos";
                        else if (sreporte == "ORDENES FACTURADAS - SERVICIO") quien = "ofacturadas";
                        else if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "oproceso";
                        else if (sreporte == "ORDENES FACTURADAS - HyP") quien = "ofachyp";
                        else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "oprocesohyp";
                        //Response.Write(var_datos + "  " + var_series + " " + boton + " " + depto + " " + sreporte);
                        validar = true;
                        tit = "VENTAS DE AUTOS";
                        subtit = "POR SERIES DE PERIODOS";
                    }
                }
                else if (seccion == "quince")
                {
                    if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["series"] != null) || (Request.QueryString["series"] != ""))
                    {
                        rango = Request.QueryString["rango"];
                        marca = Request.QueryString["marca"];
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        subtit = "POR DESGLOSE DE MARCA Y FUENTES";
                    }
                }
                else if (seccion == "diezyseis")
                {
                    if ((Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != ""))
                    {
                        var_series = Request.QueryString["series"];
                        rango = Request.QueryString["rango"];
                        boton = "true";
                        //Response.Write(var_series + "   " + rango);
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        //subtit = "POR SERIES DE MESES";
                    }
                }
                else if (seccion == "diezysiete")
                {
                    if ((Request.QueryString["series"] != null) || (Request.QueryString["series"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != ""))
                    {
                        var_series = Request.QueryString["series"];
                        boton = Request.QueryString["boton"];
                        fuentesitas = Request.QueryString["fuentes"];
                        /////Response.Write(var_series + " " + boton + "   " +fuentesitas);
                        validar = true;
                        tit = "NÚMERO DE FUENTES";
                        //subtit = "POR SERIES DE MESES";
                    }
                }
                else if (seccion == "veinte")
                {
                    if ((Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != "") || (Request.QueryString["reporte"] != null) || (Request.QueryString["reporte"] != ""))
                    {
                        var_datos = Request.QueryString["datos"];
                        var_series = Request.QueryString["rango"];
                        depto = Request.QueryString["depto"];
                        sreporte = Request.QueryString["reporte"];
                        if (sreporte == "UNIDADES VENDIDAS - NUEVOS") quien = "venta";
                        else if (sreporte == "UNIDADES VENDIDAS - SEMINUEVOS") quien = "seminuevos";
                        /*else if (sreporte == "ORDENES FACTURADAS - SERVICIO") quien = "ofacturadas";
                        else if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "oproceso";
                        else if (sreporte == "ORDENES FACTURADAS - HyP") quien = "ofachyp";
                        else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "oprocesohyp";*/
                        //Response.Write(var_datos + "  " + var_series + " " + boton + " " + depto + " " + sreporte);
                        validar = true;
                        tit = "VENTAS DE AUTOS";
                        subtit = "POR SERIES DE PERIODOS";
                    }
                }
                /***else if (seccion == "veinteyuno")
                {
                    if ((Request.QueryString["data"] != null) || (Request.QueryString["data"] != ""))
                    {
                        var_data = Request.QueryString["data"];
                        //Response.Write(var_series);
                        validar = true;
                        tit = "NÚMERO DE PROSPECTOS";
                        //subtit = "POR SERIES DE MESES";
                    }
                }***/


            }
        }

        protected void pedazo1()
        {
            if (!validar) return;
            try
            {
                int i, j, total = 0, grantotal = 0;

                if (seccion == "uno")
                {
                    pedazos1 = rango.Split('!');
                    if (filtro) pedazos2 = lmar.Split('%');
                    else pedazos2 = marcas.Split('%');
                    ////max1 = new int[pedazos2.Length+1];
                    max1 = new int[pedazos2.Length];
                    ////int[] carone = new int[noseries];
                    ////for (j = 0; j < noseries; j++) carone[j]=0;                            

                    for (i = 0; i < pedazos2.Length; i++)
                    {
                        //if (filtro) sql1 = "select fuente,count(*) as Prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by fuente order by CONVERT(INT, fuente)";
                        //else sql1 = "select fuente,count(*) as Prospectos from tfuentes where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + val1(pedazos1[1]) + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + val1(pedazos1[4]) + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' group by fuente order by CONVERT(INT, fuente)";
                        if (filtro) sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' and agencia='" + lage + "' group by fuente order by CONVERT(INT, fuente)";
                        else sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + pedazos2[i] + "' group by fuente order by CONVERT(INT, fuente)";
                        if (get_dato(sql1))
                        {
                            max1[i] = int.Parse(aux.Rows[0][1].ToString());
                            for (j = 0; j < aux.Rows.Count; j++)
                            {
                                if (int.Parse(aux.Rows[j][1].ToString()) > max1[i]) max1[i] = int.Parse(aux.Rows[j][1].ToString());
                                total += int.Parse(aux.Rows[j][1].ToString());
                            }

                            for (j = 0; j < noseries; j++)
                            {
                                if (val2(j.ToString()))
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    ////carone[j] += int.Parse(valor);
                                }
                                else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                            }
                        }

                        if (pedacitos != "")
                        {
                            pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                            if (filtro) series += "{name: '" + pedazos2[i] + " " + lage + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            else series += "{name: '" + pedazos2[i] + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            grantotal += total;
                            pedacitos = "";
                            counter++;
                            total = 0;
                        }
                    }

                    //añadir carone
                    //========================================================================
                    /*total = 0;
                    max1[i] = carone[0];
                    for (j = 0; j < noseries; j++)
                    {
                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + carone[j] + " },";
                        if (carone[j] > max1[i]) max1[i] = carone[j];
                        total += carone[j];
                    }
                    if (pedacitos != "")
                    {
                        pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                        if (filtro) series += "{name: 'TOTAL " + lage + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                        else series += "{name: 'TOTAL (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";                        
                    }*/
                    //============================================================================================0

                    for (j = 0; j < noseries; j++) xtitle += "'" + lasfuentes[j] + "',";

                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max = max1[0];

                    for (i = 0; i < max1.Length; i++)
                    {
                        if (max1[i] > max) max = max1[i];
                    }

                    //if (max < 6) max = 6;
                    //else max = (max / 5) + max;
                    max += 10;
                    tamanio = "11";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas();
                }
                else if (seccion == "dos")
                {
                    pedazos1 = rango.Split('!');

                    if (get_dato("select agencia,fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' group by agencia,fuente order by agencia,CONVERT(INT, fuente)"))
                    {
                        String ant = aux.Rows[0][0].ToString();
                        max = int.Parse(aux.Rows[0][2].ToString());
                        String lostotales = "";
                        String[] ag = val5(ant).ToString().Split('%');

                        for (j = 0; j < ag.Length; j++)
                        {
                            for (i = 0; i < noseries; i++)
                            {
                                if (val4(ag[j], i.ToString()))
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    total += int.Parse(valor);
                                }
                                else
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                                }
                            }

                            pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                            series += "{name: '" + ag[j] + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            lostotales = total.ToString() + "%";
                            grantotal += total;
                            total = 0;
                            pedacitos = "";
                            counter++;
                        }

                        for (j = 0; j < noseries; j++) xtitle += "'" + lasfuentes[j] + "',";

                        series = series.Substring(0, (series.Length - 1));
                        xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                        max += 10;
                        tamanio = "11";
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();
                    }
                }
                else if (seccion == "tres")
                {
                    pedazos1 = rango.Split('!');
                    pedazos2 = peleadores.Split('!');

                    sql1 = "(select marca,agencia,CONVERT(INT, fuente) as fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' group by marca,agencia,fuente) union ";
                    sql1 += "(select marca,agencia,CONVERT(INT, fuente) as fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + pedazos2[2] + "' and agencia='" + pedazos2[3] + "' group by marca,agencia,fuente) order by marca,agencia,CONVERT(INT, fuente)";
                    if (get_dato(sql1))
                    {
                        max = int.Parse(aux.Rows[0][3].ToString());

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (int.Parse(aux.Rows[i][3].ToString()) > max) max = int.Parse(aux.Rows[i][3].ToString());
                        }

                        for (j = 0; j < 4; j++)
                        {
                            for (i = 0; i < noseries; i++)
                            {
                                if (val6(pedazos2[j].ToString(), pedazos2[(j + 1)].ToString(), i.ToString()))
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    total += int.Parse(valor);
                                }
                                else
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                                }
                            }

                            pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                            series += "{name: '" + pedazos2[j] + " " + pedazos2[(j + 1)] + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            ////lostotales = total.ToString() + "%";
                            grantotal += total;
                            total = 0;
                            pedacitos = "";
                            counter++;
                            j++;
                        }

                        for (j = 0; j < noseries; j++) xtitle += "'" + lasfuentes[j] + "',";

                        series = series.Substring(0, (series.Length - 1));
                        xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                        max += 10;
                        tamanio = "10";
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();

                    }
                }
                else if (seccion == "cuatro")
                {
                    String str;
                    int ini, fin;
                    pedazos1 = var_datos.Split('!');
                    pedazos2 = var_series.Split('!');
                    ini = int.Parse(pedazos1[2]);
                    fin = int.Parse(pedazos1[3]);
                    max1 = new int[pedazos2.Length];
                    String[] temp;
                    for (i = 0; i < pedazos2.Length; i++)
                    {
                        temp = pedazos2[i].Split('/');
                        if (pedazos1[0] == "TOTAL CARONE") sql1 = "select fecha,fecha,count(*) as prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Dom'" +
                               "WHEN 2 THEN 'Lun'" +
                               "WHEN 3 THEN 'Mar'" +
                               "WHEN 4 THEN 'Mie'" +
                               "WHEN 5 THEN 'Jue'" +
                               "WHEN 6 THEN 'Vie'" +
                               "WHEN 7 THEN 'Sab'" +
                               "END) as día,fecha,CONVERT(SmallDateTime, fecha, 103) as fechas from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + val3(ini) + "/" + val1(temp[0]) + "/" + temp[1] + "', 103) and CONVERT(SmallDateTime, '" + val3(fin) + "/" + val1(temp[0]) + "/" + temp[1] + "', 103) group by fecha,CONVERT(SmallDateTime, fecha, 103)";
                        else sql1 = "select marca,agencia,count(*) as prospectos,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Dom'" +
                               "WHEN 2 THEN 'Lun'" +
                               "WHEN 3 THEN 'Mar'" +
                               "WHEN 4 THEN 'Mie'" +
                               "WHEN 5 THEN 'Jue'" +
                               "WHEN 6 THEN 'Vie'" +
                               "WHEN 7 THEN 'Sab'" +
                               "END) as día,fecha,CONVERT(SmallDateTime, fecha, 103) as fechas from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + val3(ini) + "/" + val1(temp[0]) + "/" + temp[1] + "', 103) and CONVERT(SmallDateTime, '" + val3(fin) + "/" + val1(temp[0]) + "/" + temp[1] + "', 103) and marca='" + pedazos1[0] + "' and agencia='" + pedazos1[1] + "' group by marca,agencia,fecha,CONVERT(SmallDateTime, fecha, 103)";
                        if (get_dato(sql1))
                        {
                            aux.Columns.Remove(aux.Columns[5].Caption);
                            max1[i] = int.Parse(aux.Rows[0][2].ToString());
                            total = 0;
                            for (j = 0; j < aux.Rows.Count; j++)
                            {
                                if (int.Parse(aux.Rows[j][2].ToString()) > max1[i]) max1[i] = int.Parse(aux.Rows[j][2].ToString());
                                total += int.Parse(aux.Rows[j][2].ToString());
                            }

                            for (j = ini; j <= fin; j++)
                            {
                                str = val3(j) + "/" + val1(temp[0]) + "/" + temp[1];
                                if (val7(str)) pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                            }

                            pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                            series += "{name: '" + pedazos2[i] + " (" + total + ")',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            pedacitos = "";
                            grantotal += total;
                            counter++;
                            temp = new String[0];
                        }
                    }

                    if (series != "")
                    {
                        for (j = ini; j <= fin; j++) xtitle += "'" + val3(j) + "',";

                        series = series.Substring(0, (series.Length - 1));
                        xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                        max = max1[0];

                        for (i = 0; i < pedazos2.Length; i++) if (max1[i] > max) max = max1[i];

                        //if (max < 6) max = 6;
                        //else max = (max / 5) + max;
                        max += 10;
                        tamanio = "11";
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas3();
                    }
                }
                else if (seccion == "cinco")
                {
                    pedazos1 = var_series.Split('!');
                    max1 = new int[pedazos1.Length];
                    String tomorrow, eldia, no_semana, day;
                    DateTime dateval;
                    cmd.Value = "";
                    for (i = 0; i < pedazos1.Length; i++)
                    {
                        pedazos2 = pedazos1[i].Split('-');
                        pedazos3 = pedazos2[0].Split('/');
                        marca = pedazos3[0];
                        agencia = pedazos3[1];
                        pedazos3 = null;
                        //pedazos2[1]  = numero de semana
                        pedazos3 = pedazos2[1].Split('/');
                        switch (pedazos3[0])
                        {
                            case "1": day = "01"; break;
                            case "2": day = "08"; break;
                            case "3": day = "15"; break;
                            case "4": day = "22"; break;
                            case "5": day = "29"; break;
                            case "6": day = "31"; break;
                            default: day = "01"; break;
                        }
                        //////////pedazos3=  semana/mes/año
                        //////pedazos3[1] = val1(pedazos3[1]);
                        pedazos2 = null;
                        //////sql1 = "SELECT DATEADD(wk, DATEDIFF(wk, 6, '1/1/" + pedazos3[2] + "') + (DATEPART(WK, CONVERT(SmallDateTime, '" + pedazos3[0] + "/" + pedazos3[1] + "/" + pedazos3[2] + "', 103))-1), 6) AS startOfWeek,DATEADD(wk, DATEDIFF(wk, 5, '1/1/" + pedazos3[2] + "') + (DATEPART(WK, CONVERT(SmallDateTime, '" + pedazos3[0] + "/" + pedazos3[1] + "/" + pedazos3[2] + "', 103))-1), 5) AS EndOfWeek,DATEPART(WK, CONVERT(SmallDateTime, '" + pedazos3[0] + "/" + pedazos3[1] + "/" + pedazos3[2] + "', 103)) as numero_semana";
                        ///  dado la sememana del año sql1 = "SELECT DATEADD(wk, DATEDIFF(wk, 6, '1/1/" + pedazos3[1] + "') + (" + int.Parse(pedazos3[0]) + "-1), 6) AS startOfWeek,DATEADD(wk, DATEDIFF(wk, 5, '1/1/" + pedazos3[1] + "') + (" + int.Parse(pedazos3[0]) + "-1), 5) AS EndOfWeek";                        
                        sql1 = "SELECT DATEADD(wk, DATEDIFF(wk, 6, '1/1/" + pedazos3[2] + "') + (DATEPART(WK, CONVERT(SmallDateTime,'" + day + "/" + val1(pedazos3[1]) + "/" + pedazos3[2] + "', 103))-1), 6) AS startOfWeek,DATEADD(wk, DATEDIFF(wk, 5, '1/1/" + pedazos3[2] + "') + (DATEPART(WK, CONVERT(SmallDateTime, '" + day + "/" + val1(pedazos3[1]) + "/" + pedazos3[2] + "', 103))-1), 5) AS EndOfWeek";
                        if (get_dato(sql1))
                        {
                            data = aux.Rows[0][0].ToString();
                            var_datos = data.Substring(0, data.IndexOf(' '));
                            data = aux.Rows[0][1].ToString();
                            var_series = data.Substring(0, data.IndexOf(' '));
                            ///no_semana = aux.Rows[0][2].ToString();
                            no_semana = pedazos3[0];
                            if (marca == "TOTAL CARONE")
                            {
                                sql1 = "select fecha,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos,CONVERT(SmallDateTime, fecha, 103) as fechas from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + var_datos + "', 103) and CONVERT(SmallDateTime, '" + var_series + "', 103) group by fecha order by CONVERT(SmallDateTime, fecha, 103)";
                                agencia = "";
                            }
                            else sql1 = "select fecha,(CASE DATEPART(weekday,CONVERT(SmallDateTime, fecha, 103))" +
                               "WHEN 1 THEN 'Domingo'" +
                               "WHEN 2 THEN 'Lunes'" +
                               "WHEN 3 THEN 'Martes'" +
                               "WHEN 4 THEN 'Miercoles'" +
                               "WHEN 5 THEN 'Jueves'" +
                               "WHEN 6 THEN 'Viernes'" +
                               "WHEN 7 THEN 'Sabado'" +
                               "END) as día,count(*) as Prospectos,CONVERT(SmallDateTime, fecha, 103) as fechas from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + var_datos + "', 103) and CONVERT(SmallDateTime, '" + var_series + "', 103) and marca='" + marca + "' and agencia='" + agencia + "' group by fecha order by CONVERT(SmallDateTime, fecha, 103)";
                            if (get_dato(sql1))
                            {
                                //Response.Write((int)System.DateTime.Now.DayOfWeek + "   " + System.DateTime.Now.ToString("dddd",new CultureInfo("es-ES")));
                                //Response.Write((int)System.DateTime.Now.DayOfWeek + "   " + System.DateTime.Now.ToString("dddd"));                                
                                //Response.Write(var_datos + "   " + weekdays[(int)dateval.DayOfWeek] + "   " + dateval.AddDays(1));                                
                                //Response.Write(var_datos + "   " + eldia + "   " + tomorrow);
                                max1[i] = int.Parse(aux.Rows[0][2].ToString());
                                for (j = 0; j < 7; j++)
                                {
                                    pedazos2 = var_datos.Split('/');
                                    dateval = new DateTime(int.Parse(pedazos2[2].ToString()), int.Parse(pedazos2[1].ToString()), int.Parse(pedazos2[0].ToString()));
                                    eldia = weekdays[(int)dateval.DayOfWeek];
                                    tomorrow = dateval.AddDays(1).ToString();
                                    tomorrow = tomorrow.Substring(0, tomorrow.IndexOf(' '));
                                    cmd.Value += var_datos + ",";

                                    if (val4(var_datos, eldia))
                                    {
                                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                        if (int.Parse(valor) > max1[i]) max1[i] = int.Parse(valor);
                                        total += int.Parse(valor);
                                    }
                                    else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";

                                    var_datos = tomorrow;
                                    pedazos2 = null;
                                }

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                                    cmd.Value = cmd.Value.Substring(0, (cmd.Value.Length - 1)) + "!";
                                    series += "{name: '" + marca + " " + agencia + " (" + total.ToString() + ") / semana(" + no_semana + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    grantotal += total;
                                    pedacitos = "";
                                    counter++;
                                    total = 0;
                                }
                            }//end get_dato (tabla)
                        }//end get_dato (inicio y final de semana)
                    }//end for

                    for (j = 0; j < 7; j++) xtitle += "'" + weekdays[j] + "',";
                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    cmd.Value = cmd.Value.Substring(0, (cmd.Value.Length - 1));
                    max = max1[0];

                    for (i = 0; i < pedazos1.Length; i++) if (max1[i] > max) max = max1[i];

                    max += 10;
                    tamanio = "14";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas4();
                }
                else if (seccion == "seis")
                {
                    int max1 = 0;
                    pedazos1 = rango.Split('!');

                    sql1 = "select fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  group by fuente order by CONVERT(INT, fuente)";
                    if (get_dato(sql1))
                    {
                        max1 = int.Parse(aux.Rows[0][1].ToString());
                        for (j = 0; j < aux.Rows.Count; j++)
                        {
                            if (int.Parse(aux.Rows[j][1].ToString()) > max1) max1 = int.Parse(aux.Rows[j][1].ToString());
                            total += int.Parse(aux.Rows[j][1].ToString());
                        }

                        for (j = 0; j < noseries; j++)
                        {
                            if (val2(j.ToString())) pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                            else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                        }
                    }

                    if (pedacitos != "")
                    {
                        pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                        series += "{name: 'CARONE (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                        pedacitos = "";
                        counter++;
                        total = 0;
                    }


                    for (j = 0; j < noseries; j++) xtitle += "'" + lasfuentes[j] + "',";

                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max = max1 + 10;
                    tamanio = "11";
                    pan1.Visible = true;
                    cadenas();
                }
                else if (seccion == "diez")
                {
                    String dia1, dia2, mes1, mes2, anio1, anio2, actual, monton, input, mes_act, mientras, adecuar;
                    DateTime fecha_ini;
                    Boolean vuelta, entro;
                    int zo, no_meses = 0, mesini, anioini, vant;
                    float porcent;
                    pedazos1 = var_series.Split('!');
                    arreglo = "var porcentajes = [\n";
                    max1 = new int[pedazos1.Length];

                    for (i = 0; i < pedazos1.Length; i++)
                    {
                        vuelta = true;
                        entro = false;
                        pedazos2 = pedazos1[i].Split('/');
                        marca = pedazos2[0];
                        agencia = pedazos2[1];
                        dia1 = pedazos2[2];
                        mes1 = pedazos2[3];
                        mesini = int.Parse(mes1);
                        anio1 = pedazos2[4];
                        anioini = int.Parse(anio1);
                        dia2 = pedazos2[5];
                        mes2 = pedazos2[6];
                        anio2 = pedazos2[7];
                        vant = -1;

                        if (i == 0) subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;

                        input = anio1 + "-" + mes1 + "-" + dia1;
                        if (DateTime.TryParse(input, out fecha_ini))
                        {
                            while (vuelta)
                            {
                                xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                no_meses++;
                                fecha_ini = fecha_ini.AddMonths(1);
                                mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                                if (mes_act == mes2 + "/" + anio2)
                                {
                                    xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                    no_meses++;
                                    vuelta = false;
                                }
                            }
                        }
                        else
                        {
                            Response.Write("No se pudo convertir fecha...");
                            return;
                        }

                        mientras = xtitle.Substring(0, (xtitle.Length - 1));
                        pedazos3 = mientras.Split(',');
                        //select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from tfuentes with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=1 and CAST(SUBSTRING(fecha,1,2) AS INT)<=15 and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/12/2016', 103) and CONVERT(SmallDateTime, '15/06/2017', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
                        if (marca == "TOTAL CARONE") sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        //select marca,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from tfuentes with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=01 and CAST(SUBSTRING(fecha,1,2) AS INT)<=15 and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/12/2016', 103) and CONVERT(SmallDateTime, '15/06/2017', 103) group by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
                        else if (marca == "TOTAL MARCAS") sql1 = "select marca,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        //select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from tfuentes with (nolock) where marca='CHEVROLET' and CAST(SUBSTRING(fecha,1,2) AS INT)>=01 and CAST(SUBSTRING(fecha,1,2) AS INT)<=15 and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/12/2016', 103) and CONVERT(SmallDateTime, '15/06/2017', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
                        else if (agencia == "TODAS") sql1 = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else
                        {
                            //select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from tfuentes with (nolock) where marca='CHEVROLET' and agencia='universidad' and CAST(SUBSTRING(fecha,1,2) AS INT)>=01 and CAST(SUBSTRING(fecha,1,2) AS INT)<=15 and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/12/2016', 103) and CONVERT(SmallDateTime, '15/06/2017', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                            entro = true;
                        }

                        if (get_dato(sql1))
                        {
                            if ((marca == "TOTAL CARONE") || (entro))
                            {
                                max = int.Parse(aux.Rows[0][2].ToString());
                                for (j = 0; j < no_meses; j++)
                                {
                                    valor = val92(mesini.ToString(), anioini.ToString());
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    if (int.Parse(valor) > max) max = int.Parse(valor);

                                    if (vant <= 0) porcent = 0;
                                    else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                    if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                    else adecuar = porcent.ToString("0.##"); ;

                                    vant = int.Parse(valor);

                                    arreglo += "['" + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";
                                    total += int.Parse(valor);
                                    mesini++;
                                    if (mesini == 13)
                                    {
                                        mesini = 1;
                                        anioini++;
                                    }
                                }

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                    if (entro) series += "{name: '" + agencia + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    else series += "{name: '" + marca + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";

                                    grantotal += total;
                                    total = 0;
                                    pedacitos = "";
                                    counter++;
                                }
                            }
                            else if ((marca == "TOTAL MARCAS") || (agencia == "TODAS"))
                            {
                                actual = aux.Rows[0][0].ToString();
                                max = int.Parse(aux.Rows[0][3].ToString());
                                monton = actual + ",";
                                for (j = 0; j < aux.Rows.Count; j++)
                                {
                                    if (int.Parse(aux.Rows[j][3].ToString()) > max) max = int.Parse(aux.Rows[j][3].ToString());
                                    if (actual != aux.Rows[j][0].ToString())
                                    {
                                        monton += aux.Rows[j][0] + ",";
                                        actual = aux.Rows[j][0].ToString();
                                    }
                                }
                                monton = monton.Substring(0, (monton.Length - 1));
                                pedazos4 = monton.Split(',');
                                for (zo = 0; zo < pedazos4.Length; zo++)
                                {
                                    total = 0;
                                    mesini = int.Parse(mes1);
                                    anioini = int.Parse(anio1);

                                    for (j = 1; j <= no_meses; j++)
                                    {
                                        valor = val91(pedazos4[zo], mesini.ToString(), anioini.ToString());
                                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";

                                        if (vant <= 0) porcent = 0;
                                        else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                        if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                        else adecuar = porcent.ToString("0.##"); ;

                                        vant = int.Parse(valor);

                                        if (marca == "TOTAL MARCAS") arreglo += "['" + marca + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + adecuar + "'],\n";
                                        arreglo += "['" + agencia + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + adecuar + "'],\n";

                                        total += int.Parse(valor);
                                        mesini++;
                                        if (mesini == 13)
                                        {
                                            mesini = 1;
                                            anioini++;
                                        }
                                    }//end for 13

                                    if (pedacitos != "")
                                    {
                                        pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                                        series += "{name: '" + pedazos4[zo] + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                        grantotal += total;
                                        pedacitos = "";
                                        counter++;
                                    }

                                }//end for marcas
                            }
                        }

                        max1[i] = max;
                    }

                    arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                    arreglo += "\n];\n\n";
                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max = max1[0];
                    for (i = 0; i < pedazos1.Length; i++) if (max1[i] > max) max = max1[i];
                    max += 10;
                    tamanio = "14";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas2();
                }
                else if (seccion == "doce")
                {
                    String dia1, dia2, mes1, mes2, anio1, anio2, actual, monton, input, mes_act, mientras, adecuar;
                    DateTime fecha_ini;
                    Boolean vuelta = true, entro = false;
                    int zo, no_meses = 0, mesini, anioini, vant;
                    float porcent;

                    pedazos1 = rango.Split('!');
                    pedazos2 = agencia.Split('!');
                    arreglo = "var porcentajes = [\n";
                    marca = pedazos2[0];
                    agencia = pedazos2[1];
                    dia1 = pedazos1[0];
                    mes1 = pedazos1[1];
                    mesini = int.Parse(mes1);
                    anio1 = pedazos1[2];
                    anioini = int.Parse(anio1);
                    dia2 = pedazos1[3];
                    mes2 = pedazos1[4];
                    anio2 = pedazos1[5];
                    vant = -1;

                    subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;

                    input = anio1 + "-" + mes1 + "-" + dia1;
                    if (DateTime.TryParse(input, out fecha_ini))
                    {
                        while (vuelta)
                        {
                            xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                            no_meses++;
                            fecha_ini = fecha_ini.AddMonths(1);
                            mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                            if (mes_act == mes2 + "/" + anio2)
                            {
                                xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                no_meses++;
                                vuelta = false;
                            }
                        }
                    }
                    else
                    {
                        Response.Write("No se pudo convertir fecha...");
                        return;
                    }

                    mientras = xtitle.Substring(0, (xtitle.Length - 1));
                    pedazos3 = mientras.Split(',');

                    if (marca == "TOTAL CARONE") sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    //else if (marca == "TOTAL MARCAS") sql1 = "select marca,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    else if (agencia == "TODAS") sql1 = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    else
                    {
                        sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        entro = true;
                    }

                    if (get_dato(sql1))
                    {
                        if ((marca == "TOTAL CARONE") || (entro))
                        {
                            max = int.Parse(aux.Rows[0][2].ToString());
                            for (j = 0; j < no_meses; j++)
                            {
                                valor = val92(mesini.ToString(), anioini.ToString());
                                pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                if (int.Parse(valor) > max) max = int.Parse(valor);

                                if (vant <= 0) porcent = 0;
                                else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                else adecuar = porcent.ToString("0.##"); ;

                                vant = int.Parse(valor);

                                arreglo += "['" + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";
                                total += int.Parse(valor);
                                mesini++;
                                if (mesini == 13)
                                {
                                    mesini = 1;
                                    anioini++;
                                }
                            }

                            if (pedacitos != "")
                            {
                                pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                if (entro) series += "{name: '" + agencia + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                else series += "{name: '" + marca + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";

                                grantotal += total;
                                total = 0;
                                pedacitos = "";
                                counter++;
                            }
                        }
                        else if ((marca == "TOTAL MARCAS") || (agencia == "TODAS"))
                        {
                            actual = aux.Rows[0][0].ToString();
                            max = int.Parse(aux.Rows[0][3].ToString());
                            monton = actual + ",";
                            for (j = 0; j < aux.Rows.Count; j++)
                            {
                                if (int.Parse(aux.Rows[j][3].ToString()) > max) max = int.Parse(aux.Rows[j][3].ToString());
                                if (actual != aux.Rows[j][0].ToString())
                                {
                                    monton += aux.Rows[j][0] + ",";
                                    actual = aux.Rows[j][0].ToString();
                                }
                            }
                            monton = monton.Substring(0, (monton.Length - 1));
                            pedazos4 = monton.Split(',');
                            for (zo = 0; zo < pedazos4.Length; zo++)
                            {
                                total = 0;
                                mesini = int.Parse(mes1);
                                anioini = int.Parse(anio1);

                                for (j = 1; j <= no_meses; j++)
                                {
                                    valor = val91(pedazos4[zo], mesini.ToString(), anioini.ToString());
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";

                                    if (vant <= 0) porcent = 0;
                                    else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                    if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                    else adecuar = porcent.ToString("0.##"); ;

                                    vant = int.Parse(valor);

                                    if (marca == "TOTAL MARCAS") arreglo += "['" + marca + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + adecuar + "'],\n";
                                    arreglo += "['" + agencia + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + adecuar + "'],\n";

                                    total += int.Parse(valor);
                                    mesini++;
                                    if (mesini == 13)
                                    {
                                        mesini = 1;
                                        anioini++;
                                    }
                                }//end for 13

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                                    series += "{name: '" + pedazos4[zo] + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    grantotal += total;
                                    pedacitos = "";
                                    counter++;
                                }

                            }//end for marcas
                        }
                    }

                    arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                    arreglo += "\n];\n\n";
                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max += 10;
                    tamanio = "14";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas2();

                }
                else if (seccion == "catorce")
                {
                    pedazos1 = var_datos.Split('!');
                    pedazos2 = var_series.Split('!');

                    if (pedazos1[0] == "TOTAL CARONE")
                    {
                        //
                    }
                    else if (pedazos1[1] == "TODAS")
                    {
                        //
                    }
                    else
                    {
                        //tipos de sreporte
                        if ((sreporte == "UNIDADES VENDIDAS - NUEVOS") || (sreporte == "UNIDADES VENDIDAS - SEMINUEVOS") || (sreporte == "ORDENES FACTURADAS - SERVICIO") || (sreporte == "ORDENES FACTURADAS - HyP") || (sreporte == "ORDENES EN PROCESO - SERVICIO") || (sreporte == "ORDENES EN PROCESO - HyP"))
                        {
                            if (pedazos1[0] == "MERCEDES BENZ")
                            {
                                //
                            }
                            else if (pedazos1[0] == "SEAT")
                            {
                                //
                            }
                            else if (pedazos1[0] == "VOLKSWAGEN")
                            {
                                //
                            }
                            else procede();
                        }
                    }
                }//end catorce
                else if (seccion == "quince")
                {
                    pedazos1 = rango.Split('!');

                    if (get_dato("select agencia,fuente,count(*) as Prospectos from " + tabla + " with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103)  and marca='" + marca + "' and agencia <> 'TLALPAN' and agencia <> 'LAS BOMBAS' group by agencia,fuente order by agencia,CONVERT(INT, fuente)"))
                    {
                        String ant = aux.Rows[0][0].ToString();
                        max = int.Parse(aux.Rows[0][2].ToString());
                        String lostotales = "";
                        String[] ag = val5(ant).ToString().Split('%');

                        for (j = 0; j < ag.Length; j++)
                        {
                            for (i = 0; i < noseries; i++)
                            {
                                if (val4(ag[j], i.ToString()))
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    total += int.Parse(valor);
                                }
                                else
                                {
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                                }
                            }

                            pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                            series += "{name: '" + ag[j] + " (" + total.ToString() + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                            lostotales = total.ToString() + "%";
                            grantotal += total;
                            total = 0;
                            pedacitos = "";
                            counter++;
                        }

                        for (j = 0; j < noseries; j++) xtitle += "'" + lasfuentes[j] + "',";

                        series = series.Substring(0, (series.Length - 1));
                        xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                        max += 10;
                        tamanio = "11";
                        pan1.Visible = true;
                        tit += " (" + grantotal + ")";
                        cadenas();
                    }
                }
                else if (seccion == "diezyseis")
                {
                    String dia1, dia2, mes1, mes2, anio1, anio2, actual, monton, input, mes_act, mientras, adecuar, adecuar2;
                    DateTime fecha_ini;
                    Boolean vuelta = true, entro = false;
                    int zo, no_meses = 0, mesini, anioini, vant;
                    float porcent, porcent2;

                    pedazos1 = rango.Split('!');
                    dia1 = pedazos1[0];
                    mes1 = pedazos1[1];
                    mesini = int.Parse(mes1);
                    anio1 = pedazos1[2];
                    anioini = int.Parse(anio1);
                    dia2 = pedazos1[3];
                    mes2 = pedazos1[4];
                    anio2 = pedazos1[5];

                    arreglo = "var porcentajes2 = [\n";

                    subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;
                    input = anio1 + "-" + mes1 + "-" + dia1;
                    if (DateTime.TryParse(input, out fecha_ini))
                    {
                        while (vuelta)
                        {
                            xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                            no_meses++;
                            fecha_ini = fecha_ini.AddMonths(1);
                            mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                            if (mes_act == mes2 + "/" + anio2)
                            {
                                xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                no_meses++;
                                vuelta = false;
                            }
                        }
                    }
                    else
                    {
                        Response.Write("No se pudo convertir fecha...");
                        return;
                    }

                    mientras = xtitle.Substring(0, (xtitle.Length - 1));
                    pedazos3 = mientras.Split(',');
                    pedazos5 = var_series.Split('!');
                    max1 = new int[pedazos5.Length];

                    for (i = 0; i < pedazos5.Length; i++)
                    {
                        vant = -1;
                        pedazos2 = pedazos5[i].Split('/');
                        marca = pedazos2[0];
                        agencia = pedazos2[1];
                        modelo = pedazos2[2];
                        mesini = int.Parse(mes1);
                        anioini = int.Parse(anio1);

                        if (marca == "TOTAL CARONE") sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else if (agencia == "POR MARCA") sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        //else if (marca == "TOTAL MARCAS") sql1 = "select marca,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by marca,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else if (agencia == "TODAS") sql1 = "select agencia,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by agencia,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else
                        {
                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos from " + tabla2 + " with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and modelo='" + modelo + "' group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                            entro = true;
                        }

                        if (get_dato(sql1))
                        {
                            if ((marca == "TOTAL CARONE") || (agencia == "POR MARCA") || (entro))
                            {
                                max = int.Parse(aux.Rows[0][2].ToString());
                                for (j = 0; j < no_meses; j++)
                                {
                                    valor = val92(mesini.ToString(), anioini.ToString());
                                    if (j == 0) nprimero = valor;
                                    else if (j == (no_meses - 1))
                                    {
                                        nultimo = valor;
                                    }
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    if (int.Parse(valor) > max) max = int.Parse(valor);

                                    if (vant <= 0) porcent = 0;
                                    else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                    if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                    else adecuar = porcent.ToString("0.##");

                                    vant = int.Parse(valor);

                                    arreglo += "['" + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + modelo + "','" + adecuar + "'],\n";
                                    total += int.Parse(valor);
                                    mesini++;
                                    if (mesini == 13)
                                    {
                                        mesini = 1;
                                        anioini++;
                                    }
                                }

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                    if (int.Parse(nprimero) <= 0) porcent2 = 0;
                                    else porcent2 = (((float)(int.Parse(nultimo)) / (float)(int.Parse(nprimero))) - 1) * 100;

                                    if (porcent2 >= 0) adecuar2 = "+" + porcent2.ToString("0.##");
                                    else adecuar2 = porcent2.ToString("0.##");

                                    if (entro) series += "{name: '" + marca + "-" + agencia + "/" + modelo + "  (" + total + ") [" + adecuar2 + "%]',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    else series += "{name: '" + marca + "/" + modelo + " (" + total + ") [" + adecuar2 + "%]',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    nprimero = "";
                                    nultimo = "";
                                    grantotal += total;
                                    total = 0;
                                    pedacitos = "";
                                    counter++;
                                }
                            }
                            else if ((marca == "TOTAL MARCAS") || (agencia == "TODAS"))
                            {
                                actual = aux.Rows[0][0].ToString();
                                max = int.Parse(aux.Rows[0][3].ToString());
                                monton = actual + ",";
                                for (j = 0; j < aux.Rows.Count; j++)
                                {
                                    if (int.Parse(aux.Rows[j][3].ToString()) > max) max = int.Parse(aux.Rows[j][3].ToString());
                                    if (actual != aux.Rows[j][0].ToString())
                                    {
                                        monton += aux.Rows[j][0] + ",";
                                        actual = aux.Rows[j][0].ToString();
                                    }
                                }
                                monton = monton.Substring(0, (monton.Length - 1));
                                pedazos4 = monton.Split(',');
                                for (zo = 0; zo < pedazos4.Length; zo++)
                                {
                                    total = 0;
                                    mesini = int.Parse(mes1);
                                    anioini = int.Parse(anio1);

                                    for (j = 1; j <= no_meses; j++)
                                    {
                                        valor = val91(pedazos4[zo], mesini.ToString(), anioini.ToString());
                                        if (j == 1) nprimero = valor;
                                        ///else if (j == (no_meses - 1))
                                        if (j == (no_meses - 1))
                                        {
                                            nultimo = valor;
                                        }
                                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";

                                        if (vant <= 0) porcent = 0;
                                        else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                                        if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                                        else adecuar = porcent.ToString("0.##"); ;

                                        vant = int.Parse(valor);

                                        if (marca == "TOTAL MARCAS") arreglo += "['" + marca + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + adecuar + "'],\n";
                                        arreglo += "['" + agencia + "','" + pedazos4[zo] + "'," + pedazos3[(j - 1)] + ",'" + modelo + "','" + adecuar + "'],\n";

                                        total += int.Parse(valor);
                                        mesini++;
                                        if (mesini == 13)
                                        {
                                            mesini = 1;
                                            anioini++;
                                        }
                                    }//end for 13

                                    if (pedacitos != "")
                                    {
                                        pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                        if (int.Parse(nprimero) <= 0) porcent2 = 0;
                                        else porcent2 = (((float)(int.Parse(nultimo)) / (float)(int.Parse(nprimero))) - 1) * 100;

                                        if (porcent2 >= 0) adecuar2 = "+" + porcent2.ToString("0.##");
                                        else adecuar2 = porcent2.ToString("0.##");

                                        series += "{name: '" + pedazos4[zo] + "/" + modelo + " (" + total + ") [" + adecuar2 + "%]',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                        nprimero = "";
                                        nultimo = "";
                                        grantotal += total;
                                        pedacitos = "";
                                        counter++;
                                    }

                                }//end for marcas
                            }
                        }//end get dato

                        max1[i] = max;

                    }//end for

                    arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                    arreglo += "\n];\n\n";
                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max = max1[0];
                    for (i = 0; i < pedazos5.Length; i++) if (max1[i] > max) max = max1[i];
                    max += 10;
                    tamanio = "14";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas2();
                }
                else if (seccion == "diezysiete")
                {
                    String dia1, dia2, mes1, mes2, anio1, anio2, input, mes_act, mientras, adecuar;
                    DateTime fecha_ini;
                    Boolean vuelta, entro;
                    int no_meses = 0, mesini, anioini, vant;
                    float porcent;
                    pedazos1 = var_series.Split('!');
                    arreglo = "var porcentajes = [\n";
                    max1 = new int[pedazos1.Length];

                    for (i = 0; i < pedazos1.Length; i++)
                    {
                        vuelta = true;
                        entro = false;
                        pedazos2 = pedazos1[i].Split('/');
                        marca = pedazos2[0];
                        agencia = pedazos2[1];
                        dia1 = pedazos2[2];
                        mes1 = pedazos2[3];
                        mesini = int.Parse(mes1);
                        anio1 = pedazos2[4];
                        anioini = int.Parse(anio1);
                        dia2 = pedazos2[5];
                        mes2 = pedazos2[6];
                        anio2 = pedazos2[7];
                        vant = -1;

                        if (i == 0)
                        {
                            subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;
                            input = anio1 + "-" + mes1 + "-" + dia1;
                            if (DateTime.TryParse(input, out fecha_ini))
                            {
                                while (vuelta)
                                {
                                    xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                    no_meses++;
                                    fecha_ini = fecha_ini.AddMonths(1);
                                    mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                                    if (mes_act == mes2 + "/" + anio2)
                                    {
                                        xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                                        no_meses++;
                                        vuelta = false;
                                    }
                                }
                            }
                            else
                            {
                                Response.Write("No se pudo convertir fecha...");
                                return;
                            }

                            mientras = xtitle.Substring(0, (xtitle.Length - 1));
                            pedazos3 = mientras.Split(',');

                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                            if (get_dato(sql1)) aux2 = aux.Copy();
                        }

                        String[] mat_fuentes, arrancar;
                        mat_fuentes = fuentesitas.Split('!');
                        int giro;
                        String filtro_fuente = "", arrancado, arrancado2, respaldo, respaldo2;

                        for (giro = 0; giro < mat_fuentes.Length; giro++)
                        {
                            arrancar = mat_fuentes[giro].Split('/');
                            arreglo_fuentes += arrancar[1] + ",";
                            filtro_fuente += "'" + arrancar[0] + "',";
                        }

                        arreglo_fuentes = arreglo_fuentes.Substring(0, (arreglo_fuentes.Length - 1));
                        arreglodelasfuentes = arreglo_fuentes.Split(',');
                        filtro_fuente = filtro_fuente.Substring(0, (filtro_fuente.Length - 1));


                        if (marca == "TOTAL CARONE")
                        {
                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos,fuente as fuentes from " + tabla2 + " with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and fuente in (" + filtro_fuente + ") group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT),fuente order by fuente,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        }
                        else if (agencia == "TODAS")
                        {
                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,count(*) as prospectos,fuente as fuentes from " + tabla2 + " with (nolock) where marca='" + marca + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and fuente in (" + filtro_fuente + ") group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT),fuente order by fuente,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        }
                        else
                        {
                            sql1 = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as prospectos,fuente as " + tabla2 + " from Tfuentes with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + dia1 + "/" + mes1 + "/" + anio1 + "', 103) and CONVERT(SmallDateTime, '" + dia2 + "/" + mes2 + "/" + anio2 + "', 103) and fuente in (" + filtro_fuente + ") group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT),fuente order by fuente,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                            entro = true;
                        }

                        if (get_dato(sql1))
                        {
                            max = int.Parse(aux.Rows[0][2].ToString());
                            respaldo = mesini.ToString();
                            respaldo2 = anioini.ToString();

                            for (giro = 0; giro < mat_fuentes.Length; giro++)
                            {
                                arrancar = mat_fuentes[giro].Split('/');
                                arrancado = arrancar[0];
                                arrancado2 = arrancar[1];
                                mesini = int.Parse(respaldo);
                                anioini = int.Parse(respaldo2);

                                for (j = 0; j < no_meses; j++)
                                {
                                    valor = val93(mesini.ToString(), anioini.ToString(), arrancado);
                                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                                    if (int.Parse(valor) > max) max = int.Parse(valor);
                                    vant = int.Parse(val95(mesini.ToString(), anioini.ToString()));
                                    porcent = ((float)int.Parse(valor) / (float)vant) * 100;
                                    adecuar = porcent.ToString("0.##");

                                    if (entro) arreglo += "['" + arrancado2 + " " + agencia + "','" + marca + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";
                                    else arreglo += "['" + arrancado2 + " " + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";

                                    total += int.Parse(valor);
                                    mesini++;
                                    if (mesini == 13)
                                    {
                                        mesini = 1;
                                        anioini++;
                                    }
                                }

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));

                                    if (entro) series += "{name: '" + arrancado2 + " " + agencia + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    else series += "{name: '" + arrancado2 + " " + marca + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";

                                    grantotal += total;
                                    total = 0;
                                    pedacitos = "";
                                    counter++;
                                }
                            }
                        }

                        max1[i] = max;
                    }

                    arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                    arreglo += "\n];\n\n";
                    series = series.Substring(0, (series.Length - 1));
                    xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                    max = max1[0];
                    for (i = 0; i < pedazos1.Length; i++) if (max1[i] > max) max = max1[i];
                    max += 10;
                    tamanio = "14";
                    pan1.Visible = true;
                    tit += " (" + grantotal + ")";
                    cadenas2();
                }
                else if (seccion == "veinte")
                {
                    pedazos1 = var_datos.Split('!');
                    pedazos2 = var_series.Split('!');

                    if (pedazos1[0] == "TOTAL CARONE")
                    {
                        //
                    }
                    else if (pedazos1[1] == "TODAS")
                    {
                        //
                    }
                    else
                    {
                        //tipos de sreporte
                        if ((sreporte == "UNIDADES VENDIDAS - NUEVOS") || (sreporte == "UNIDADES VENDIDAS - SEMINUEVOS") || (sreporte == "ORDENES FACTURADAS - SERVICIO") || (sreporte == "ORDENES FACTURADAS - HyP") || (sreporte == "ORDENES EN PROCESO - SERVICIO") || (sreporte == "ORDENES EN PROCESO - HyP"))
                        {
                            if (pedazos1[0] == "MERCEDES BENZ")
                            {
                                //
                            }
                            else if (pedazos1[0] == "SEAT")
                            {
                                //
                            }
                            else if (pedazos1[0] == "VOLKSWAGEN")
                            {
                                //
                            }                            
                            else procede2();
                        }
                    }
                }//end veinte
                





            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void procede()
        {
            int i, j, total = 0, grantotal = 0, ini, fin, sumatoria = 0;
            String str;
            ini = int.Parse(pedazos1[2]);
            fin = int.Parse(pedazos1[3]);
            max1 = new int[pedazos2.Length];
            min1 = new int[pedazos2.Length];


            String[] temp;
            for (i = 0; i < pedazos2.Length; i++)
            {
                temp = pedazos2[i].Split('/');

                if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "conteo1";
                else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "conteo2";

                /*if (bateo2(pedazos1[0], pedazos1[1], temp[1] + val1(temp[0]) + pedazos1[2], temp[1] + val1(temp[0]) + pedazos1[3]))
                {
                    
                }*/

                if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "oproceso";
                else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "oprocesohyp";

                if (bateo2(pedazos1[0], pedazos1[1], temp[1] + val1(temp[0]) + pedazos1[2], temp[1] + val1(temp[0]) + pedazos1[3]))
                {
                    max1[i] = int.Parse(dt.Rows[0][1].ToString());
                    min1[i] = int.Parse(dt.Rows[0][1].ToString());
                    total = 0;

                    for (j = 0; j < dt.Rows.Count; j++)
                    {
                        if (int.Parse(dt.Rows[j][1].ToString()) > max1[i]) max1[i] = int.Parse(dt.Rows[j][1].ToString());
                        if (int.Parse(dt.Rows[j][1].ToString()) < min1[i]) min1[i] = int.Parse(dt.Rows[j][1].ToString());
                        total += int.Parse(dt.Rows[j][1].ToString());
                    }

                    for (j = ini; j <= fin; j++)
                    {
                        str = val3(j) + "/" + val1(temp[0]) + "/" + temp[1];
                        if (val9(str)) pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                        else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                    }

                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                    series += "{name: '" + pedazos2[i] + " (" + total + ")',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                    pedacitos = "";
                    grantotal += total;
                    counter++;
                    temp = new String[0];
                } //end bateo2
            }  //end for

            if (series != "")
            {
                for (j = ini; j <= fin; j++) xtitle += "'" + val3(j) + "',";

                series = series.Substring(0, (series.Length - 1));
                xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                max = max1[0];
                minimo = min1[0];

                for (i = 0; i < pedazos2.Length; i++)
                {
                    if (max1[i] > max) max = max1[i];
                    if (min1[i] < minimo) minimo = min1[i];
                }

                //if (max < 6) max = 6;
                //else max = (max / 5) + max;

                if (seccion == "catorce")
                {
                    if (minimo >= 0) minimo = 0;
                    else minimo += -3;

                    max += 3;
                    elminimo = minimo;
                }
                else
                {
                    max += 10;
                }

                tamanio = "11";
                pan1.Visible = true;
                tit += " (" + grantotal + ")";
                cadenas3();
            }
        }

        private void procede2()
        {
            String dia1, dia2, mes1, mes2, anio1, anio2, actual, monton, input, mes_act, mientras, adecuar = "", str;
            String[] temporal;
            DateTime fecha_ini;
            Boolean vuelta;
            int zo, no_meses = 0, mesini, anioini, vant;
            int i, j, total = 0, grantotal = 0, ini, fin, sumatoria = 0;
            ini = int.Parse(pedazos2[0]);
            fin = int.Parse(pedazos2[3]);

            vuelta = true;
            dia1 = pedazos2[0];
            mes1 = pedazos2[1];
            mesini = int.Parse(mes1);
            anio1 = pedazos2[2];
            anioini = int.Parse(anio1);
            dia2 = pedazos2[3];
            mes2 = pedazos2[4];
            anio2 = pedazos2[5];
            vant = -1;

            subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;

            input = anio1 + "-" + mes1 + "-" + dia1;
            if (DateTime.TryParse(input, out fecha_ini))
            {
                while (vuelta)
                {
                    xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                    adecuar += fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2) + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4) + ",";

                    /*str = val3(int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))) + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4);
                    if (val9(str))
                    {
                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                        total += int.Parse(valor);
                    }
                    else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";*/

                    no_meses++;
                    fecha_ini = fecha_ini.AddMonths(1);
                    mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                    if (mes_act == mes2 + "/" + anio2)
                    {
                        xtitle += "'" + meses[int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))] + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2) + "',";
                        adecuar += fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2) + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4) + ",";
                        /*str = val3(int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2))) + "/" + fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4);
                        if (val9(str))
                        {
                            pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + valor + " },";
                            total += int.Parse(valor);
                        }
                        else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";*/
                        no_meses++;
                        vuelta = false;
                    }
                }
            }
            else
            {
                Response.Write("No se pudo convertir fecha...");
                return;
            }

            mientras = xtitle.Substring(0, (xtitle.Length - 1));
            pedazos3 = mientras.Split(',');
            mientras = adecuar.Substring(0, (adecuar.Length - 1));
            pedazos4 = mientras.Split(',');
            max1 = new int[1];
            min1 = new int[1];

            ///aqui mero
            
            if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "conteo1";
            else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "conteo2";

            if (sreporte == "ORDENES EN PROCESO - SERVICIO") quien = "oproceso";
            else if (sreporte == "ORDENES EN PROCESO - HyP") quien = "oprocesohyp";

            for (i = 0; i < pedazos4.Length; i++)
            {
                temporal = pedazos4[i].Split('/');

                str = temporal[1] + temporal[0] + pedazos2[0];
                actual = temporal[1] + temporal[0] + pedazos2[3];

                if (bateo3(pedazos1[0], pedazos1[1], str, actual))
                {
                    if (i == 0)
                    {
                        if (dt.Rows[0][0].ToString().Trim() == "")
                        {
                            max1[0] = 0;
                            min1[0] = 0;
                        }
                        else
                        {
                            max1[0] = int.Parse(dt.Rows[0][0].ToString());
                            min1[0] = int.Parse(dt.Rows[0][0].ToString());
                        }                        
                    }
                    else
                    {
                        if (dt.Rows[0][0].ToString().Trim() != "")
                        {
                            if (int.Parse(dt.Rows[0][0].ToString()) > max1[0]) max1[0] = int.Parse(dt.Rows[0][0].ToString());
                            if (int.Parse(dt.Rows[0][0].ToString()) < min1[0]) min1[0] = int.Parse(dt.Rows[0][0].ToString());
                        }
                    }

                    if (dt.Rows[0][0].ToString().Trim() == "") pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                    else pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + dt.Rows[0][0] + " },";

                    if (dt.Rows[0][0].ToString().Trim() != "") total += int.Parse(dt.Rows[0][0].ToString());
                }
                else
                {
                    if (i == 0)
                    {
                        max1[0] = 0;
                        min1[0] = 0;
                    }

                    pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: 0 },";
                }
            }   ////end for

            if (pedacitos != "")
            {
                pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                series += "{name: '" + pedazos1[0] + " " + pedazos1[1] + " (" + total + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                grantotal += total;
                total = 0;
                pedacitos = "";
                counter++;
            }

            if (series != "")
            {
                ///for (j = ini; j <= fin; j++) xtitle += "'" + val3(j) + "',";

                series = series.Substring(0, (series.Length - 1));
                ////xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                max = max1[0];
                minimo = min1[0];

                /*for (i = 0; i < pedazos2.Length; i++)
                {
                    if (max1[i] > max) max = max1[i];
                    if (min1[i] < minimo) minimo = min1[i];
                }*/

                //if (max < 6) max = 6;
                //else max = (max / 5) + max;

                if (seccion == "veinte")
                {
                    if (minimo >= 0) minimo = 0;
                    else minimo += -3;

                    max += 3;
                    elminimo = minimo;
                }
                else
                {
                    max += 10;
                }

                tamanio = "11";
                pan1.Visible = true;
                tit += " (" + grantotal + ")";
                cadenas3();
                //////arreglo = arreglo.Substring(0, (arreglo.Length - 2));

                //xtitle = xtitle.Substring(0, (xtitle.Length - 1));                
                //cadenas2();


            }
        }

        private Boolean bateo2(String marca, String agencia, String fec_ini, String fec_fin)
        {
            wfunciones1 obj = new wfunciones1();
            if (obj.conexion4(quien, marca, agencia, fec_ini, fec_fin))
            {
                if (obj.dt.Rows.Count < 1)
                {
                    error = "Vacio";
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return false;
                }
                else
                {
                    dt = obj.dt.Copy();
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return true;
                }
            }
            else
            {
                //intentar 2 veces para kia gonzalitos
                if (obj.error == "Error: No Abrió")
                {
                    if (obj.conexion4(quien, marca, agencia, fec_ini, fec_fin))
                    {
                        if (obj.dt.Rows.Count < 1)
                        {
                            error = "Vacio";
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                            return false;
                        }
                        else
                        {
                            dt = obj.dt.Copy();
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                            return true;
                        }
                    }
                    else
                    {
                        error = obj.error;
                        obj.error = null;
                        obj = null;
                        return false;
                    }
                    ////intentar 2 veces para kia gonzalitos
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
        }

        private Boolean bateo3(String marca, String agencia, String fec_ini, String fec_fin)
        {
            wfunciones1 obj = new wfunciones1();
            if (obj.conexion6(quien, marca, agencia, fec_ini, fec_fin))
            {
                if (obj.dt.Rows.Count < 1)
                {
                    error = "Vacio";
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return false;
                }
                else
                {
                    dt = obj.dt.Copy();
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return true;
                }
            }
            else
            {
                //intentar 2 veces para kia gonzalitos
                if (obj.error == "Error: No Abrió")
                {
                    if (obj.conexion6(quien, marca, agencia, fec_ini, fec_fin))
                    {
                        if (obj.dt.Rows.Count < 1)
                        {
                            error = "Vacio";
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                            return false;
                        }
                        else
                        {
                            dt = obj.dt.Copy();
                            obj.dt.Dispose();
                            obj.dt = null;
                            obj = null;
                            return true;
                        }
                    }
                    else
                    {
                        error = obj.error;
                        obj.error = null;
                        obj = null;
                        return false;
                    }
                    ////intentar 2 veces para kia gonzalitos
                }
                else
                {
                    error = obj.error;
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
        }

        private void cadenas()
        {
            StringBuilder js = new StringBuilder();

            /* else
           {
               for (i = 0; i < (numero_dias - 1); i++) xtitle += "'" + val3(i + 1) + "',";
               xtitle += "'" + val3(i + 1) + "'";
           }  */


            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart;\n" +
        "        $(document).ready(function () {\n" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
                /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + (0) + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, 0.7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#FFF',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }

        private void cadenas2()
        {
            StringBuilder js = new StringBuilder();
            int xi;
            String elboton, condicion = "";

            if (boton == "true")
            {
                if (seccion == "diezyseis") elboton = "return this.y + ' (' + hola2(this.series.name,this.x) + '%)';";
                else if (seccion == "diezysiete") elboton = "return this.y + ' (' + hola3(this.series.name,this.x) + '%)';";
                else elboton = "return this.y + ' (' + hola(this.series.name,this.x) + '%)';";
            }
            else elboton = "return this.y;";

            condicion += "if (porcentajes[i][0] == marcaagencia) {" +
                         "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +
                         "}\n";

            /*for (xi = 0; xi < arreglodelasfuentes.Length; xi++)
            {
                condicion += "if (porcentajes[i][0] == '" + arreglodelasfuentes[xi] + " TOTAL CARONE') {" +
                             "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +                    
                             "}\n";
            }*/

            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart;\n" +
        "        $(document).ready(function () {\n" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
                /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + elminimo + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    "formatter: function() {" +
                                    elboton +
                                    "}," +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, .7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#202020',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold',\n" +
                                        "fontSize: '13px'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +

                    "function hola(marcaagencia, fecha){\n" +
                //"alert('hola= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    arreglo +
                    "for (i = 0; i < porcentajes.length; i++) {\n" +
                    "if (porcentajes[i][0] == 'TOTAL CARONE') {" +
                    "if (porcentajes[i][2] == fecha) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TOTAL MARCAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TODAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else{" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    "function hola2(marcaagencia, fecha){\n" +
                ///"alert('hola2= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i,modelito,laagencia,agency;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    "modelito = marcaagencia.substring((marcaagencia.indexOf('/')+1));\n" +
                    "modelito = modelito.trim();\n" +
                    "marcaagencia = marcaagencia.substring(0,marcaagencia.indexOf('/'));\n" +
                    "laagencia = marcaagencia.substring(0,marcaagencia.indexOf('-'));\n" +
                    "agency = marcaagencia.substring((marcaagencia.indexOf('-')+1));\n" +
                    arreglo +
                //"alert(marcaagencia + ' --  ' + modelito);\n" +   
                    "for (i = 0; i < porcentajes2.length; i++) {\n" +
                /////"alert(porcentajes2[i][0] + ' --  ' + porcentajes2[i][3] + '___' + modelito);\n" +   
                    "if ((porcentajes2[i][0] == 'TOTAL CARONE')&&(porcentajes2[i][3] == modelito)) {" +
                    "if (porcentajes2[i][2] == fecha) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else if (porcentajes2[i][1] == 'POR MARCA') {" +
                    "if ((porcentajes2[i][0]==marcaagencia)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else if (porcentajes2[i][0] == 'TODAS') {" +
                    "if ((porcentajes2[i][1]==marcaagencia)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if
                    "else{" +
                //"alert('--' + laagencia + '--' + agency + '--' + modelito + '--' + fecha + '--');\n" + 
                    "if ((porcentajes2[i][1]==agency)&&(porcentajes2[i][2] == fecha)&&(porcentajes2[i][0] == laagencia)&&(porcentajes2[i][3] == modelito)) return porcentajes2[i][4];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    "function hola3(marcaagencia, fecha){\n" +
                ///"alert('hola3= ' + marcaagencia + '  ' + fecha);\n" +   
                    "var i;\nmarcaagencia = marcaagencia.substring(0,marcaagencia.indexOf(' ('));\n" +
                    arreglo +
                    "for (i = 0; i < porcentajes.length; i++) {\n" +
                    condicion +
                    "else if (porcentajes[i][0] == 'TOTAL MARCAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else if (porcentajes[i][0] == 'TODAS') {" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if
                    "else{" +
                    "if ((porcentajes[i][1]==marcaagencia)&&(porcentajes[i][2] == fecha)) return porcentajes[i][3];" +
                    "}\n" +  //end if

                    "}\n\n" +  //end for
                    "return '';" +
                    "\n}\n\n" +  // end function

                    /*"function eval1(mes) {\n" +
                       "var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];\n" +
                       "var i;\n" +
                       "for (i = 0; i < 12; i++) {\n" +
                          "if (mes == meses[i]) {\n" +
                             "if (i < 10) return '0' + i;\n" +
                             "else return i;\n" +
                          "}\n" +
                       "}\n\n" +
                       "return 0;\n" +
                    "}\n" +*/
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }

        private void cadenas3()
        {
            StringBuilder js = new StringBuilder();
            String elboton;
            if (boton == "true") elboton = "return hola(this.x + '/' + this.series.name.substring(0, 8)) + ': ' + this.y;";
            else elboton = "return this.y;";

            /* else
           {
               for (i = 0; i < (numero_dias - 1); i++) xtitle += "'" + val3(i + 1) + "',";
               xtitle += "'" + val3(i + 1) + "'";
           }  */


            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart;\n" +
        "        $(document).ready(function () {\n" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
                /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + elminimo + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    "formatter: function() {" +
                                    elboton +
                                    "}," +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, 0.7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#FFF',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +

                    "function hola(fecha){\n" +
                ///"alert(fecha);\n" +
                //"var weekdays = ['Dom', 'Lun', 'Mar', 'Mie', 'Jue', 'Vie', 'Sab'];\n" +
                       "var weekdays = ['Domingo', 'Lunes', 'Martes', 'Miercoles', 'Jueves', 'Viernes', 'Sabado'];\n" +
                       "var pedazos = fecha.split('/');\n" +
                       "var date = new Date(pedazos[2], eval1(pedazos[1]), pedazos[0]);\n" +
                //"return weekdays[date.getDay()] + ' ' + pedazos[0];\n" +
                       "return weekdays[date.getDay()];\n" +
                    "}\n\n" +

                    "function eval1(mes) {\n" +
                       "var meses = ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun', 'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'];\n" +
                       "var i;\n" +
                       "for (i = 0; i < 12; i++) {\n" +
                          "if (mes == meses[i]) {\n" +
                             "if (i < 10) return '0' + i;\n" +
                             "else return i;\n" +
                          "}\n" +
                       "}\n\n" +
                       "return 0;\n" +
                    "}\n" +
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }

        private void cadenas4()
        {
            StringBuilder js = new StringBuilder();
            String agregar = "";

            if (boton == "true") agregar = "formatter: function() {" +
                                       "return hola2() + ': ' + this.y;" +
                                       "},";

            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart,i,numero=0,fila=0,ped1,ped2=[],cade;\n" +
        "        $(document).ready(function () {\n" +
        "            ped1=$('#cmd').val().split('!');" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
                /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + (0) + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    agregar +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                //"backgroundColor: 'rgba(0, 0, 0, 0.7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#FFF',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n\n" +

                    "function hola2(){\n" +
                //"alert('numero= ' + numero + '  ped2[fila]= ' + ped2[fila] + '   ped2[fila][numero++]= ' + ped2[fila][numero++]);" +
                ////"alert('numero= ' + numero + '   fila= ' + fila);" +
                       "if(numero==0) {ped2[fila]=ped1[fila].split(',');}\n" +
                       "if(numero<7) cade=ped2[fila][numero];\n" +
                       "numero++;" +
                       "if(numero==7) {numero=0;fila++;}\n" +
                       "return cade;\n" +
                    "}\n\n" +

                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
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

        private String val1(String mes)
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
        }

        private Boolean val2(String fuente)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (fuente == aux.Rows[i][0].ToString())
                {
                    valor = aux.Rows[i][1].ToString();
                    return true;
                }
            }

            return false;
        }

        private String val3(int i)
        {
            if (i < 10) return "0" + i.ToString();
            else return i.ToString();
        }

        private Boolean val4(String agen, String fuente)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((agen == aux.Rows[i][0].ToString()) && (fuente == aux.Rows[i][1].ToString()))
                {
                    valor = aux.Rows[i][2].ToString();
                    return true;
                }
            }

            return false;
        }

        private String val5(String ant)
        {
            int i;
            String cad = ant + "%";

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (ant != aux.Rows[i][0].ToString())
                {
                    cad += aux.Rows[i][0].ToString() + "%";
                    ant = aux.Rows[i][0].ToString();
                }
                if (int.Parse(aux.Rows[i][2].ToString()) > max) max = int.Parse(aux.Rows[i][2].ToString());
            }

            cad = cad.Substring(0, (cad.Length - 1));
            return cad;
        }

        private Boolean val6(String marca, String agen, String fuente)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if ((marca == aux.Rows[i][0].ToString()) && (agen == aux.Rows[i][1].ToString()) && (fuente == aux.Rows[i][2].ToString()))
                {
                    valor = aux.Rows[i][3].ToString();
                    return true;
                }
            }

            return false;
        }

        private Boolean val7(String fecha)
        {
            int i;
            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (fecha == aux.Rows[i][4].ToString())
                {
                    valor = aux.Rows[i][2].ToString();
                    return true;
                }
            }

            return false;
        }

        private String val8(String mes)
        {
            int z, totalmes = 0;
            if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if (mes == aux.Rows[z][0].ToString().Substring(3, 2)) totalmes += int.Parse(aux.Rows[z][1].ToString());
            }

            return totalmes.ToString();
        }

        private String val81(String mes, String marca)
        {
            int z;
            if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((marca == aux.Rows[z][0].ToString()) && (mes == aux.Rows[z][1].ToString())) return aux.Rows[z][2].ToString();
            }

            return "0";
        }

        private String val90(String mes, String anio)
        {
            int z;
            if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((mes == aux.Rows[z][0].ToString()) && (anio == aux.Rows[z][1].ToString())) return aux.Rows[z][2].ToString();
            }

            return "0";
        }

        private String val91(String marca, String mes, String anio)
        {
            int z;
            //if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((marca == aux.Rows[z][0].ToString()) && (mes == aux.Rows[z][1].ToString()) && (anio == aux.Rows[z][2].ToString())) return aux.Rows[z][3].ToString();
            }

            return "0";
        }

        private String val92(String mes, String anio)
        {
            int z;
            //if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((mes == aux.Rows[z][0].ToString()) && (anio == aux.Rows[z][1].ToString())) return aux.Rows[z][2].ToString();
            }

            return "0";
        }

        private String val93(String mes, String anio, String fuente)
        {
            int z;
            //if (mes.Length < 2) mes = "0" + mes;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((mes == aux.Rows[z][0].ToString()) && (anio == aux.Rows[z][1].ToString()) && (fuente == aux.Rows[z][3].ToString())) return aux.Rows[z][2].ToString();
            }

            return "0";
        }

        private String val95(String mes, String anio)
        {
            int z;

            for (z = 0; z < aux2.Rows.Count; z++)
            {
                if ((mes == aux2.Rows[z][0].ToString()) && (anio == aux2.Rows[z][1].ToString())) return aux2.Rows[z][2].ToString();
            }

            return "0";
        }

        private Boolean val9(String fecha)
        {
            int i;
            for (i = 0; i < dt.Rows.Count; i++)
            {
                if (fecha == dt.Rows[i][0].ToString())
                {
                    valor = dt.Rows[i][1].ToString();
                    return true;
                }
            }

            return false;
        }

        /*protected void data_enlace(object sender, GridViewRowEventArgs e)
        {

        }*/



    }
}