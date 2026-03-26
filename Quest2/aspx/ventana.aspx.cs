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
    public partial class ventana : System.Web.UI.Page
    {
        String sql,anterior;
        String[] series,pedazos2;        
        DataTable aux,aux1;
        Boolean sindato,cambio;
        int total,nodias;
        int[] totales;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["pregunta"] != null) || (Request.QueryString["pregunta"] != "") || (Request.QueryString["titulo"] != null) || (Request.QueryString["titulo"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["datos"] != null) || (Request.QueryString["datos"] != "") || (Request.QueryString["tipopreg"] != null) || (Request.QueryString["tipopreg"] != "") || (Request.QueryString["cond"] != null) || (Request.QueryString["cond"] != ""))
            {
                //Response.Write(Request.QueryString["pregunta"] + "   " + Request.QueryString["titulo"] + "   " + Request.QueryString["boton"] + "   " + Request.QueryString["datos"] + "   " + Request.QueryString["tipopreg"]);
                //datos1.Value = Request.QueryString["pregunta"] + "!" + Request.QueryString["titulo"] + "!" + Request.QueryString["boton"] + "!" + Request.QueryString["tipopreg"];
                //datos.Value = Request.QueryString["datos"];

                String pregunta = Request.QueryString["pregunta"];
                losdatos.Value = Request.QueryString["datos"];
                pedazos2 = losdatos.Value.Split('!');
                marca.Value = pedazos2[0];
                agencia.Value = pedazos2[1];
                quien.Value = pedazos2[2];
                titulo.Text = pregunta + ".- " + Request.QueryString["titulo"];
                lapregunta.Value = titulo.Text;
                boton.Value=Request.QueryString["boton"];
                tipopreg.Value = Request.QueryString["tipopreg"];
                question.Value = pregunta;
                cond.Value = Request.QueryString["cond"];

                if ( boton.Value== "Tabla")
                {
                    cont2.Visible = false;
                    sql = "select count(id) as total from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                    sindato = false;
                    if (get_dato(sql))
                    {
                        total = int.Parse(aux.Rows[0][0].ToString());
                        sql = "select distinct fecha from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        sindato = false;
                        if (get_dato(sql))
                        {
                            nodias = aux.Rows.Count;
                            sql = "select count(id) as Total,Fecha from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) group by fecha order by CONVERT(SmallDateTime, fecha, 103)";
                            sindato = false;
                            if (get_dato(sql))
                            {
                                aux.Columns.Add("Promedio", typeof(System.String));
                                foreach (DataRow row in aux.Rows)
                                {
                                    row[2] = ((float.Parse(row[0].ToString()) / total) * 100).ToString("00.00") + " %";
                                }
                                
                                aux1 = aux.Copy();
                                gv.DataSource = aux;
                                gv.DataBind();

                                if (tipopreg.Value == "opinion")
                                {
                                    if ((marca.Value == "KIA") || (marca.Value == "CHRYSLER") || (marca.Value == "FIAT") || (marca.Value == "MITSUBISHI") || (marca.Value == "FORD") || (marca.Value == "NISSAN"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "TLALPAN"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS BOMBAS"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "RUIZ CORTINES"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "UNIVERSIDAD"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS TORRES"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "ALLENDE"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "NOGALAR"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else if ((marca.Value == "CHEVROLET") && (agencia.Value == "CONCORDIA"))
                                    {
                                        sql = "select invord2 as InvOrd2,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                    }
                                    else sql = "select invord as InvOrd,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) and R" + pregunta + " <> '' order by CONVERT(SmallDateTime, fecha, 103),id";
                                 
                                }
                                else sql = "select count(R" + pregunta + ") as Total,Fecha,R" + pregunta + " as Respuesta from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103) group by R" + pregunta + ",fecha order by CONVERT(SmallDateTime, fecha, 103)";
                                sindato = false;
                                if (get_dato(sql))
                                {
                                    if (!((tipopreg.Value == "entrega") || (tipopreg.Value == "opinion") || (tipopreg.Value == "comen") || (tipopreg.Value == "terminar")))
                                    {
                                        aux.Columns.Add("Promedio", typeof(System.String));
                                        foreach (DataRow row in aux.Rows)
                                        {
                                            row[3] = eval1(row[0].ToString(), row[1].ToString());
                                        }
                                        promedios.Text = "Promedio = ((total dia/total periodo)*100) %&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + total + " Encuestas, " + nodias + " Días, " + float.Parse((total / nodias).ToString()).ToString("00.00") + " Encuestas En Promedio Por Día";
                                    }
                                    else promedios.Text = total + " Encuestas, " + nodias + " Días, " + float.Parse((total / nodias).ToString()).ToString("00.00") + " Encuestas En Promedio Por Día"; 
                                    
                                    gv1.DataSource = aux;
                                    gv1.DataBind();
                                }
                                else
                                {
                                    if (sindato) Response.Write("<center>Sin Datos</center>");
                                }
                            }
                            else
                            {
                                if (sindato) Response.Write("<center>Sin Datos</center>");
                            }
                        }
                        else
                        {
                            if (sindato) Response.Write("<center>Sin Datos</center>");
                        }
                    }
                    else
                    {
                        if (sindato) Response.Write("<center>Sin Datos</center>");
                    }
                }
                


            }
        }

        protected void pedazo1()
        {            
            String cad = "",cad2, serie = "",cad1;
            int i,j;

            if (boton.Value == "3D-Pie")
            {
                if ((tipopreg.Value == "entrega") || (tipopreg.Value == "opinion") || (tipopreg.Value == "comen") || (tipopreg.Value == "terminar"))
                {
                    cont1.Visible = false;
                    cont2.Visible = false;
                    titulo.Visible = false;
                    Response.Write("<br/><br/><center>Sin Gráfica</center>");
                    return;
                }

                cont1.Visible = false;
                String pregunta = question.Value;              
                sql = "select R" + pregunta + " as Respuesta,count(*) as Total from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)  group by R" + pregunta + " order by R" + pregunta;
                sindato = false;
                if (get_dato(sql))
                {
                    series = new String[1];
                    totales = new int[1];
                    for (j = 0; j < aux.Rows.Count; j++)
                    {
                        cad = aux.Rows[j][1].ToString();
                        cad1 = aux.Rows[j][0].ToString();
                        total += int.Parse(cad);
                        
                        if (cad1 == "") cad1 = eval2();
                        if ((cad1.Trim() == "Totalmente Satisfecho") || (cad1.Trim() == "Muy Satisfecho") || (cad1.Trim() == "Poco Satisfecho") || (cad1.Trim() == "Nada Satisfecho")) cad1 = cad1.Replace(" ", "<br/>");
                        
                        if (cad1.Trim() == "Excede mis Expectativas") cad1 = "Excede mis<br/>Expectativas";
                        if (cad1.Trim() == "Cubre mis Expectativas") cad1 = "Cubre mis<br/>Expectativas";
                        if (cad1.Trim() == "No cubre mis Expectativas") cad1 = "No cubre mis<br/>Expectativas";

                        if ((cad1.Trim() == "Un Poco Satisfecho") || (cad1.Trim() == "Algo Satisfecho") || (cad1.Trim() == "Completamente Satisfecho")) cad1 = cad1.Replace(" ", "<br/>");

                        serie += "['" + cad1 + " (" + cad + ")'," + cad + "],";                        
                    }
                    series[0] = serie.Substring(0, (serie.Length - 1));
                    totales[0] = total;
                    serie = "";
                    lostotales.Value = totales[0].ToString();
                    hseries.Value = series[0].ToString().Replace("<", "¡").Replace(">", "!").Replace("\'","|");
                    cadenas();
                    if (cond.Value.Trim() != "")
                    {
                        sindato = false;
                        cad2 = "'" + cond.Value.Replace(",","','") + "'";
                        if ((pedazos2[0].ToString() == "KIA") || (pedazos2[0].ToString() == "CHRYSLER") || (pedazos2[0].ToString() == "FIAT") || (pedazos2[0].ToString() == "MITSUBISHI") || (pedazos2[0].ToString() == "FORD") || (pedazos2[0].ToString() == "NISSAN")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "TLALPAN")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "LAS BOMBAS")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "RUIZ CORTINES")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "LAS TORRES")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "ALLENDE")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "NOGALAR")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "CONCORDIA")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        else if ((pedazos2[0].ToString() == "CHEVROLET") && (agencia.Value == "UNIVERSIDAD")) sql = "select id,usuario,invord2,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";                        
                        else sql = "select id,usuario,invord,R" + question.Value + ",fecha,hora from tencuestas with (nolock) where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and tipoenc='" + pedazos2[2] + "' and R" + question.Value + " in (" + cad2 + ") and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos2[3] + "', 103) and CONVERT(SmallDateTime, '" + pedazos2[4] + "', 103)";
                        if (get_dato(sql))
                        {
                            gv2.DataSource = aux;
                            gv2.DataBind();
                            aux.Dispose();
                        }
                    }                    
                }
                else
                {
                    if (sindato) Response.Write("<center>Sin Datos</center>");
                }
            }
        }

       
        protected String eval1(String valor,String fecha)
        {
            int i;
            for (i = 0; i < aux1.Rows.Count;i++ )
            {
                if (aux1.Rows[i][1].ToString() == fecha)
                {
                    return ((float.Parse(valor) / int.Parse(aux1.Rows[i][0].ToString())) * 100).ToString("00.00") + " %";
                }
            }
            return "";
        }

        protected String eval2()
        {
            if ((tipopreg.Value == "entrega") || (tipopreg.Value == "opinion") || (tipopreg.Value == "comen") || (tipopreg.Value == "terminar")) return "";
            else return "No Aplica";
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            if (boton.Value == "Tabla")
            {
                if (tipopreg.Value == "opinion")
                {
                    int i;
                    Panel div;
                    String ids;

                    if (e.Row.DataItemIndex > -1)
                    {
                        ids = e.Row.Cells[0].Text.ToString();

                        for (i = 0; i < e.Row.Cells.Count; i++)
                        {
                            div = new Panel();
                            div.ID = "nek" + i;
                            div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                            e.Row.Cells[i].Text = "";
                            e.Row.Cells[i].Controls.Add(div);
                            div = null;
                        }
                    }
                }
                else
                {
                    //agrega encabezado ded columna nueva
                    /*if (e.Row.RowType == DataControlRowType.Header)
                    {
                        TableHeaderCell hcell = new TableHeaderCell();
                        hcell.Text = "Img";
                        e.Row.Cells.Add(hcell);
                    }*/
                    if (e.Row.DataItemIndex > -1)
                    {
                        if (e.Row.DataItemIndex == 0) anterior = e.Row.Cells[1].Text;

                        if (anterior != e.Row.Cells[1].Text)
                        {
                            anterior = e.Row.Cells[1].Text;
                            cambio = !cambio;
                        }

                        if (cambio) e.Row.BackColor = System.Drawing.Color.Aquamarine;
                        else e.Row.BackColor = System.Drawing.Color.White;

                        e.Row.Style.Add("vertical-align", "bottom");

                        e.Row.Cells[2].Text = imagen(e.Row.Cells[2].Text.Trim());
                        ///e.Row.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        //e.Row.Cells[2].Text = "<center><img src='../img/bullets/1.png'><br/>" + e.Row.Cells[2].Text + "</center>";

                        //agrega valor de columna nueva
                        /*if (e.Row.RowType == DataControlRowType.DataRow)
                        {
                            TableCell cell = new TableCell();
                            cell.Text = "Test";
                            e.Row.Cells.Add(cell);
                        }*/
                    }
                }                
            }            
        }

        protected void data_enlace2(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int i;
                Panel div;
                String ids;

                if (e.Row.DataItemIndex > -1)
                {
                    ids = e.Row.Cells[0].Text.ToString();

                    for (i = 0; i < e.Row.Cells.Count; i++)
                    {
                        div = new Panel();
                        div.ID = "nek" + i + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private String imagen(String resp)
        {
            String cad = "";

            if (tipopreg.Value == "5b")
            {
                switch (resp)
                {
                    case "Totalmente Satisfecho": cad = "face1.png"; break;
                    case "Muy Satisfecho": cad = "face2.png"; break;
                    case "Satisfecho": cad = "face3.png"; break;
                    case "Poco Satisfecho": cad = "face4.png"; break;
                    case "Nada Satisfecho": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }            
            else if (tipopreg.Value == "5w")
            {
                switch (resp)
                {
                    case "Completamente Satisfecho": cad = "face1.png"; break;
                    case "Muy Satisfecho": cad = "face2.png"; break;
                    case "Algo Satisfecho": cad = "face3.png"; break;
                    case "Un Poco Satisfecho": cad = "face4.png"; break;
                    case "Nada Satisfecho": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            else if (tipopreg.Value == "5v")
            {
                switch (resp)
                {
                    case "Completamente Satisfecho": cad = "face1.png"; break;
                    case "Muy Satisfecho": cad = "face5.png"; break;
                    case "Algo Satisfecho": cad = "face5.png"; break;
                    case "Un Poco Satisfecho": cad = "face5.png"; break;
                    case "Nada Satisfecho": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            else if (tipopreg.Value == "5t")
            {
                switch (resp)
                {
                    case "Excelente": cad = "face1.png"; break;
                    case "Muy Buena": cad = "face2.png"; break;
                    case "Buena": cad = "face3.png"; break;
                    case "Regular": cad = "face4.png"; break;
                    case "Mala": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            if (tipopreg.Value == "5c")
            {
                switch (resp)
                {
                    case "Excelente": cad = "face1.png"; break;
                    case "Buena": cad = "face2.png"; break;
                    case "Regular": cad = "face3.png"; break;
                    case "Insuficiente": cad = "face4.png"; break;
                    case "Inaceptable": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            if (tipopreg.Value == "5d")
            {
                switch (resp)
                {
                    case "Muy Buenas": cad = "face1.png"; break;
                    case "Buenas": cad = "face2.png"; break;
                    case "Regular": cad = "face3.png"; break;
                    case "Mejorable": cad = "face4.png"; break;
                    case "Insuficiente": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            if (tipopreg.Value == "5o")
            {
                switch (resp)
                {
                    case "Excelente": cad = "face1.png"; break;
                    case "Muy Bueno": cad = "face2.png"; break;
                    case "Bueno": cad = "face3.png"; break;
                    case "Regular": cad = "face4.png"; break;
                    case "Malo": cad = "face5.png"; break;
                    default: cad = "face8.png"; break;
                }

                if (resp == "&nbsp;") resp = "No Aplica";
                return "<center><img width='25' height='25' src='../img/resp/" + cad + "'><br/>" + resp + "</center>";
            }
            else if (tipopreg.Value == "10b")
            {
                return "<center><img width='25' height='25' src='../img/resp/b" + resp + ".png'></center>";
            }
            else if (tipopreg.Value == "11b")
            {
                return "<center><img width='25' height='25' src='../img/resp/m" + resp + ".png'></center>";
            }
            else if (tipopreg.Value == "tcontacto")
            {
                switch (resp)
                {
                    case "Email": cad = "email.png"; break;
                    case "Telefono": cad = "telefono.png"; break;
                    default: cad = "face8.png"; break;
                }
                if (resp == "&nbsp;") resp = "No Aplica";
                return "<img width='25' height='25' src='../img/resp/" + cad + "'>&nbsp;&nbsp;" + resp;
            }
            else if (tipopreg.Value == "y/n")
            {
                switch (resp)
                {
                    case "Si": cad = "face6.png"; break;
                    case "No": cad = "face7.png"; break;
                    default: cad = "face8.png"; break;
                }
                if (resp == "&nbsp;") resp = "No Aplica";
                return "<img width='25' height='25' src='../img/resp/" + cad + "'>&nbsp;&nbsp;" + resp;
            }
            else if (tipopreg.Value == "y/n/na")
            {
                switch (resp)
                {
                    case "Si": cad = "face6.png"; break;
                    case "No": cad = "face7.png"; break;
                    case "No Aplica": cad = "face8.png"; break;
                }
                return "<img width='25' height='25' src='../img/resp/" + cad + "'>&nbsp;" + resp;
            }
            else if (tipopreg.Value == "sc10")
            {
                return "<center><img width='25' height='25' src='../img/resp/n" + resp + ".png'></center>";
            }
            else if (tipopreg.Value == "sc5")
            {
                return "<center><img width='25' height='25' src='../img/resp/n" + resp + ".png'></center>";
            }
            else if (tipopreg.Value == "5stars")
            {
                return "<center>" + resp + "&nbsp;&nbsp;<img width='25' height='25' src='../img/resp/estrella.png'></center>";
            }
            else if (tipopreg.Value == "5s")
            {
                return "<center><img width='45' height='45' src='../img/resp/s" + convierteme(resp) + ".png'></center>";
            }
            else if ((tipopreg.Value == "entrega") || (tipopreg.Value == "opinion") || (tipopreg.Value == "tipopago") || (tipopreg.Value == "4b") || (tipopreg.Value == "comen") || (tipopreg.Value == "terminar") || (tipopreg.Value == "4ele") || (tipopreg.Value == "4op") || (tipopreg.Value == "4b") || (tipopreg.Value == "3ca") || (tipopreg.Value == "3ele") || (tipopreg.Value == "3s") || (tipopreg.Value == "3zo") || (tipopreg.Value == "6b"))
            {
                return resp;
            }

            return cad;
        }

        private string convierteme(String valor)
        {
            switch (valor)
            {
                case "uno": return "1";
                case "dos": return "2";
                case "tres": return "3";
                case "cuatro": return "4";
                case "cinco": return "5";
                default: return "";
            }
        }

        private void cadenas()
        {
            StringBuilder js = new StringBuilder();
            String cad = "", cad1 = "";

            cad = "<div id='container0' style='min-width: 310px; height: 400px; max-width: 600px; margin: 0 auto'></div><br/><br/>\n\n";

            cad1 ="$(function () {\n" +
                  "    Highcharts.getOptions().colors = Highcharts.map(Highcharts.getOptions().colors, function (color) {\n" +
                  "       return {\n" +
                  "           radialGradient: { cx: 0.5, cy: 0.3, r: 0.7 },\n" +
                  "           stops: [\n" +
                  "               [0, color],\n" +
                  "               [1, Highcharts.Color(color).brighten(-0.3).get('rgb')]\n" +
                  "           ]\n" +
                  "       };\n" +
                  "    });\n\n" +
                  "    $('#container0').highcharts({\n" +
                  "        chart: {\n" +
                  "            type: 'pie',\n" +
                  "            plotBackgroundColor: null,\n" +
                  "            plotBorderWidth: null,\n" +
                  "            plotShadow: false,\n" +
                  "            options3d: {\n" +
                  "               enabled: true,\n" +
                  "               alpha: 45\n" +
                  "            }\n" +
                  "        },\n" +
                  "        title: {\n" +
                  //"            text: '" + pedazos2[0] + " " + pedazos2[1] + " (" + totales[0].ToString() + ")',\n" +
                  "            text: 'Total (" + totales[0].ToString() + ")',\n" +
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
                  "                },\n" +
                  
                  
                  "                events: {" +
                  "                         click: function(event) {" +
                  //"                            alert(this.name + ' ' + event.x + ' ' + event.y);" +
                  "                            revelar();" +
                  "                        }" +   
                  "                 }," +



                  "                innerSize: 100,\n" +
                  "                depth: 45\n" +
                  "                }\n" +
                  "        },\n" +
                  "        series: [{\n" +
                  "            type: 'pie',\n" +
                  "            name: '',\n" +
                  "            data: [\n" + series[0] +
                  "            ]\n" +
                  "            }]\n" +
                  "        });\n";

            pan1.Controls.Add(new LiteralControl(cad + "\n"));
            js.Append("\n<script>\n" + cad1 + "     });\n</script>\n\n");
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


    }
}