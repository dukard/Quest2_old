using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using qlibrary5;
using ClosedXML.Excel;
using System.IO;
using wlibrary1;

namespace Quest2.aspx
{
    public partial class vendedores2 : System.Web.UI.Page
    {
        Boolean sindato = false, exportar = false;
        DataTable aux,dt;
        int total = 0, total2 = 0, j;
        String error,depto,tabla="",quien;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                if (cmd.Value == "export")
                {
                    exportar = true;
                    llena();
                }
            }
            else
            {
                if ((Request.QueryString["agencia"] != null) || (Request.QueryString["agencia"] != "") || (Request.QueryString["rango"] != null) || (Request.QueryString["rango"] != "") || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
                {
                    //Response.Write(Request.QueryString["rango"] + "      " + Request.QueryString["agencia"]);
                    rango.Value = Request.QueryString["rango"].ToString();
                    agencia.Value = Request.QueryString["agencia"].ToString();
                    depto = Request.QueryString["depto"];

                    if (depto.Trim() != "")
                    {
                        if (depto.Trim() == "nuevos")
                        {
                            tabla = "tfuentes";
                            quien = "venta";
                        }
                        else if (depto.Trim() == "seminuevos")
                        {
                            tabla = "tfuentes3";
                            quien = "";
                        }
                    }

                    llena();
                }                
            }            
        }

