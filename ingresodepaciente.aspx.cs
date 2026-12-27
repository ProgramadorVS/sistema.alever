using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Globalization;

public partial class ingresodepaciente : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
      
        lb_error.Text = "";
        ibtn_imprime.Attributes.Add("onclick", "return CallPrint('di1')");
       
        if (!Page.IsPostBack)
        {

            text_nombre.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
              "{if ((event.which == 13) || (event.keyCode == 13)) " +
              "{document.getElementById('\"+imgbtn_busca.UniqueID\"').click(); " +
              "return false; }} else {return true}; ");
            cargarsession(); // pone nombre al encabezado del usuario
            verificarCookies();
            PonPaciente();
            }
      
        }
    
    protected void imgbtn_busca_Click(object sender, ImageClickEventArgs e)
    {
        try
        {

            data_pacientes.DataBind();
            grid_pacientes.DataBind();
            grid_pacientes.SelectedIndex = 0;

            if (grid_pacientes.Rows.Count > 0)
            {
                int exp = Convert.ToInt32(grid_pacientes.SelectedDataKey.Value.ToString());
             //   int ultimaconsulta = getultimaconsulta(exp.ToString());

                Session.Add("exp", exp);
             //   Session.Add("con", ultimaconsulta);

            }
            text_nombre.Focus();
        }
        catch (Exception ex)
        {
            lb_error.Text = " " + ex.Message;
        }
    } 


    protected void PonPaciente()
        {

        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        //
        // In a using statement, acquire the SqlConnection as a resource.
        //
        
            if (Session["exp"] != null)
            {
         
           

            using (SqlConnection con = new SqlConnection(connectionString))
            {
            string selectpaciente = "";
            selectpaciente = "select *,Convert(nvarchar,tFing,103) as tFing1,Convert(nvarchar,tFnac,103) as tFnac1 from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente  Where dg.Expediente=" + Session["exp"].ToString();
            using (SqlCommand command = new SqlCommand(selectpaciente, con))
                {
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                    {

                    text_expediente.Text = dt.Rows[0]["Expediente"].ToString();
                    //Session["exp"] = text_expediente.Text;
                    text_fechaIng.Text = dt.Rows[0]["tFing1"].ToString();

                    text_nfechaNac.Text = dt.Rows[0]["tFnac1"].ToString();

                    text_nombreide.Text = dt.Rows[0]["Nombre"].ToString();
                       
                        // fecha ultima consulta
                        string xfecha = "";
                    datos d = new datos();
                    string xsql = "SELECT convert(varchar,max(TFecha),103) as TFECHA1 FROM Notas_Evolucion WHERE (Expediente='" + dt.Rows[0]["Expediente"].ToString() + "')";
                    xfecha = d.ObtenerString(xsql);
                    // fecha ultima consulta
                    text_ultimaconsulta.Text = xfecha;
                    if (dt.Rows[0]["Sexo"].ToString() == "False")
                        {
                        // FALSE ES FEMENINO
                        text_sexo.Text = "Femenino";
                        }
                    else
                        {
                        text_sexo.Text = "Masculino";
                        }

                    clinica c = new clinica();

                    text_edad.Text = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), dt.Rows[0]["tFnac1"].ToString());
                    text_padre.Text = dt.Rows[0]["Padre"].ToString();
                    text_madre.Text = dt.Rows[0]["Madre"].ToString();
                    this.text_Responsable.Text = dt.Rows[0]["Responsable"].ToString();

                    if (dt.Rows[0]["AvisosFirmados"].ToString() == "True")
                        {
                        this.text_AvisosFirmados.Text = "SI";
                        }
                    else
                        {
                        this.text_AvisosFirmados.Text = "NO";
                        }
                    this.text_FechaFirma.Text = dt.Rows[0]["FechaFirma"].ToString();
          //          ReiniciaInfoVacuna();
                    }
                }
            }
      //  cargargridpacientesvacunas(Session["exp"].ToString());

    //    Session.Add("paciente", Session["exp"].ToString());
     //   lbnombre.Text = Session["paciente"].ToString();
     //   Session.Add("cpaciente", Session["exp"].ToString());
     //   grid_vacunas.DataBind();

            }

        }
    protected void grid_pacientes_SelectedIndexChanged(object sender, EventArgs e)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        //
        // In a using statement, acquire the SqlConnection as a resource.
        //
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string selectpaciente ="";
            selectpaciente = "select *,Convert(nvarchar,tFing,103) as tFing1,Convert(nvarchar,tFnac,103) as tFnac1 from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente  Where dg.Expediente=" + grid_pacientes.SelectedDataKey.Value;
            using (SqlCommand command = new SqlCommand(selectpaciente, con))
            {
                SqlDataAdapter da = new SqlDataAdapter(command);
                DataTable dt = new DataTable();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
              
                    text_expediente.Text = dt.Rows[0]["Expediente"].ToString();
                    Session["exp"] = text_expediente.Text;
                    Session["expMostrador"] = text_expediente.Text; 
                    text_fechaIng.Text = dt.Rows[0]["tFing1"].ToString();
                  
                    text_nfechaNac.Text = dt.Rows[0]["tFnac1"].ToString();
                   
                    text_nombreide.Text = dt.Rows[0]["Nombre"].ToString();
                 
                    // fecha ultima consulta
                    string xfecha = "";
                    datos d = new datos();
                    string xsql = "SELECT convert(varchar,max(TFecha),103) as TFECHA1 FROM Notas_Evolucion WHERE (Expediente='" + dt.Rows[0]["Expediente"].ToString() + "')";
                    xfecha = d.ObtenerString(xsql);
                    // fecha ultima consulta
                    text_ultimaconsulta.Text = xfecha;
                    if (dt.Rows[0]["Sexo"].ToString() == "False")
                    {
                        // FALSE ES FEMENINO
                        text_sexo.Text = "Femenino";
                    }
                    else
                    {
                        text_sexo.Text = "Masculino";
                    }

                    clinica c = new clinica();

                    text_edad.Text = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), dt.Rows[0]["tFnac1"].ToString());
                    text_padre.Text = dt.Rows[0]["Padre"].ToString();
                    text_madre.Text = dt.Rows[0]["Madre"].ToString();
                    this.text_Responsable.Text = dt.Rows[0]["Responsable"].ToString();

                    if (dt.Rows[0]["AvisosFirmados"].ToString() == "True")
                    {
                        this.text_AvisosFirmados.Text = "SI";
                    }
                    else
                    {
                        this.text_AvisosFirmados.Text = "NO";
                    }
                    this.text_FechaFirma.Text = dt.Rows[0]["FechaFirma"].ToString();
                    ReiniciaInfoVacuna();
                }
            }
        }
        cargargridpacientesvacunas(grid_pacientes.SelectedRow.Cells[0].Text);
      
        Session.Add("paciente", grid_pacientes.SelectedRow.Cells[0].Text);
        lbnombre.Text = Session["paciente"].ToString();
        Session.Add("cpaciente", grid_pacientes.SelectedDataKey.Value);
        grid_vacunas.DataBind();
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
    protected void grid_pacientes2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.grid_pacientes2, "Select$" + e.Row.RowIndex);
        }
    }
    protected void grid_pacientes2_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ibtn_imprime.Enabled = true;
        string nvacuna = grid_pacientes2.SelectedDataKey.Value.ToString();
        string expe = grid_pacientes2.SelectedRow.Cells[0].Text;
        DateTime fecha = System.DateTime.Now;
        string finico = fecha.ToString("dd/MM/yyyy");
        string ffin = fecha.AddMonths(2).ToString("dd/MM/yyyy");
        Session.Add("exp", expe);
        Session.Add("vac", nvacuna);
        cargargridvacunas(expe, nvacuna);
        lbfoliovacuna.Text = "    " + grid_pacientes2.SelectedRow.Cells[0].Text; ;
        lbnombre.Text = grid_pacientes2.SelectedRow.Cells[1].Text;
        lbfechavacuna.Text = "Fecha: " + finico +" - " + ffin;
        Session["paciente"] = grid_pacientes2.SelectedRow.Cells[1].Text;
     
        }


    public string obtenerUltimoExpediente()
    {
        string expediente = "";
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select MAX(Expediente) From Datos_generales";
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    expediente = command.ExecuteScalar().ToString();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expediente;
    }

    protected void lbtn_modificarexp_Click(object sender, EventArgs e)
        {
        if (Session["expMostrador"]  != null)
            {
            if (Session["expMostrador"].ToString() != "")
                {
                Response.Redirect("~/expediente/fichaingresoMostrador.aspx?exp=" + Session["expMostrador"].ToString());
                }
            }
        }
    protected void btnAceptarEnvio_Click(object sender, EventArgs e)
    {
        try
        {
         
            
           // VALIDAR que el nombre del paciente NO exista, si no me crea un ID sin usar   

            int xcuenta = 0;
           
            datos dat = new datos();


            xcuenta = dat.ObtenerInteger("SELECT count(expediente) FROM Datos_generales WHERE Nombre='" + this.txt_nombre.Text.ToUpper() + "'");
           
            if (xcuenta!=0 ) // quiere decir que SI existe
            {
                this.lb_error.Text = "Ya existe el mismo Nombre de paciente en la base de datos, verifique.";
                    return;
            }
            // fin de la validacion   


           // int xExpediente = 0;


           // xExpediente = dat.ObtenerInteger("SELECT max(expediente) FROM Datos_generales");
          //  xExpediente++;


          /*   DateTime fechanacimiento = DateTime.ParseExact(txt_fnacimiento.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            string fechan = fechanacimiento.ToString("dd/MM/yyyy");


           data_cliente.InsertParameters["Expediente"].DefaultValue = xExpediente.ToString();

            data_cliente.InsertParameters["tFnac"].DefaultValue = fechan;
            data_cliente.InsertParameters["Nombre"].DefaultValue = txt_nombre.Text.ToUpper();
            if (rbl_sexo.SelectedValue == "F")
            {
             
                data_cliente.InsertParameters["Sexo"].DefaultValue = "False";
               
            }
            else
            {
                data_cliente.InsertParameters["Sexo"].DefaultValue = "True";
             
            }
            data_cliente.InsertParameters["tFing"].DefaultValue = DateTime.Now.ToString("dd/MM/yyyy");
            data_cliente.InsertParameters["pendiente"].DefaultValue = "True";
            data_cliente.InsertParameters["TipoPaciente"].DefaultValue = "1";
*/
            //*****************************

            //grabar paciente
            string Nombre = "";
            string Sexo = "";
            string tFnac = "";
            string Direccion = "";
            string Ciudad = "";
            string cp = "";
            string Estado = "";
            string Pais = "";
            string Ocupacion = "";
            string Telefono = "";
            string telefono2 = "";
            string whatsapp = "";
            string Bip = "";
            string email = "";
            string TipoPaciente = "";
            string Edad0 = "";
            string Edad1 = "";
            string nFing = "";
            string nFnac = "";
            string pendienteconsulta = "0";
            string pendiente = "0";
          
            Nombre = txt_nombre.Text.Trim();

            if (this.rbl_sexo.SelectedIndex == -1)
            {
                Sexo = "False";
            }
            else
            {
                if (this.rbl_sexo.SelectedItem.Text == "F")
                {

                    Sexo = "False";
                }
                else
                {

                    Sexo = "True";
                }
            }
             DateTime fechanacimiento = DateTime.ParseExact(txt_fnacimiento.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
           string fechan = fechanacimiento.ToString("dd/MM/yyyy");
           
            tFnac = fechan;
          
            nFnac = fechanacimiento.ToOADate().ToString();
           
            nFing = DateTime.Now.ToOADate().ToString();
          
            clinica c = new clinica();
         
           // TextBox tbedad = (TextBox)(Page.Master.FindControl("txt_edadVisor"));
            Edad0 = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), fechanacimiento.ToString("dd/MM/yyyy"));
            
            Direccion = txt_direecion.Text;
          
            Ciudad = txt_ciudad.Text;
          
            cp = txt_cp.Text;
           
            Estado = txt_estado.Text.ToUpper();
        
            Pais = txt_pais.Text.ToUpper();
          
            Ocupacion = txt_ocupacion.Text.ToUpper();
         
            Telefono = txt_telefono.Text;
            telefono2 = txt_loc.Text;
            whatsapp = txt_whatsapp.Text;
            email = txt_email.Text.ToLower();
                  
            TipoPaciente = ddl_tipo.SelectedValue;
           


        //   datos dat = new datos();

          int xExpediente = 0;


            xExpediente = dat.ObtenerInteger("SELECT max(expediente) FROM Datos_generales");
            xExpediente++;

            string query = "INSERT INTO [Datos_generales] (Expediente,[Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono],[telefono2],[whatsapp], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing]) VALUES " +
                        " (" + xExpediente + ",  UPPER('" + Nombre + "'), '" + Sexo + "', getDate(), Convert(date, '" + tFnac + "',103), UPPER('" + Direccion + "'), UPPER('" + Ciudad + "'), '" + cp + "' " +
                        ", '" + Estado + "', '" + Pais + "', '" + Ocupacion + "', '" + Telefono + "','" + telefono2 + "','"  +  whatsapp + "','" + Bip + "', '" + email + "', '" + TipoPaciente + "' " +
                        ", '" + Edad0 + "', '" + Edad1 + "', " + nFing + ", " + nFnac + ", 'False', " + pendienteconsulta + ", " + pendiente + ", 'True')";
            datos cl = new datos();
            cl.obtenerdt(query);
           
            //grabar expediente        
            string ultimoexp = "";
            //grabar referencales
            ultimoexp = obtenerUltimoExpediente();
            data_referenciales.InsertParameters["Expediente"].DefaultValue = ultimoexp;
            data_referenciales.InsertParameters["Padre"].DefaultValue = txt_padre.Text;
            data_referenciales.InsertParameters["OcupacionPadre"].DefaultValue = txt_ocupacionp.Text;
            data_referenciales.InsertParameters["Madre"].DefaultValue = txt_madre.Text;
            data_referenciales.InsertParameters["OcupacionMadre"].DefaultValue = txt_ocupacionm.Text;
            data_referenciales.InsertParameters["Conyuge"].DefaultValue = txt_conyuge.Text;
            data_referenciales.InsertParameters["OcupacionConyuge"].DefaultValue = txt_ocupacionc.Text;
            data_referenciales.InsertParameters["Recomienda"].DefaultValue = txt_recomienda.Text;
            data_referenciales.InsertParameters["Domicilio"].DefaultValue = txt_domicilior.Text;
            data_referenciales.InsertParameters["Telefono"].DefaultValue = txt_telefonor.Text;
            data_referenciales.InsertParameters["Responsable"].DefaultValue = this.txtResponsable.Text;
            data_referenciales.Insert();
            
            //*****************************

            data_pacientes.DataBind();
            grid_pacientes.DataBind();
            grid_pacientesespera.DataBind();
            this.txt_fnacimiento.Text = "";
            this.txt_nombre.Text = "";
            this.rbl_sexo.SelectedValue = "M";
            this.txt_padre.Text = "";
            this.txt_ocupacionp.Text = "";
            this.txt_madre.Text = "";
            this.txt_ocupacionm.Text = "";
            this.txt_conyuge.Text = "";
            this.txt_ocupacionc.Text = "";
            this.txt_recomienda.Text = "";
            this.txt_domicilior.Text = "";
            this.txt_telefonor.Text = "";
            this.txt_email.Text="";
            this.txt_telefono.Text="";
            this.txt_ocupacion.Text="";
            this.txt_pais.Text="";
            this.txt_estado.Text="";
            this.txt_cp.Text="";
            this.txt_ciudad.Text="";
            this.txt_direecion.Text = "";
            this.txtResponsable.Text = "";
            //lb_error.Text = "termino";
        }
        catch (Exception ex)
        {
            lb_error.Text = "Error: " + ex.Message;
          
        }
    }

    public int getexpediente()
    {
        int expediente = 0;
        //Seleccionar ultima insercion
        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {
            string StrComando = "SELECT MAX(Expediente) FROM [Datos_generales]";
            SqlCommand comando = new SqlCommand(StrComando, conexion);
            conexion.Open();
            expediente = Convert.ToInt32(comando.ExecuteScalar().ToString());
            conexion.Close();
        }
        catch (Exception ex)
        {
            conexion.Close();
            lb_error.Text = ex.Message;
        }
        return expediente;
    }    
    // al dar clic en que doctor se le mandara al paciente ( ACEPTAR )
    protected void btnAceptarEspera_Click(object sender, EventArgs e)
    {        
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            
            string consulta = "Update Datos_generales set pendiente='True' , registro=" + this.DropDownList1.SelectedValue + " WHERE Expediente='" + Session["cpaciente"].ToString() + "'"; 
            using (SqlCommand command = new SqlCommand(consulta, con))
            {
                con.Open();
                command.ExecuteScalar();
                con.Close();
                data_pacientespendientes.DataBind();
                grid_pacientesespera.DataBind();
            }
        }
    }
    protected void lbtn_salir_Click(object sender, EventArgs e)
    {
        //Salir y Quitar Cookies
        Session["exp"] = null;
        Session["expMostrador"] = null;
        Session["con"] = null;
        Session["busca"] = null;
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }
    protected void lbtn_nuevavacuna_Click(object sender, EventArgs e)
    {
        this.mdlPopupVacuna.Show();
    }

    //Metodos de menus y botones ***************************************
    // AL DARLE CLIC EN EL BOTON NUEVA VACUNA EN LA VENTANA DE USUARIO
    protected void btnAceptarVacuna_Click(object sender, EventArgs e)
    {
        //Verificar Usuario
        int verificauser;
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string consulta = "select Registro from Usuarios where Cuenta='" + text_usuario.Text + "' and Password='" + text_contra.Text + "'";
            using (SqlCommand command = new SqlCommand(consulta, con))
            {
                con.Open();
                verificauser = Convert.ToInt32( command.ExecuteScalar());
                con.Close();
            }
        }
        if (verificauser > 1) // SI EXISTE EL USUARIO
        {
            //Entrar a vacunacion
            Session["Registro"] = verificauser;
            string nombrep = "";
            if (Session["paciente"] != null)
            {
                nombrep = Session["paciente"].ToString();
                          
                lb_error.Text = "";
              
                cargarultimavacuna(text_expediente.Text);
             
                ibtn_crearvacuna.Visible = true;
            }
            else
            {
                //Response.Write(@"<script language='javascript'>alert('Falta seleccionar paciente!')</script>");
                lb_error.Text = "Falta seleccionar paciente";
            }
        }
        Session["paciente"] = null;
    }
    protected void lbtn_pacienteespera_Click(object sender, ImageClickEventArgs e)
    {
        txt_pacienteespera.Text = Session["paciente"].ToString();
        this.mdlPopupEspera.Show();
    }
    protected void lbtn_nuevopaciente_Click(object sender, EventArgs e)
    {
        this.txt_fnacimiento.Text = "";
        this.txt_nombre.Text = "";
        this.rbl_sexo.SelectedValue = "M";
        this.mdlPopup.Show();
    }
    protected void ibtn_nuevopaciente_Click(object sender, ImageClickEventArgs e)
    {
        this.txt_fnacimiento.Text = "";
        this.txt_nombre.Text = "";
        this.rbl_sexo.SelectedValue = "M";
        this.mdlPopup.Show();
    }
    protected void ibtn_pacienteespera_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["paciente"] != null)
        {
            txt_pacienteespera.Text = HttpUtility.HtmlDecode(Session["paciente"].ToString());
            this.mdlPopupEspera.Show();
        }
        else
        {
          
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "test", "<script>alert('No se seleccionó a Ningún Paciente');</script>");
        }

    }
    protected void lbtn_pacienteespera_Click1(object sender, EventArgs e)
    {
          if (Session["paciente"] != null)
        {
        txt_pacienteespera.Text = HttpUtility.HtmlDecode(Session["paciente"].ToString());
        this.mdlPopupEspera.Show();
        }
          else
          {
            
              Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "test", "<script>alert('No se seleccionó a Ningún Paciente');</script>");
          }
    }
    
    public void cargargridpacientesvacunas(string nombre)
    {
       
        string nvacuna = "0";
        string nombrep = "%";
        if (nombre != "") { nombrep = nombre; }        
        try
        {
            datos d = new datos();
            //string nvacuna = "";
            DataTable dt = new DataTable();
            string query = "";
            string connombre = "";
            if (nombre != "") { connombre="and dg.Nombre like '" + nombrep + "'"; }
            //Obtener ultima vacuna del expediente

            query = "SELECT dg.Nombre,fv.Expediente,fv.Vacuna " +
                    "FROM Frascos_Vacunas fv join Datos_generales dg on fv.Expediente=dg.Expediente " +
                    "Where Recepcion=1 and fv.Vacuna>36493 " + connombre + // para que no cargue todas
                    "group by fv.Vacuna,dg.Nombre,fv.Expediente " +
                    "order by dg.Nombre ";
            //Llenar Grid con dt segun consulta o sesion
            dt = d.obtenerdt(query);
            if (dt.Rows.Count > 0) {                  
                if (dt.Rows.Count > 0)
                {
                    nvacuna = dt.Rows[0][2].ToString();
                }                
            }
          
            grid_pacientes2.DataSource = dt;
            grid_pacientes2.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }        
    }
    public void cargargridvacunas(string expe,string nvacuna)
    {
        try
        {
            datos d = new datos();
            //string nvacuna = "";
            DataTable dt = new DataTable();
            string query = "";
            //Obtener ultima vacuna del expediente
 
            query = "SELECT ClaveAntigeno as Clave,pc.Nombre,af.Concentracion,af.Dosis,af.Reaccion,af.Vacuna " +
                    ",Acuosa,tipovacuna1,Oral,tipovacuna2,Alergoide,Nasal,convert (varchar,FechaPreparado,103) FechaPreparado, fv.Recepcion " +
                    "FROM Frascos_Vacunas fv " +
                    "join Antigenos_Frascos af on fv.Expediente=af.Frasco " +
                    "join Pruebas_Cutaneas pc on ClaveAntigeno=pc.Clave " +                    
                    "Where fv.Vacuna=" + nvacuna + " and af.Vacuna=" + nvacuna +
                    " order by fv.Vacuna desc,Expediente,Nfecha,ClaveAntigeno"; //" and fv.Vacuna=" + nvacuna + " " +
            //Llenar Grid con dt segun consulta o sesion
            dt = d.obtenerdt(query);
            //LLenar Datos de la vacuna
            check_acuosa.Checked = regresaBool(dt.Rows[0][6].ToString());
            if (dt.Rows[0][7].ToString().Trim() != "") { cbTipovacuna1.Checked = true; } else { cbTipovacuna1.Checked = false; }
            txttipovacuna1.Text = dt.Rows[0][7].ToString();
            check_oral.Checked = regresaBool(dt.Rows[0][8].ToString());
            if (dt.Rows[0][9].ToString().Trim() != "") { cbTipovacuna2.Checked = true; } else { cbTipovacuna2.Checked = false; }
            txttipocavuna2.Text = dt.Rows[0][9].ToString();
            check_alergoide.Checked = regresaBool(dt.Rows[0][10].ToString());
            check_nasal.Checked = regresaBool(dt.Rows[0][11].ToString());

            text_fecha.Text = dt.Rows[0][12].ToString();
            text_frasco.Text = dt.Rows[0][5].ToString();

            bool xrecepcion = false;
            xrecepcion = Convert.ToBoolean(dt.Rows[0][13].ToString());
            if (xrecepcion == false)
            {
                this.chkImpreso.Text = "SI";
            }
            else
            {
                this.chkImpreso.Text = "NO";
            }

            grid_vacunas.DataSource = dt;
            grid_vacunas.DataBind();

            
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    //Visualizar ultima vacuna
    public void cargarultimavacuna(string expe)
    {
        try
        {
            string nvacuna="";
            datos d = new datos();
            //string nvacuna = "";
            DataTable dt = new DataTable();
            string query = "";
            //Obtener ultima vacuna del expediente
            if (expe == "") { expe = "-1"; }
            query = "Select Max(Vacuna) from Frascos_Vacunas where Expediente=" + expe;
            dt = d.obtenerdt(query);
            if (dt.Rows.Count > 0) 
            { 
                nvacuna = dt.Rows[0][0].ToString();
                if (nvacuna != "")
                {
                    if (nvacuna == "") { nvacuna = "-1"; }
                    query = "SELECT ClaveAntigeno as Clave,pc.Nombre,af.Concentracion,af.Dosis,af.Reaccion,af.Vacuna " +
                            ",Acuosa,tipovacuna1,Oral,tipovacuna2,Alergoide,Nasal,convert(varchar,FechaPreparado,103) FechaPreparado,fv.Recepcion " +
                            "FROM Frascos_Vacunas fv " +
                            "join Antigenos_Frascos af on fv.Expediente=af.Frasco " +
                            "join Pruebas_Cutaneas pc on ClaveAntigeno=pc.Clave " +
                            "Where fv.Vacuna=" + nvacuna + " and af.Vacuna=" + nvacuna +
                            " order by fv.Vacuna desc,Expediente,Nfecha,ClaveAntigeno"; //" and fv.Vacuna=" + nvacuna + " " +
                    //Llenar Grid con dt segun consulta o sesion
                    dt = d.obtenerdt(query);
                    //LLenar Datos de la vacuna
                    check_acuosa.Checked = regresaBool(dt.Rows[0][6].ToString());
                    if (dt.Rows[0][7].ToString().Trim() != "") { cbTipovacuna1.Checked = true; } else { cbTipovacuna1.Checked = false; }
                    txttipovacuna1.Text = dt.Rows[0][7].ToString();
                    check_oral.Checked = regresaBool(dt.Rows[0][8].ToString());
                    if (dt.Rows[0][9].ToString().Trim() != "") { cbTipovacuna2.Checked = true; } else { cbTipovacuna2.Checked = false; }
                    txttipocavuna2.Text = dt.Rows[0][9].ToString();
                    check_alergoide.Checked = regresaBool(dt.Rows[0][10].ToString());
                    check_nasal.Checked = regresaBool(dt.Rows[0][11].ToString());
                    DateTime xfecha = DateTime.ParseExact(dt.Rows[0][12].ToString(),"dd/MM/yyyy",null);
                    text_fecha.Text = xfecha.ToString("dd/MM/yyyy");
                    text_frasco.Text = dt.Rows[0][5].ToString();
                    bool xrecepcion =false;
                    xrecepcion = Convert.ToBoolean(dt.Rows[0][13].ToString());
                    if (xrecepcion == false)
                    {
                        this.chkImpreso.Text = "SI";
                    }
                    else
                    {
                        this.chkImpreso.Text = "NO";
                    }
                    
                    
                    grid_vacunas.DataSource = dt;
                    grid_vacunas.DataBind();
                }
                else { lb_error.Text = "No tiene Vacunas anteriores"; }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    protected void ibtn_actudatos_Click(object sender, ImageClickEventArgs e)
    {
       cargargridpacientesvacunas("");
       grid_vacunas.DataBind();
    }

    public void ejecutarjs(string metodojs)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "myScript", "<script>javascript:" + metodojs + ";</script>");
    }

    // BOTON QUE IMPRIME LAS VACUNAS EN LA ETIQUETA

    protected void ibtn_imprime_Click1(object sender, ImageClickEventArgs e)
    {
       
        string folio = "0";
       
        if (lbfoliovacuna.Text != "") { folio = lbfoliovacuna.Text; }
        string query = "UPDATE Frascos_Vacunas SET Recepcion=0 where Vacuna=" + folio;
        datos d = new datos();
        d.obtenerdt(query);
        string nombrep = "";
        if (Session["paciente"] != null) 
        { 
            nombrep = Session["paciente"].ToString();
            cargargridpacientesvacunas(nombrep);
        }
       
        
     
       // SI LA VACUNA YA ESTA IMPRESA ENTONCES NO MANDAR A IMPRIMIR.
      //  if (Session["vac"] == null)
      //  {
      //      Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "test", "<script>alert('NO se puede Mostrar la pantalla de Composición de la Vacuna, ya que no hay una vacuna activa');</script>");
      //  }
      //  else
      //  {

                 ReiniciaInfoVacuna();
                Session["paciente"] = null;
           
          //      abrir = "reportes/repcomposicion.aspx?exp=" + Session["exp"].ToString() + "&vac=" + Session["vac"].ToString() + "";
          //      abreVentana(abrir);
         
     //   }
     //   this.chkImpreso.Text="1"; // ya impresa despues de este boton
    }

    public void ReiniciaInfoVacuna()
    {
        grid_vacunas.DataSource = null;
        grid_vacunas.DataBind();

        check_acuosa.Checked = false;
        cbTipovacuna1.Checked = false;
        txttipovacuna1.Text = "";
        check_oral.Checked = false;
        cbTipovacuna2.Checked = false;
        txttipocavuna2.Text = "";
        check_alergoide.Checked = false;
        check_nasal.Checked = false;

        text_fecha.Text = "";
        text_frasco.Text = "";
        this.chkImpreso.Text = "NO";
        ibtn_crearvacuna.Visible = false;
    }

   
    private void abreVentana(string ventana)
    {
        string Clientscript = "<script>window.open('" +
                              ventana +
                              "')</script>";

        if (!this.IsStartupScriptRegistered("WOpen"))
        {
            this.RegisterStartupScript("WOpen", Clientscript);
        }
    }

    public Boolean regresaBool(string dtbool)
    {
        Boolean regresa = false;
        if (dtbool == "1") { regresa = true; }
        if (dtbool == "True") { regresa = true; }
        return regresa;
    }

    public Boolean verificarCookies()
    {
        Boolean validar = false;
        HttpCookie myCookie = new HttpCookie("clinica");
        myCookie = Request.Cookies["clinica"];
        if (myCookie != null)
        {
            Session.Add("Registro", myCookie.Values["0"].ToString());
            Session.Add("Cuenta", myCookie.Values["1"].ToString());
            Session.Add("Password", myCookie.Values["2"].ToString());
            Session.Add("idTipoUsuario", myCookie.Values["3"].ToString());
            Session.Add("TipoUsuario", myCookie.Values["4"].ToString());
            Session.Add("Recepcion", myCookie.Values["5"].ToString());
            
            validar = true;
        }
        return validar;
    }

    public void cargarsession()
    {
        if (Session["Cuenta"] != null)
        {
            if (Session["Cuenta"].ToString() == "SCA")
            {
                lbbienvanido.Text = "Bienvenido:";
                lbsecion.Text = " Dr. " + Session["Cuenta"].ToString();
            }
            else
            {
                lbsecion.Text = Session["Cuenta"].ToString();
            }
        }
    }

    protected void lbtncerrasecion_Click(object sender, EventArgs e)
    {
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }
    
    //Crear nueva vacuna del anterior registro en el paciente
    # region ValicacionLicensiaArkam3Net

    //Metodo del menu que llama modal para validar si se realiza la nueva vacuna
    protected void lbtn_nuevavacuna_Click1(object sender, EventArgs e)
    {
        this.mdlPopupVacuna.Show();
    }
    //Metodo de herramienta que llama modal para validar si se realiza la nueva vacuna
    protected void ibtn_nuevavacuna_Click(object sender, ImageClickEventArgs e)
    {
        this.mdlPopupVacuna.Show();
    }
    //Guardar Vacuna y Composición, boton de inyeccion
    protected void ibtn_crearvacuna_Click(object sender, ImageClickEventArgs e)
    {
        DateTime fecha = System.DateTime.Now;
        string finico = fecha.ToString("dd/MM/yyyy");
        string ffin = fecha.AddMonths(2).ToString("dd/MM/yyyy");
         
        lbfechavacuna.Text = "Fecha: " + finico + " - " + ffin;
      
        ibtn_crearvacuna.Visible = false;
    
    
        crearnuevavacuna();
    }

    public string crearnuevavacuna()
    {
        string s1="";

        string s2 = "";
        try
        {
            string s3 = obtenerultimofrasco();
            string s4 = "";
            string s5 = "0";
            if ((Request.QueryString["exp"] != null) && Request.QueryString["exp"].ToString() != "")
            {
                if ((Request.QueryString["con"] != null) && Request.QueryString["con"] != "")
                    s5 = Request.QueryString["con"];
                s4 = Request.QueryString["exp"];
            }
            Session["exp"] = s4;
            Session["vac"] = s3;
            s1 = s3;
            lbfoliovacuna.Text = "     " + s3;
           
            string Tipovacuna1 = txttipovacuna1.Text;
            string Tipovacuna2 = txttipocavuna2.Text; 
            DateTime dateTime1 = DateTime.Now;
            string s6 = dateTime1.ToString("dd/MM/yyyy");
            double d = dateTime1.ToOADate();
            string s7 = d.ToString();
            int s8 = 2;
          
            string s10 = obtenerultimofrascoExp(text_expediente.Text);
            if (Session["Registro"] != null)
                s8 = int.Parse(Session["Registro"].ToString());
            s2 = " INSERT INTO Frascos_Vacunas     (Vacuna     ,Expediente     ,NFecha     ,TFecha     ,Acuosa     ,Glicerinada     ,Allpyral     ,tipovacuna1     ,tipovacuna2     ,Alergoide     ,Oral     ,Nasal     ,Preparado     ,FechaPreparado     ,NFechaPreparado     ,Usuario         ,Recepcion)   select " + s1 + "     ,Expediente     ," + s7 + "    ,Convert(date,'" + s6 + "',103)    ,Acuosa     ,Glicerinada     ,Allpyral     ,tipovacuna1     ,tipovacuna2     ,Alergoide     ,Oral     ,Nasal     ,Preparado     ,'" + s6 + "'    ," + s7 + "    ," + s8 + "  ,1 from Frascos_Vacunas where Vacuna=" + s10 + " ";
            datos datos = new datos();
            datos.obtenerdt(s2);
            grabarVacunaComposicion(s1, s10);
            Session.Add("loadgv", "False");
            this.chkImpreso.Text = "NO";
        }
        catch (Exception e)
        {
            string xmensaje = "";
            if (e.Message.Substring(0, 5).ToString() == "dupli")
            {
                xmensaje = "Recuerde primero imprimir la vacuna activa antes de crear una nueva";
                cargargridpacientesvacunas("");
                cargargridvacunas(text_expediente.Text, s1);
            }
            else
            {
                xmensaje = e.Message.ToString();
            }
           
            lb_error.Text = xmensaje;
            s1 = e.Message ;
            Session.Add("loadgv", "False");
            this.chkImpreso.Text = "NO";
        }
        return s1;
      

    }

    public void grabarVacunaComposicion(string Vacuna,string exp)
    {
        try
        {

            string query = "";
            DataTable tablaComposicion = new DataTable();
            
            datos d = new datos();

            query = "INSERT INTO Antigenos_Frascos" +
                    "(Frasco         " +
                    ",ClaveAntigeno  " +
                    ",Concentracion  " +
                    ",Dosis          " +
                    ",Reaccion      " +
                    ",Vacuna)      " +
                    " " +
                    " select Frasco " +
                    ",ClaveAntigeno  " +
                    ",Concentracion  " +
                    ",Dosis          " +
                    ",Reaccion       " +
                    ",'" + Vacuna + "' From Antigenos_Frascos Where Vacuna=(select Max(Vacuna) " +
                    "   From Antigenos_Frascos Where Frasco=" + text_expediente.Text + ") and Frasco=" + text_expediente.Text + "";
            d.obtenerdt(query);
            this.lb_error.Text = "Vacuna Creada Correctamente. ";
            cargargridpacientesvacunas("");
            cargargridvacunas(exp, Vacuna);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public string obtenerultimofrasco()
    {
        string regresar = "";
        datos d = new datos();
        string query = "";
        query = "select max(Vacuna) from Frascos_Vacunas";
        DataTable dt = new DataTable();
        dt = d.obtenerdt(query);
        string nuevonumero = "";
        Int64 numero = 0;
        if (dt.Rows.Count > 0)
        {
            nuevonumero = dt.Rows[0][0].ToString();
            numero = Convert.ToInt64(nuevonumero);
            nuevonumero = (numero + 1).ToString();
        }
        regresar = nuevonumero;
        return regresar;
    }
    public string obtenerultimofrascoExp(string exp)
    {
        string regresar = "";
        datos d = new datos();
        string query = "";
        query = "select max(Vacuna) from Frascos_Vacunas Where Expediente="+ exp;
        DataTable dt = new DataTable();
        dt = d.obtenerdt(query);
        string nuevonumero = "";
       
        if (dt.Rows.Count > 0)
        {
            nuevonumero = dt.Rows[0][0].ToString();                        
        }
        regresar = nuevonumero;
        return regresar;
    }
    
    # endregion

    //Para guardado
    public string regresabit(Boolean cboxtrue)
    {
        string regresa = "0";
        if (cboxtrue) { regresa = "1"; }
        return regresa;
    }

    protected void lbtn_listado_Click(object sender, EventArgs e)
    {
        //Response.Redirect("~/pacientesespera.aspx");
        this.ModalPopupExtender1.Show();
    }

   
    
    protected void ibtn_listapaciente_Click(object sender, ImageClickEventArgs e)
    {
        grid_pacientesespera.DataBind();
        data_pacientespendientes.DataBind();
        ModalPopupExtender1.Show();
    }

    protected void lbtn_reparchivomuertoing_Click(object sender, EventArgs e)
    {
       
       abreVentana("reportes/reportes/reparchivomuertoing.aspx");
    }
    protected void ibtn_monitorcomposicion_Click(object sender, ImageClickEventArgs e)
    {
        abreVentana("reportes/repcomposicion.aspx");
    }

    protected void ibtn_monitorcomposicion_Click(object sender, EventArgs e)
    {
        abreVentana("reportes/repcomposicion.aspx");
    }
  
}
