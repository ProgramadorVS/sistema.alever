using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.ComponentModel;
using System.Text;

using System.IO;
using Microsoft.Reporting.WebForms;

public partial class consultas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            lb_error.Text = "";
            btnimprimirvacuna.Attributes.Add("onclick", "return CallPrint('di1')");
            if (Page.IsPostBack != true)
            {
                //Cargar llenado de Grid dianosticos secundario
                cargarGrid();                
                cargarGridLaboratorios();                
                cargarGridGruposLab();
                cargarGridLabOtros();
                cargarGridExaLabs();
                cargarGridExaLabsGabin();
                cargarMedicamentos();                                

                //Verificar varible query string ing y exp
                if (Request.QueryString["ing"] != null)
                {
                    if (Request.QueryString["ing"].ToString() == "True")
                    {
                        Response.Redirect("antecedentesherencia.aspx?exp=" + Request.QueryString["exp"].ToString(), false);
                    }
                }

                if (Request.QueryString["con"] != null)
                {
                    Session["con"] = Request.QueryString["con"];
                }
                else 
                { 
                   // Session["con"]=null;
                }

                if (Request.QueryString["exp"] != null)
                {
                    if (Request.QueryString["exp"].ToString() != "")
                    {
                        string exp = Request.QueryString["exp"].ToString();
                        Session["exp"] = Request.QueryString["exp"];
                        
                        quitarPendieteConsulta(exp);
                       
                        cargarTodasVacunas(exp);

                        if (Session["con"] != null)
                        {
                            if (Session["con"].ToString() != "")
                            {
                                // SE METE CUANDO ES CONSULTA
                                string con = Session["con"].ToString();
                                cargarConVacunas(exp,"");
                                cargar_notas_de_evolucion(exp, con);                                
                                cargarGridAtigenosVacunas(exp,con);
                                lbfoliovacuna.Text = "    " + con;
                                string consulta = "select Nombre from [Datos_generales] dg left join [Datos_referenciales] dr on dg.Expediente=dr.Expediente where dg.Expediente=" + exp;
                                datos d = new datos();                                
                                DataTable dt = new DataTable();
                                dt = d.obtenerdt(consulta);
                                lbnombre.Text = dt.Rows[0][0].ToString();
                                DateTime fecha = System.DateTime.Now;
                                string finico = fecha.ToString("dd/MM/yyyy");
                                string ffin = fecha.AddMonths(2).ToString("dd/MM/yyyy");
                                lbfechavacuna.Text = "Cad: " + finico + " - " + ffin;
                            }
                            else
                            {
                                // SE METE CUANDO NO TIENE PARAMETRO DE CONSULTA
                                cargar_notas_de_evolucion(exp, "");
                                cargarGridAtigenosVacunas(exp, "");
                            }
                        }
                        else
                        {
                            // SE METE CUANDO ES NUEVA CONSULTA
                            cargar_notas_de_evolucion(exp, "");
                        }
                    }
                    if (txtsoliciexalab.Text != "") { cbExaLab.Checked = true; }
                    if (txtsoliciexagab.Text != "") { cbExaGab.Checked = true; }
                    if (txtsoliciexaotro.Text != "") { cbExaOtros.Checked = true; }
                      
                }
                //ibtn_visor.PostBackUrl = "~/expediente.aspx";
                Session.Add("loadgv", "False");   
            }
         //   btnimprimirfolio.Attributes.Add("onclick", "return window.alert('La vacuna se a guardado correctamente!')");
            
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

    //Cargar Informacion    
    public void cargar_notas_de_evolucion(string expediente, string nconsulta)
    {
        try
        {
            DataTable dt = new DataTable();
            string consulta = "";
            if (nconsulta != "")
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    consulta = "select * from Notas_Evolucion where Expediente=" + expediente + " and NFecha=" + nconsulta;
                    using (SqlCommand command = new SqlCommand(consulta, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(command);
                        da.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            //txttiempoevolucion.Text = dt.Rows[0]["TiempoEvolucion"].ToString();
                            txt_sintomas.Text = dt.Rows[0]["sintomas"].ToString();
                            cb_recibio.Checked = regresaBoolean(dt.Rows[0]["inhaloterapia"].ToString());

                            txt_peso.Text = getString0(dt.Rows[0]["peso"].ToString());
                            txt_talla.Text = getString0(dt.Rows[0]["talla"].ToString());
                           
                            txt_arterial1.Text = getString0(dt.Rows[0]["sistolica"].ToString());
                            txt_arterial2.Text = getString0(dt.Rows[0]["diastolica"].ToString());
                            txt_temp.Text = getString0(dt.Rows[0]["temperatura"].ToString());
                            
                            txt_notas.Text = dt.Rows[0]["notas_de_la_exploracion"].ToString();
                            cargarDiagsnostiPrinciapalExp(expediente,nconsulta);

                            txt_diagnosticoConsultas.Text = dt.Rows[0]["diagnosticoConsultas"].ToString();
                            //txt_diagnostico.Text = dt.Rows[0]["diagnostico"].ToString();
                          
                            txtRecTrata.Text = dt.Rows[0]["tratamiento"].ToString();
                            txtRecTrata2.Text = dt.Rows[0]["tratamiento2"].ToString();

                            if (txtRecTrata2.Text == "")
                            { txtRecTrata2.Text = dt.Rows[0]["tratamiento"].ToString(); }

                            //solicitud_de_laboratorio
                            //,solicitud_de_laboratorio
                            //,solicitud_de_otros
                            string resultado = dt.Rows[0]["resultado_de_examenes"].ToString();

                            txtsoliciexalab.Text = dt.Rows[0]["solicitud_de_laboratorio"].ToString();
                            txtresulexalab.Text = resultado;

                            txtsoliciexagab.Text = dt.Rows[0]["solicitud_de_gabinete"].ToString();
                            //txtresulexagab.Text = resultado;

                            txtsoliciexaotro.Text = dt.Rows[0]["solicitud_de_otros"].ToString();
                            //txtresulexaotro.Text = resultado;
                            
                        }                        
                    }
                }
                
      
                //LLenar datos de Receta
                txtpedientespaciente.Text = dt.Rows[0]["pendiente"].ToString();
                //txtRecTrata.Text = "";
                
                cbExaLab.Checked = false;
                cbExaGab.Checked = false;
                cbExaOtros.Checked = false;
               
            }
            else
            {
            
                cargarDiagsnostiPrinciapalExp(expediente,"0");
              
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public String getString0(String valor)
    {
        String regresa = "";
        if (valor != "0")
            regresa = valor;
        return regresa;
    }
    //Guardar Informacion    
    public void guardarNotas_Evolucion(string expediente)
    {
        try
        {
            datos d = new datos();
            DataTable dt = new DataTable();
            string exp = expediente;            
            string query = "";

            DateTime fechahoy = DateTime.Now;
            string TFecha = fechahoy.ToString("dd/MM/yyyy");
            int numerofecha = 0;
           
            /* Obtener ultimo nuevo de Nfecha de la consulta */
            query = "select Max(Nfecha) from Notas_Evolucion WHERE Expediente='" + expediente + "'";
            datos dati = new datos();
            // genero el Nfecha siguiente
            numerofecha= dati.ObtenerInteger(query);
            numerofecha = numerofecha + 1;
            int numerofechai = Convert.ToInt32(numerofecha);
            string NFecha = numerofechai.ToString();
            Session["con"] = NFecha;
            int xRegistro = Convert.ToInt32(Session["Registro"].ToString()); // doctor
    
            dt = d.obtenerdt("select Convert(varchar,tFnac,103) as tFnac from Datos_generales Where Expediente=" + expediente);
            string edadactual = new clinica().calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), dt.Rows[0]["tFnac"].ToString());


          
            // convertir la edad en decimal Ejemplo 10 años 0 meses 0 dias  = 10
            DateTime xfecha1 = DateTime.ParseExact(dt.Rows[0]["tFnac"].ToString(), "dd/MM/yyyy", null); // edad de nacimiento
            DateTime xfecha2 = DateTime.ParseExact((DateTime.Now.ToString("dd/MM/yyyy")), "dd/MM/yyyy", null); // fecha hoy
            TimeSpan dias = xfecha2.Subtract(xfecha1);

            float xaños = (float)dias.Days / 365;

            string sintomas = txt_sintomas.Text.Replace("'", "''");
            string inhaloterapia = regresabit(cb_recibio.Checked);
            string notas_de_la_exploracion = txt_notas.Text.Replace("'", "''"); ;
            string peso = txt_peso.Text.Replace(",", ".");
            if (peso==""){peso="0";}            
            string talla = txt_talla.Text.Replace(",", ".");
            if (talla == "") { talla = "0"; }            
            string diastolica = txt_arterial2.Text.Replace(",", ".");
            if (diastolica == "") { diastolica = "0"; }            
            string sistolica = txt_arterial1.Text.Replace(",", ".");
            if (sistolica == "") { sistolica = "0"; }            
            string temperatura = txt_temp.Text.Replace(",", ".");
            if (temperatura == "") { temperatura = "0"; }
            string diagnostico = txt_diagnostico.Text.Replace("'", "''");
            string diagnosticoConsultas = txt_diagnosticoConsultas.Text.Replace("'", "''");
            string tratamiento = txtRecTrata.Text.Replace("'", "''");
            string tratamiento2 = txtRecTrata2.Text.Replace("'", "''");
            string solicitud_de_laboratorio = txtsoliciexalab.Text.Replace("'", "''"); 
            string solicitud_de_gabinete = txtsoliciexagab.Text.Replace("'", "''");
            string solicitud_de_otros = txtsoliciexaotro.Text.Replace("'", "''");
            string resultado_de_examenes = txtresulexalab.Text.Replace("'", "''");
            string Peso_Talla = "0";
            string PCefalico = "0";
            string Tension_Arterial = "0";
            string pendiente = txtpedientespaciente.Text;
        
            query = " INSERT INTO Notas_Evolucion " + 
                            "    (Expediente " + 
                            "    ,NFecha " + 
                            "    ,TFecha " + 
                            "    ,sintomas " + 
                            "    ,inhaloterapia " + 
                            "    ,notas_de_la_exploracion " + 
                            "    ,peso " + 
                            "    ,talla " + 
                            "    ,diastolica " + 
                            "    ,sistolica " + 
                            "    ,temperatura " + 
                            "    ,diagnostico " +
                            "    ,diagnosticoConsultas " + 
                            "    ,tratamiento " +
                            "    ,tratamiento2 " + 
                            "    ,solicitud_de_laboratorio " + 
                            "    ,solicitud_de_gabinete " + 
                            "    ,solicitud_de_otros " + 
                            "    ,resultado_de_examenes " + 
                            "    ,Peso_Talla " + 
                            "    ,PCefalico " +
                            "    ,edadactual " +
                            "    ,pendiente " +
                            "    ,Tension_Arterial,edadactualdecimal,Registro) " + 
                            " VALUES " + 
                            " (" + exp + " " +
                            ", " + NFecha + " " +
                            ", Convert(date,'" + TFecha + "',103) " +
                            ", '" + sintomas + "' " +
                            ", " + inhaloterapia + " " +
                            ", '" + notas_de_la_exploracion + "' " +
                            ", " + peso + " " +
                            ", " + talla + " " +
                            ", " + diastolica + " " +
                            ", " + sistolica + " " +
                            ", " + temperatura + " " +
                            ", '" + diagnostico + "' " +
                            ", '" + diagnosticoConsultas + "' " +
                            ", '" + tratamiento + "' " +
                            ", '" + tratamiento2 + "' " +
                            ", '" + solicitud_de_laboratorio + "' " +
                            ", '" + solicitud_de_gabinete + "' " +
                            ", '" + solicitud_de_otros + "' " +
                            ", '" + resultado_de_examenes + "' " +
                            ", " + Peso_Talla + " " +
                            ", " + PCefalico + " " +
                            ", '" + edadactual + "' " +
                            ", '" + pendiente + "' " +
                            ", " + Tension_Arterial + "," + xaños + "," + xRegistro + ")";
            
            d.obtenerdt(query);
            //query = "select Max(Nfecha) from Notas_Evolucion";            
            //dt = d.obtenerdt(query);
            //con = dt.Rows[0][0].ToString();
            //insertarantigeno("90");
            
            //Response.Redirect("consultas.aspx?exp="+exp+"&con="+con,false);            
            //ejecutarjsadd("&con=" + con);
            //Session.Add("con", NFecha);
            datos_notasevolucion.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void ejecutarjsadd(string add)
    {
        //function urlcambiar(add) {
        //    var url = window.location.href;
        //    window.location.href = url + add;   
        //}
        ClientScript.RegisterStartupScript(this.GetType(), "myScript", "<script>javascript:window.location.href=window.location.href+'" + add + "'</script>");
    }
    public void ejecutarjs(string metodojs)
    {
        ClientScript.RegisterStartupScript(this.GetType(), "myScript", "<script>javascript:" + metodojs + "();</script>");
    }

    //Actualizar Informacion
    public void actualizarNotas_Evolucion(string expediente,string consulta)
    {
        try
        {
            string exp = expediente;
            string con = consulta;
            
            string sintomas = txt_sintomas.Text.Replace("'","''");
            string inhaloterapia = regresabit(cb_recibio.Checked);
            string notas_de_la_exploracion = txt_notas.Text.Replace("'", "''");
            string peso = txt_peso.Text;
            if (peso == "") { peso = "0"; }  
            string talla = txt_talla.Text;
            if (talla == "") { talla = "0"; }  
            string diastolica = txt_arterial2.Text;
            if (diastolica == "") { diastolica = "0"; }  
            string sistolica = txt_arterial1.Text;
            if (sistolica == "") { sistolica = "0"; }  
            string temperatura = txt_temp.Text;
            if (temperatura == "") { temperatura = "0"; }  
            string diagnostico = txt_diagnostico.Text;
            string diagnosticoConsultas = txt_diagnosticoConsultas.Text;
            string tratamiento = txtRecTrata.Text.Replace("'", "''");
            string tratamiento2 = txtRecTrata2.Text.Replace("'", "''");
            string solicitud_de_laboratorio = txtsoliciexalab.Text.Replace("'", "''");
            string solicitud_de_gabinete = txtsoliciexagab.Text.Replace("'", "''");
            string solicitud_de_otros = txtsoliciexaotro.Text.Replace("'", "''");
            string resultado_de_examenes = txtresulexalab.Text.Replace("'", "''");
            string Peso_Talla = "0";
            string PCefalico = "0";
            string Tension_Arterial = "0";
            string pendiente = txtpedientespaciente.Text;
            string query = "";
            string edadactual = "0";


            edadactual = Master.GettxtEdadConsulta;


            //*****
            //obtengo la fecha de nacimiento
            string xfechanac = ((TextBox)Master.FindControl("txt_FechaNac")).Text;
            string xfechacon = ((TextBox)Master.FindControl("txtFechaConsulta")).Text;
            //obtengo la fecha de la consulta
            // convertir la edad en decimal Ejemplo 10 años 0 meses 0 dias  = 10
            DateTime xfecha1 = DateTime.ParseExact(xfechanac, "dd/MM/yyyy", null);
            DateTime xfecha2 = DateTime.ParseExact(xfechacon, "dd/MM/yyyy", null); // fecha hoy
            TimeSpan dias = xfecha2.Subtract(xfecha1);

            float xaños = (float)dias.Days / 365;

            //****

      
            query = "UPDATE Notas_Evolucion SET " +
                " sintomas='" + sintomas + "'" +
                " ,inhaloterapia=" + inhaloterapia +
                " ,notas_de_la_exploracion='" + notas_de_la_exploracion + "'" +
                " ,peso=" + peso.Replace(",",".") +
                " ,talla=" + talla.Replace(",", ".") +
                " ,diastolica=" + diastolica.Replace(",", ".") + "" +
                " ,sistolica=" + sistolica.Replace(",", ".") +
                " ,temperatura=" + temperatura.Replace(",", ".") +                
                " ,diagnostico='" + diagnostico + "'" +
                " ,diagnosticoConsultas='" + diagnosticoConsultas + "'" +
                " ,tratamiento='" + tratamiento + "'" +
                " ,tratamiento2='" + tratamiento2 + "'" +
                " ,solicitud_de_laboratorio='" + solicitud_de_laboratorio + "'" +
                " ,solicitud_de_gabinete='" + solicitud_de_gabinete + "'" +
                " ,solicitud_de_otros='" + solicitud_de_otros + "'" +
                " ,resultado_de_examenes='" + resultado_de_examenes + "'" +
                " ,Peso_Talla=" + Peso_Talla +
                " ,PCefalico=" + PCefalico +
                " ,pendiente='" + pendiente + "'"+
                " ,edadactual='" + edadactual + "'" +
                " ,Tension_Arterial=" + Tension_Arterial +
                " ,edadactualdecimal=" + xaños +  
                " WHERE Expediente="+ exp +" and NFecha="+ con;
            datos d = new datos();
            d.obtenerdt(query);
            //guardarVacuna();
            //Response.Redirect("consultas.aspx?exp=" + exp + "&con=" + con);
            datos_notasevolucion.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    //Metodos de guardar
    public void guardar()
    {
        if (Request.QueryString["exp"] != null)
        {
            string exp = Request.QueryString["exp"].ToString();
            if (Request.QueryString["con"] != null)
            {
                Session["con"] = Request.QueryString["con"];
            }
            else { 
              //  Session["con"]=null;
            }


            if (Session["con"] != null)
            {
                string con = Session["con"].ToString();
               
                if (con != "")
                {
                    actualizarNotas_Evolucion(exp, con);
                }

            }
            else
            {
                //llamar insertar actualizarsintomasprin()
                if (Session["nuevacon"] != null)
                {
                    string fecha ="";
                    DataTable dt = new DataTable();
                    dt = new datos().obtenerdt("select Convert(varchar,TFecha,103) Fecha from Notas_Evolucion where Expediente="+ exp + " order by Tfecha desc");
                    if (dt.Rows.Count>0){ fecha =dt.Rows[0][0].ToString();}
                    if (DateTime.Now.ToString("dd/MM/yyyy") != fecha)
                    {
                        guardarNotas_Evolucion(exp);
                    }
                    else
                    {
                        lb_error.Text = "La consulta a crear ya existe!";
                    }
                }
            }         
        }
    }

    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            if (Session["con"] != null)
            {
                string con = Session["con"].ToString();
                //Llamar metodo de guardar o Actualizar
                if (verificarNotas_Evolucion(exp, con))
                {
                    //llamar Actualizar guardarsintomasprin()
                    actualizarNotas_Evolucion(exp, con);
                }
               
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                if (Session["nuevacon"] != null)
                {
                    string fecha = "";
                    DataTable dt = new DataTable();
                    dt = new datos().obtenerdt("select Convert(varchar,TFecha,103) Fecha from Notas_Evolucion where Expediente=" + exp + " order by Tfecha desc");
                    if (dt.Rows.Count > 0) { fecha = dt.Rows[0][0].ToString(); }
                    if (DateTime.Now.ToString("dd/MM/yyyy") != fecha)
                    {
                        guardarNotas_Evolucion(exp);
                    }
                    else
                    {
                        lb_error.Text = "La consulta a crear ya existe!";
                    }
                }
            }
        }
    }

    public Boolean verificarNotas_Evolucion(string exp,string consulta)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            if (exp!="" && consulta!="")
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = "select Expediente,NFecha from Notas_Evolucion where Expediente=" + exp + " and NFecha=" + consulta;
                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        con.Open();
                        if (command.ExecuteScalar()!=null)
                        {
                            if (command.ExecuteScalar().ToString() != "")
                            {
                                expGuardado = true;
                            }
                        }
                        con.Close();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expGuardado;
    }
   
    public Boolean regresaBoolean(string valor)
    {
        Boolean regresar = false;
        if (valor == "1")
        {
            regresar = true;
        }
        else
        {
            regresar = false;
        }
        return regresar;
    }

    public void cargarGrid()
    {
        datos d = new datos();
        gvdiagnosticosec.DataSource = d.obtenerdt("SELECT Diagnostico FROM Diagnosticos_secundarios ORDER BY Diagnostico");
        gvdiagnosticosec.DataBind();        
    }

    public void agregarGrupoLab(string nombre)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string grupo = "";
        string query = "SELECT e.Examen " +
                        "FROM Examenes_Laboratorio e " +
                        "INNER JOIN Examenes_Laboratorio_Grupo v on e.Clave=v.Examen " +
                        "INNER JOIN Grupos_Laboratorio g on v.Grupo=g.Clave " +
                        "Where g.NombreGrupo='"+nombre+"'";
        dt=d.obtenerdt(query);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            grupo = grupo + HttpUtility.HtmlDecode(dt.Rows[i][0].ToString());
            if (i < dt.Rows.Count - 1) { grupo = grupo + "\r\n"; }
        }
        if (txtsoliciexalab.Text == "") { txtsoliciexalab.Text = HttpUtility.HtmlDecode(grupo); }
        else { txtsoliciexalab.Text = HttpUtility.HtmlDecode(txtsoliciexalab.Text + "\r\n" + grupo); }
    }
    public void agregarGrupoGab(string nombre)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string grupo = "";
        string query = "SELECT e.Examen " +
                        "FROM Examenes_Gabinete e " +
                        "INNER JOIN Examenes_Gabinete_Grupo v on e.Clave=v.Examen " +
                        "INNER JOIN Grupos_Gabinete g on v.Grupo=g.Clave " +
                        "Where g.NombreGrupo='"+nombre+"'";
        dt = d.obtenerdt(query);
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            grupo = grupo + HttpUtility.HtmlDecode(dt.Rows[i][0].ToString());
            if (i < dt.Rows.Count - 1) { grupo = grupo + "\r\n"; }
        }
        if (txtsoliciexagab.Text == "") { txtsoliciexagab.Text = HttpUtility.HtmlDecode(grupo); }
        else { txtsoliciexagab.Text = HttpUtility.HtmlDecode(txtsoliciexagab.Text + "\r\n" + grupo); }
    }
        
    # region Metodos para GridView
    //Metodos para los grid de Diagnostico Secundario
    protected void gvdiagnosticosec_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvdiagnosticosec, "Select$" + e.Row.RowIndex);

        }
    }

    protected void gvdiagnosticosec_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txt_diagnosticoConsultas.Text == "")
        {
            txt_diagnosticoConsultas.Text = HttpUtility.HtmlDecode(gvdiagnosticosec.SelectedRow.Cells[0].Text);
        }
        else
        {
            txt_diagnosticoConsultas.Text = HttpUtility.HtmlDecode(txt_diagnosticoConsultas.Text) + "\r\n" + HttpUtility.HtmlDecode(gvdiagnosticosec.SelectedRow.Cells[0].Text);
        }
    }

    //Metodos para los grid de Tab Laboratorio
    protected void gvexalabsLab_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvexalabsLab, "Select$" + e.Row.RowIndex);

        }
    }

    protected void gvexalabsLab_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexalab.Text == "")
        {
            txtsoliciexalab.Text = HttpUtility.HtmlDecode(gvexalabsLab.SelectedRow.Cells[0].Text);
            cbExaLab.Checked = true;
        }
        else
        {
            txtsoliciexalab.Text = HttpUtility.HtmlDecode(txtsoliciexalab.Text) + "\r\n" + HttpUtility.HtmlDecode(gvexalabsLab.SelectedRow.Cells[0].Text);
            cbExaLab.Checked = true;
        }
    }

    protected void gvgruposlab_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvgruposlab, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvgruposlab_SelectedIndexChanged(object sender, EventArgs e)
    {
        agregarGrupoLab(gvgruposlab.SelectedRow.Cells[0].Text);
        cbExaLab.Checked = true;
  
    }

    protected void gvlistalablab_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvlistalablab, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvlistalablab_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexalab.Text == "")
        {
            txtsoliciexalab.Text = HttpUtility.HtmlDecode(gvlistalablab.SelectedRow.Cells[0].Text + ".- " + gvlistalablab.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaLab.Checked = true;
        }
        else
        {
            txtsoliciexalab.Text = HttpUtility.HtmlDecode(txtsoliciexalab.Text + "\r\n" + gvlistalablab.SelectedRow.Cells[0].Text + ".- " + gvlistalablab.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaLab.Checked = true;
        }
    }

    //Metodos para los grid de Tab Gabinete 
    protected void gvexalabsgabi_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvexalabsgabi, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvexalabsgabi_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexagab.Text == "")
        {
            txtsoliciexagab.Text = HttpUtility.HtmlDecode(gvexalabsgabi.SelectedRow.Cells[0].Text);
            cbExaGab.Checked = true;
        }
        else
        {
            txtsoliciexagab.Text = HttpUtility.HtmlDecode(txtsoliciexagab.Text + "\r\n" + gvexalabsgabi.SelectedRow.Cells[0].Text );
            cbExaGab.Checked = true;
        }
    }

    protected void gvgruposgabi_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvgruposgabi, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvgruposgabi_SelectedIndexChanged(object sender, EventArgs e)
    {
        agregarGrupoGab(gvgruposgabi.SelectedRow.Cells[0].Text);
        cbExaGab.Checked = true;
    }

    protected void gvlistalabgab_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvlistalabgab, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvlistalabgab_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexagab.Text == "")
        {
            txtsoliciexagab.Text = HttpUtility.HtmlDecode(gvlistalabgab.SelectedRow.Cells[0].Text + ".- " + gvlistalabgab.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaGab.Checked = true;
        }
        else
        {
            txtsoliciexagab.Text = HttpUtility.HtmlDecode(txtsoliciexagab.Text + "\r\n" + gvlistalabgab.SelectedRow.Cells[0].Text + ".- " + gvlistalabgab.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaGab.Checked = true;
        }
    }

    //Metodos para los grid de Tab Otros
    protected void gvexalabsotro_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvexalabsotro, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvexalabsotro_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexaotro.Text == "")
        {
            txtsoliciexaotro.Text = HttpUtility.HtmlDecode(gvexalabsotro.SelectedRow.Cells[0].Text );
            cbExaOtros.Checked = true;
        }
        else
        {
            txtsoliciexaotro.Text = HttpUtility.HtmlDecode(txtsoliciexaotro.Text + "\r\n" + gvexalabsotro.SelectedRow.Cells[0].Text );
            cbExaOtros.Checked = true;
        }
    }

    protected void gvgruposotro_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvgruposotro, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvgruposotro_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtsoliciexaotro.Text == "")
        {
            txtsoliciexaotro.Text = HttpUtility.HtmlDecode(gvgruposotro.SelectedRow.Cells[0].Text + ".- " + gvgruposotro.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaOtros.Checked = true;
        }
        else
        {
            txtsoliciexaotro.Text = HttpUtility.HtmlDecode(txtsoliciexaotro.Text + "\r\n" + gvgruposotro.SelectedRow.Cells[0].Text + ".- " + gvgruposotro.SelectedDataKey.Value + "\r\n" + "Favor de realizar: ");
            cbExaOtros.Checked = true;
        }
    }

    // Metodos para grid de VACUNAS en Vacunas
    protected void gvantigenovacunas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (Session["loadgv"]!=null)
        {
            if (Session["loadgv"].ToString() == "True")
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
                    e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
                    e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvantigenovacunas, "Select$" + e.Row.RowIndex);
                }
            }
        }
    }

    protected void gvantigenovacunas_SelectedIndexChanged(object sender, EventArgs e)
    {
        string clave = gvantigenovacunas.SelectedRow.Cells[0].Text;
        cargarantigenoparavacunanueva(clave);
        //cargarGridAntigeno();
        btnimprimirfolio.Enabled = true;
    }

    // Metodos para grid Mecicamentos en Receta
    protected void gvMedicamentos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvMedicamentos, "Select$" + e.Row.RowIndex);
        }
    }

    protected void gvMedicamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (txtRecTrata.Text == "")
        {
            txtRecTrata.Text = HttpUtility.HtmlDecode(gvMedicamentos.SelectedRow.Cells[0].Text);
            txtRecTrata2.Text = HttpUtility.HtmlDecode(gvMedicamentos.SelectedRow.Cells[0].Text);
        }
        else
        {
            txtRecTrata.Text = HttpUtility.HtmlDecode(txtRecTrata.Text + "\r\n" + gvMedicamentos.SelectedRow.Cells[0].Text);
            txtRecTrata2.Text = HttpUtility.HtmlDecode(txtRecTrata2.Text + "\r\n" + gvMedicamentos.SelectedRow.Cells[0].Text);
        }
    }

    #endregion

    #region CargarGrids

    //LLenar grig catalogo de laboratorios gvexalabsLab
    public void cargarGridLaboratorios()
    {
        try
        {
            datos d = new datos();
            DataTable dt =d.obtenerdt("SELECT Empresa,Direccion FROM Laboratorios");
            gvexalabsLab.DataSource = dt;
            gvexalabsLab.DataBind();            
            gvlistalablab.DataSource = dt;
            gvlistalablab.DataBind();            
            gvlistalabgab.DataSource = dt;
            gvlistalabgab.DataBind();
            gvgruposotro.DataSource = dt;
            gvgruposotro.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //llenar grid catalogo de grupos de lab gvgruposlab
    public void cargarGridGruposLab()
    {
        try
        {
            datos d = new datos();
            DataTable dt = d.obtenerdt("SELECT NombreGrupo FROM Grupos_Laboratorio");
            gvgruposlab.DataSource = dt;
            gvgruposlab.DataBind();
            gvgruposgabi.DataSource = dt;
            gvgruposgabi.DataBind();
            
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //llenar grid catalogo otros labs gvexalabsotro
    public void cargarGridLabOtros()
    {
        try
        {
            datos d = new datos();
            DataTable dt = d.obtenerdt("SELECT Examen FROM Examenes_Otros order by Examen");
            gvexalabsotro.DataSource = dt;
            gvexalabsotro.DataBind();
           
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //llenar grids catalogo de Examanes de Labs
    public void cargarGridExaLabs()
    {
        try
        {
            datos d = new datos();
            DataTable dt = d.obtenerdt("SELECT Examen FROM Examenes_Laboratorio");
            gvexalabsLab.DataSource = dt;
            gvexalabsLab.DataBind();
            gvexalabsgabi.DataSource = dt;
            gvexalabsgabi.DataBind();
            
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }    
        
    }
    //llenar exa labs gabinete
    public void cargarGridExaLabsGabin()
    {
        try
        {
            datos d = new datos();
            DataTable dt = d.obtenerdt("SELECT Examen FROM Examenes_Gabinete");
            gvexalabsgabi.DataSource = dt;
            gvexalabsgabi.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }

    }
    //llenar grid no de antigenos en vacunas
    public void cargarGridAtigenosVacunas(string expe,string con)
    {
        try
        {
            string conexion = "-1";
            if (con != "") { conexion = con; }
            string query = "SELECT p.Clave,p.Nombre FROM Registro_Pruebas_Cutaneas r " +
                            " INNER JOIN Pruebas_Cutaneas p on r.Prueba=p.Clave " +
                            " WHERE Expediente =" + expe;            
            datos d = new datos();
            DataTable dt = d.obtenerdt(query); 
            //Agregamos manualmente antigeno 90
            DataRow dr;
            dr = dt.NewRow();
            dr["Clave"] = "90";
            dr["Nombre"] = "MRV / VITS";
            dt.Rows.Add(dr);
            //DataRow dr3;
            //dr3 = dt.NewRow();
            //dr3["Clave"] = "90";
            //dr3["Nombre"] = "VITS:";
            //dt.Rows.Add(dr3);

            DataRow dr2;
            dr2 = dt.NewRow();
            dr2["Clave"] = "1000";
            dr2["Nombre"] = "AFORAR A:";
            dt.Rows.Add(dr2);


            gvantigenovacunas.DataSource = dt;
            gvantigenovacunas.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }

    }

    public void cargarConVacunas(string expe, string con)
    {
        try
        {
            datos d = new datos();
            string nvacuna = "";
            DataTable dt = new DataTable();
            string query = "";

            if (Session["tablaComposicion"] != null)
            {
                dt = (DataTable)Session["tablaComposicion"];
            }
            else
            {
                //Obtener ultima vacuna del expediente
                if (expe == "") { expe = "-1"; }
                query = "Select Max(Vacuna) from Frascos_Vacunas where Expediente=" + expe;
                dt = d.obtenerdt(query);
                if (dt.Rows.Count > 0) { nvacuna = dt.Rows[0][0].ToString(); }
                if (nvacuna == "") { nvacuna = "-1"; }
                query = "SELECT fv.Vacuna,fv.Expediente,ClaveAntigeno as Clave,pc.Nombre,af.Concentracion,af.Dosis,af.Reaccion " +
                        ",Acuosa,tipovacuna1,Oral,tipovacuna2,Alergoide,Nasal,FechaPreparado,Allpyral " +
                        "FROM Frascos_Vacunas fv " +
                        "join Antigenos_Frascos af on fv.Expediente=af.Frasco and af.Vacuna=" + nvacuna +
                        "join Pruebas_Cutaneas pc on ClaveAntigeno=pc.Clave " +
                        "Where Expediente=" + expe + " and fv.Vacuna=" + nvacuna + " " +
                        "order by fv.Vacuna desc,Expediente,Nfecha,ClaveAntigeno";                
                //Llenar Grid y datos con dt segun consulta o sesion
                dt = d.obtenerdt(query);
            }
            if (dt.Rows.Count > 0)
            {
                cbAcuosa.Checked = regresaBool(dt.Rows[0][7].ToString());
                if (dt.Rows[0][8].ToString() != "") { cbTipovacuna1.Checked = true; }
                txttipovacuna1.Text = dt.Rows[0][8].ToString();
                cbOral.Checked = regresaBool(dt.Rows[0][9].ToString());
                if (dt.Rows[0][10].ToString() != "") { cbTipovacuna2.Checked = true; }
                txttipocavuna2.Text = dt.Rows[0][10].ToString();
                cbAlergoide.Checked = regresaBool(dt.Rows[0][11].ToString());
                cbNasal.Checked = regresaBool(dt.Rows[0][12].ToString());
                cbAllpyral.Checked = regresaBool(dt.Rows[0]["Allpyral"].ToString());

                txtfechevacunas.Text = dt.Rows[0][13].ToString();
                txtfrascovacunas.Text = dt.Rows[0][0].ToString();

                gvcompsicionvacuna.DataSource = dt;
                gvcompsicionvacuna.DataBind();
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void cargarTodasVacunas(string expe)
    {
        try
        {
            datos d = new datos();
            string query = "SELECT convert(varchar,TFecha,103) as " +
                            "Fecha,fv.Vacuna as Frasco,'Tipo',af.ClaveAntigeno as 'Clave antigeno'," +
                            "pc.Nombre as 'Nombre del antígeno',[Concentracion],[Dosis],[Reaccion],  " +
                            "fv.Acuosa,fv.Glicerinada,fv.Allpyral,fv.Alergoide,fv.Oral,fv.Nasal,fv.tipovacuna1,fv.tipovacuna2 " +
                            "FROM Frascos_Vacunas fv  join (         " +
                            "			select ClaveAntigeno,Frasco as Frasco,Concentracion as Concentracion         " +
                            "			,Dosis as Dosis,Reaccion as Reaccion,af.Vacuna " +
                            "			from Antigenos_Frascos af         " +
                            "			) af " +
                            "			on af.Vacuna=fv.Vacuna  " +
                            "join Pruebas_Cutaneas pc on af.ClaveAntigeno=pc.Clave			  " +
                            "Where Expediente=" + expe + 
                            " group by TFecha,fv.Vacuna,ClaveAntigeno,pc.Nombre,Concentracion,Dosis, fv.Acuosa,fv.Glicerinada,fv.Allpyral,fv.Alergoide,fv.Oral,fv.Nasal,fv.tipovacuna1,fv.tipovacuna2" +
                            " ,Reaccion,Expediente,NFecha " +
                            " order by fv.Vacuna desc,Nfecha desc,Expediente,ClaveAntigeno ";
            DataTable dt = new DataTable();
            dt = d.obtenerdt(query);
            //Inicia el código para crear tabla :)
            //<tr>
            //    <th>Fecha</th>
            //    <th>Frascos</th>
            //    <th>Tipo</th>
            //    <th>Clave antigeno</th>
            //    <th>Nombre del antígeno</th>
            //    <th>Concentración</th>
            //    <th>Dosis</th>
            //    <th>Reacción</th>
            //</tr>
            string fechacompara = "";
            string fecha = "";
            string frascos = "";
            string frascoscompar = "";
            string tipo = "";
            string clave = "";
            string nomanti = "";
            string concen = "";
            string dosis = "";
            string reaccion = ""; 
            int cantFrasAlpiral=0;
            int cantFrasAlergoide=0;
            int catnFrasTotal = 0;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            //Crear dt Vacunas
            DataTable tablaVacunas= new DataTable();
            tablaVacunas.Columns.Add("Fecha", typeof(string));
            tablaVacunas.Columns.Add("Folio", typeof(string));
            tablaVacunas.Columns.Add("Tipo", typeof(string));
            tablaVacunas.Columns.Add("Antigeno", typeof(string));
            tablaVacunas.Columns.Add("Nombre", typeof(string));
            tablaVacunas.Columns.Add("Concentracion", typeof(string));
            tablaVacunas.Columns.Add("Dosis", typeof(string));
            tablaVacunas.Columns.Add("Reaccion", typeof(string));
            DataRow dr = null;
            //Iniciar llenado nuevo
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sb.Append(@" <tr>");
                if (dt.Rows[i][1].ToString() == frascoscompar)
                {
                    fecha = "";
                    frascos = "";
                    tipo = "";
                }
                else
                {
                    fecha = dt.Rows[i][0].ToString();
                    frascos = dt.Rows[i][1].ToString();
                    //tipo = dt.Rows[i][2].ToString(); "fv.Acuosa,fv.Glicerinada,fv.Allpyral,fv.Alergoide,fv.Oral,fv.Nasal,fv.tipovacuna1,fv.tipovacuna2" +
                    //Verificr tipo de vacuna
                    //Frasco
                    if (dt.Rows[i]["Acuosa"].ToString() == "1") { tipo = "Acuosa"; cantFrasAlergoide++; }
                    if (dt.Rows[i]["Oral"].ToString() == "1") { tipo = "Oral"; cantFrasAlergoide++; }
                    if (dt.Rows[i]["Nasal"].ToString() == "1") { tipo = "Nasal"; cantFrasAlergoide++; }
                    if (dt.Rows[i]["tipovacuna1"].ToString() != "") { tipo = dt.Rows[i]["tipovacuna1"].ToString(); cantFrasAlergoide++; }                    
                    //Dosis
                    if (dt.Rows[i]["Alergoide"].ToString() == "1") { tipo = "Alergoide"; cantFrasAlpiral++; }
                    if (dt.Rows[i]["Allpyral"].ToString() == "1") { tipo = "Allpyral"; cantFrasAlpiral++; }
                    if (dt.Rows[i]["tipovacuna2"].ToString() != "") { tipo = dt.Rows[i]["tipovacuna2"].ToString(); cantFrasAlpiral++; }
                }
                clave = dt.Rows[i][3].ToString();
                nomanti = dt.Rows[i][4].ToString();
                concen = dt.Rows[i][5].ToString();
                dosis = dt.Rows[i][6].ToString();
                reaccion = dt.Rows[i][7].ToString();
                fechacompara = dt.Rows[i][0].ToString();
                frascoscompar = dt.Rows[i][1].ToString();

                dr = tablaVacunas.NewRow();                
                dr["Fecha"] = fecha;
                dr["Folio"] = frascos;
                dr["Tipo"] = tipo;
                dr["Antigeno"] = clave;
                dr["Nombre"] = nomanti;
                dr["Concentracion"] = concen;
                dr["Dosis"] = dosis;
                dr["Reaccion"] = reaccion;
                tablaVacunas.Rows.Add(dr);                

                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th style=""width:110px;"">" + fecha + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th style=""width:80px;"">" + frascos + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th style=""width:100px;"">" + tipo + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th>" + clave + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th style=""width:350px;"">" + nomanti + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th>" + concen + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th>" + dosis + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@"    <th>" + reaccion + "</th>");
                //sb.Append(@"   " + Environment.NewLine);
                //sb.Append(@" </tr>");
            }
            //Literal1.Text = sb.ToString();
            //gvFrascos.DataSource = d.obtenerdt(query);
            catnFrasTotal = cantFrasAlergoide + cantFrasAlpiral;

            lbNoFracos.Text= cantFrasAlergoide.ToString();

            lbNoAllpyral.Text = cantFrasAlpiral.ToString();

            lbNoTotales.Text = catnFrasTotal.ToString();

            gvFrascos.DataSource=tablaVacunas;
            //gvFrascosCabecera.DataSource = tablaVacunas;
            gvFrascos.DataBind();
            //gvFrascosCabecera.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    //gvMedicamentos
    public void cargarMedicamentos()
    {
        try
        {
            datos d = new datos();
            string query = "SELECT medicina FROM Medicamentos order by medicina ";
            gvMedicamentos.DataSource = d.obtenerdt(query);
            gvMedicamentos.DataBind();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    #endregion

    protected void btn_agregar_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("~/catalogos/catdiagconsulta.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }        
    }
    protected void btnagregarexalab_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("~/catalogos/catexamenes.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    //btnagregarlablab_Click
    protected void btnagregarlablab_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("~/catalogos/catlabclinicos.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    //btnagregarexagabi_Click
    protected void btnagregarexagabi_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("~/catalogos/catexamenes.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    //btnagregarexagabi_Click
    protected void btnagregarexaotro_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("~/catalogos/catexamenes.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    //Cargar tab Vacunas
    public void cargarVacunas()
    {

    }

    // Nueva Vacuna
    protected void btngrabarvacunas_Click(object sender, EventArgs e)
    {        

        string exp = "";
        string con = "";        
        Session.Add("loadgv", "True");
        if (Request.QueryString["exp"] != null)
        {
            exp = Request.QueryString["exp"].ToString();
            if (Session["con"] != null)
            {
                con = Session["con"].ToString();
                cargarGridAtigenosVacunas(exp, con);
            }
        }
        cbAcuosa.Enabled = true;
        cbAcuosa.Checked = false;
        cbTipovacuna1.Enabled = true;
        cbTipovacuna1.Checked = false;
        txttipovacuna1.ReadOnly = false;
        txttipovacuna1.Text = "";
        cbOral.Enabled = true;
        cbOral.Checked = false;
        cbTipovacuna2.Enabled = true;
        cbTipovacuna2.Checked = false;
        txttipocavuna2.ReadOnly = false;
        txttipocavuna2.Text="";
        cbAlergoide.Enabled = true;
        cbAlergoide.Checked = false;
        cbNasal.Enabled = true;
        cbNasal.Checked = false;
        cbAllpyral.Enabled = true;
        cbAllpyral.Checked = false;
        txtfechevacunas.Text = "";
        txtfrascovacunas.Text = "";
        crearnuevavacuna();
        btncancelarvacunas.Enabled = true;
    }
    public void crearnuevavacuna()
    {
        gvcompsicionvacuna.DataSource = null;
        gvcompsicionvacuna.DataBind();
        Session["tablaComposicion"] = null;
    }

    protected void btncancelarvacunas_Click(object sender, EventArgs e)
    {

        string exp = "";
        string con = "";
        Session.Add("loadgv", "False");
        if (Request.QueryString["exp"] != null)
        {
            exp = Request.QueryString["exp"].ToString();
            if (Request.QueryString["con"] != null)
            {
                con = Request.QueryString["con"].ToString();
                cargarGridAtigenosVacunas(exp, con);
                crearnuevavacuna();                
            }
        }
        cbAcuosa.Enabled = false;
        cbAcuosa.Checked = false;
        cbTipovacuna1.Enabled = false;
        cbTipovacuna1.Checked = false;
        txttipovacuna1.ReadOnly = true;
        txttipovacuna1.Text = "";
        cbOral.Enabled = false;
        cbOral.Checked = false;
        cbTipovacuna2.Enabled = false;
        cbTipovacuna2.Checked = false;
        txttipocavuna2.ReadOnly = true;
        txttipocavuna2.Text = "";
        cbAlergoide.Enabled = false;
        cbAlergoide.Checked = false;
        cbNasal.Enabled = false;
        cbNasal.Checked = false;
        cbAllpyral.Checked = false;
        cbAllpyral.Checked = false;
        txtfechevacunas.Text = "";
        txtfrascovacunas.Text = "";
        btncancelarvacunas.Enabled = false;
        btnimprimirfolio.Enabled = false;
    }
    
  

    public void cargarantigenoparavacunanueva(string clave)
    {
        string query = "";
        try
        {
            string Expediente = "";
            string con = "0";
            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["exp"].ToString() != "")
                {
                    if (Request.QueryString["con"] != null)
                    {
                        if (Request.QueryString["con"] != "")
                        {
                            con = Request.QueryString["con"];
                        }
                    }
                    Expediente = Request.QueryString["exp"];
                }
            }           
            //Crear e Insertar en tabla temporal            
            DataTable tablaComposicion = new DataTable();
            tablaComposicion.Columns.Add("Frasco", typeof(string));
            tablaComposicion.Columns.Add("Clave", typeof(string));
            tablaComposicion.PrimaryKey = new DataColumn[] { tablaComposicion.Columns["Clave"] };
            tablaComposicion.Columns.Add("Nombre", typeof(string));
            tablaComposicion.Columns.Add("Concentracion", typeof(string));
            tablaComposicion.Columns.Add("Dosis", typeof(string));
            tablaComposicion.Columns.Add("Reaccion", typeof(string));
            if (Session["tablaComposicion"] != null) { tablaComposicion = (DataTable)(Session["tablaComposicion"]); }
            //Obtener Nombre del antigeno
            query = "select Nombre from Pruebas_Cutaneas Where Clave="+ clave;
            datos d = new datos();
            string nombreantigeno = "";
            if (d.obtenerdt(query).Rows.Count > 0) { nombreantigeno = d.obtenerdt(query).Rows[0][0].ToString(); }
            //Insertar registro
            if (clave == "90")
            {
                tablaComposicion.Rows.Add(new Object[] { Expediente, clave, nombreantigeno, "1", "0.3", "" });
            }
            else{
                if (clave == "1000")
                {
                    tablaComposicion.Rows.Add(new Object[] { Expediente, clave, "AFORAR A:", "1", "0", "" });
                }
                else
                {
                    tablaComposicion.Rows.Add(new Object[] { Expediente, clave, nombreantigeno, "1", "0", "" });
                }
            }
                        
            //Cargar datatable temporal
            gvcompsicionvacuna.DataSource = tablaComposicion;
            gvcompsicionvacuna.DataBind();
            //Guardar datatable temporal
            Session.Add("tablaComposicion", tablaComposicion);
            //cargarConVacunas(Expediente, con);
        }
        catch (Exception ex)
        {
            //lb_error.Text = query + " " + ex.Message;
            lb_error.Text = "Verificar si el antigeno ya existe en el compuesto.";
        }
    }
    //Para guardado
    public string regresabit(Boolean cboxtrue)
    {
        string regresa = "0";
        if (cboxtrue) { regresa = "1"; }
        return regresa;
    }
    //Para llenado
    public Boolean regresaBool(string dtbool)
    {
        Boolean regresa = false;
        if (dtbool == "1") { regresa = true; }
        if (dtbool == "True") { regresa = true; }
        return regresa;
    }
    //Creacion de vacunas
    //Insercion del antigeno temporal 
    public void insertarantigeno(string clave)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string query = "";

        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        string numerof = DateTime.Now.DayOfYear.ToString();
        string expe = Request.QueryString["exp"].ToString();
        
        query = "INSERT INTO Registro_Pruebas_Cutaneas " +
           "(Expediente,NFecha,Prueba,Reacción,TFecha) VALUES (" +
           expe +
           ",'" + numerof + "' " +
           ",'" + clave + "' " +
           ",'' " +
           ",'" + fecha + "')";
                
        dt = d.obtenerdt(query);
    }



    protected void gvcompsicionvacuna_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "guardar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string clave = gvcompsicionvacuna.Rows[index].Cells[0].Text;
            string concentracion = "0";
            string reaccion = "";
            string dosis = "0";
            TextBox txtconcentracion = new TextBox();
            txtconcentracion = (TextBox)gvcompsicionvacuna.Rows[index].Cells[3].FindControl("txtconcentracion");
            if (txtconcentracion.Text != "") { concentracion = txtconcentracion.Text;}            

            TextBox txtreaccion = new TextBox();
            txtreaccion = (TextBox)gvcompsicionvacuna.Rows[index].Cells[3].FindControl("TxtReaccion");
            //if (txtreaccion.Text != null) { reaccion = txtreaccion.Text; }            
            reaccion = txtreaccion.Text;

            TextBox txtdosis = new TextBox();
            txtdosis = (TextBox)gvcompsicionvacuna.Rows[index].Cells[3].FindControl("TxtDosis");
            if (txtdosis.Text != "") { dosis = txtdosis.Text; }

           
            string exp = "";
            string con = "";
            if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
            if (Request.QueryString["con"] != null) { con = Request.QueryString["con"].ToString(); }
            //query = "Update Antigenos_Frascos set Dosis = " + dosis + " ,Reaccion ='" + reaccion + "',Concentracion="+concentracion+" WHERE Frasco = " + exp + " and ClaveAntigeno=" + clave + "";
            //datos d = new datos();
            //d.obtenerdt(query);
            //cargarConVacunas(exp, con);
            guardarDetalleComposicion(clave, concentracion, dosis, reaccion);

            //Cargar datatable temporal
            DataTable tablaComposicion = new DataTable();
            if (Session["tablaComposicion"] != null) { tablaComposicion = (DataTable)(Session["tablaComposicion"]); }
            gvcompsicionvacuna.DataSource = tablaComposicion;
            gvcompsicionvacuna.DataBind();
            
        }
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string clave = gvcompsicionvacuna.Rows[index].Cells[0].Text;
            DataTable tablaComposicion = new DataTable();
            if (Session["tablaComposicion"] != null)
            {
                tablaComposicion = (DataTable)(Session["tablaComposicion"]);                
                tablaComposicion.Rows[index].Delete();
            }
            //Cargar datatable temporal
            gvcompsicionvacuna.DataSource = tablaComposicion;
            gvcompsicionvacuna.DataBind();
            //Guardar datatable temporal
            Session.Add("tablaComposicion", tablaComposicion);
        }
    }
    public void guardarDetalleComposicion(string clave,string concentracion,string dosis,string reaccion)
    {

        //Actualizar datatable temporal
        //Crear e Insertar en tabla temporal            
        DataTable tablaComposicion = new DataTable();
        if (Session["tablaComposicion"] != null)
        {
            tablaComposicion = (DataTable)(Session["tablaComposicion"]);
            DataRow dr = null;
            dr = tablaComposicion.Rows.Find(clave);
            if (dr == null)
            {
                //No se encontró la fila. Crear nueva fila
                dr = tablaComposicion.NewRow();
                //dr["Frasco"] = concentracion;
                //dr["Clave"] = concentracion;
                //dr["Nombre"] = concentracion;
                dr["Concentracion"] = concentracion;
                dr["Dosis"] = dosis;
                dr["Reaccion"] = reaccion;
                tablaComposicion.Rows.Add(dr);
            }
            else
            {
                //Fila encontrada
                dr["Concentracion"] = concentracion;
                dr["Dosis"] = dosis;
                dr["Reaccion"] = reaccion;
            }
        }        
        //Guardar datatable temporal
        Session.Add("tablaComposicion", tablaComposicion);
    }

    public void borrarAntigenos_Frascos(string frasco)
    {
        string nofrasco="0";
        if (frasco!=""){ nofrasco=frasco;}
        string query = " Delete from Antigenos_Frascos where Frasco=" + nofrasco;
        datos d = new datos();
        d.obtenerdt(query);
    }
    
    public string obtenerultimofrasco()
    {
        string regresar = "";
        datos d = new datos();
        string query = "";
        query = "select max(Vacuna) from Frascos_Vacunas";
        DataTable dt = new DataTable();
        dt=d.obtenerdt(query);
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

    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
            guardarCerrar();
        }
    }

    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {
        guardar();
    }

    //guardarVacuna();
    protected void btnguardarimprimirfolio_Click(object sender, EventArgs e)
    {
        if (this.gvcompsicionvacuna.Rows.Count == 0)
        {
            ((Button)sender).Enabled = false;
            lb_error.Text = "No ha seleccionado ningun componente";
            return;
        }
        
        
        if (cbAcuosa.Checked || cbAlergoide.Checked || cbAllpyral.Checked || cbNasal.Checked || cbOral.Checked || cbTipovacuna1.Checked || cbTipovacuna2.Checked)
        {
            guardarDetalleComposicionTotal(); //Temporal
            //Cargar datatable temporal
            DataTable tablaComposicion = new DataTable();
            if (Session["tablaComposicion"] != null) { tablaComposicion = (DataTable)(Session["tablaComposicion"]); }
            gvcompsicionvacuna.DataSource = tablaComposicion;
            gvcompsicionvacuna.DataBind();

            guardarVacuna();
            cbAcuosa.Enabled = false;
            cbTipovacuna1.Enabled = false;
            txttipovacuna1.ReadOnly = true;
            cbOral.Enabled = false;
            cbTipovacuna2.Enabled = false;
            txttipocavuna2.ReadOnly = true;
            cbAlergoide.Enabled = false;
            cbNasal.Enabled = false;
            cbAllpyral.Enabled = false;
            cbAllpyral.Checked = false;
            string expe = "";
            if (Request.QueryString["exp"].ToString() != null) { expe = Request.QueryString["exp"].ToString(); }
            cargarTodasVacunas(expe);
            ((Button)sender).Enabled = false;
           
            this.btncancelarvacunas.Enabled = false;
        }
        else { lb_error.Text = "Selecciona tipo de vacuna"; }
    }
    //Guardar Vacuna y Composición
    public void guardarDetalleComposicionTotal()
    {        
        string clave = "";
        string concentracion = "0";
        string reaccion = "";
        string dosis = "0";        
        
        string exp = "";
        string con = "";
        if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
        if (Request.QueryString["con"] != null) { con = Request.QueryString["con"].ToString(); }

        for (int i = 0; i < gvcompsicionvacuna.Rows.Count; i++)
        {
            clave = gvcompsicionvacuna.Rows[i].Cells[0].Text;
            TextBox txtconcentracion = new TextBox();
            txtconcentracion = (TextBox)gvcompsicionvacuna.Rows[i].Cells[3].FindControl("txtconcentracion");
            if (txtconcentracion.Text != "") { concentracion = txtconcentracion.Text; }

            TextBox txtreaccion = new TextBox();
            txtreaccion = (TextBox)gvcompsicionvacuna.Rows[i].Cells[3].FindControl("TxtReaccion");
            //if (txtreaccion.Text != null) { reaccion = txtreaccion.Text; }            
            reaccion = txtreaccion.Text;

            TextBox txtdosis = new TextBox();
            txtdosis = (TextBox)gvcompsicionvacuna.Rows[i].Cells[3].FindControl("TxtDosis");
            if (txtdosis.Text != "") { dosis = txtdosis.Text; }

            guardarDetalleComposicion(clave, concentracion, dosis, reaccion);
        }
    }
    public void guardarVacuna() 
    {
        string query = "";
        try
        {
            if (Session["tablaComposicion"] != null && Session["loadgv"] == "True")
            {

                string clave = obtenerultimofrasco();
                string Expediente = "";
                string con = "0";
                if (Request.QueryString["exp"] != null)
                {
                    if (Request.QueryString["exp"].ToString() != "")
                    {
                        if (Request.QueryString["con"] != null)
                        {
                            if (Request.QueryString["con"] != "")
                            {
                                con = Request.QueryString["con"];
                            }
                        }
                        Expediente = Request.QueryString["exp"];
                    }
                }

                string Vacuna = clave;
                txtfrascovacunas.Text = clave;
                string NFecha = DateTime.Now.ToOADate().ToString();
               // string TFecha = DateTime.Now.ToString("dd/MM/yyyy").Substring(0, 10);
                string TFecha = DateTime.Now.ToString("dd/MM/yyyy");
                txtfechevacunas.Text = TFecha;
                string Acuosa = regresabit(cbAcuosa.Checked);
                string Tipovacuna1 = txttipovacuna1.Text;
                string Tipovacuna2 = txttipocavuna2.Text;
                string Alergoide = regresabit(cbAlergoide.Checked);
                string Oral = regresabit(cbOral.Checked);
                string Nasal = regresabit(cbNasal.Checked);
                string allpyral = regresabit(cbAllpyral.Checked);
                string Preparado = "0";
                DateTime fechahoy = DateTime.Now;
               // string FechaPreparadoarchar = fechahoy.ToString("dd/MM/yyyy").Substring(0, 10);
                string FechaPreparadoarchar = fechahoy.ToString("dd/MM/yyyy");
                string NFechaPreparadont = fechahoy.ToOADate().ToString();
                int Usuario = 2;
              //  string Hora = "00:00:00";
                string Recepcion = "1";
                if (Session["Registro"] != null) { Usuario = int.Parse(Session["Registro"].ToString()); }
                query = " INSERT INTO Frascos_Vacunas " +
                        "    (Vacuna " +
                        "    ,Expediente " +
                        "    ,NFecha " +
                        "    ,TFecha " +
                        "    ,Acuosa " +
                        "    ,tipovacuna1 " +
                        "    ,tipovacuna2 " +
                        "    ,Alergoide " +
                        "    ,Oral " +
                        "    ,Nasal " +
                        "    ,Preparado " +
                        "    ,FechaPreparado " +
                        "    ,NFechaPreparado " +
                        "    ,Usuario " +
                      //  "    ,Hora " +
                        "    ,Allpyral " +
                        "    ,Recepcion,bandera) " +
                        " VALUES " +
                        "(" + Vacuna + " " +
                        ", " + Expediente + " " +
                        ", " + NFecha + " " +
                        ", Convert(date,'" + TFecha + "',103) " +
                        ", " + Acuosa + " " +
                        ", '" + Tipovacuna1 + "' " +
                        ", '" + Tipovacuna2 + "' " +
                        ", " + Alergoide + " " +
                        ", " + Oral + " " +
                        ", " + Nasal + " " +
                        ", " + Preparado + " " +
                        //", '" + FechaPreparadoarchar + "' " +
                       ",  Convert(date,'" + FechaPreparadoarchar + "',103) " +
                        ", " + NFechaPreparadont + " " +
                        ", " + Usuario + " " +
                      //  ", '" + Hora + "' " +
                        ", " + allpyral + " " +
                        ", '" + Recepcion + "',1) "; // le pongo un uno ya que deberan de guardarse siempre con 1 para no permitir duplicados
                datos d = new datos();
                d.obtenerdt(query);
                //Insertar Composicion de la Vacuna insertarda        
                grabarVacunaComposicion(Vacuna);
                Session.Add("loadgv", "False");
                btnimprimirvacuna.Enabled = true;
                lbfoliovacuna.Text = "    " + clave;
                
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message + query;
        }

    }
    public void grabarVacunaComposicion(string Vacuna)
    {
        try
        {

            string Frasco = "0";
            string ClaveAntigeno = "";
            string Concentracion = "0";
            string Dosis = "0";
            string Reaccion = "";
            string query = "";
            DataTable tablaComposicion = new DataTable();
            if (Session["tablaComposicion"] != null)
            {
                datos d = new datos();
                tablaComposicion = (DataTable)(Session["tablaComposicion"]);
                //Obtener ultimo frasco
                //query = "Select Max(Frasco) From Antigenos_Frascos ";
                //int nFrasco=Convert.ToInt32(d.obtenerdt(query).Rows[0][0])+1;
                //Frasco = nFrasco.ToString();
                if (Request.QueryString["exp"] != null) { Frasco = Request.QueryString["exp"].ToString(); }
                //Insertar datatable temporal
                for (int i = 0; i < tablaComposicion.Rows.Count; i++)
                {
                    //Insertar a base de datos
                    ClaveAntigeno = tablaComposicion.Rows[i][1].ToString();
                    Concentracion = tablaComposicion.Rows[i][3].ToString();
                    Dosis = tablaComposicion.Rows[i][4].ToString();
                    Reaccion = tablaComposicion.Rows[i][5].ToString();
                    query = "INSERT INTO Antigenos_Frascos" +
                            "(Frasco         " +
                            ",ClaveAntigeno  " +
                            ",Concentracion  " +
                            ",Dosis          " +
                            ",Vacuna          " +
                            ",Reaccion)      " +
                            "VALUES          " +
                            "(" + Frasco + "" +
                            "," + ClaveAntigeno + "" +
                            "," + Concentracion + "" +
                            "," + Dosis + "" +
                            "," + Vacuna + "" +
                            ",'" + Reaccion + "')";
                    d.obtenerdt(query);
                   
                }
                Session["tablaComposicion"] = null;
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    protected void ibtn_imprime_Click(object sender, EventArgs e)
    {        
        string folio = "0";

        if (lbfoliovacuna.Text != "") { folio = lbfoliovacuna.Text; }
        double numerofecha = DateTime.Now.ToOADate();
        string query = "UPDATE Frascos_Vacunas SET Recepcion=0, FechaPreparado=CAST(GETDATE() AS date), Hora=GETDATE(), NFechaPreparado=" + numerofecha + " where Vacuna=" + folio;
        datos d = new datos();        
        d.obtenerdt(query);
        btnimprimirvacuna.Enabled = false;
        btnimprimirfolio.Enabled = false;
    }

    //Cargar los Diagnositicos Principales a la consulta tomados de la Vista => Vista_Diagnostico0_Historia
    public void cargarDiagsnostiPrinciapalExp(string exp,string nconsulta)
    {
        datos c = new datos();
        string query = "";
        DataTable dt = new DataTable();
      
        
        // si la consulta NO es la ultima entonces muestro los diagnosticos de la consulta
        // aunque tengan nuevos diagnosticos
        int ultimaConsulta = c.ObtenerInteger("SELECT max(NFecha) FROM Notas_Evolucion WHERE Expediente=" + exp );

        if (ultimaConsulta == Convert.ToInt32(nconsulta) || nconsulta=="0") // si es la ultima consulta, hace lo mismo
        {

          
            query = "select * from Vista_Diagnostico0_Historia Where Expediente='" + exp + "'";

            dt = c.obtenerdt(query);
            if (dt.Rows.Count > 0)
            {
                string diagnosticos = "";
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][1].ToString()); if (dt.Rows[0][1].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][2].ToString()); if (dt.Rows[0][2].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][3].ToString()); if (dt.Rows[0][3].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][4].ToString()); if (dt.Rows[0][4].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][5].ToString()); if (dt.Rows[0][5].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][6].ToString()); if (dt.Rows[0][6].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][7].ToString()); if (dt.Rows[0][7].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][8].ToString()); if (dt.Rows[0][8].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][9].ToString()); if (dt.Rows[0][9].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][10].ToString()); if (dt.Rows[0][10].ToString().Trim() != "") { diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][11].ToString());
                if (dt.Rows[0][11].ToString().Trim() != "") { diagnosticos = diagnosticos + " " + HttpUtility.HtmlDecode(dt.Rows[0][12].ToString()); diagnosticos = diagnosticos + "\r\n"; }
                diagnosticos = diagnosticos + HttpUtility.HtmlDecode(dt.Rows[0][13].ToString());
                if (dt.Rows[0][13].ToString().Trim() != "") { diagnosticos = diagnosticos + " " + HttpUtility.HtmlDecode(dt.Rows[0][14].ToString()); diagnosticos = diagnosticos + "\r\n"; }
                if (diagnosticos.Length > 2)
                {
                    txt_diagnostico.Text = diagnosticos.Substring(0, diagnosticos.Length - 2);
                }
            }
            query = "select c.Diagnostico from Diagnostico1_Historia d Join Diagnosticos_Historia c on d.Diagnostico=c.Clave Where Expediente=" + exp;
            dt = c.obtenerdt(query);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                txt_diagnostico.Text = HttpUtility.HtmlDecode(txt_diagnostico.Text) + "\r\n" + HttpUtility.HtmlDecode(dt.Rows[i][0].ToString());
           
            }
            this.txt_diagnostico.BackColor = Color.White;
        }
        else {  // no es la ultima consulta entonces pongo los diagnosticos guardados
           string consulta = "select diagnostico from Notas_Evolucion WHERE Expediente=" + exp + " and NFecha=" + nconsulta;
           txt_diagnostico.Text = HttpUtility.HtmlDecode(c.ObtenerString(consulta));
           this.txt_diagnostico.BackColor = Color.PapayaWhip;
        }

    }

    //Imprimir Receta Medicas *************************************************
 
    protected void btnRecFormImprimir_Click(object sender, EventArgs e)
    {
        try
        {
                 
            ibtn_guardar_Click(null, new ImageClickEventArgs(0, 0));
          
            Microsoft.Reporting.WebForms.Warning[] warnings;
            string[] streamids;
            string mimeType;
            string encoding;
            string extension;
            ReportViewer rv = new ReportViewer();
            ReportDataSource reportDataSource = new ReportDataSource();
            ReportParameter[] parameters = new ReportParameter[2];
            reportDataSource.Name = "DataSet1";
            datos_notasevolucion.DataBind();     
            reportDataSource.Value = datos_notasevolucion;
          
            string receta = "reprecetamedica.rdlc";
            int valor = 0;
            
            if (cbImprimidoble.Checked) { valor = valor + 1; }
            if (cbExaLab.Checked) { valor = valor + 2; }
            if (cbExaGab.Checked) { valor = valor + 3; }
            if (cbExaOtros.Checked) { valor = valor + 4; }

            if (!cbreceta.Checked) { valor = valor + 20; }
  
            switch (valor)
            {
                case 0:
                    receta = "reprecetamedica.rdlc";
                    break;
                case 1:
                    receta = "reprecetamedicadoble.rdlc";
                    break;
                case 2:
                    receta = "reprecetalab.rdlc";
                    break;
                case 3:
                    if (cbImprimidoble.Checked && cbExaLab.Checked) { receta = "reprecetamedicadoblelab.rdlc"; }
                    else { receta = "reprecetagab.rdlc"; }
                    break;
                case 4:
                    if (cbImprimidoble.Checked && cbExaGab.Checked) { receta = "reprecetamedicadoblegab.rdlc"; }
                    else { receta = "reprecetaotros.rdlc"; }
                    break;
                case 5:
                    if (cbImprimidoble.Checked && cbExaOtros.Checked) { receta = "reprecetamedicadobleotros.rdlc"; }
                    else { receta = "reprecetalabgab.rdlc"; }
                    break;
                case 6:
                    if (cbExaLab.Checked && cbExaOtros.Checked) { receta = "reprecetalabotros.rdlc"; }
                    else { receta = "reprecetamedicadoblelabgab.rdlc"; }
                    break;
                case 7:
                    if (cbExaGab.Checked && cbExaOtros.Checked) { receta = "reprecetagabbotros.rdlc"; }
                    else { receta = "reprecetamedicadoblelabotros.rdlc"; }
                    break;
                case 8:
                    receta = "reprecetamedicadoblegabotros.rdlc";
                    break;
                case 9:
                    receta = "reprecetamedicalabgabotros.rdlc";
                    break;
                case 10:
                    receta = "reprecetamedicadoblelabgabotros.rdlc";
                    break;
                //Sin Receta Medica! 
                case 21: // receta para la farmacia
                    receta = "repfarmacia.rdlc";
                    break;          
                case 22:
                    receta = "replab.rdlc";
                    break;
                case 23:
                    receta = "repgab.rdlc";
                    break;
                case 24:
                    receta = "repotros.rdlc";
                    break;
                case 25:
                    receta = "replabgab.rdlc"; 
                    break;
                case 26:
                    receta = "replabotros.rdlc";                    
                    break;
                case 27:
                    receta = "regabbotros.rdlc";                    
                    break;
                case 29:
                    receta = "replabgabotros.rdlc";
                    break;
            }
          //  datos_notasevolucion.DataBind();     
            rv.LocalReport.ReportPath = Server.MapPath(@"~/recetas/" + receta);
            rv.LocalReport.DataSources.Clear();

            rv.LocalReport.DataSources.Add(reportDataSource);
            rv.LocalReport.Refresh();
            byte[] bytes;
            
            bytes = rv.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);
          
            string con = "";
            if (Session["con"] != null) { con = Session["con"].ToString(); }
            FileStream fs = new FileStream(Server.MapPath(@"~/recetas/receta" + con + ".pdf"), FileMode.Create);
            fs.Write(bytes, 0, bytes.Length);
            fs.Close();
           
            Page.RegisterStartupScript("script", "<script>window.open('../recetas/receta" + con + ".pdf' ,'Receta Medica','width=750,height=450,left=300,top=80')</script>");
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
 

}
