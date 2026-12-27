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

                            string exp = Request.QueryString["exp"].ToString();
                            llenarFicha(exp);
                           
                           
         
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
          //  data_expediente.UpdateParameters["edad0"].DefaultValue = c.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"),fechanacimiento.ToString("dd/MM/yyyy")); //txt_edadVisor.Text; // calcularedad(a, m, d, DateTime.Now);            
            data_expediente.UpdateParameters["nFnac"].DefaultValue = fechanacimiento.ToOADate().ToString();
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
                
                
                Response.Redirect("~/ingresodepaciente.aspx?exp=" + exp, false);
            }
        }
       
    }
 
 

    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
        {
        guardar();
        }

    protected void ibtn_Salir_Click(object sender, ImageClickEventArgs e)
        {
        if (Session["exp"] != null)
            {
            if (Session["exp"].ToString() != "")
                {
                string exp = Session["exp"].ToString();
                


                Response.Redirect("~/ingresodepaciente.aspx?exp=" + exp, false);
                }
            else
                {
                Response.Redirect("~/ingresodepaciente.aspx", false);
                }
            }
        }
    }
