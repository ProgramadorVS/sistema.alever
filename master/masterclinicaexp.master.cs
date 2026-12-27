using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Web.Services;

public partial class masterclinicaexp : System.Web.UI.MasterPage
{
    // para pasarle a la pagina hija el dato de la edad
    public virtual String GettxtEdadConsulta
    {
        get { return this.txtEdadConsulta.Text; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
      
        if (!Page.IsPostBack)
        {
            string pagina = Request.Url.AbsolutePath;
            pagina = Request.Url.Segments[Request.Url.Segments.Count() - 2] + "/" + Request.Url.Segments[Request.Url.Segments.Count() - 1];
            Session["anterior"] = "~//"+ pagina;

          
            this.ibtn_visor.Attributes.Add("onClick", "if(!confirm('Esta seguro de regresar al visor?')){return false;};");

            if (Request.QueryString["exp"] != null)
            {
                Session["exp"] = Request.QueryString["exp"];
              //  Session["con"] = Request.QueryString["con"];
            }

            if (Request.QueryString["con"] != null)
            {
                Session["con"] = Request.QueryString["con"];
                //  Session["con"] = Request.QueryString["con"];
            }
            else 
            {
               // Session["con"] = null;
            }

            fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");

            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["exp"].ToString() != "")
                {

                    llenarSession(Request.QueryString["exp"].ToString());  // aqui llena los datos del paciente
                    cargaralergicoa(Request.QueryString["exp"].ToString());
                   
                    verificarCookies();
                    cargarsession();
                
                  
                }
            }
            enable();
            enableMenuVertical();
        }
        cargarimgbotones();

    }

    protected void lbtn_DocFirma_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/replistadocumentos.aspx");
    }

    protected void lbtn_resultadoexamGabinete_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/represultadoexamenGabinete.aspx?exp=" + Session["exp"].ToString());
        }
    }


    protected void lbtn_resultadoexamPulmonares_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/represultadoexamenPulmonares.aspx?exp=" + Session["exp"].ToString());
        }
    }


    protected void lbtn_ListadoVacunas_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ListaVacunas.aspx");
    }
   


    public void cargarimgbotones()
    {
        if (Session["exp"] == null)
        {            
            //ibtn_ficheingreso.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            //ibtn_cintomaprin.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_antecedentes.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_carnetvacunas.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_antecedentespato.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_exporacionfisica.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_diagnosticoprin.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_resultadoexamen.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_pruebascut.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
            ibtn_costoconsulta.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
         
        }
    }
    public void enable()
    {
        // procedimiento para habilitar los controles de menu.


        string xsql = "";
        if (Session["Registro"] != null)
        {

            string xusuario = Session["Registro"].ToString();
            xsql = "SELECT        U.Registro, U.Cuenta, MTU.idMenuUsuario, MTU.idTipoUsuario, M.NombreControl, MTU.permiso";
            xsql += " FROM            Usuarios AS U INNER JOIN";
            xsql += " Tbl_MenusTipoUsuarios AS MTU ON U.idTipoUsuario = MTU.idTipoUsuario INNER JOIN";
            xsql += " Tbl_Menus AS M ON MTU.idmenu = M.idmenu";
            xsql += " WHERE        (U.Registro = " + int.Parse(xusuario) + ") AND (MTU.permiso =0)";

            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt(xsql);
            // me da el listado de menus y su permiso

            string ctl = "";
            bool permiso = false;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ctl = dt.Rows[i]["NombreControl"].ToString();
                permiso = bool.Parse(dt.Rows[i]["permiso"].ToString());

                //  busco ese control en todos los controles de la pagina

                foreach (Control controles in Controls)
                {

                    foreach (Control childc in controles.Controls)
                    {
                        if (childc is LinkButton || childc is HyperLink)
                        {
                            if (childc.ID.ToString() == ctl)
                            {

                                if (childc is LinkButton)
                                {
                                    ((LinkButton)childc).Enabled = permiso;
                                    ((LinkButton)childc).ForeColor = System.Drawing.Color.Red;
                                    //if (permiso == false) { ((LinkButton)childc).ForeColor = System.Drawing.Color.Red; }
                                    //else { ((LinkButton)childc).ForeColor = System.Drawing.Color.Black; }
                                }
                                else
                                {
                                    ((HyperLink)childc).Enabled = permiso;
                                    ((HyperLink)childc).ForeColor = System.Drawing.Color.Red;
                                    // if (permiso == false) { ((HyperLink)childc).ForeColor = System.Drawing.Color.Red; }
                                    //else { ((HyperLink)childc).ForeColor = System.Drawing.Color.Black; }
                                }
                            }
                        }
                    }


                }
            }
        }
        else
        {
            // perdio la session del usuario
            Response.Redirect("~/default.aspx", true);
        }


    }
    public void enableMenuVertical()
    {
        // procedimiento para habilitar los controles de menu.


        string xsql = "";
        if (Session["Registro"] != null)
        {

            string xusuario = Session["Registro"].ToString();
            xsql = "SELECT        U.Registro, U.Cuenta, MTU.idMenuUsuario, MTU.idTipoUsuario, M.ControlVertical, MTU.permiso";
            xsql += " FROM            Usuarios AS U INNER JOIN";
            xsql += " Tbl_MenusTipoUsuarios AS MTU ON U.idTipoUsuario = MTU.idTipoUsuario INNER JOIN";
            xsql += " Tbl_Menus AS M ON MTU.idmenu = M.idmenu";
            xsql += " WHERE        (U.Registro = " + int.Parse(xusuario) + ") AND   (NOT (ControlVertical IS NULL)) AND ( MTU.permiso = 0)";

            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt(xsql);
            // me da el listado de menus y su permiso

            string ctl = "";
            bool permiso = false;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ctl = dt.Rows[i]["ControlVertical"].ToString();
                permiso = bool.Parse(dt.Rows[i]["permiso"].ToString());

                //  busco ese control en todos los controles de la pagina

                foreach (Control controles in Controls)
                {

                    foreach (Control childc in controles.Controls)
                    {
                        if (childc is ImageButton)
                        {
                            if (childc.ID.ToString() == ctl)
                            {

                                if (childc is ImageButton)
                                {
                                    ((ImageButton)childc).Enabled = permiso;
                                    ((ImageButton)childc).BackColor = System.Drawing.Color.Red;
                                    //  if (permiso == false) { ((ImageButton)childc).BackColor = System.Drawing.Color.Red; }
                                    // else { ((ImageButton)childc).BackColor = System.Drawing.Color.Transparent; }
                                }




                            }
                        }
                    }


                }
            }
        }
        else
        {
            // perdio la session del usuario
            Response.Redirect("~/default.aspx", true);
        }


    }

      
    #region Eventos de Menu (LinkButton)
    //Menú Archivo
    protected void lbtn_nuevopaci_Click(object sender, EventArgs e)
    {
        Session["exp"] = null;
        Session["con"] = null;
        //Response.Redirect("~/expediente/fichaingreso.aspx");
        Server.Transfer("~/expediente/fichaingreso.aspx");
    }
    protected void lbtn_nuevaconsulta_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                string exp = Session["exp"].ToString();
                Session["con"] = null;
                Session["nuevacon"] = "True";
                string fecha = "";
                DataTable dt = new DataTable();
                dt = new datos().obtenerdt("select Convert(varchar,TFecha,103) Fecha from Notas_Evolucion where Expediente=" + exp + " order by Tfecha desc");
                if (dt.Rows.Count > 0) { fecha = dt.Rows[0][0].ToString(); }
                if (DateTime.Now.ToString("dd/MM/yyyy") != fecha)
                {
                    Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString());
                }
                else
                {
                    Response.Write(@"<script language='javascript'>alert('Ya se creo vacuna para este dia!')</script>");
                }
            }
        }
    }
    protected void lbtn_modificarexp_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/fichaingreso.aspx?exp=" + Session["exp"].ToString());
            }
        }
    }
    protected void lbtn_modiconsulta_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                if (Session["con"] != null)
                {
                    
                    if (Session["con"].ToString() != "")
                    {
                        Session["nuevacon"] = null;
                        Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["con"].ToString());
                    }

                }
            }
        }
    }
    protected void lbtn_archivomuerto_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/catalogos/archivomuerto.aspx");
    }
 
    protected void lbtn_regresarvisor_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/expediente.aspx");
    }
    protected void lbimprimir_Click(object sender, EventArgs e)
    {

    }
    protected void lbsalir_Click(object sender, EventArgs e)
    {
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }
    //Menú Reportes
    //Submenú cunsultas
    protected void lbtn_ficheingreso_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repfichaingreso.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_sintomasprinciales_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repsintomaspricipales.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_atecendesheredofami_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repantecedentesheredfam.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_carnetvaci_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repcarnetvacunasped.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_carnetvacii_Click(object sender, EventArgs e)
    {
        //if (Session["exp"] != null)
        //{
        //    Response.Redirect("~/reportes/expediente/repcarnetvacunasii.aspx?exp=" + Session["exp"].ToString());
        //}
    }
    protected void lbtn_antecepatomedio_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repantecedentespatologicos.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_explofisica_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repexploracionfisica.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_diagnostico_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repdiagnostico.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_otrodiagnostico_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repotrodiagnostico.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_resultadoexam_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/represultadoexamenLaboratorio.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_resultadocuatenas_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/represultadopruebascutaneas.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_ordenespruebacut_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/expediente/repordenesdepruebas.aspx?exp=" + Session["exp"].ToString());
        }
    }
    //Submenú Consulta
    protected void lbtn_consultaseleccionada_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["con"] != null)
            {
                Response.Redirect("~/reportes/consulta/repconsultasel.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["con"].ToString());
            }
        }

    }
    protected void lbtn_todoasconsultas_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/consulta/reptodasconsultas.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_resultadoexamenes_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/consulta/represulexas.aspx?exp=" + Session["exp"].ToString());
        }
    }
    //Menú Reportes
    protected void lbtn_vacupedi_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/reportes/repvacunaspediatrica.aspx?exp=" + Session["exp"].ToString());
        }
    }
    protected void lbtn_vacuoral_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            Response.Redirect("~/reportes/reportes/repvacunaoral.aspx?exp=" + Session["exp"].ToString());
        }

    }
    protected void lbtn_asistenciaconsultas_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/consulta.aspx");


    }
    protected void lbtn_asistenciafrascos_Click(object sender, EventArgs e)
    {

     //   Response.Redirect("~/reportes/reportes/repasistenteporvacuna.aspx");
        Response.Redirect("~/ListaVacunas.aspx"); 
    }
    protected void lbtn_asistenciapordosisallpyral_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/reppordosis.aspx");


    }
    protected void lbtn_padiatrica_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/repvacunapediatrica.aspx");


    }
    //protected void lbtn_asistenciapordosisalergoide_Click(object sender, EventArgs e)
    //{

    //    Response.Redirect("~/consulta.aspx");       

    //}
    protected void lbtn_asistenciaporpruebacutaneas_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/reppruebacutaneas.aspx");


    }
    protected void lbtn_asistenciaporinhaloterapia_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/repporinhaloterapia.aspx");


    }
    protected void lbtn_listatotaldepacientes_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/replistapacientes.aspx");


    }
    protected void lbtn_listaportipodepacientes_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/replistatipopaciente.aspx");

    }
    protected void lbtn_listapacientexfecha_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/reppacientesxfecha.aspx");
    }
    protected void lbtn_reparchivomuerto_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/reparchivomuerto.aspx");
    }
    protected void lbtn_repdirecciones_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/repdirecciones.aspx");
    }
    //Menú Herramientas
    protected void lbtn_graficador_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Session["exp"].ToString());
            }

        }

    }
    //Menú Ventanas (Expediente)   
    protected void lbtn_vfichaingreso_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/fichaingreso.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vsintomasprinci_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/sintomasprinevol.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vanteceheredo_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentesherencia.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vcarnetvacuna_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/carnetvacunas.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vantecepato_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentespatologicos.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vexplofisica_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/exploracionfisica.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vdiagnosotico_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/diagnosticopricipal.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vresultadoexa_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/resultadoexamenes.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vpruebacutaneas_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/pruebascutaneas.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }
    protected void lbtn_vconsultas_Click(object sender, EventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                if (Session["con"] != null)
                {
                    Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["con"].ToString());
                }
                else
                {
                    Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["exp"].ToString());
                }
            }

        }

    }
    #endregion

    public void llenarSession(string expediente)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
      
        try
        {
            lb_error.Text = "";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //string expediente = Session["expediente"].ToString();
                string xsql = "";
                if ((Session["con"] != null) && (Session["con"].ToString()!="0"))
                {
                    xsql = "SELECT        dg.Nombre, dg.Sexo, dr.Padre, dg.Edad0, dr.Madre, CONVERT(varchar, dg.tFnac, 103) AS tFnac, CONVERT(varchar, dg.tFing, 103) AS tFing, NE.NFecha, CONVERT(varchar, NE.TFecha, 103) as TFecha, ";
                    xsql += "  NE.edadactual";
                    xsql += " FROM            Datos_generales AS dg INNER JOIN";
                    xsql += "              Notas_Evolucion AS NE ON dg.Expediente = NE.Expediente LEFT OUTER JOIN";
                    xsql += "             Datos_referenciales AS dr ON dg.Expediente = dr.Expediente";
                    xsql += " WHERE        (dg.Expediente ='" + expediente + "') AND (NE.NFecha = '" + Session["con"] + "')";
                }
                else
                {
                    xsql="select Nombre,Sexo,Padre,Edad0,Madre,Convert(varchar, dg.tFnac,103) as tFnac,Convert(varchar, dg.tFing,103) as tFing from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente where dg.Expediente=" + expediente;
                }
                // string consulta = "select Nombre,Sexo,Padre,Edad0,Madre,Convert(varchar, dg.tFnac,103) as tFnac,Convert(varchar, dg.tFing,103) as tFing from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente where dg.Expediente=" + expediente;

               



                      using (SqlCommand command = new SqlCommand(xsql, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    //text_expediente.Text = tds.Tables[0].Rows[0]["clave"].ToString();
                    txt_nombreVisor.Text = dt.Rows[0]["Nombre"].ToString();
                    if (dt.Rows[0]["Sexo"].ToString() == "True")
                    {
                        txt_sexoVisor.Text = "MASCULINO";
                    }
                    else
                    {
                        txt_sexoVisor.Text = "FEMENINO";
                    }
                    txt_padreVisor.Text = dt.Rows[0]["Padre"].ToString();
                    // edad actual
                    txt_edadVisor.Text = new clinica().calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), dt.Rows[0]["tFnac"].ToString());
                    txt_madreVisor.Text = dt.Rows[0]["Madre"].ToString();
                    txt_ingresoVisor.Text = dt.Rows[0]["tFing"].ToString();
                    txt_FechaNac.Text = dt.Rows[0]["tFnac"].ToString();
                    if (Session["con"] != null) // es consulta
                    {
                        if (dt.Rows[0]["edadactual"].ToString() != null)
                        {
                            // SI POR ALGUNA RAZON NO TIENE EDAD SE CALCULA OTRA VEZ
                            datos d = new datos();
                            DataTable dX = new DataTable();
                            dX = d.obtenerdt("select Convert(varchar,tFnac,103) as tFnac from Datos_generales Where Expediente=" + expediente);
                            txtEdadConsulta.Text = new clinica().calcularEdad(dt.Rows[0]["TFecha"].ToString(), dt.Rows[0]["tFnac"].ToString());
                        }
                        else
                        {
                            txtEdadConsulta.Text = dt.Rows[0]["edadactual"].ToString();
                        }
                        

                        txtFechaConsulta.Text = dt.Rows[0]["TFecha"].ToString();
                        
                    }
                    else// es nuevo 
                    {
                    
                        txtFechaConsulta.Text = DateTime.Now.ToString("dd/MM/yyyy");
                        txtEdadConsulta.Text=new clinica().calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), dt.Rows[0]["tFnac"].ToString());

                    }
                    //  string TFecha = fechahoy.ToString("dd/MM/yyyy");
                   


                    txt_alegicoVisor.Text = "";
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    
   

    #region ibtn_barralateral
        
    protected void ibtn_visor_Click(object sender, ImageClickEventArgs e)
    {
      
        Response.Redirect("~/expediente.aspx");
        Session["exp"] = null;
        Session["con"] = null;
        //Server.Transfer("~/expediente.aspx"); 
    }
    protected void ibtn_ficheingreso_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/fichaingreso.aspx?exp=" + Session["exp"].ToString());
            }            
        }         
        
    }
    protected void ibtn_cintomaprin_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/sintomasprinevol.aspx?exp=" + Session["exp"].ToString());
            }
           
        }        
     
                
    }
    protected void ibtn_antecedentes_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentesherencia.aspx?exp=" + Session["exp"].ToString());
            }
         
        }
      
        
    }
    protected void ibtn_carnetvacunas_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/carnetvacunas.aspx?exp=" + Session["exp"].ToString());
            }
   
        }
      
    }
    protected void ibtn_antecedentespato_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentespatologicos.aspx?exp=" + Session["exp"].ToString());
            }
      
        }
   
    }
    protected void ibtn_exporacionfisica_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {

                Response.Redirect("~/expediente/exploracionfisica.aspx?exp=" + Session["exp"].ToString());
            }
      
        }
   
    }
    protected void ibtn_diagnosticoprin_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {

                Response.Redirect("~/expediente/diagnosticopricipal.aspx?exp=" + Session["exp"].ToString());
            }
      
        }
     
    }
    protected void ibtn_resultadoexamen_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {

                Response.Redirect("~/expediente/resultadoexamenes.aspx?exp=" + Session["exp"].ToString());
            }
        
        }
    
    }
    protected void ibtn_pruebascut_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {

                Response.Redirect("~/expediente/pruebascutaneas.aspx?exp=" + Session["exp"].ToString());
            }
    
        }
   
    }
    protected void ibtn_costoconsulta_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                string exp = Session["exp"].ToString();
                string con = "";
                if (Session["con"] != null) { if (Session["con"].ToString() != "") { con = getultimaconsulta(exp); } }
                if (con != "") { Session.Add("con", con); } else { Session["con"] = null; }
                Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString());
            }
        }
        
        
    }
    
    #endregion

    public void cargarSession()
    {
        //if (Session["exp"] != null)
        //{
        //    Session.Add("exp", Session["exp"].ToString());
        //}
        //if (Session["con"] != null)
        //{
        //    Session.Add("con", Session["con"].ToString());
        //}
    }



    public string getultimaconsulta(string expediente)
    {
        string regresar = "";
        string query = "select NFecha from Notas_Evolucion where Expediente=" + expediente + " Order by NFecha desc";
        datos d = new datos();
        if (d.obtenerdt(query).Rows.Count > 0)
        {
            regresar = d.obtenerdt(query).Rows[0][0].ToString();
        }
        return regresar;
    }

    public void cargaralergicoaOLD(string expediente)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string query = "";
        
        query = "select Dalergia_a_medicamentos1,Dalergia_a_alimentos1 from Diagnostico0_Historia Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
        string alergico = "";

        if (Session["alergico"] == null)
        {
            if (dt.Rows.Count > 0)
            {
                dt = d.obtenerdt(query);
                //agregar alergia a medicamentos  
                if (dt.Rows[0][0].ToString() != "") { alergico = dt.Rows[0][0].ToString().ToUpper(); }
                if (dt.Rows[0][1].ToString() != "") { alergico = alergico + " " + dt.Rows[0][1].ToString().ToUpper(); }
            }
            else
            {
                query = "select * from Medio_Ambiente Where Expediente=" + expediente;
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
            }
            Session.Add("alergico", alergico);
        }
        else { alergico = Session["alergico"].ToString(); }
        
        txt_alegicoVisor.Text = alergico;
    }
    public void cargaralergicoa(string expediente)
    {
        datos d = new datos();
        //TextBox txt_alegicoVisora = (TextBox)Page.Master.FindControl("txt_alegicoVisor");
        DataTable dt = new DataTable();
        string query = "select * from Medio_Ambiente Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
        string alergico = "";
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["Ampenicilina"].ToString() == "1") { alergico = alergico + "PENICILINA" + " | "; }
            if (dt.Rows[0]["Amsulfas"].ToString() == "1") { alergico = alergico + "SULFAS" + "  | "; }
            if (dt.Rows[0]["Ammacrolidos"].ToString() == "1") { alergico = alergico + "MACROLIDOS" + "  | "; }
            if (dt.Rows[0]["Amasa"].ToString() == "1") { alergico = alergico + "ASA" + " | "; }
            if (dt.Rows[0]["Amdipirona"].ToString() == "1") { alergico = alergico + "DIPIRONA" + " | "; }
            if (dt.Rows[0]["Amaminoglocucido"].ToString() == "1") { alergico = alergico + "AMINOGLOCUCIDOS" + " | "; }
            if (dt.Rows[0]["Ammedios_de_contraste"].ToString() == "1") { alergico = alergico + "MEDIOS DE CONTRASTE" + " | "; }
            if (dt.Rows[0]["Amanestesicos"].ToString() == "1") { alergico = alergico + "ANESTESICOS" + " | "; }
            if (dt.Rows[0]["Amaines"].ToString() == "1") { alergico = alergico + "AINES" + " | "; }
            if (dt.Rows[0]["Amquinolonas"].ToString() == "1") { alergico = alergico + "QUINOLONA" + " | "; }
          //  txtotrosmedicamentosmas.Text = alergico;
            if (dt.Rows[0]["Amotros"].ToString() == "1") { alergico = alergico + dt.Rows[0]["Amotros1"].ToString().ToUpper(); }
        }
         
        Session.Add("alergico", alergico);

        // AHORA PONER A LOS ALIMENTOS


       
       
        query = "select Dalergia_a_alimentos1 from Diagnostico0_Historia Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
      

        if (dt.Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty( dt.Rows[0][0].ToString()) )
            {

                alergico += " ALIMENTOS: " + dt.Rows[0][0].ToString();
            }
           
        }

           txt_alegicoVisor.Text = alergico;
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
            if (Session["Cuenta"].ToString() == "Sergio Carvajal")
            {
                //lbbienvanido.Text = "Bienvenido:";
                lbsecion.Text = " Dr." + Session["Cuenta"].ToString();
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

 
}
