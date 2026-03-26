using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using qlibrary5;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class total : System.Web.UI.Page
    {
        String sql, marca, agencia, tipo, fecha1, fecha2, subtit, xtitle, valor, pedacitos = "", pedacitos2 = "", pedacitos3 = "", pedacitos4 = "", series = "", tamanio, tit = "TOTAL", arreglo, error = "", dia1, dia2, mes1, mes2, anio1, anio2;
        String[] pedazos1, pedazos2, pedazos3;
        DataTable aux, tabla1, tabla2, tabla3, tabla4, tabla5, tabla6,dt6;
        DataRow tfila;
        Boolean sindato;
        int var_total = 0, var_total2 = 0, counter = 0, grantotal = 0, max = 0, elminimo = 0;
        float var_total3 = 0, var_total4 = 0, var_total5 = 0, grantotal2 = 0;
        int[] max1;
        String[] meses = { "", "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
        String[] color = { "#898308", "#566b28", "#FF4A0D", "#7059B0", "#61728e", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };


        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != ""))
            {
                losdatos.Value = Request.QueryString["datos"].ToString();
                asesor.Value = Request.QueryString["asesor"].ToString();
            }
        }

        protected void pedazo1()
        {
            //Response.Write(Request.QueryString["datos"]);
            pedazos2 = losdatos.Value.Split('!');
            marca = pedazos2[0].ToString();

            if (marca == "")
            {
                return;
            }

            agencia = pedazos2[1];
            tipo = pedazos2[2];
            fecha1 = pedazos2[3];
            fecha2 = pedazos2[4];

            String actual, monton, input, mes_act, mientras, adecuar, asesor_var, var2, var3;
            DateTime fecha_ini;
            Boolean vuelta, entro,bencuestadas,balarmas;
            int i, j, zo, yo, no_meses = 0, mesini, mesini2, anioini, anioini2, vant, var1;
            float porcent, porcent2, vant2;
            //pedazos1 = var_series.Split('!');
            arreglo = "var porcentajes = [\n";
            max1 = new int[1];

            for (i = 0; i < 1; i++)
            {
                vuelta = true;
                entro = false;
                pedazos1 = fecha1.Split('/');
                dia1 = pedazos1[0];
                mes1 = pedazos1[1];
                mesini = int.Parse(mes1);
                mesini2 = mesini;
                anio1 = pedazos1[2];
                anioini = int.Parse(anio1);
                anioini2 = anioini;
                pedazos1 = fecha2.Split('/');
                dia2 = pedazos1[0];
                mes2 = pedazos1[1];
                anio2 = pedazos1[2];
                vant = -1;
                vant2 = -1;

                if (i == 0) subtit = "Del Día: " + dia1 + " Al " + dia2 + " --> Del Periodo: " + meses[int.Parse(mes1)] + "/" + anio1 + " a " + meses[int.Parse(mes2)] + "/" + anio2;

                input = anio1 + "-" + mes1 + "-" + dia1;
                if (DateTime.TryParse(input, out fecha_ini))
                {
                    tabla1 = new DataTable();
                    tabla2 = new DataTable();
                    tabla3 = new DataTable();
                    tabla4 = new DataTable();
                    tabla5 = new DataTable();
                    tabla6 = new DataTable();
                    tabla1.Clear();
                    tabla2.Clear();
                    tabla3.Clear();
                    tabla4.Clear();
                    tabla5.Clear();
                    tabla6.Clear();
                    tabla1.Columns.Add("MES", typeof(string));
                    tabla2.Columns.Add("MES", typeof(string));
                    tabla3.Columns.Add("MES", typeof(string));
                    tabla4.Columns.Add("MES", typeof(string));
                    tabla5.Columns.Add("MES", typeof(string));
                    tabla6.Columns.Add("MES", typeof(string));
                    tabla1.Columns.Add("ANIO", typeof(string));
                    tabla2.Columns.Add("ANIO", typeof(string));
                    tabla3.Columns.Add("ANIO", typeof(string));
                    tabla4.Columns.Add("ANIO", typeof(string));
                    tabla5.Columns.Add("ANIO", typeof(string));
                    tabla6.Columns.Add("ANIO", typeof(string));
                    tabla1.Columns.Add("TOTAL", typeof(string));
                    tabla2.Columns.Add("TOTAL", typeof(string));
                    tabla3.Columns.Add("TOTAL", typeof(string));
                    tabla4.Columns.Add("TOTAL", typeof(string));
                    tabla5.Columns.Add("TOTAL", typeof(string));
                    tabla6.Columns.Add("TOTAL", typeof(string));

                    while (vuelta)
                    {
                        var1 = int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2));
                        var2 = fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2);
                        var3 = fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4);

                        xtitle += "'" + meses[var1] + "/" + var2 + "',";

                        tfila = tabla1.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla1.Rows.Add(tfila);

                        tfila = tabla2.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla2.Rows.Add(tfila);

                        tfila = tabla3.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla3.Rows.Add(tfila);

                        tfila = tabla4.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla4.Rows.Add(tfila);

                        tfila = tabla5.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla5.Rows.Add(tfila);

                        tfila = tabla6.NewRow();
                        tfila["MES"] = var1.ToString();
                        tfila["ANIO"] = var3;
                        tfila["TOTAL"] = "0";
                        tabla6.Rows.Add(tfila);

                        no_meses++;
                        fecha_ini = fecha_ini.AddMonths(1);
                        mes_act = fecha_ini.ToString("dd/MM/yyyy").Substring(3);
                        if (mes_act == mes2 + "/" + anio2)
                        {
                            var1 = int.Parse(fecha_ini.ToString("dd/MM/yyyy").Substring(3, 2));
                            var2 = fecha_ini.ToString("dd/MM/yyyy").Substring(8, 2);
                            var3 = fecha_ini.ToString("dd/MM/yyyy").Substring(6, 4);

                            xtitle += "'" + meses[var1] + "/" + var2 + "',";

                            tfila = tabla1.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla1.Rows.Add(tfila);

                            tfila = tabla2.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla2.Rows.Add(tfila);

                            tfila = tabla3.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla3.Rows.Add(tfila);

                            tfila = tabla4.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla4.Rows.Add(tfila);

                            tfila = tabla5.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla5.Rows.Add(tfila);

                            tfila = tabla6.NewRow();
                            tfila["MES"] = var1.ToString();
                            tfila["ANIO"] = var3;
                            tfila["TOTAL"] = "0";
                            tabla6.Rows.Add(tfila);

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

                if (asesor.Value == "")
                {
                    asesor_var = "";
                }
                else
                {
                    asesor_var = "and asesor='" + asesor.Value + "' ";
                }

                //calculo  ==>  ordenes facturadas o ventas entregadas
                if (ordfact_ventas())
                {
                    /*if (asesor.Value != "")
                    {
                        asesor.Value = asesor.Value;
                    }*/

                    //total encuestadas, ventas/postventa      

                    if (agencia == "TODAS")
                    {
                        if (asesor.Value == "") sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + marca + "' and tipoenc='" + tipo + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from enc_vend with (nolock) where vendedor='" + asesor.Value + "' and marca='" + marca + "' and tipoenc='" + tipo + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        //else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + marca + "' and tipoenc='" + tipo + "' and id in (select idenc from Talarmas where asesor='" + asesor.Value + "') and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    }
                    else
                    {
                        if (asesor.Value == "") sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from enc_vend with (nolock) where vendedor='" + asesor.Value + "' and marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                        //else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' and id in (select idenc from Talarmas where asesor='" + asesor.Value + "') and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    }

                    if (get_dato(sql)) bencuestadas = true;
                    else
                    {
                        if (sindato)
                        {
                            bencuestadas = true;
                            if (aux != null) aux.Clear();
                        }
                        else bencuestadas = false;
                    }

                    if (bencuestadas)
                    {
                        if (aux != null)
                        {
                            for (zo = 0; zo < aux.Rows.Count; zo++)
                            {
                                for (yo = 0; yo < tabla2.Rows.Count; yo++)
                                {
                                    if ((aux.Rows[zo][0].ToString() == tabla2.Rows[yo][0].ToString()) && (aux.Rows[zo][1].ToString() == tabla2.Rows[yo][1].ToString()))
                                    {
                                        tabla2.Rows[yo][2] = int.Parse(tabla2.Rows[yo][2].ToString()) + int.Parse(aux.Rows[zo][2].ToString());
                                    }
                                }
                            }
                        }
                    }

                    // calculo de porcentaje de:  encuestadas/ordenes facturadas-ventas entregadas

                    for (zo = 0; zo < tabla3.Rows.Count; zo++)
                    {
                        if (int.Parse(tabla1.Rows[zo][2].ToString()) <= 0) porcent2 = 0;
                        else porcent2 = (((float)(int.Parse(tabla2.Rows[zo][2].ToString()))) / ((float)(int.Parse(tabla1.Rows[zo][2].ToString())))) * 100;

                        tabla3.Rows[zo][2] = porcent2.ToString("0.##");
                    }


                    // alarmas

                    if (agencia == "TODAS") sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as alarmas from Talarmas with (nolock) where marca='" + marca + "' and tipoenc='" + tipo + "' " + asesor_var + "and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";
                    else sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as alarmas from Talarmas with (nolock) where marca='" + marca + "' and agencia='" + agencia + "' and tipoenc='" + tipo + "' " + asesor_var + "and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(" + dia1 + " AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(" + dia2 + " AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecha1 + "', 103) and CONVERT(SmallDateTime, '" + fecha2 + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                    entro = true;
                    sindato = false;

                    if (get_dato(sql)) balarmas = true;
                    else
                    {
                        if (sindato)
                        {
                            balarmas = true;
                            //if (aux.Rows.Count > 0) aux.Clear();
                            if (aux != null) aux.Clear();
                        }
                        else balarmas = false;
                    }

                    if (balarmas)
                    {
                        if (aux != null)
                        {
                            for (zo = 0; zo < aux.Rows.Count; zo++)
                            {
                                for (yo = 0; yo < tabla4.Rows.Count; yo++)
                                {
                                    if ((aux.Rows[zo][0].ToString() == tabla4.Rows[yo][0].ToString()) && (aux.Rows[zo][1].ToString() == tabla4.Rows[yo][1].ToString()))
                                    {
                                        tabla4.Rows[yo][2] = int.Parse(tabla4.Rows[yo][2].ToString()) + int.Parse(aux.Rows[zo][2].ToString());
                                    }
                                }
                            }
                        }
                    }

                    
                    // calculo porcentaje calificacion
                    for (zo = 0; zo < tabla5.Rows.Count; zo++)
                    {
                        if (int.Parse(tabla2.Rows[zo][2].ToString()) <= 0) porcent2 = 0;
                        else porcent2 = ((((float)(int.Parse(tabla2.Rows[zo][2].ToString()))) - ((float)(int.Parse(tabla4.Rows[zo][2].ToString())))) / (((float)(int.Parse(tabla2.Rows[zo][2].ToString())))) * 100);

                        tabla5.Rows[zo][2] = porcent2.ToString("0.##");

                        if ((float.Parse(tabla3.Rows[zo][2].ToString()) >= 85.0) && (float.Parse(tabla5.Rows[zo][2].ToString()) >= 95.0)) tabla6.Rows[zo][2] = "SI";
                        else tabla6.Rows[zo][2] = "NO";
                    }

                    max = int.Parse(tabla4.Rows[0][2].ToString());
                    for (j = 0; j < no_meses; j++)
                    {
                        //valor = val92(mesini.ToString(), anioini.ToString());
                        //valor2 = val93(mesini.ToString(), anioini.ToString());
                        valor = tabla4.Rows[j][2].ToString();
                        //valor2 = tabla5.Rows[j][2].ToString();
                        pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + tabla3.Rows[j][2].ToString() + " },";
                        pedacitos2 += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter + 1] + "' }, y: " + tabla5.Rows[j][2].ToString() + " },";
                        pedacitos3 += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter + 2] + "' }, y: 150 },";
                        pedacitos4 += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter + 3] + "' }, y: " + tabla4.Rows[j][2].ToString() + " },";
                        if (int.Parse(valor) > max) max = int.Parse(valor);

                        if (vant <= 0) porcent = 0;
                        else porcent = (((float)(int.Parse(valor)) / (float)(vant)) - 1) * 100;

                        if (porcent >= 0) adecuar = "+" + porcent.ToString("0.##");
                        else adecuar = porcent.ToString("0.##"); ;

                        vant = int.Parse(valor);

                        //arreglo += "['" + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + adecuar + "'],\n";
                        arreglo += "['" + marca + "','" + agencia + "'," + pedazos3[j] + ",'" + tabla6.Rows[j][2].ToString() + "'],\n";
                        var_total3 += float.Parse(tabla3.Rows[j][2].ToString());
                        var_total4 += float.Parse(tabla5.Rows[j][2].ToString());
                        var_total5 += float.Parse(tabla4.Rows[j][2].ToString());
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
                         pedacitos2 = pedacitos2.Substring(0, (pedacitos2.Length - 1));
                         pedacitos3 = pedacitos3.Substring(0, (pedacitos3.Length - 1));
                         pedacitos4 = pedacitos4.Substring(0, (pedacitos4.Length - 1));
                         //true/false
                         //agencia/marca
                         if (entro) series += "{name: '% de encuestas(" + var_total3 + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                         else series += "{name: '% de encuestas(" + var_total3 + ") ',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                         //true/false
                         //agencia/marca
                         if (entro) series += "{name: '% de calificación(" + var_total4 + ") ',data: [" + pedacitos2 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 2) + ".png)' }},";
                         else series += "{name: '% de calificación(" + var_total4 + ") ',data: [" + pedacitos2 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 2) + ".png)' }},";
                         
                         if (entro) series += "{name: 'Aprobación',data: [" + pedacitos3 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 3) + ".png)' }},";
                         else series += "{name: 'Aprobación',data: [" + pedacitos3 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 3) + ".png)' }},";

                         if (entro) series += "{name: 'Alarmas(" + var_total5 + ") ',data: [" + pedacitos4 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 4) + ".png)' }},";
                         else series += "{name: 'Alarmas(" + var_total5 + ") ',data: [" + pedacitos4 + "], marker: { symbol: 'url(../img/bullets/" + (counter + 4) + ".png)' }},";

                         grantotal2 += var_total3 + var_total4 + var_total5;
                         var_total = 0;
                         pedacitos = "";
                         counter++;
                     }

                     max1[i] = max;
                     max1[i] = 150;
                     gv.DataSource = tabla1;
                     gv.DataBind();
                     gv1.DataSource = tabla2;
                     gv1.DataBind();
                     gv2.DataSource = tabla3;
                     gv2.DataBind();
                     gv3.DataSource = tabla4;
                     gv3.DataBind();
                     gv4.DataSource = tabla5;
                     gv4.DataBind();

                     if (series != "")
                     {
                         arreglo = arreglo.Substring(0, (arreglo.Length - 2));
                         arreglo += "\n];\n\n";
                         series = series.Substring(0, (series.Length - 1));
                         xtitle = xtitle.Substring(0, (xtitle.Length - 1));
                         max = max1[0];
                         for (i = 0; i < 1; i++) if (max1[i] > max) max = max1[i];
                         max += 10;
                         tamanio = "14";
                         pan1.Visible = true;
                         tit += " (" + grantotal + ")";
                         cadenas2();
                     }

                } //end ordernas faturadas ventas entregadas                
            }  // end for de 1

        }


        private bool ordfact_ventas()
        {
            if (asesor.Value != "")
            {
                asesor.Value = asesor.Value;
            }
            
            if ((marca == "MERCEDES BENZ") || (marca == "SEAT") || (marca == "VOLKSWAGEN"))
            {
                return false;
            }
            else
            {
                wfunciones1 obj6 = new wfunciones1();
                String ips = "";
                int ho, jo, io;               

                if (agencia == "TODAS")
                {
                    if (marca == "KIA") ips = "GONZALITOS,LINDA VISTA,REYNOSA,LAREDO";
                    else if (marca == "CHRYSLER") ips = "CUMBRES,SANTA LUCIA,P.ABASTOS,LINARES,CONTRY";
                    else if (marca == "FORD") ips = "VALLE,VASCONCELOS";
                    else if (marca == "FIAT") ips = "CUMBRES";
                    else if (marca == "MITSUBISHI") ips = "SANTA LUCIA";
                    else if (marca == "CHEVROLET") ips = "TLALPAN,LAS BOMBAS,RUIZ CORTINES,NOGALAR,CONCORDIA,LAS TORRES,ALLENDE,UNIVERSIDAD";

                    string[] ags = ips.Split(',');

                    for (ho = 0; ho < ags.Length; ho++)
                    {
                        if (obj6.conexion7(tipo, marca, ags[ho], anio1 + mes1 + dia1, anio2 + mes2 + dia2, asesor.Value))
                        {
                            if (obj6.dt.Rows.Count < 1)
                            {
                                //
                            }
                            else
                            {
                                for (jo = 0; jo < obj6.dt.Rows.Count; jo++)
                                {
                                    for (io = 0; io < tabla1.Rows.Count; io++)
                                    {
                                        /*String uno = obj6.dt.Rows[jo][0].ToString();
                                        String dos = tabla1.Rows[io][0].ToString();
                                        String tres = obj6.dt.Rows[jo][1].ToString();
                                        String cuatro = tabla1.Rows[io][1].ToString();*/

                                        if ((obj6.dt.Rows[jo][0].ToString().Trim() == tabla1.Rows[io][0].ToString().Trim()) && (obj6.dt.Rows[jo][1].ToString().Trim() == tabla1.Rows[io][1].ToString().Trim()))
                                        {
                                            tabla1.Rows[io][2] = int.Parse(tabla1.Rows[io][2].ToString()) + int.Parse(obj6.dt.Rows[jo][2].ToString());
                                            //String cinco = tabla1.Rows[io][2].ToString();
                                        }
                                    }
                                }

                                obj6.dt.Dispose();
                                //dt6 = tabla_aux.Copy();
                            }
                        }
                    }

                    return true;

                }
                else
                {
                    if (obj6.conexion7(tipo, marca, agencia, anio1 + mes1 + dia1, anio2 + mes2 + dia2, asesor.Value))
                    {
                        if (obj6.dt.Rows.Count < 1)
                        {
                            //
                        }
                        else
                        {
                            for (jo = 0; jo < obj6.dt.Rows.Count; jo++)
                            {
                                for (io = 0; io < tabla1.Rows.Count; io++)
                                {
                                    if ((obj6.dt.Rows[jo][0].ToString() == tabla1.Rows[io][0].ToString()) && (obj6.dt.Rows[jo][1].ToString() == tabla1.Rows[io][1].ToString()))
                                    {
                                        tabla1.Rows[io][2] = int.Parse(tabla1.Rows[io][2].ToString()) + int.Parse(obj6.dt.Rows[jo][2].ToString());
                                    }
                                }
                            }

                            obj6.dt.Dispose();
                            return true;
                        }
                    }
                }

                return false;
            }

        }


        private void cadenas2()
        {
            StringBuilder js = new StringBuilder();
            int xi;
            String elboton, condicion = "";

            /*if (boton == "true")
            {
                if (seccion == "diezyseis") elboton = "return this.y + ' (' + hola2(this.series.name,this.x) + '%)';";
                else if (seccion == "diezysiete") elboton = "return this.y + ' (' + hola3(this.series.name,this.x) + '%)';";
                else elboton = "return this.y + ' (' + hola(this.series.name,this.x) + '%)';";
            }
            else elboton = "return this.y;";*/

            ///////////////////////////////////////elboton = "return this.y;";
            elboton = "return hola5(this.series.name,this.x,this.y);";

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

                    "function hola5(marcaagencia, fecha,valorcito){\n" +
                    //"alert('hola5= ' + marcaagencia + '  ' + fecha + '    ' + valorcito);\n" +   
                    "var i;\n\n" +
                    arreglo +
                    "if(marcaagencia=='Aprobación'){ \n" +
                    "for (i = 0; i < porcentajes.length; i++) {\n" +
                    "if(porcentajes[i][2]==fecha){ \n" +
                    "return porcentajes[i][3];" +
                    "\n}" + //end if
                    "}\n\n" +  //end for
                    "\n}" + //end if
                    "else return valorcito;" +

                    
                    /*
                    
                    "if (porcentajes[i][2] == fecha) {return porcentajes[i][3];" +
                    
                    "}\n" +  //end if
                    
                    */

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

        private String val93(String mes, String anio)
        {
            int z;

            for (z = 0; z < dt6.Rows.Count; z++)
            {
                if ((mes == dt6.Rows[z][0].ToString()) && (anio == dt6.Rows[z][1].ToString())) return dt6.Rows[z][2].ToString();
            }

            return "0";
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