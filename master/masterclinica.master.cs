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

public partial class masterclinica : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {

        Session["alergico"] = null;
        if (!IsPostBack)
        {
                  

            if (Session["anterior"] != null) { ibtn_previo.Visible = true; }
            cargarSession(); // del expediente del paciente
           
            verificarCookies();
            cargarsession();// carga session del usuario que usa el sistema en el label del encabezado

            fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
            enable(); // habilita los controles del menu ( permisos )
            enableMenuHorizontal();
        }
            
        
           
        if (Session["exp"] != null)
        {
      //      quitarMsqFaltaSeleccionar();
        }
        tbpacienteespera();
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
    #region Eventos de Menu (LinkButton)
    //Menú Archivo
    protected void lbtn_nuevopaci_Click(object sender, EventArgs e)
    {
        Session["exp"] = null;
        Session["con"] = null;
        //Response.Redirect("~/expediente/fichaingreso.aspx");
        Server.Transfer("~/expediente/fichaingreso.aspx"); 
    }




    //

    protected void lbtn_DocFirma_Click(object sender, EventArgs e)
    {

        Response.Redirect("~/reportes/reportes/replistadocumentos.aspx");
    }

    protected void lbtn_ListadoVacunas_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ListaVacunas.aspx");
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
                    Response.Write(@"<script language='javascript'>alert('Ya se creo consulta para este dia!')</script>");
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
    protected void lbtn_pacienteespera_Click(object sender, EventArgs e)
    {
        Session["exp"] = null;
        Session["con"] = null;
        //Response.Redirect("~/pacientesespera.aspx");
        //data_pacientespendientes.DataBind();
        //grid_pacientesespera.DataBind();
        //this.mdlPopupPaciente.Show();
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
        Session["exp"]=null;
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

      //  Response.Redirect("~/reportes/reportes/repasistenteporvacuna.aspx");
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
                //Session["con"] = null;
                //Response.Redirect("~/expediente/consultas.aspx?exp=" + Session["exp"].ToString());                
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
                    Response.Write(@"<script language='javascript'>alert('Ya se creo consulta para este dia!')</script>");
                }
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
        Response.Redirect("~/catalogos/catdiagconsulta.aspx");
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
        Session["exp"] = null;
        Session["con"] = null;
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
            urlanterior = Session["anterior"].ToString().Replace("//","/"); 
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

    public void cargarSession()
    {
        if (Session["exp"] != null)
        {
            Session.Add("exp", Session["exp"].ToString());
        }
        if (Session["con"] != null)
        {
            Session.Add("con", Session["con"].ToString());
        }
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
    // carga session del usuario que usa el sistema en el label del encabezado
    public void cargarsession()
    {
        if (Session["Cuenta"] != null)
        {
            if (Session["Cuenta"].ToString() == "SCA")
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

    public void msjFaltaSeccionar()
    {
        //.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
        ibtn_nuevaconsulta.Attributes.Add("onclick", "return window.alert('Falta seleccionar Expediente!')");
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
        ibtn_nuevaconsulta.Attributes.Remove("onclick");
        ibtn_modificarhistcli.Attributes.Remove("onclick");
        ibtn_modificarconsulta.Attributes.Remove("onclick");
        ibtn_reportefichaingreso.Attributes.Remove("onclick");
       
        ibtn_reportepruebcutaneas.Attributes.Remove("onclick");
        ibtn_reporteconsulta.Attributes.Remove("onclick");
        ibtn_reportetodaconsulta.Attributes.Remove("onclick");
        ibtn_reporteresultadoexa.Attributes.Remove("onclick");
        ibtn_reporteresultadoexa.Attributes.Remove("onclick");
    }


       
    public void actulizarPage(string exp)
    {
   
        string query = "SELECT g.Expediente ,g.Nombre ,g.Sexo ,g.Edad0 ,CONVERT(VARCHAR(10), g.tFing, 103) tFing ,CONVERT(VARCHAR(10), g.tFnac, 103) tFnac ,g.Direccion ,g.Ciudad ,g.cp ,g.Estado ,g.Pais ,g.Ocupacion ,g.Telefono " +
                                ",g.email ,r.Padre ,r.OcupacionPadre ,r.Madre ,r.OcupacionMadre ,r.Conyuge ,r.OcupacionConyuge ,r.Recomienda ,r.Domicilio ,r.Telefono " +
                                ",g.Bip ,g.email " +
                                "FROM Datos_generales g " +
                                " left JOIN Datos_referenciales r on g.Expediente=r.Expediente where g.Expediente=" + exp;

    }

    protected void ibtn_actudatos_Click(object sender, ImageClickEventArgs e)
    {
        Session["nuevacon"] = "True";
        Session["con"] = null;
        Session["exp"] = null;
        
        Session["busca"] = null;
        Response.Redirect("~/expediente.aspx", false);
    }

    [WebMethod]
    public static string FechaHoraServer()
    {
        return DateTime.UtcNow.ToString();
    }
    [WebMethod]
    public static bool consultarExpediente(string id)
    {
        Boolean retorna = false;
        try
        {
            datos d = new datos();
            DataTable dt = new DataTable();
            string query = " ";
            dt = d.obtenerdt(query);
            retorna = true;
        }
        catch (Exception ex)
        {
            //cls_envioerror envioerror = new cls_envioerror(ex.Message);
            //lberror.Text = "No existe el nombre de usuario o correo electrinico.";
            //ejecutarjs("llama");
        }
        return retorna;
    }

    public void tbpacienteespera()
    {
        litbpacienteespera.Text = "";
        string tabla="";
        datos d = new datos();
        DataTable dt = new DataTable();
        string query = " SELECT [Expediente], [Nombre],nuevoing, (Case nuevoing	When 1 then 'Primera vez' else 'Subsecuente' end) tipo FROM [Datos_generales] WHERE pendiente=1 and registro=" +  Session["Registro"];
        dt = d.obtenerdt(query);
     
        for (int i = 0; i < dt.Rows.Count; i++)
        {

            tabla = tabla + "<tr>";
            tabla = tabla + "<td><a href=\"#\" onclick=\"buscar("+ dt.Rows[i][0].ToString() +")\">Seleccionar</a></td> ";
            tabla = tabla + "<td><a href=\"expediente/fichaingreso.aspx?exp=" + dt.Rows[i][0].ToString() + "&ing=" + dt.Rows[i][2].ToString() + "\" >" + dt.Rows[i][1].ToString() + "</a></td>";
            tabla = tabla + "<td>" + dt.Rows[i][3].ToString() + "</td>";


            //tabla = tabla + "<td><a href=\"expediente.aspx?borrar=" + dt.Rows[i][0].ToString() + "\" onclick=\"seguroespera()\">Eliminar</a></td> ";
            tabla = tabla + "<td><a href=\"#\" onclick=\"seguroespera(" + dt.Rows[i][0].ToString() + ")\">Eliminar</a></td> ";
            tabla = tabla + "</tr>";
        }
        
        litbpacienteespera.Text = tabla;
    }
 
}
