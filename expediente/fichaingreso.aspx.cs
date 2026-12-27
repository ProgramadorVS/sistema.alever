using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class fichaingresoO : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {            
            if (!Page.IsPostBack) // es que entra desde otra pagina
            {
                // le pongo ahora la session del expediente que esta agarrando 
                if (Request.QueryString["exp"]!=null)
                {
                    Session["exp"] = Request.QueryString["exp"].ToString();
                }
                this.txt_nombre.Focus();
                if (Request.QueryString["exp"] != null)
                {
                    if (Request.QueryString["exp"].ToString() != "")
                    {
                      
                                           
                        if (Request.QueryString["ing"]!=null)
                        {
                            if (Request.QueryString["ing"].ToString() == "False")
                            {
                                // si ya es paciente mete a la consulta nueva
                                Session["nuevacon"] = "True";
                                  // para que no marque error al momento de jalar a un paciente en espera 
                        // cuando antes ya estaba la session de consulta activa
                                Session["con"] = null;
                                Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"].ToString(),false);
                            }
                            else
                            {
                                // si es primera vez me mete a ponerle los datos del expediente ES NUEVO PACIENTE
                                Session["con"] = null;
                                string exp = Request.QueryString["exp"].ToString();
                                llenarFicha(exp);
                                quitarPendieteConsulta(exp);
                                //llenarSession(exp);
                            }
                        }
                        else
                        {
                            // se mete directamente a cambiar el expediente porque es un paciente que ya esta


                            string exp = Request.QueryString["exp"].ToString();
                            llenarFicha(exp);
                            quitarPendieteConsulta(exp);
                            //llenarSession(exp);
                        }
                    }
                }
                else
                {
                    if (Request.QueryString["exp"] != null)
                        {
                            if (Request.QueryString["ing"].ToString() != "")
                            {
                                string exp = Request.QueryString["exp"].ToString();
                                
                                if (Request.QueryString["ing"] != null)
                                {
                                    if (Request.QueryString["ing"].ToString() == "False")
                                    {
                                        // esas lineas son para que no marque error si antes entro a una consulta 
                                        // y ahora esta intentando entrar desde paciente en espera
                                        Session["nuevacon"] = "True";
                                        Session["con"] = null;
                                        Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"].ToString(), false);
                                    }
                                    else
                                    {                                        
                                        llenarFicha(exp);
                                        quitarPendieteConsulta(exp);
                                        
                                    }
                                }
                            }
                        }
                }
            } 
            lb_error.Text="";
           
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }    
    public void llenarFicha(string expediente)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        
        try
        {
            lb_error.Text = "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //string expediente = Request.QueryString["expediente"].ToString();
                string consulta = "select *,Convert(varchar, dg.tFnac,103) as fechanacimiento from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente where dg.Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    //text_expediente.Text = tds.Tables[0].Rows[0]["clave"].ToString();
                    txt_nombre.Text = dt.Rows[0]["Nombre"].ToString();
                    if (dt.Rows[0]["Sexo"].ToString() == "True")
                    {
                        rbl_sexo.SelectedValue = "MASCULINO";
                    }
                    else
                    {
                        rbl_sexo.SelectedValue = "FEMENINO";
                    }
                    
                    string fecha = dt.Rows[0]["fechanacimiento"].ToString();
                    DateTime fechan = DateTime.ParseExact(fecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    string fechanacimiento = fechan.ToString("dd/MM/yyyy");                        
                    txt_fnacimiento.Text = fechanacimiento;                 
                    txt_direecion.Text = dt.Rows[0]["Direccion"].ToString().ToUpper();
                    txt_ciudad.Text = dt.Rows[0]["Ciudad"].ToString().ToUpper();
                    txt_cp.Text = dt.Rows[0]["cp"].ToString();
                    txt_estado.Text = dt.Rows[0]["Estado"].ToString().ToUpper();
                    txt_pais.Text = dt.Rows[0]["Pais"].ToString().ToUpper();
                    txt_ocupacion.Text = dt.Rows[0]["Ocupacion"].ToString().ToUpper();
                    txt_telefono.Text = dt.Rows[0]["Telefono"].ToString().ToUpper();
                    txt_loc.Text = dt.Rows[0]["telefono2"].ToString().ToUpper();
                    txt_whatsapp.Text = dt.Rows[0]["whatsapp"].ToString().ToUpper();
                    txt_email.Text = dt.Rows[0]["email"].ToString().ToLower();
                    ddl_tipo.SelectedValue= dt.Rows[0]["TipoPaciente"].ToString();
                    txt_padre.Text = dt.Rows[0]["Padre"].ToString();
                    txt_ocupacionp.Text = dt.Rows[0]["OcupacionPadre"].ToString();
                    txt_madre.Text = dt.Rows[0]["Madre"].ToString();
                    txt_ocupacionm.Text = dt.Rows[0]["OcupacionMadre"].ToString();
                    txt_conyuge.Text = dt.Rows[0]["Conyuge"].ToString();
                    txt_ocupacionc.Text = dt.Rows[0]["OcupacionConyuge"].ToString();
                    txt_recomienda.Text = dt.Rows[0]["Recomienda"].ToString();
                    txt_domicilior.Text = dt.Rows[0]["Domicilio"].ToString();
                    txt_telefonor.Text = dt.Rows[0]["Telefono1"].ToString();
                    this.txtResponsable.Text = dt.Rows[0]["Responsable"].ToString();
                    //llenarSession(expediente);
                }
            }            
        }
        catch (Exception ex)
        {
            lb_error.Text = lb_error.Text + ex.Message;
        }
    }
   
    public string guardarFicha()
    {        
        string ultimoexp="";
        try
        {
            if (txt_nombre.Text != "" && txt_fnacimiento.Text != "" && txt_fnacimiento.Text != "  /  /    ") 
            {
                if (new clinica().verificarPersona(txt_nombre.Text, txt_fnacimiento.Text))
                {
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
                    //data_expediente.InsertParameters["Nombre"].DefaultValue = txt_nombre.Text;
                    Nombre = txt_nombre.Text.Trim();
                    if (rbl_sexo.SelectedItem.Text == "F")
                    {
                        //data_expediente.InsertParameters["Sexo"].DefaultValue = "True";
                        Sexo = "False";
                    }
                    else
                    {
                        //data_expediente.InsertParameters["Sexo"].DefaultValue = "False";
                        Sexo = "True";
                    }
                    DateTime fechanacimiento = DateTime.ParseExact(txt_fnacimiento.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    string fechan = fechanacimiento.ToString("dd/MM/yyyy");
                    //data_expediente.InsertParameters["tFnac"].DefaultValue = DateTime.Now.ToString();
                    tFnac = fechan;
                    //data_expediente.UpdateParameters["nFing"].DefaultValue = "0";            

                    //data_expediente.InsertParameters["nFnac"].DefaultValue = fechanacimiento.ToOADate().ToString();
                    nFnac = fechanacimiento.ToOADate().ToString();
                    //data_expediente.InsertParameters["nFing"].DefaultValue = DateTime.Now.ToOADate().ToString();
                    nFing = DateTime.Now.ToOADate().ToString();
                    //int a, m, d;
                    //d = Convert.ToInt32(txt_fnacimiento.Text.Substring(0, 2));
                    //m = Convert.ToInt32(txt_fnacimiento.Text.Substring(3, 2));
                    //a = Convert.ToInt32(txt_fnacimiento.Text.Substring(6, 4));
                    clinica c = new clinica();
                    //data_expediente.InsertParameters["edad0"].DefaultValue = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), fechanacimiento.ToString("dd/MM/yyyy")); 
                    TextBox tbedad = (TextBox)(Page.Master.FindControl("txt_edadVisor"));
                    Edad0 = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), fechanacimiento.ToString("dd/MM/yyyy"));
                    //data_expediente.InsertParameters["Direccion"].DefaultValue = txt_direecion.Text;
                    Direccion = txt_direecion.Text;
                    //data_expediente.InsertParameters["Ciudad"].DefaultValue = txt_ciudad.Text;
                    Ciudad = txt_ciudad.Text;
                    //data_expediente.InsertParameters["cp"].DefaultValue = txt_cp.Text;
                    cp = txt_cp.Text;
                    //data_expediente.InsertParameters["Estado"].DefaultValue = txt_estado.Text;
                    Estado = txt_estado.Text.ToUpper();
                    //data_expediente.InsertParameters["Pais"].DefaultValue = txt_pais.Text;
                    Pais = txt_pais.Text.ToUpper();
                    //data_expediente.InsertParameters["Ocupacion"].DefaultValue = txt_ocupacion.Text;
                    Ocupacion = txt_ocupacion.Text.ToUpper();
                    //data_expediente.InsertParameters["Telefono"].DefaultValue = txt_telefono.Text;
                    Telefono = txt_telefono.Text;
                    telefono2 = txt_loc.Text;
                    whatsapp = txt_whatsapp.Text;
                    //data_expediente.InsertParameters["email"].DefaultValue = txt_email.Text;
                    email = txt_email.Text.ToLower();
                    //data_expediente.InsertParameters["TipoPaciente"].DefaultValue = ddl_tipo.SelectedValue;            
                    TipoPaciente = ddl_tipo.SelectedValue;
                    //data_expediente.Insert();
                   
                    
                    datos dat = new datos();

                    int xExpediente = 0;


                    xExpediente = dat.ObtenerInteger("SELECT max(expediente) FROM Datos_generales");
                    xExpediente++;

                    string query = "INSERT INTO [Datos_generales] (Expediente,[Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [telefono2],[Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing]) VALUES " +
                                " (" + xExpediente + ",  UPPER('" + Nombre + "'), '" + Sexo + "', getDate(), Convert(date, '" + tFnac + "',103), UPPER('" + Direccion + "'), UPPER('" + Ciudad + "'), '" + cp + "' " +
                                ", '" + Estado + "', '" + Pais + "', '" + Ocupacion + "', '" + Telefono + "','" + telefono2 +"', '" + Bip + "', '" + email + "', '" + TipoPaciente + "' " +
                                ", '" + Edad0 + "', '" + Edad1 + "', " + nFing + ", " + nFnac + ", 'False', " + pendienteconsulta + ", " + pendiente + ", 'True')";
                    datos cl = new datos();
                    cl.obtenerdt(query);
                    Session["con"] = null;
                    //grabar expediente        
                    //data_expediente.InsertParameters["paciente"].DefaultValue = obtenerUltimoPaciente();
                    //data_expediente.InsertParameters["medico"].DefaultValue = Session["medico"].ToString();
                    //data_expediente.Insert();
                    //grabar referencales
                    ultimoexp =  obtenerUltimoExpediente();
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
                    data_referenciales.InsertParameters["Responsable"].DefaultValue =this.txtResponsable.Text;
                    data_referenciales.Insert();
                    Session.Add("exp", ultimoexp);
                }
                else { lb_error.Text = "Ya existe un Expediente con ese Nombre y Fecha de nacimiento. Si no se visualiza, puede buscarlo en Archimo muerto."; }
            }            
        }        
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return ultimoexp;
    }    
    public void actulizarFicha(string expediente)
    {           
        try
        {
            //actulizar paciente            
            //data_expediente.UpdateParameters["clave"].DefaultValue = obtenerPaciente(expediente);
            data_expediente.UpdateParameters["Nombre"].DefaultValue = txt_nombre.Text;
            if (rbl_sexo.SelectedItem.Text == "F")
            {
                data_expediente.UpdateParameters["Sexo"].DefaultValue = "False";
            }
            else
            {
                data_expediente.UpdateParameters["Sexo"].DefaultValue = "True";
            }
            DateTime fechanacimiento = DateTime.ParseExact(txt_fnacimiento.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture); 
            data_expediente.UpdateParameters["tFnac"].DefaultValue = fechanacimiento.ToString();
            //int a, m, d;
            //d = Convert.ToInt32(txt_fnacimiento.Text.Substring(0, 2));
            //m = Convert.ToInt32(txt_fnacimiento.Text.Substring(3, 2));
            //a = Convert.ToInt32(txt_fnacimiento.Text.Substring(6, 4));
            clinica c = new clinica();
            TextBox tbedad = (TextBox)(Page.Master.FindControl("txt_edadVisor"));
            data_expediente.UpdateParameters["edad0"].DefaultValue = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"),fechanacimiento.ToString("dd/MM/yyyy")); //txt_edadVisor.Text; // calcularedad(a, m, d, DateTime.Now);            
            data_expediente.UpdateParameters["nFnac"].DefaultValue = fechanacimiento.ToOADate().ToString();
            data_expediente.UpdateParameters["Borrado"].DefaultValue = "False";
            data_expediente.UpdateParameters["Direccion"].DefaultValue = txt_direecion.Text;
            data_expediente.UpdateParameters["Ciudad"].DefaultValue = txt_ciudad.Text;
            data_expediente.UpdateParameters["cp"].DefaultValue = txt_cp.Text;
            data_expediente.UpdateParameters["Estado"].DefaultValue = txt_estado.Text;
            data_expediente.UpdateParameters["Pais"].DefaultValue = txt_pais.Text;
            data_expediente.UpdateParameters["Ocupacion"].DefaultValue = txt_ocupacion.Text;
            data_expediente.UpdateParameters["Telefono"].DefaultValue = txt_telefono.Text;
            data_expediente.UpdateParameters["telefono2"].DefaultValue = this.txt_loc.Text;
            data_expediente.UpdateParameters["whatsapp"].DefaultValue = this.txt_whatsapp.Text;
            data_expediente.UpdateParameters["email"].DefaultValue = txt_email.Text;
            data_expediente.UpdateParameters["TipoPaciente"].DefaultValue = ddl_tipo.SelectedValue;


            data_expediente.Update();
            //actulizar referencales    
            if (verificarReferenciales(expediente))
            {                
                data_referenciales.UpdateParameters["Padre"].DefaultValue = txt_padre.Text ;
                data_referenciales.UpdateParameters["OcupacionPadre"].DefaultValue = txt_ocupacionp.Text;
                data_referenciales.UpdateParameters["Madre"].DefaultValue = txt_madre.Text;
                data_referenciales.UpdateParameters["OcupacionMadre"].DefaultValue = txt_ocupacionm.Text;
                data_referenciales.UpdateParameters["Conyuge"].DefaultValue = txt_conyuge.Text;
                data_referenciales.UpdateParameters["OcupacionConyuge"].DefaultValue = txt_ocupacionc.Text;
                data_referenciales.UpdateParameters["Recomienda"].DefaultValue = txt_recomienda.Text;
                data_referenciales.UpdateParameters["Domicilio"].DefaultValue = txt_domicilior.Text;
                data_referenciales.UpdateParameters["Telefono"].DefaultValue = txt_telefonor.Text;
                data_referenciales.UpdateParameters["Responsable"].DefaultValue = this.txtResponsable.Text;
                data_referenciales.Update();           
            }
            else
            {
                data_referenciales.InsertParameters["Expediente"].DefaultValue = expediente;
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
            }

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        } 

    }   
    protected void ibtn_visor_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/expediente.aspx");
    }
    protected void lbtn_salir_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/default.aspx");
        //eliminar cookies
    }
    protected void lbtn_agregarantecedentes_Click(object sender, EventArgs e)
    {
        guardar();
        if (Session["exp"]!=null)
        {
            guardarantecedentes(Session["exp"].ToString());
            data_antecedentes.DataBind();
            grid_antecedentes.DataBind();
            txt_medico.Text = "";
            txt_fecha.Text = "";
            txt_tratamiento.Text = "";
        }
    }
    public string obtenerUltimoPaciente() 
    {
        string clave="";
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;       
        using (SqlConnection con = new SqlConnection(connectionString))
        {            
            string consulta = "select MAX(clave) From paciente";
            using (SqlCommand command = new SqlCommand(consulta, con))
            {
                con.Open();
                clave = command.ExecuteScalar().ToString();
                con.Close();
            }
        }
        return clave;
    }
    public string obtenerPaciente(string expediente)
    {
        
        string clave = "";
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select paciente From expediente Where expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    clave = command.ExecuteScalar().ToString();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return clave;
    }
    public string obtenerUltimoExpediente()
    {
        string expediente="";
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
    public Boolean verificarReferenciales(string expediente)
    {
        Boolean refe=false ;
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select count(*) from Datos_referenciales where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                    {
                        refe = true;
                    }
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return refe;
    }
    public void guardarantecedentes(string expediente)
    {
        try
        {
            if (txt_medico.Text != "" && txt_fecha.Text != "" && txt_tratamiento.Text!="")
            {
            data_antecedentes.InsertParameters["expediente"].DefaultValue = expediente;
            data_antecedentes.InsertParameters["medico"].DefaultValue = txt_medico.Text;
            data_antecedentes.InsertParameters["fecha"].DefaultValue = txt_fecha.Text;
            data_antecedentes.InsertParameters["trataexam"].DefaultValue = txt_tratamiento.Text;
            data_antecedentes.Insert();
            data_antecedentes.DataBind();
            //grid_antecedentes.DataBind();
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void quitarPendieteConsulta(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "UPDATE Datos_generales SET nuevoing='False',pendiente=0 WHERE Expediente=" + expediente;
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
    protected void ibtn_consulta_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/consulta.aspx");
    }
    /*public void llenarAlergia()
    {
        Session.Add("alergico", txt_alegicoVisor.Text);
    } */

    /*public string calcularedad(int a, int m, int d, DateTime fechaactual)
    //{
    //    string edad = "";
    //    TimeSpan fechan;
    //    fechan = fechaactual.Subtract(new DateTime(a, m, d));
    //    string[] edad1;
    //    string edad2 = (fechan.TotalDays / 365).ToString();
    //    edad1 = edad2.Split('.');
    //    string an = edad1[0].ToString();
    //    string me = (Convert.ToInt64(edad1[1].ToString().Substring(0, 2)) / 12).ToString();
    //    string[] dia1;
    //    dia1 = me.Split('.');
    //    if (dia1.Count() == 1)
    //    {
    //        edad = an + "a " + me + "m ";
    //    }
    //    else
    //    {
    //        string dia = (Convert.ToInt64(dia1[1].ToString().Substring(0, 2)) / 12).ToString();
    //        edad = an + "a " + me + "m " + dia + "d";
    //    }

    //    return edad;
    }*/

    public void guardar()
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                string exp = Session["exp"].ToString();
                actulizarFicha(exp);
                Session.Add("exp", exp);
                llenarFicha(exp);
                
                
                Response.Redirect("fichaingreso.aspx?exp=" + exp, false);
            }
        }
        else
        {
            if (txt_nombre.Text == "" || txt_fnacimiento.Text == "" || rbl_sexo.SelectedValue == "")
            {
                lb_error.Text = "Faltan datos por capturar.";
            }
            else
            {
                lb_error.Text = "";
                string exp = guardarFicha();
                if (exp != "")
                {
                    Session.Add("exp", exp);
                    llenarFicha(exp);
                    
                    //llenarSession(exp);
                    Response.Redirect("fichaingreso.aspx?exp=" + exp,false);
                }
            }
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                actulizarFicha(Session["exp"].ToString());
            }
        }
        else
        {
            if (txt_nombre.Text == "" || txt_fnacimiento.Text == "" || rbl_sexo.SelectedValue == "")
            {
                lb_error.Text = "Faltan datos por capturar.";
            }
            else
            {
                lb_error.Text = "";
                string exp = guardarFicha();
                if (exp != "")
                {
                    //Response.Redirect("fichaingreso.aspx?exp=" + exp);
                }
            }
        }
    }
    
    protected void LinkButton2_Click(object sender, EventArgs e)
    {

        Response.Redirect("grafica.aspx");
    }

    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {
        guardar();
    }

    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
            guardarCerrar();
        }
    }

    //protected void rbl_sexo_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (rbl_sexo.SelectedIndex == 0)
    //    {
    //        txt_sexoVisor.Text = "Femenino";
    //    }
    //    else { txt_sexoVisor.Text = "Masculino"; }
    //}
    
    public void cargaralergicoa(string expediente)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string query = "select * from Medio_Ambiente Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
        string alergico = "";
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["Ampenicilina"].ToString() == "1") { alergico = alergico + "PENICILINA" + " | "; }
            if (dt.Rows[0]["Amsulfas"].ToString() == "1") { alergico = alergico + "SULFAS" + " | "; }
            if (dt.Rows[0]["Ammacrolidos"].ToString() == "1") { alergico = alergico + "MACROLIDOS" + " | "; }
            if (dt.Rows[0]["Amasa"].ToString() == "1") { alergico = alergico + "ASA" + " | "; }
            if (dt.Rows[0]["Amdipirona"].ToString() == "1") { alergico = alergico + "DIPIRONA" + " | "; }
            if (dt.Rows[0]["Amaminoglocucido"].ToString() == "1") { alergico = alergico + "AMINOGLOCUCIDOS" + " | "; }
            if (dt.Rows[0]["Ammedios_de_contraste"].ToString() == "1") { alergico = alergico + "MEDIOS DE CONTRASTE" + " | "; }
            if (dt.Rows[0]["Amanestesicos"].ToString() == "1") { alergico = alergico + "ANESTESICOS" + " | "; }
            if (dt.Rows[0]["Amaines"].ToString() == "1") { alergico = alergico + "AINES" + " | "; }
            if (dt.Rows[0]["Amquinolonas"].ToString() == "1") { alergico = alergico + "QUINOLONA" + " | "; }
            if (dt.Rows[0]["Amotros"].ToString() == "1") { alergico = alergico + dt.Rows[0]["Amotros1"].ToString().ToUpper(); }
        }
        //for(int i =0;i<dt.Rows.Count;i++)
        //{
        //    alergico= alergico + "\r\n" + dt.Rows[i][0].ToString();
        //}
        Session.Add("alergico", alergico);

        //txt_alegicoVisor.Text = alergico;
    }

    
}