        private void llena()
        {
            String[] pedazos1 = rango.Value.Split('!');
            String[] pedazos2 = agencia.Value.Split('!');

            if (pedazos2[1] == "BOMBAS") pedazos2[1] = "LAS BOMBAS";

            String sql = "";
            int i;

            try
            {
                sql = "select vendedor,count(*) as prospectos from " + tabla + " where marca='" + pedazos2[0] + "' and agencia='" + pedazos2[1] + "' and CONVERT(SmallDateTime,fecha, 103) between CONVERT(SmallDateTime, '" + pedazos1[0] + "/" + pedazos1[1] + "/" + pedazos1[2] + "', 103) and CONVERT(SmallDateTime, '" + pedazos1[3] + "/" + pedazos1[4] + "/" + pedazos1[5] + "', 103) group by vendedor order by vendedor,count(*) desc";

                if (get_dato(sql))
                {
                    gv.DataSource = aux;
                    gv.DataBind();

                    if (bateo(pedazos2[0], pedazos2[1], pedazos1[2] + pedazos1[1] + pedazos1[0], pedazos1[5] + pedazos1[4] + pedazos1[3]))
                    {
                        int total_prosp = 0, total_vtas = 0, parseo, parseo3;
                        float total_ub = 0.0F, parseo2;

                        DataTable cruzado = new DataTable();
                        cruzado.Columns.Add("Vendedor", typeof(string));
                        //cruzado.Columns.Add("Email", typeof(string));
                        cruzado.Columns.Add("Prospectos", typeof(string));
                        cruzado.Columns.Add("% del Total Prospectos", typeof(string));
                        cruzado.Columns.Add("Ventas Reales", typeof(string));
                        cruzado.Columns.Add("% Bateo", typeof(string));
                        cruzado.Columns.Add("Utilidad Bruta", typeof(string));
                        cruzado.Columns.Add("% del Total UB", typeof(string));



                        for (i = 0; i < dt.Rows.Count; i++)
                        {
                            if (int.TryParse(dt.Rows[i][1].ToString(), out parseo)) total_vtas += parseo;
                            if (float.TryParse(dt.Rows[i][2].ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parseo2)) total_ub += parseo2;
                        }

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (int.TryParse(aux.Rows[i][1].ToString(), out parseo)) total_prosp += parseo;
                        }

                        DataRow dr;

                        for (i = 0; i < dt.Rows.Count; i++)
                        {
                            dr = cruzado.NewRow();
                            dr[0] = dt.Rows[i][0].ToString();
                            //dr[1] = dt.Rows[i][1].ToString();
                            if (dt.Rows[i][0].ToString().Trim() == "") dr[1] = "0";
                            else dr[1] = num_pros(dt.Rows[i][0].ToString().Trim());
                            if (int.TryParse(dr[2].ToString(), out parseo))
                            {
                                if (total_prosp > 0) dr[2] = (((float)parseo / (float)total_prosp) * 100).ToString("0.##");
                                else dr[2] = "0.00";
                            }
                            dr[3] = dt.Rows[i][1].ToString();
                            //
                            if (int.TryParse(dr[3].ToString(), out parseo))
                            {
                                if (int.TryParse(dr[1].ToString(), out parseo3))
                                {
                                    if (parseo3 > 0)
                                    {
                                        dr[4] = (((float)parseo / (float)parseo3) * 100).ToString("0.##");
                                    }
                                    else dr[4] = "?";
                                }
                            }
                            dr[5] = dt.Rows[i][2].ToString();
                            if (float.TryParse(dr[5].ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parseo2))
                            {
                                if (total_ub > 0) dr[6] = ((parseo2 / total_ub) * 100).ToString("0.##");
                            }
                            cruzado.Rows.Add(dr);
                        }

                        /*
                        int z;

                        for (i = 0; i < aux.Rows.Count; i++)
                        {
                            if (aux.Rows[i][1].ToString().Trim() == "")
                            {
                                dr = cruzado.NewRow();
                                dr[0] = aux.Rows[i][0].ToString();
                                dr[1] = "";
                                dr[2] = "0";
                                dr[3] = "0.00";
                                dr[4] = "0";
                                dr[5] = "0.00";
                                dr[6] = "0.00";
                                dr[7] = "0.00";
                                cruzado.Rows.Add(dr);
                            }
                            else
                            {
                                z = buscar(aux.Rows[i][1].ToString().Trim());
                                if (z < 0)
                                {
                                    dr = cruzado.NewRow();
                                    dr[0] = aux.Rows[i][0].ToString();
                                    dr[1] = aux.Rows[i][1].ToString();
                                    dr[2] = aux.Rows[i][2].ToString();
                                    if (int.TryParse(dr[2].ToString(), out parseo))
                                    {
                                        if (total_prosp > 0) dr[3] = (((float)parseo / (float)total_prosp) * 100).ToString("0.##");
                                        else dr[3] = "0.00";
                                    }
                                    dr[4] = "0";
                                    dr[5] = "0.00";
                                    dr[6] = "0.00";
                                    dr[7] = "0.00";
                                    cruzado.Rows.Add(dr);
                                }
                            }
                        }
                        

                        dr = cruzado.NewRow();
                        dr[0] = "";
                        dr[1] = "TOTALES:";
                        dr[2] = total_prosp.ToString();
                        dr[3] = "";
                        dr[4] = total_vtas.ToString();
                        dr[5] = "";
                        dr[6] = total_ub.ToString();
                        dr[7] = "";
                        cruzado.Rows.Add(dr);

                        */
                        
                        gv3.DataSource = cruzado;
                        gv3.DataBind();                        
                        gv2.DataSource = dt;
                        gv2.DataBind();
                        //gv3.DataSource = dt;
                        //gv3.DataBind();
                    }//end bateo
                    
                    if (exportar)
                    {
                        var wb = new XLWorkbook();
                        wb.Worksheets.Add(aux, "Vendedores");
                        Response.Clear();
                        Response.ClearHeaders();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=Vendedores.xlsx");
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
                        exportar = false;
                    }
                }//end get dato
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        String num_pros(String nombre_del_vendedor)
        {
            int g;
            
            for (g = 0; g < aux.Rows.Count; g++)
            {
                if (aux.Rows[g][0].ToString() == nombre_del_vendedor) return aux.Rows[g][1].ToString();
            }
            
            return "0";
        }

        int buscar(String email)
        {
            int g;

            for (g = 0; g < dt.Rows.Count; g++)
            {
                if (dt.Rows[g][1].ToString() == email) return g;
            }

            return -1;
        }

        private Boolean bateo(String marca, String agencia,String fec_ini,String fec_fin)
        {
            wfunciones1 obj = new wfunciones1();
            if (obj.conexion3(quien, marca, agencia,fec_ini,fec_fin))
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
                    if (obj.conexion3(quien, marca, agencia, fec_ini, fec_fin))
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

        private String val1(String fecha, String agencia)
        {
            String[] pedazos = agencia.Split('%');
            int z;

            for (z = 0; z < aux.Rows.Count; z++)
            {
                if ((fecha == aux.Rows[z][2].ToString()) && (pedazos[0] == aux.Rows[z][0].ToString()) && (pedazos[1] == aux.Rows[z][1].ToString()))
                {
                    return aux.Rows[z][3].ToString();
                }
            }

            return "0";
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.DataItemIndex > -1)
            {
                /*if (e.Row.DataItemIndex == 0)
                {
                    gv.HeaderRow.Cells[0].Text = "Id";
                    gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                    gv.HeaderRow.Cells[1].Text = "Marca";
                    gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                    gv.HeaderRow.Cells[2].Text = "Agencia";
                    gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                }*/

                //e.Row.Cells[j].Text = e.Row.Cells[j].ToString("00.00");                
                //e.Row.Cells[j].HorizontalAlign = HorizontalAlign.Center;
                //e.Row.Cells[(j + 1)].HorizontalAlign = HorizontalAlign.Center;
            }
        }

        protected void data_enlace2(object sender, GridViewRowEventArgs e)
        {
        }

        protected void data_enlace3(object sender, GridViewRowEventArgs e)
        {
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