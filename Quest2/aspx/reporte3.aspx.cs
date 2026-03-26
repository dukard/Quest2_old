using System;
using System.IO;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using ClosedXML.Excel;
using qlibrary5;
using wlibrary;

namespace Quest2.aspx
{
    public partial class reporte3 : System.Web.UI.Page
    {
        DataTable aux,aux1,questions;
        Boolean sindato,ventas_global;
        String sql,tipo,cad,cad2,cad3;
        String[] pedazos1;
        int i;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["rango"] + "  " + Request.QueryString["marca"] + "  " + Request.QueryString["agencia"] + "  " + Request.QueryString["iduser"] + "  " + Request.QueryString["boton"] + "  " + Request.QueryString["boton2"]);
            if ((Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["marca"] != null) || (Request.QueryString["marca"] != "") || (Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["iduser"] != null) || (Request.QueryString["iduser"] != "") || (Request.QueryString["boton"] != null) || (Request.QueryString["boton"] != "") || (Request.QueryString["boton2"] != null) || (Request.QueryString["boton2"] != ""))
            {
                rango.Value = Request.QueryString["rango"];
                marca.Value = Request.QueryString["marca"];
                agencia.Value = Request.QueryString["agencia"];
                iduser.Value = Request.QueryString["iduser"];
                boton.Value = Request.QueryString["boton"];
                boton2.Value = Request.QueryString["boton2"];

                pedazos1 = rango.Value.Split('!');
                if (boton.Value == "true") tipo = "venta";
                else tipo = "postventa";

                sql = "select * from Tpreguntas with (nolock) where marca='" + marca.Value + "' and tipo='" + tipo + "' order by posicion";
                if (get_dato(sql))
                {
                    questions = aux.Copy();
                    nopreg.Value = questions.Rows.Count.ToString();
                    aux.Dispose();
                    cad = "";
                    cad2 = "";
                    cad3 = "ORDEN,FECHA DE ENTREGA,CLIENTE,EMAIL,TELÉFONO,HORARIO DE CONTACTO,CONSULTOR,MODELO,SATISFACCIÓN DEL CLIENTE ENCUESTA DE BUZÓN,AMABILIDAD Y TRANSPARENCIA DEL PERSONAL DEL DISTRIBUIDOR,ATENCIÓN INMEDIATA AL LLEGAR A RECEPCIÓN,ENTREGA EN FECHA Y HORA PROMETIDA,LIMPIEZA DEL VEHÍCULO AL MOMENTO DE LA ENTREGA,SE RESPETO EL PRECIO DEL SERVICIO O REPARACIÓN PACTADO,COMENTARIOS DE LA EXPERIENCIA DE SERVICIO EN ENCUESTA DE BUZÓN,PROPORCIONAR INFORMACIÓN DEL CLIENTE,BIEN A LA PRIMERA,P9 RAZÓN DE FALLO (FRFT),P10 COMENTARIOS TELEFONICOS,CALIFICACION FINAL ENCUESTA DE BUZÓN,TECNICO,QUEJAS,ELOGIOS,HORARIO ENTREGA,TIPO DE CLIENTE,TIPO DE SERVICIO,FECHA DE ENTRADA,VIN,A.Paterno,A.Materno,Nombre de la empresa,Telefono1,Extensión,Telefono2,Extensión2,ILOCALIZABLE,TPU,MARCA";
                    for (i = 0; i < questions.Rows.Count; i++)
                    {
                        cad += "R" + eval1(i + 1) + ",";
                        if (i < (questions.Rows.Count - 3)) cad2 += "R" + eval1(i + 1) + ",";
                    }
                    
                    cad = "id,usuario,invord," + cad + "fecha,hora,invord2";                    
                    if ((marca.Value == "CHEVROLET") && (tipo == "postventa")) cad2 = "id,usuario,invord," + cad2 + "Horario,Datos,Terminar,fecha,hora,invord2";


                    /*if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa")) sql = "select id,usuario,invord,R01,R02,R03,R04,R05,R06,R07,R08,R09,R10,R11,R12,R13,R14,fecha,hora,invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "' order by CONVERT(SmallDateTime, fecha, 103),id";
                    else sql = "select " + cad + " from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "' order by CONVERT(SmallDateTime, fecha, 103),id";
                    */

                    sql = "select " + cad + " from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "' order by CONVERT(SmallDateTime, fecha, 103),id";
                     
                    if (get_dato(sql))
                    {
                        if (boton2.Value == "false")
                        {
                            if ((marca.Value == "CHEVROLET") && (tipo == "postventa")) adecuar_aux2();
                            else adecuar_aux();
                        }   
                        
                        gv.DataSource = aux;
                        gv.DataBind();
                        

                        //////////   start export
                        if (cmd.Value == "export1")
                        {
                            ventas_global = false;
                            var wb = new XLWorkbook();
                            wb.Worksheets.Add(aux, "Tabla");
                            wb.Worksheets.Add(questions, "Preguntas");

                            if ((marca.Value == "MERCEDES BENZ"))
                            {
                                Response.Clear();
                                Response.ClearHeaders();
                                Response.Buffer = true;
                                Response.Charset = "";
                                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                Response.AddHeader("content-disposition", "attachment;filename=Encuestas.xlsx");
                                //Response.ContentEncoding = Encoding.UTF8;
                                using (MemoryStream memoryStream = new MemoryStream())
                                {
                                    memoryStream.Capacity = (int)memoryStream.Length;
                                    wb.SaveAs(memoryStream);
                                    memoryStream.WriteTo(Response.OutputStream);
                                    Response.Flush();
                                    //Response.End();
                                    Response.SuppressContent = true;
                                }
                            }
                            else if ((marca.Value == "KIA") || (marca.Value == "CHRYSLER") || (marca.Value == "FIAT") || (marca.Value == "MITSUBISHI") || (marca.Value == "FORD") || (marca.Value == "NISSAN"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "TLALPAN"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS BOMBAS"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "RUIZ CORTINES"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "NOGALAR"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "CONCORDIA"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS TORRES"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "ALLENDE"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "UNIVERSIDAD"))
                            {
                                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                if (tipo == "venta") ventas_global = true;
                                else ventas_global = false;
                            }
                            else
                            {
                                sql = "select distinct invord from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
                                ventas_global = false;
                            }

                            if (get_dato(sql))
                            {
                                String lalista = "";

                                if (ventas_global)
                                {
                                    for (i = 0; i < aux.Rows.Count; i++) lalista += "INVENTARIO like '" + aux.Rows[i][0].ToString().Trim().Replace(" ", "% %").Replace("  ", "% %") + "' or ";
                                    lalista = lalista.Substring(0, (lalista.Length - 3));
                                }
                                else
                                {
                                    for (i = 0; i < aux.Rows.Count; i++) lalista += aux.Rows[i][0] + ",";
                                    lalista = lalista.Substring(0, (lalista.Length - 1));                                   
                                }

                                aux.Dispose();
                                wfunciones obj = new wfunciones();
                                if (obj.tabla_clientes(tipo, marca.Value, agencia.Value, lalista, ventas_global))
                                {

                                    if (marca.Value == "NISSAN")
                                    {
                                    }
                                    else
                                    {
                                        wb.Worksheets.Add(obj.dt, "Datos_Cliente");
                                        obj.dt.Dispose();
                                        obj = null;
                                    }
                                                                        
                                    Response.Clear();
                                    Response.ClearHeaders();
                                    Response.Buffer = true;
                                    Response.Charset = "";
                                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                                    Response.AddHeader("content-disposition", "attachment;filename=Encuestas.xlsx");
                                    //Response.ContentEncoding = Encoding.UTF8;
                                    using (MemoryStream memoryStream = new MemoryStream())
                                    {
                                        memoryStream.Capacity = (int)memoryStream.Length;
                                        wb.SaveAs(memoryStream);
                                        memoryStream.WriteTo(Response.OutputStream);
                                        Response.Flush();
                                        //Response.End();
                                        Response.SuppressContent = true;
                                    }
                                }
                                else
                                {
                                    Response.Write("Error: " + obj.error);
                                    obj.error = null;
                                    obj = null;
                                }
                            }
                        }
                        
                        ///////////////////////////  end export


                        aux.Dispose();
                        int j = 0,u=0,y=0;

                        if ((marca.Value == "CHEVROLET") && (tipo == "postventa")) cad = cad2;

                        if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa")) cad = cad3;
                        String[] cab = cad.Split(',');
                        cad = "<table id='latabla' class='bordo1' cellspacing='0' cellpadding='0' border='0'>\n<tr style='font-size:15px;background-color:#0C7FA8;color:#FFFFFF'>\n";
                        for (i = 0; i < cab.Length; i++)
                        {
                            ////if (i == 10) j = u + 1;                            

                            if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa"))
                            {
                                cad += "<th align='left'><div class='cabeza'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' /><div style='display:inline-block' alt='" + questions.Rows[j][5] + "' title='" + questions.Rows[j][4] + "' data-title='" + questions.Rows[j][4] + "'>" + cab[i] + "</div></div></th>\n";
                            }
                            else
                            {
                                if ((i > 2) && (i < (questions.Rows.Count + 3)))
                                {
                                    if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa"))
                                    {
                                        if ((i == 8) || (i == 9)) cad += "<th align='left'><div class='cabeza'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' /><div style='display:inline-block' alt='" + questions.Rows[u][5] + "' title='" + questions.Rows[u][4] + "' data-title='" + questions.Rows[u][4] + "'>" + cab[i] + "</div></div></th>\n";
                                        else cad += "<th align='left'><div class='cabeza'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' /><div style='display:inline-block' alt='" + questions.Rows[j][5] + "' title='" + questions.Rows[j][4] + "' data-title='" + questions.Rows[j][4] + "'>" + cab[i] + "</div></div></th>\n";
                                    }
                                    else cad += "<th align='left'><div class='cabeza'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' /><div style='display:inline-block' alt='" + questions.Rows[j][5] + "' title='" + questions.Rows[j][4] + "' data-title='" + questions.Rows[j][4] + "'>" + cab[i] + "</div></div></th>\n";

                                    /*if (i == 7)
                                    {
                                        u = j;
                                        y = i;
                                    }*/
                                    /////////cad += "<th align='left'><div class='cabeza'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' /><div style='display:inline-block' alt='" + questions.Rows[j][5] + "' title='" + questions.Rows[j][4] + "' data-title='" + questions.Rows[j][4] + "'>" + cab[i] + "</div></div></th>\n";
                                    j++;
                                }
                                else
                                {
                                    cad += "<th align='left'><div class='cabeza" + i + "'><img src='../img/sortup.png' class='sorti' alt='' border='0' /><img src='../img/sortdown.png' class='sorti' alt='' border='0' />" + cab[i] + "</div></th>\n";
                                }
                            }
                                                        
                        }
                        cad += "</tr>\n</table>";
                        pan2.Controls.Add(new LiteralControl(cad));                        
                    }
                }
            }
        }

        protected void adecuar_aux()
        {
            int j,k,l;
            DataTable aux2;
            String l1,l2;

            aux2=aux.Copy();
            if (get_dato("select respuesta,valor from Ttiposresp with (nolock) where clave in (select distinct claveresp from Tpreguntas with (nolock) where marca='" + marca.Value + "' and tipo='" + tipo + "')"))
            {
                for (j = 0; j < aux2.Rows.Count; j++)
                {
                    for(k=3;k<(aux2.Columns.Count-2);k++)
                    {
                        for (l = 0; l < aux.Rows.Count; l++)
                        {
                            l1 = aux2.Rows[j][k].ToString();
                            l2 = aux.Rows[l][0].ToString();
                            if (aux2.Rows[j][k].ToString() == aux.Rows[l][0].ToString())
                            {
                                aux2.Rows[j][k] = aux.Rows[l][1];
                                break;
                            }
                        }                            
                    }//end for columnas
                }//end for filas
            }//end getdato

            aux = null;
            aux = aux2.Copy();
            aux2.Dispose();
        }

        protected void adecuar_aux2()
        {
            int i;
            DataTable aux2,aux3;

            string[,] valores = new string[,]
            {
              {"1", "2","3","4","5"},       //p1    5v
              {"0", ".25",".5",".75","1"},  //p2    5v
              {"1", "0","","",""},          //p3    y/n
              {"1", "0","","",""},          //p4    y/n
              {"1", "0","","",""},          //p5    y/n
              {"1", "0","","",""},          //p6    y/n
              {"", "","","",""},            //p7  comentario
              {"1", "0","","",""},          //p8   y/n
              {"", "","","",""},            //p9   horario
              {"", "","","",""},            //p10  datos
              {"", "","","",""},            //
              {"", "","","",""},            //
              {"", "","","",""},            //
              {"0", ".25",".5",".75","1"},   //p1  pero en valores
            };

            aux2 = aux.Copy();

            ////  OBTENER DATOS DEL CLIENTE
            if ((marca.Value == "MERCEDES BENZ"))
            {
                //
            }
            else if ((marca.Value == "KIA") || (marca.Value == "CHRYSLER") || (marca.Value == "FIAT") || (marca.Value == "MITSUBISHI") || (marca.Value == "FORD"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "TLALPAN"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS BOMBAS"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "RUIZ CORTINES"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "NOGALAR"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "CONCORDIA"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "LAS TORRES"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "ALLENDE"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else if ((marca.Value == "CHEVROLET") && (agencia.Value == "UNIVERSIDAD"))
            {
                sql = "select distinct invord2 from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }
            else
            {
                sql = "select distinct invord from Tencuestas with (nolock) where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) and marca='" + marca.Value + "' and agencia='" + agencia.Value + "' and tipoenc='" + tipo + "'";
            }


            if (get_dato(sql))
            {
                String lalista2 = "";
                for (i = 0; i < aux.Rows.Count; i++) lalista2 += aux.Rows[i][0] + ",";
                lalista2 = lalista2.Substring(0, (lalista2.Length - 1));
                aux.Dispose();
                wfunciones obj3 = new wfunciones();
                if (obj3.tabla_clientes(tipo, marca.Value, agencia.Value, lalista2,ventas_global))
                {
                    aux1 = obj3.dt.Copy();                    
                    obj3.dt.Dispose();
                    obj3 = null;
                    aux3 = new DataTable();
                    aux3.Columns.Add("ORDEN", typeof(string));   //1
                    aux3.Columns.Add("FECHA DE ENTREGA", typeof(string));   //2
                    aux3.Columns.Add("CLIENTE", typeof(string));   //3
                    aux3.Columns.Add("EMAIL", typeof(string));   //4
                    aux3.Columns.Add("TELÉFONO", typeof(string));   //5
                    aux3.Columns.Add("HORARIO DE CONTACTO", typeof(string));   //6
                    aux3.Columns.Add("CONSULTOR", typeof(string));    //7
                    aux3.Columns.Add("MODELO", typeof(string));    //8
                    aux3.Columns.Add("SATISFACCIÓN DEL CLIENTE ENCUESTA DE BUZÓN", typeof(string));  //9       pregunta1
                    aux3.Columns.Add("AMABILIDAD Y TRANSPARENCIA DEL PERSONAL DEL DISTRIBUIDOR", typeof(string));   //10     pregunta2
                    aux3.Columns.Add("ATENCIÓN INMEDIATA AL LLEGAR A RECEPCIÓN", typeof(string));   //11     pregunta3
                    aux3.Columns.Add("ENTREGA EN FECHA Y HORA PROMETIDA", typeof(string));   //12    pregunta4
                    aux3.Columns.Add("LIMPIEZA DEL VEHÍCULO AL MOMENTO DE LA ENTREGA", typeof(string));   //13    pregunta5
                    aux3.Columns.Add("SE RESPETO EL PRECIO DEL SERVICIO O REPARACIÓN PACTADO", typeof(string));   //14   pregunta6
                    aux3.Columns.Add("COMENTARIOS DE LA EXPERIENCIA DE SERVICIO EN ENCUESTA DE BUZÓN", typeof(string));   //15   pregunta 7  opinion
                    aux3.Columns.Add("PROPORCIONAR INFORMACIÓN DEL CLIENTE", typeof(string));   //16   pregunta8   permiso
                    aux3.Columns.Add("BIEN A LA PRIMERA", typeof(string));   //17    blanco
                    aux3.Columns.Add("P9 RAZÓN DE FALLO (FRFT)", typeof(string));   //18   blanco
                    aux3.Columns.Add("P10 COMENTARIOS TELEFONICOS", typeof(string));   //19   blanco
                    aux3.Columns.Add("CALIFICACION FINAL ENCUESTA DE BUZÓN", typeof(string));   //20   de la pregunta1 pero en incrementos de .25
                    aux3.Columns.Add("TECNICO", typeof(string));   //21   blanco
                    aux3.Columns.Add("QUEJAS", typeof(string));   //22   blanco
                    aux3.Columns.Add("ELOGIOS", typeof(string));   //23   blanco
                    aux3.Columns.Add("HORARIO ENTREGA", typeof(string));   //24    blanco
                    aux3.Columns.Add("TIPO DE CLIENTE", typeof(string));   //25     blanco
                    aux3.Columns.Add("TIPO  DE SERVICIO", typeof(string));    //26   blanco
                    aux3.Columns.Add("FECHA DE ENTRADA", typeof(string));    //27    fecha entrada sistema
                    /****aux3.Columns.Add("TECNICO", typeof(string));    //28
                    aux3.Columns.Add("QUEJAS", typeof(string));    //29
                    aux3.Columns.Add("ELOGIOS", typeof(string));   //30
                    aux3.Columns.Add("HORARIO ENTREGA", typeof(string));    //31
                    aux3.Columns.Add("TIPO DE CLIENTE", typeof(string));   //32
                    aux3.Columns.Add("TIPO  DE SERVICIO", typeof(string));   //33
                    aux3.Columns.Add("(P6) SI", typeof(string));    //34
                    aux3.Columns.Add("(P6) NO", typeof(string));    //35
                    aux3.Columns.Add("(P6) SIN CITA", typeof(string));   //36
                    aux3.Columns.Add("FECHA DE ENTRADA", typeof(string));   //37****/
                    aux3.Columns.Add("VIN", typeof(string));    //28
                    aux3.Columns.Add("A.Paterno", typeof(string));   //29
                    aux3.Columns.Add("A.Materno", typeof(string));    //30
                    aux3.Columns.Add("Nombre de la empresa", typeof(string));   //31
                    aux3.Columns.Add("Telefono1", typeof(string));    //32
                    aux3.Columns.Add("Extensión", typeof(string));    //33
                    aux3.Columns.Add("Telefono2", typeof(string));    //34
                    aux3.Columns.Add("Extensión2", typeof(string));    //35
                    aux3.Columns.Add("ILOCALIZABLE", typeof(string));   //36
                    aux3.Columns.Add("TPU", typeof(string));    //37
                    aux3.Columns.Add("MARCA", typeof(string));    //38 

                    for (i = 0; i < aux2.Rows.Count; i++)
                    {
                        /*if (aux2.Rows[i][7].ToString().Trim() == "Si")
                        {
                            p6si = "1";
                            p6no = "0";
                            p6na = "0";
                        }
                        else if (aux2.Rows[i][7].ToString().Trim() == "No")
                        {
                            p6si = "0";
                            p6no = "1";
                            p6na = "0";
                        }
                        else if (aux2.Rows[i][7].ToString().Trim() == "No Aplica")
                        {
                            p6si = "0";
                            p6no = "0";
                            p6na = "1";
                        }*/

                        if(agencia.Value=="UNIVERSIDAD") aux3.Rows.Add(aux2.Rows[i][2].ToString().Trim(), datocliente(aux2.Rows[i][2].ToString().Trim(), 19), datocliente(aux2.Rows[i][2].ToString().Trim(), 2), datocliente(aux2.Rows[i][2].ToString().Trim(), 3), datocliente(aux2.Rows[i][2].ToString().Trim(), 5), aux2.Rows[i][11].ToString().Trim(), datocliente(aux2.Rows[i][2].ToString().Trim(), 15), datocliente(aux2.Rows[i][2].ToString().Trim(), 12), valores[0, eval3(aux2.Rows[i][3].ToString().Trim())], valores[1, eval3(aux2.Rows[i][4].ToString().Trim())], valores[2, eval3(aux2.Rows[i][5].ToString().Trim())], valores[3, eval3(aux2.Rows[i][6].ToString().Trim())], valores[4, eval3(aux2.Rows[i][7].ToString().Trim())], valores[5, eval3(aux2.Rows[i][8].ToString().Trim())], aux2.Rows[i][9].ToString().Trim(), valores[7, eval3(aux2.Rows[i][10].ToString().Trim())], "", "", "", valores[13, eval3(aux2.Rows[i][3].ToString().Trim())], "", "", "", "", "", "", datocliente(aux2.Rows[i][2].ToString().Trim(), 17), datocliente(aux2.Rows[i][2].ToString().Trim(), 11), "", "", "", "", "", "", "", "", "", "");
                        else aux3.Rows.Add(aux2.Rows[i][16].ToString().Trim(), datocliente2(aux2.Rows[i][16].ToString().Trim(),17), datocliente2(aux2.Rows[i][16].ToString().Trim(), 2), datocliente2(aux2.Rows[i][16].ToString().Trim(), 4), datocliente2(aux2.Rows[i][16].ToString().Trim(),5), aux2.Rows[i][11].ToString().Trim(), datocliente2(aux2.Rows[i][16].ToString().Trim(), 16), datocliente2(aux2.Rows[i][16].ToString().Trim(),13), valores[0, eval3(aux2.Rows[i][3].ToString().Trim())], valores[1, eval3(aux2.Rows[i][4].ToString().Trim())], valores[2, eval3(aux2.Rows[i][5].ToString().Trim())], valores[3, eval3(aux2.Rows[i][6].ToString().Trim())], valores[4, eval3(aux2.Rows[i][7].ToString().Trim())], valores[5, eval3(aux2.Rows[i][8].ToString().Trim())], aux2.Rows[i][9].ToString().Trim(), valores[7, eval3(aux2.Rows[i][10].ToString().Trim())], "", "", "", valores[13, eval3(aux2.Rows[i][3].ToString().Trim())], "", "", "", "", "", "", datocliente(aux2.Rows[i][2].ToString().Trim(), 18), datocliente2(aux2.Rows[i][2].ToString().Trim(), 7), "", "", "", "", "", "", "", "", "", "");
                    }

                    aux = aux3.Copy();
                    
                }
                else
                {
                    Response.Write("Error: " + obj3.error);
                    obj3.error = null;
                    obj3 = null;
                }
            }
        }

        protected String datocliente(String orden,int pos)
        {
            int i;
            
            for (i = 0; i < aux1.Rows.Count; i++)
            {
                if (orden == aux1.Rows[i][0].ToString().Trim())
                {
                    if (pos == 5)
                    {
                        String cad = "";
                        if (aux1.Rows[i][5].ToString().Trim() != "") cad = aux1.Rows[i][5].ToString().Trim() + ",";
                        if (aux1.Rows[i][6].ToString().Trim() != "") cad += aux1.Rows[i][6].ToString().Trim() + ",";
                        if (aux1.Rows[i][7].ToString().Trim() != "") cad += aux1.Rows[i][7].ToString().Trim() + ",";
                        if (aux1.Rows[i][8].ToString().Trim() != "") cad += aux1.Rows[i][8].ToString().Trim() + ",";
                        if (aux1.Rows[i][9].ToString().Trim() != "") cad += aux1.Rows[i][9].ToString().Trim() + ",";
                        cad = cad.Substring(0, (cad.Length - 1));
                        return cad;
                    }
                    else return aux1.Rows[i][pos].ToString().Trim();
                }
            }
            return "";
        }

        protected String datocliente2(String orden, int pos)
        {
            int i;

            for (i = 0; i < aux1.Rows.Count; i++)
            {
                if (orden == aux1.Rows[i][0].ToString().Trim())
                {
                    if (pos == 5)
                    {
                        String cad = "";
                        if (aux1.Rows[i][5].ToString().Trim() != "") cad = aux1.Rows[i][5].ToString().Trim() + ",";
                        if (aux1.Rows[i][6].ToString().Trim() != "") cad += aux1.Rows[i][6].ToString().Trim() + ",";
                        cad = cad.Substring(0, (cad.Length - 1));
                        return cad;
                    }
                    else return aux1.Rows[i][pos].ToString().Trim();
                }
            }
            return "";
        }

        protected String eval1(int n)
        {
            if (n < 10) return "0" + n;
            else return n.ToString();
        }

        protected int eval3(String dato)
        {
            switch (dato)
            {
                case "Nada Satisfecho": return 0;
                case "Un Poco Satisfecho": return 1;
                case "Algo Satisfecho": return 2;
                case "Muy Satisfecho": return 3;
                case "Completamente Satisfecho": return 4;
                case "Si": return 0;
                case "No": return 1;
                case "No Aplica": return 2;
            }
            return 0;
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                int i;
                Panel div;
                String ids;

                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {

                        for (i = 0; i < gv.HeaderRow.Cells.Count; i++)
                        {
                            gv.HeaderRow.Cells[i].Text = "";
                        }

                        /*for (i = 0; i < (questions.Rows.Count + 6); i++)
                        {
                            gv.HeaderRow.Cells[i].Text = "";
                        }*/
                        ///e.Row.CssClass = "bordo1";                        
                        /*if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa"))
                        {
                            while (i < 48)
                            {
                                gv.HeaderRow.Cells[i].Text = "";
                                i++;
                            }
                        }*/
                    }

                    ids = e.Row.Cells[0].Text.ToString();

                    for (i = 0; i < gv.HeaderRow.Cells.Count; i++)
                    {
                        div = new Panel();
                        div.ID = "nek" + i + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                    }

                    /*for (i = 0; i < (questions.Rows.Count + 6); i++)
                    {
                        div = new Panel();
                        div.ID = "nek" + i + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                    }*/
                    /*if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa"))
                    {
                        div = new Panel();
                        div.ID = "nek" + i + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                        e.Row.Cells[i].Text = "";
                        e.Row.Cells[i].Controls.Add(div);
                        div = null;
                        div = new Panel();
                        div.ID = "nek" + (i+1) + "_" + ids;
                        div.Controls.Add(new LiteralControl(e.Row.Cells[(i + 1)].Text.ToString()));
                        e.Row.Cells[(i + 1)].Text = "";
                        e.Row.Cells[(i + 1)].Controls.Add(div);
                        div = null;
                    }*/
                    /*if ((boton2.Value == "false") && (marca.Value == "CHEVROLET") && (tipo == "postventa"))
                    {
                        while (i < 48)
                        {
                            div = new Panel();
                            div.ID = "nek" + i + "_" + ids;
                            div.Controls.Add(new LiteralControl(e.Row.Cells[i].Text.ToString()));
                            e.Row.Cells[i].Text = "";
                            e.Row.Cells[i].Controls.Add(div);
                            div = null;
                            i++;
                        }
                    }*/

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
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