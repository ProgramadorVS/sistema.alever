using System;       
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Web.Services;

public partial class expediente : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack) // entra por primera vez no es clic en algo
        {

            if (Request.QueryString["experaborra"] != null)
            {
                string xsql = "";
                int expediente = 0;
                expediente = Convert.ToInt32(Request.QueryString["experaborra"]);
                xsql = "UPDATE Datos_Generales SET pendiente=0 WHERE expediente=" + expediente;
                datos d = new datos();
                int x = 0;
                try
                {
                    x = d.EjecutaComando(xsql);
                }
                catch (Exception)
                {
                    this.lb_error.Text = "No se pudo eliminar la espera del expediente " + expediente;
                }
               
            }
            
            
            
            // para que busque al paciente del listado

            Session["nuevacon"] = "True";
            text_nombre.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                "{if ((event.which == 13) || (event.keyCode == 13)) " +
                "{document.getElementById('\"+imgbtn_busca.UniqueID\"').click(); " +
                "return false; }} else {return true}; ");

            //*   if (Request.QueryString["exp"] != null)
            if (Session["exp"] != null)
            {
                // * if (Request.QueryString["exp"].ToString() != "")
                if (Session["exp"].ToString() != "")
                {
                    int exp = 0;
                    //* exp = Convert.ToInt32(Request.QueryString["exp"]);
                    exp = Convert.ToInt32(Session["exp"]);
                    //quitarPendieteConsulta(Request.QueryString["exp"].ToString());


                    //* poner el grid con el exp y el texto de busqueda para que no tarde
                    try
                    {

                        if (Session["busca"] != null && Session["busca"].ToString() != "")
                            {
                            this.text_nombre.Text = Session["busca"].ToString();
                            this.grid_pacientes.DataBind();

                            int ultimaconsulta = 0;
                            if (Session["con"] != null)
                            {
                                ultimaconsulta = Convert.ToInt32(Session["con"]);
                            }
                            else
                            {

                                ultimaconsulta = getultimaconsulta(exp.ToString());
                            }
                            Session["con"] = null;

                            cargarexpediente(exp);
                            cargarConsulta(exp, ultimaconsulta);
                            data_notasevolucion.SelectParameters["Expediente"].DefaultValue = exp.ToString();
                            data_notasevolucion.DataBind();
                            data_notasevolucion.Select(DataSourceSelectArguments.Empty);
                            gvconsultas.DataBind();
                        }
                    }
                    catch (Exception)
                    {
                        Session["busca"] = null;

                        Limpiarexpediente();
                        limpiarConsulta();
                    }
                }
                else
                {
                    Limpiarexpediente();
                    limpiarConsulta();
                }


            }

        }
       

            }
        
        



    protected void imgbtn_busca_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            if (this.text_nombre.Text != null)
            {
                Session["busca"] = this.text_nombre.Text;
            }
            else {
                Session["busca"] = null;
            }
            
            data_pacientes.DataBind();
            grid_pacientes.DataBind();
            grid_pacientes.SelectedIndex = 0;

            if (grid_pacientes.Rows.Count > 0)
            {
                int exp = Convert.ToInt32(grid_pacientes.SelectedDataKey.Value.ToString());
                int ultimaconsulta = getultimaconsulta(exp.ToString());
             
                Session.Add("exp", exp);
                Session.Add("con", ultimaconsulta);
               
            }
            text_nombre.Focus();          
        }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
    }        
    protected void brnAceptarPaicent_Click(object sender, EventArgs e)
    {

    }    
    protected void lbtn_pacienteespera_Click(object sender, EventArgs e)
    {
        try{
        data_pacientes.DataBind();
        grid_pacientes.DataBind();
        //this.mdlPopupPaciente.Show();
        }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
    }
    protected void grid_pacientes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.grid_pacientes, "Select$" + e.Row.RowIndex);
        }
    }

    protected void cargaDatos() {
        try
        {
           
           this.grid_pacientes.DataBind();
            int exp = Convert.ToInt32(grid_pacientes.SelectedDataKey.Value);
            //cargarexpediente(expediente);
            int ultimaconsulta = getultimaconsulta(exp.ToString());

           
            cargarexpediente(exp);
            cargarConsulta(exp, ultimaconsulta);
            Session.Add("exp", exp);
            Session.Add("con", ultimaconsulta);
           
            // int selectedIndex = grid_pacientes.SelectedIndex;
            //  this.text_nombre.Text = grid_pacientes.Rows[selectedIndex].Cells[0].Text;
            }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
    }

    protected void grid_pacientes_SelectedIndexChanged(object sender, EventArgs e)
    {
        cargaDatos();
    }
    protected void gvconsultas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvconsultas, "Select$" + e.Row.RowIndex);
        }
    }
    protected void gvconsultas_SelectedIndexChanged(object sender, EventArgs e)
    {
        try{
        Int32 consulta = Convert.ToInt32(gvconsultas.SelectedDataKey.Value);
        Session.Add("con", consulta);
       
         // carga los datos de la consulta

        cargarConsulta(Convert.ToInt64(Session["exp"]), Convert.ToInt32(Session["con"]));
        //string url = "expediente.aspx?exp=" + Session["exp"].ToString() + "&con=" + consulta;
        //Response.Redirect(url,false);
        }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
    }
    //Cargar datos del expediente en el visor
    public void Limpiarexpediente()
    {
        //new masterclinica().quitarMsqFaltaSeleccionar();
        //Seleccionar ultima insercion
                Session["con"] = null;
                tbexpeidente.Text = "";
                tbnombre.Text = "";
                rblsexo.SelectedIndex = 0;
              
                //Expendiente General
                //   tbedad.Text = datos.Rows[0][3].ToString();

                tbfecharegistro.Text = "";
                fregistroTextBox.Text = "";
                fnacimientoTextBox.Text = "";
                direccionTextBox.Text ="";
                ciudadTextBox.Text = "";
                cpTextBox.Text ="";
                estadoTextBox.Text ="";
                paisTextBox.Text = "";
                tbtelefono.Text = "";
                tbtelefonoa.Text = "";
                txt_whatsapp.Text = "";
                tbemail.Text = "";
               
                padreTextBox.Text ="";
                ocupacionpTextBox.Text = "";
                madreTextBox.Text = "";
                ocupacionmTextBox.Text = "";
                conyugeTextBox.Text = "";
               // ocupacioncTextBox.Text = "";
                recomiendaTextBox.Text = "";
                ResponsableTextBox.Text = "";
                AvisosFirmadosTextBox.Text = "";
                FechaFirmaTextBox.Text = "";
                tbedadActual.Text ="";
            }
          
    public void cargarexpediente(Int32 expediente)
    {
        //new masterclinica().quitarMsqFaltaSeleccionar();
        //Seleccionar ultima insercion
        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {
            string StrComando = "SELECT g.Expediente ,g.Nombre ,g.Sexo ,g.Edad0 ,CONVERT(VARCHAR(10), g.tFing, 103) tFing ,CONVERT(VARCHAR(10), g.tFnac, 103) tFnac ,g.Direccion ,g.Ciudad ,g.cp ,g.Estado ,g.Pais ,g.Ocupacion ,g.Telefono " +
                                ",g.email ,r.Padre ,r.OcupacionPadre ,r.Madre ,r.OcupacionMadre ,r.Conyuge ,r.OcupacionConyuge ,r.Recomienda ,r.Domicilio ,g.telefono2 " +
                                ",g.Bip ,g.email,r.Responsable,g.AvisosFirmados,g.FechaFirma, g.whatsapp " +
                                "FROM Datos_generales g " +
                                " left JOIN Datos_referenciales r on g.Expediente=r.Expediente where g.Expediente=" + expediente;
            //SqlCommand comando = new SqlCommand(StrComando, conexion);
            //conexion.Open();
            SqlDataAdapter adapter = new SqlDataAdapter(StrComando, conexion);
            DataTable datos = new DataTable();
            //SqlDataReader datos2 = new SqlDataReader();
            adapter.Fill(datos);            
            if (datos.Rows.Count > 0)
            {
               
                tbexpeidente.Text = datos.Rows[0][0].ToString();
             
                tbnombre.Text = datos.Rows[0][1].ToString();
                Session["busca"] = tbnombre.Text;

                if (datos.Rows[0]["Sexo"].ToString() == "True")
                {
                    rblsexo.SelectedIndex = 1; // masculino
                }
                else
                {
                    rblsexo.SelectedIndex = 0;//femenino
                }
                //Expendiente General
             //   tbedad.Text = datos.Rows[0][3].ToString();
               
                tbfecharegistro.Text = datos.Rows[0][4].ToString();
                fregistroTextBox.Text = datos.Rows[0][5].ToString();
                fnacimientoTextBox.Text = datos.Rows[0][6].ToString();
                direccionTextBox.Text = datos.Rows[0][7].ToString();
                ciudadTextBox.Text = datos.Rows[0][8].ToString();
                cpTextBox.Text = datos.Rows[0][9].ToString();
                estadoTextBox.Text = datos.Rows[0][10].ToString();
                paisTextBox.Text = datos.Rows[0][11].ToString();
                tbtelefono.Text = datos.Rows[0][12].ToString();
                tbtelefonoa.Text = datos.Rows[0][22].ToString();
                txt_whatsapp.Text = datos.Rows[0][28].ToString();
                tbemail.Text = datos.Rows[0][24].ToString();
                //telefonoTextBox.Text = datos.Rows[0][13].ToString();
                //Expendiente Referenciales
                padreTextBox.Text = datos.Rows[0][14].ToString();
                ocupacionpTextBox.Text = datos.Rows[0][15].ToString();
                madreTextBox.Text = datos.Rows[0][16].ToString();
                ocupacionmTextBox.Text = datos.Rows[0][17].ToString();
                conyugeTextBox.Text = datos.Rows[0][18].ToString();
             //   ocupacioncTextBox.Text = datos.Rows[0][19].ToString();
                recomiendaTextBox.Text = datos.Rows[0][20].ToString();
                ResponsableTextBox.Text = datos.Rows[0][25].ToString();

                if (datos.Rows[0][26].ToString() == "True")
                {
                    AvisosFirmadosTextBox.Text = "SI";
                }
                else {
                    AvisosFirmadosTextBox.Text = "NO";
                }

                FechaFirmaTextBox.Text = datos.Rows[0][27].ToString();

                tbedadActual.Text = new clinica().calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), datos.Rows[0][5].ToString());
            }
            //conexion.Close();
        }
        catch (Exception ex)
        {
            //conexion.Close();
            lb_error.Text = ex.Message;
        }        
    }
    //carga los datos de la consulta (no los datos generales del paciente)
    public void limpiarConsulta()
    {

                        txt_pediente_consulta.Text = "";
                        txt_motivos_consulta.Text = "";
                                                    
                        txt_diagnostico.Text = "";
                        txt_diagnosticoConsultas.Text = "";
                        txt_tratamiento.Text = "";
                        tbedad.Text = "";
                        txtConsulta.Text = "";
             
                        txt_pediente_consulta.Text = "";
                        txt_motivos_consulta.Text = "";
                        txt_diagnostico.Text = "";
                        txt_diagnosticoConsultas.Text = "";
                        txt_tratamiento.Text = "";
                  
    }
    public void cargarConsulta(Int64 expediente, Int64 nconsulta)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
               // string consulta = "select tratamiento,diagnostico,diagnosticoConsultas,notas_de_la_exploracion,sintomas,pendiente,peso,talla,diastolica,sistolica,temperatura,edadactual, Convert(nvarchar,TFecha,103) as TFecha from Notas_Evolucion WHERE Expediente=" + expediente + " and NFecha=" + nconsulta;
                string consulta = "SELECT tratamiento,diagnostico,diagnosticoConsultas,notas_de_la_exploracion,sintomas,pendiente,peso,talla,diastolica,sistolica,temperatura,edadactual, Convert(nvarchar,TFecha,103) as TFecha, Usuarios.NombreUsuario FROM Notas_Evolucion LEFT OUTER JOIN Usuarios ON Notas_Evolucion.Registro = Usuarios.Registro WHERE Expediente=" + expediente + " and NFecha=" + nconsulta;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        txt_pediente_consulta.Text = dt.Rows[0]["pendiente"].ToString();
                        txt_motivos_consulta.Text = dt.Rows[0]["sintomas"].ToString() + " \n " + dt.Rows[0]["notas_de_la_exploracion"].ToString() + " \n Peso:" + dt.Rows[0]["peso"].ToString() + " Talla:" + dt.Rows[0]["talla"].ToString() +
                                                    " T. Arterial:" + dt.Rows[0]["sistolica"].ToString() + "/" + dt.Rows[0]["diastolica"].ToString() + " Temperatura:" + dt.Rows[0]["temperatura"].ToString();
                        txt_diagnostico.Text = dt.Rows[0]["diagnostico"].ToString();
                        txt_diagnosticoConsultas.Text = dt.Rows[0]["diagnosticoConsultas"].ToString();
                        txt_tratamiento.Text = dt.Rows[0]["tratamiento"].ToString();
                        tbedad.Text = dt.Rows[0]["edadactual"].ToString(); // EDAD DE LA VISITA
                        txtConsulta.Text = dt.Rows[0]["TFecha"].ToString();
                        this.txtDoctor.Text = dt.Rows[0]["NombreUsuario"].ToString();
                    }
                    else 
                    {
                        txt_pediente_consulta.Text = "";
                        txt_motivos_consulta.Text ="";
                        txt_diagnostico.Text = "";
                        txt_diagnosticoConsultas.Text = "";
                        txt_tratamiento.Text = "";
                        this.txtDoctor.Text = "";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }        
    }

  //  public void actualizar()
   // {
   //     data_pacientes.UpdateParameters["Expeidente"].DefaultValue = grid_pacientes.SelectedIndex.ToString();
   //     data_pacientes.UpdateParameters["estatus"].DefaultValue = "1";
   //     data_pacientes.Update();
   // }
    public void quitarPendieteConsulta(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "UPDATE Datos_generales SET nuevoing='False', pendiente=0 WHERE Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteScalar();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public int getultimaconsulta(string expediente)
    {
        int regresar = 0;
        try
        {            
            string query = "select NFecha from Notas_Evolucion where Expediente=" + expediente + " Order by NFecha desc";
            datos d = new datos();
            if (d.obtenerdt(query).Rows.Count > 0)
            {
                regresar = Convert.ToInt32(d.obtenerdt(query).Rows[0][0].ToString());
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
        return regresar;
    }
    protected void data_paciente_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
    }

    protected void data_referenciales_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
    }
    protected void data_motivoconsul_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
    }
    protected void data_diagnostico_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
    }
    protected void data_tratamiento_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
    }

    protected void data_pacientes_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {

    }
    protected void data_notasevolucion_Selected(object sender, SqlDataSourceStatusEventArgs e)
    {

    }

    public void ejecutarjsadd(string add)
    {
        //function urlcambiar(add) {
        //    var url = window.location.href;
        //    window.location.href = url + add;   
        //}
        ClientScript.RegisterStartupScript(this.GetType(), "myScript", "<script>javascript:window.location.href=window.location.href+'" + add + "'</script>");
    }

    [WebMethod]
    public static string consultarExpediente(string id)
    {
        string retorna = "";
        try
        {
            datos d = new datos();
            DataTable dt = new DataTable();
            string query = " SELECT TOP 1 [Expediente] " +//0
                            "  ,[Nombre] " +                 //1           
                            "  ,[tFing] " +//2
                            "  ,[tFnac] " +//3
                            "  ,[Sexo] " + //4
                            "  ,[edadactual] " +//5 // edad de la consulta
                            "  ,[Ocupacion] " + //6
                            "  ,[Padre] " +//7
                            "  ,[OcupacionPadre] " + //8
                            "  ,[Madre] " + //9
                            "  ,[OcupacionMadre] " +//10
                            "  ,[Conyuge] " + //11
                            "  ,[OcupacionConyuge] " +//12
                            "  ,[Direccion] " +//13
                            "  ,[Ciudad] " +//14
                            "  ,[Pais] " +//15
                            "  ,[Estado] " + //16
                            "  ,[cp] " + // 17
                            "  ,[Telefono] " + //18
                            "  ,[Telefono2] " +//19
                            "  ,[email] " + //20
                            "  ,[Recomienda] " +//21
                            "  ,[Domicilio]       " + //22
                            "  ,[pendienteconsulta] " + // 23
                            "  ,[campo] " +//24
                            "  ,[diagnostico] " + //25
                            "  ,[tratamiento]"+//26
                            ",[sintomas]" +//27
                            ",[notas_de_la_exploracion]" +//28
                            ",[peso]" +//29
                            ",[talla]" +//30
                            ",[sistolica]" +//31
                            ",[diastolica]" +//32
                            ",[temperatura] " +                       //33
                            ",[cp] " +                       //34
                            "  FROM Vista_Notas_Evolucion_Datos_Generales " +
                            " WHERE Expediente=" + id + " order by NFecha desc ";
      
            dt = d.obtenerdt(query);
      
            for (int i = 0; i < dt.Columns.Count; i++)
            {
               
                retorna = retorna + dt.Rows[0][i].ToString() + "&";
            }

           
            //para ponerme la fecha de la ultima consulta
            query = " SELECT Convert(varchar,TFecha,103) TFecha FROM Notas_Evolucion Where Expediente=" + id + " order by NFecha desc ";
            dt = d.obtenerdt(query);
            // ahora le pongo la ultima consulta
            
            if (dt.Rows.Count != 0)
            {  
                // no es nuevo . se procede a buscar esos datos 
                retorna = retorna + dt.Rows[0]["TFecha"].ToString() + "&"; //35
                // ahora le pongo la edad actual apartir de la fecha de nacimiento
            }
            else {
                retorna = retorna + "&"; //35
            }


            string xfecha = "";
            xfecha = d.ObtenerString("SELECT Convert(varchar,tFnac,103) as tFnac FROM Datos_generales WHERE Expediente='" + id + "'");
            clinica cli = new clinica();

            xfecha = cli.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), xfecha);
            retorna = retorna + xfecha + "&"; //36
            //acaba el div0

            //inica el div1
            retorna = retorna + "@#~<table class=\"mGrid\"><tbody>";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                retorna = retorna + "<tr onmouseover=\"this.style.background = '#CCCCCC';\" onmouseout=\"this.style.background = '#FFFFFF';\" >"; //onclick=\"javascript:__doPostBack('ctl00$ContentPlaceHolder1$gvconsultas','Select$" + i + "')\"
                retorna = retorna + "<td>" + dt.Rows[i][0].ToString() + "</td>";
                retorna = retorna + "</tr>";
            }
            retorna = retorna + "</tbody></table>";
        }
        catch (Exception ex)
        {
            //cls_envioerror envioerror = new cls_envioerror(ex.Message);
            //lberror.Text = "No existe el nombre de usuario o correo electrinico.";
            //ejecutarjs("llama");
            retorna = "";
        }
        return retorna;
    }


}