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

public partial class masterclinicarep : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
     
        if (!IsPostBack)
        {
            
            cargarSession();
            cargarlinks();
            verificarCookies();
            cargarsession();
           enable();
           enableMenuHorizontal();
            fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
        }
        cargarmsjbtns();
       
      
    }

    protected void lbtn_DocFirma_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/replistadocumentos.aspx");
    }

    protected void lbtn_ListadoVacunas_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ListaVacunas.aspx");
    }
  

    public void cargarmsjbtns()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            lbtn_graficador.Attributes.Add("onclick", "return window.open('graficador/graficador.aspx?exp=" + exp + "')");
            //lbtn_nuevaconsulta.Attributes.Add("onclick", "lbtn_nuevaconsulta_Click");//onclick="lbtn_nuevaconsulta_Click"
        }
        else
        {
      
                    lbtn_ficheingreso.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_sintomasprinciales.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_atecendesheredofami.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_carnetvaci.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    //lbtn_carnetvacii.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_antecepatomedio.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_explofisica.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_diagnostico.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_otrodiagnostico.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_resultadoexam.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_resultadocuatenas.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_ordenespruebacut.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_consultaseleccionada.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_todoasconsultas.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    lbtn_resultadoexamenes.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
                    //lbtn_vacupedi.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
             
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
                Session["con"] = null;
                Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString());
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
    protected void lbtn_pacienteespera_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/pacientesespera.aspx");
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

       // Response.Redirect("~/reportes/reportes/repasistenteporvacuna.aspx");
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
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString());
            }

        }

    }
    //Menú Ventanas (Expediente)   
    protected void lbtn_vfichaingreso_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/fichaingreso.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vsintomasprinci_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/sintomasprinevol.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vanteceheredo_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentesherencia.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vcarnetvacuna_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/carnetvacunas.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vantecepato_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/antecedentespatologicos.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vexplofisica_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/exploracionfisica.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vdiagnosotico_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/diagnosticopricipal.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vresultadoexa_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/resultadoexamenes.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vpruebacutaneas_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/pruebascutaneas.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
        }

    }
    protected void lbtn_vconsultas_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                if (Request.QueryString["con"] != null)
                {
                    Response.Redirect("~/expediente/consultas.aspx?exp=" + Request.QueryString["exp"].ToString() + "&con=" + Request.QueryString["con"].ToString());
                }
                else
                {
                    Response.Redirect("~/expediente/consultas.aspx?exp=" + Request.QueryString["exp"].ToString() + "&con=" + Request.QueryString["exp"].ToString());
                }
            }

        }

    }
    #endregion

    public void cargarSession()
    {
        if (Request.QueryString["exp"] != null)
        {
            Session.Add("exp", Request.QueryString["exp"].ToString());
        }
        if (Request.QueryString["con"] != null)
        {
            Session.Add("con", Request.QueryString["con"].ToString());
        }
    }

    #region Eventos de imgboton
    //Expediente
    protected void ibtn_nuevopaciente_Click(object sender, ImageClickEventArgs e)
    {
        Session["exp"] = null;
        Session["con"] = null;
        //Response.Redirect("~/expediente/fichaingreso.aspx");
        Server.Transfer("~/expediente/fichaingreso.aspx");
    }
    protected void ibtn_nuevaconsulta_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Session["con"] = null;
                Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString());
            }
        }
    }
    protected void ibtn_modificarhistcli_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente/fichaingreso.aspx?exp=" + Session["exp"].ToString());
            }

        }

    }
    protected void ibtn_modificarconsultas_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                if (Session["con"] != null)
                {
                    if (Session["con"].ToString() != "" && Session["con"] != "0")
                    {
                        Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["con"].ToString());
                    }

                }

            }

        }

    }
    //Catalogo
    protected void ibtn_invocararchivomuerto_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/archivomuerto.aspx");
    }
    //Reportes
    protected void ibtn_reportefichaingreso_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/reportes/expediente/repfichaingreso.aspx?exp=" + Session["exp"].ToString());
            }

        }

    }
   
    protected void ibtn_reportepruebcutaneas_Click(object sender, ImageClickEventArgs e)
    {
        //if (Session["exp"] != null)
        //{
        //    if (Session["exp"].ToString() != "")
        //    {
        Response.Redirect("~/reportes/reportes/reppruebacutaneas.aspx");
        //    }

        //}

    }
    protected void ibtn_reporteconsulta_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                if (Session["con"] != null)
                {
                    if (Session["con"].ToString() != "")
                    {
                        Response.Redirect("~/reportes/consulta/repconsultasel.aspx?exp=" + Session["exp"].ToString() + "&con=" + Session["con"].ToString());
                    }

                }

            }

        }

    }
    protected void ibtn_reportetodaconsulta_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/reportes/consulta/reptodasconsultas.aspx?exp=" + Session["exp"].ToString());
            }

        }

    }
    protected void ibtn_reporteresultadoexa_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/reportes/expediente/represultadoexamen.aspx?exp=" + Session["exp"].ToString());
            }

        }

    }
    protected void ibtn_tipopaciente_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/cattipopaciente.aspx");
    }
    protected void ibtn_pruebascuatanes_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catpruebascutaneas.aspx");
    }
    protected void ibtn_diagnosticoprincipal_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catdiagprincipal.aspx");
    }
    protected void ibtn_diagnosticosecundario_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catdiagconsulta.aspx.aspx");
    }
    protected void ibtn_exacosnsultas_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catexamenes.aspx");
    }
    protected void ibtn_medicamentos_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catmedicamentos.aspx");
    }
    protected void ibtn_modulograficacion_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Session["exp"].ToString());
                //Response.Redirect("~/graficador/graficador.aspx");
            }

        }
    }
    protected void ibtn_cambiarpass_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/cuentausuario.aspx");
    }
    protected void ibtn_nuevousuarios_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/catalogos/catusuarios.aspx");
    }
    protected void ibtn_acercade_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/acercade.aspx");
    }
    protected void ibtn_salir_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }

    protected void ibtn_previo_Click(object sender, ImageClickEventArgs e)
    {
        string urlanterior = "";
        if (Session["anterior"] != null)
        {
            urlanterior = Session["anterior"].ToString().Replace("//", "/");
            Session["anterior"] = null;
            //Server.Transfer(urlanterior);
            Response.Redirect(urlanterior);
        }
    }
    protected void ibtn_siguiente_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/default.aspx", false);
    }

    protected void lbtn_graficador_Click(object sender, ImageClickEventArgs e)
    {
        if (Session["exp"] != null)
        {
            if (Session["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Session["exp"].ToString());
            }
        }

    }

    #endregion

    public void cargarlinks()
    {
        
        //hlconsultaseleccionada.NavigateUrl = "~/repconsulta.aspx?exp=" + exp;
        hl_cattipospacientes.NavigateUrl = "~/catalogos/cattipopaciente.aspx";
        hl_catpruebacut.NavigateUrl = "~/catalogos/catpruebascutaneas.aspx";
        hl_catdiagpricipales.NavigateUrl = "~/catalogos/catdiagprincipal.aspx";
        hl_catdiagconsultas.NavigateUrl = "~/catalogos/catdiagconsulta.aspx";
        //hl_catsustanciaactiva.NavigateUrl = "~/catalogos/catsustanciaactiva.aspx";
        hl_catmedicamentos.NavigateUrl = "~/catalogos/catmedicamentos.aspx";
        hl_catexamenes.NavigateUrl = "~/catalogos/catexamenes.aspx";
        hl_catgruposexamenes.NavigateUrl = "~/catalogos/catgrupoexamenes.aspx";
        hl_catlabclinicos.NavigateUrl = "~/catalogos/catlabclinicos.aspx";
        lb_cuentas.NavigateUrl = "~/catalogos/catusuarios.aspx";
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
    protected void ibtn_visor_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/expediente.aspx", false);
    }

    public void msjFaltaSeccionar()
    {
        //.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_modificarhistcli.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_modificarconsulta.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_reportefichaingreso.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");

        ibtn_reportepruebcutaneas.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_reporteconsulta.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_reportetodaconsulta.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_reporteresultadoexa.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_reporteresultadoexa.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        
    
    }
    public void quitarMsqFaltaSeleccionar()
    {
        ibtn_modificarhistcli.Attributes.Remove("onclick");
        ibtn_modificarconsulta.Attributes.Remove("onclick");
        ibtn_reportefichaingreso.Attributes.Remove("onclick");

        ibtn_reportepruebcutaneas.Attributes.Remove("onclick");
        ibtn_reporteconsulta.Attributes.Remove("onclick");
        ibtn_reportetodaconsulta.Attributes.Remove("onclick");
        ibtn_reporteresultadoexa.Attributes.Remove("onclick");
        ibtn_reporteresultadoexa.Attributes.Remove("onclick");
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

    public void enableMenuHorizontal()
    {
        // procedimiento para habilitar los controles de menu.


        string xsql = "";
        if (Session["Registro"] != null)
        {

            string xusuario = Session["Registro"].ToString();
            xsql = "SELECT        U.Registro, U.Cuenta, MTU.idMenuUsuario, MTU.idTipoUsuario, M.ControlHorizontal, MTU.permiso";
            xsql += " FROM            Usuarios AS U INNER JOIN";
            xsql += " Tbl_MenusTipoUsuarios AS MTU ON U.idTipoUsuario = MTU.idTipoUsuario INNER JOIN";
            xsql += " Tbl_Menus AS M ON MTU.idmenu = M.idmenu";
            xsql += " WHERE        (U.Registro = " + int.Parse(xusuario) + ") AND   (NOT (ControlHorizontal IS NULL)) AND ( MTU.permiso = 0)";

            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt(xsql);
            // me da el listado de menus y su permiso

            string ctl = "";
            bool permiso = false;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                ctl = dt.Rows[i]["ControlHorizontal"].ToString();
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


}
