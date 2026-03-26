using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;
using System.Data;
using qlibrary5;

namespace Quest2.aspx
{
    public partial class arbol : System.Web.UI.Page
    {
        DataTable aux,aux1,aux2;
        String sql1, seccion, rango, marca, depto, tabla = "",cadena;
        Boolean sindato,primero;
        String[] pedazos1,pedazos2;
        int[] aventa, apostventa,sventa,spostventa;

        protected void Page_Load(object sender, EventArgs e)
        {
            if ((Request.QueryString["seccion"] != null) || (Request.QueryString["seccion"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
                seccion = Request.QueryString["seccion"];
                depto = Request.QueryString["depto"];
                rango = Request.QueryString["rango"];
                marca = Request.QueryString["marca"];

                /*if (depto.Trim() != "")
                {
                    if (depto.Trim() == "nuevos") tabla = "tfuentes";
                    else if (depto.Trim() == "seminuevos") tabla = "tfuentes3";
                }*/

                //if (seccion == "diezynueve") tabla = "tencuestas";
            }

        }

        protected void pedazo1()
        {
            StringBuilder js = new StringBuilder();
            String cad;

            pedazos1 = rango.Split('!');

            sql1 = "select tipo,posicion,pregunta,claveresp from Tpreguntas with (nolock) where marca='" + marca + "' order by tipo,posicion";
            if (get_dato(sql1))
            {
                aux1 = aux.Copy();
                sql1 = "select agencia,tipoenc,asesor,COUNT(*) as Alarmas from Talarmas where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' group by agencia,tipoenc,asesor order by agencia,tipoenc,COUNT(*) desc";
                if (get_dato(sql1))
                {
                    aux2 = aux.Copy();
                    sql1 = "select * from Talarmas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca + "' order by marca,agencia,CONVERT(SmallDateTime, fecha, 103)";
                    if (get_dato(sql1))
                    {
                        cad = "<table id='example-advanced'>\n";
                        cad += "<caption>\n";
                        cad += "<a href=|#| onclick=|jQuery('#example-advanced').treetable('expandAll'); return false;|>Expandir</a>\n".Replace('|', '"');
                        cad += "&nbsp;&nbsp;&nbsp;<a href=|#| onclick=|jQuery('#example-advanced').treetable('collapseAll'); return false;|>Comprimir</a>\n".Replace('|', '"');
                        cad += "</caption>\n";
                        cad += "<thead>\n";
                        cad += "<tr>\n";
                        cad += "<th>Nombre</th>\n";
                        cad += "<th>T1</th>\n";
                        cad += "<th>T2</th>\n";
                        cad += "<th>T3</th>\n";
                        cad += "</tr>\n";
                        cad += "</thead>\n";
                        cad += "<tbody>\n";
                        cad += llena_body();
                        cad += "</tbody>\n";
                        cad += "</table>\n\n";
                        js.Append(cad);
                        Response.Write(js);
                    }
                }
            }
        }

        private String llena_body()
        {
            int i, j = 2, k, cagencias = 0, cventa = 0, cpostventa = 0, tventa = 0, tpostventa = 0;
            String ant,ant_agen="",valor5;
            ant=aux.Rows[0][1] + "-" + aux.Rows[0][2];            
            primero = true;
            Boolean uno = true, dos = true, tres = true, cuatro = true;

            for (i = 0; i < aux.Rows.Count; i++)
            {
                if (ant != aux.Rows[i][1] + "-" + aux.Rows[i][2])
                {
                    if (primero)
                    {
                        pegar_cadena(0, aux.Rows[0][2].ToString(), cagencias,cventa,cpostventa);
                        primero = false;
                    }
                    else pegar_cadena(j, ant_agen, cagencias,cventa,cpostventa);

                    tres = true;
                    cuatro = true;
                    j++;
                    cagencias = 0;
                    cventa = 0;
                    cpostventa = 0;
                    ant = aux.Rows[i][1] + "-" + aux.Rows[i][2];
                    ant_agen = aux.Rows[i][2].ToString();
                    i--;
                }
                else
                {
                    cagencias++;
                    if (aux.Rows[i][3].ToString() == "venta")
                    {
                        if (dos)
                        {
                            dos = false;
                            pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");
                            aventa=new int[pedazos1.Length];                            
                            for (k = 0; k < pedazos1.Length; k++) aventa[k]=0;                            
                        }

                        if (cuatro)
                        {
                            cuatro = false;
                            pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");                            
                            sventa = new int[pedazos1.Length];                            
                            for (k = 0; k < pedazos1.Length; k++) sventa[k] = 0;
                        }

                        cventa++;
                        tventa++;
                        pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");
                        
                        for (k = 0; k < pedazos1.Length; k++)
                        {
                            pedazos2 = pedazos1[k].Split('+');
                            if (pedazos2[0] == "#FF0000")
                            {
                                aventa[k]++;
                                sventa[k]++;
                            }
                        }
                            
                    }
                    if (aux.Rows[i][3].ToString() == "postventa")
                    {
                        if (uno)
                        {
                            uno=false;
                            pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");
                            apostventa = new int[pedazos1.Length];                            
                            for (k = 0; k < pedazos1.Length; k++) apostventa[k] = 0;                            
                        }

                        if (tres)
                        {
                            tres = false;
                            pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");                            
                            spostventa = new int[pedazos1.Length];
                            for (k = 0; k < pedazos1.Length; k++) spostventa[k] = 0;
                        }
                        
                        cpostventa++;
                        tpostventa++;
                        pedazos1 = Regex.Split(aux.Rows[i][7].ToString(), "%&");

                        for (k = 0; k < pedazos1.Length; k++)
                        {
                            pedazos2 = pedazos1[k].Split('+');
                            if (pedazos2[0] == "#FF0000")
                            {
                                apostventa[k]++;
                                spostventa[k]++;
                            }
                        }
                        
                    }
                }
            }

            //TOTAL MARCA
            pegar_cadena(j, ant_agen, cagencias, cventa, cpostventa);
            cadena += "<tr data-tt-id='0'><td><span class='folder'>===>TOTAL MARCA</span></td><td>  </td><td>  </td><td>  </td></tr>\n";
            cadena += "<tr data-tt-id='0-1' data-tt-parent-id='0'><td><span class='folder'>Venta</span></td><td>  </td><td>" + tventa + "</td><td>  </td></tr>\n";
            cadena += "<tr data-tt-id='0-1-1' data-tt-parent-id='0-1'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

            for (i = 0; i < aux1.Rows.Count; i++)
            {
                if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                {
                    if (aux1.Rows[i][0].ToString() == "venta")
                    {
                        if (cventa == 0) valor5 = "0";
                        else valor5 = aventa[(int.Parse(aux1.Rows[i][1].ToString()) - 1)].ToString();
                        cadena += "<tr data-tt-id='0-1-1-" + (i + 1) + "' data-tt-parent-id='0-1-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor5 + "</td></tr>\n";
                    }
                }
            }
                        
            cadena += "<tr data-tt-id='0-1-2' data-tt-parent-id='0-1'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

            for (i = 0; i < aux2.Rows.Count; i++)
            {
                if (aux2.Rows[i][1].ToString() == "venta")
                {
                    cadena += "<tr data-tt-id='0-1-2-" + (i + 1) + "' data-tt-parent-id='0-1-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                }
            }

            cadena += "<tr data-tt-id='0-2' data-tt-parent-id='0'><td><span class='folder'>PostVenta</span></td><td>  </td><td>" + tpostventa + "</td><td>  </td></tr>\n";
            cadena += "<tr data-tt-id='0-2-1' data-tt-parent-id='0-2'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

            for (i = 0; i < aux1.Rows.Count; i++)
            {
                if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                {
                    if (aux1.Rows[i][0].ToString() == "postventa")
                    {
                        if (cpostventa == 0) valor5 = "0";
                        else valor5 = apostventa[(int.Parse(aux1.Rows[i][1].ToString()) - 1)].ToString();
                        cadena += "<tr data-tt-id='0-2-1-" + (i + 1) + "' data-tt-parent-id='0-2-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor5 + "</td></tr>\n";
                    }
                }
            }

            cadena += "<tr data-tt-id='0-2-2' data-tt-parent-id='0-2'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";
            
            for (i = 0; i < aux2.Rows.Count; i++)
            {
                if (aux2.Rows[i][1].ToString() == "postventa")
                {
                    cadena += "<tr data-tt-id='0-2-2-" + (i + 1) + "' data-tt-parent-id='0-2-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                }
            }

            ///////

            return cadena;
        }

        private void pegar_cadena(int j,String agencia,int tot_agencia,int vta,int postvta)
        {
            int i;
            String valor;

            if (primero)
            {                
                cadena = "<tr data-tt-id='1'><td><span class='folder'>" + agencia + "</span></td><td>" + tot_agencia + "</td><td>  </td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='1-1' data-tt-parent-id='1'><td><span class='folder'>Venta</span></td><td>  </td><td>" + vta + "</td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='1-1-1' data-tt-parent-id='1-1'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux1.Rows.Count; i++)
                {
                    if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                    {                        
                        if (aux1.Rows[i][0].ToString() == "venta")
                        {
                            if (vta == 0) valor = "0";
                            else valor = sventa[(int.Parse(aux1.Rows[i][1].ToString())-1)].ToString();
                            cadena += "<tr data-tt-id='1-1-1-" + (i + 1) + "' data-tt-parent-id='1-1-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor + "</td></tr>\n";
                        }
                    }                    
                }   

                cadena += "<tr data-tt-id='1-1-2' data-tt-parent-id='1-1'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux2.Rows.Count; i++)
                {
                    if ((aux2.Rows[i][0].ToString() == agencia) && (aux2.Rows[i][1].ToString() == "venta"))
                    {
                        cadena += "<tr data-tt-id='1-1-2-" + (i + 1) + "' data-tt-parent-id='1-1-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                    }
                }
                
                cadena += "<tr data-tt-id='1-2' data-tt-parent-id='1'><td><span class='folder'>PostVenta</span></td><td>  </td><td>" + postvta + "</td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='1-2-1' data-tt-parent-id='1-2'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux1.Rows.Count; i++)
                {
                    if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                    {                        
                        if (aux1.Rows[i][0].ToString() == "postventa")
                        {
                            if (postvta == 0) valor = "0";
                            else valor = spostventa[(int.Parse(aux1.Rows[i][1].ToString())-1)].ToString();
                            cadena += "<tr data-tt-id='1-2-1-" + (i + 1) + "' data-tt-parent-id='1-2-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor + "</td></tr>\n";
                        }
                    }
                }

                cadena += "<tr data-tt-id='1-2-2' data-tt-parent-id='1-2'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux2.Rows.Count; i++)
                {
                    if ((aux2.Rows[i][0].ToString() == agencia) && (aux2.Rows[i][1].ToString() == "postventa"))
                    {
                        cadena += "<tr data-tt-id='1-2-2-" + (i + 1) + "' data-tt-parent-id='1-2-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                    }
                }
            }
            else
            {
                cadena += "<tr data-tt-id='" + j + "'><td><span class='folder'>" + agencia + "</span></td><td>" + tot_agencia + "</td><td>  </td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='" + j + "-1' data-tt-parent-id='" + j + "'><td><span class='folder'>Venta</span></td><td>  </td><td>" + vta + "</td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='" + j + "-1-1' data-tt-parent-id='" + j + "-1'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux1.Rows.Count; i++)
                {
                    if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                    {
                        if (aux1.Rows[i][0].ToString() == "venta")
                        {
                            if (vta == 0) valor = "0";
                            else valor = sventa[(int.Parse(aux1.Rows[i][1].ToString()) - 1)].ToString();
                            cadena += "<tr data-tt-id='" + j + "-1-1-" + (i + 1) + "' data-tt-parent-id='" + j + "-1-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor + "</td></tr>\n";
                        }
                    }
                }

                cadena += "<tr data-tt-id='" + j + "-1-2' data-tt-parent-id='" + j + "-1'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux2.Rows.Count; i++)
                {
                    if ((aux2.Rows[i][0].ToString() == agencia) && (aux2.Rows[i][1].ToString() == "venta"))
                    {
                        cadena += "<tr data-tt-id='" + j + "-1-2-" + (i + 1) + "' data-tt-parent-id='" + j + "-1-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                    }
                }

                cadena += "<tr data-tt-id='" + j + "-2' data-tt-parent-id='" + j + "'><td><span class='folder'>PostVenta</span></td><td>  </td><td>" + postvta + "</td><td>  </td></tr>\n";
                cadena += "<tr data-tt-id='" + j + "-2-1' data-tt-parent-id='" + j + "-2'><td><span class='folder'>Preguntas</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux1.Rows.Count; i++)
                {
                    if ((aux1.Rows[i][3].ToString() != "comen") && (aux1.Rows[i][3].ToString() != "entrega") && (aux1.Rows[i][3].ToString() != "terminar") && (aux1.Rows[i][3].ToString() != "opinion"))
                    {
                        if (aux1.Rows[i][0].ToString() == "postventa")
                        {
                            if (postvta == 0) valor = "0";
                            else valor = spostventa[(int.Parse(aux1.Rows[i][1].ToString()) - 1)].ToString();
                            cadena += "<tr data-tt-id='" + j + "-2-1-" + (i + 1) + "' data-tt-parent-id='" + j + "-2-1'><td><span class='file'>" + aux1.Rows[i][1] + ".- " + aux1.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + valor + "</td></tr>\n";
                        }
                    }
                }                 

                cadena += "<tr data-tt-id='" + j + "-2-2' data-tt-parent-id='" + j + "-2'><td><span class='folder'>Vendedores</span></td><td>  </td><td>  </td><td>  </td></tr>\n";

                for (i = 0; i < aux2.Rows.Count; i++)
                {
                    if ((aux2.Rows[i][0].ToString() == agencia) && (aux2.Rows[i][1].ToString() == "postventa"))
                    {
                        cadena += "<tr data-tt-id='" + j + "-2-2-" + (i + 1) + "' data-tt-parent-id='" + j + "-2-2'><td><span class='file'>" + aux2.Rows[i][2] + "</span></td><td>  </td><td>  </td><td>" + aux2.Rows[i][3] + "</td></tr>\n";
                    }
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