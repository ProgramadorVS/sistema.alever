using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class diagnosticopricipal : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!Page.IsPostBack)
        {
            if (Request.QueryString["exp"] != null)
            {
                string exp = Request.QueryString["exp"].ToString();
                cargar_Diagnostico0_Historia(exp);
                cargar_diagnosticohistoria(exp);
                cargaralergicoa(exp);
            }
        }
    }
    
    //Cargar Informacion Diagnostico0_Historia
    public void cargar_Diagnostico0_Historia(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Diagnostico0_Historia where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        cb_Drinitis_alergica.Checked = regresaBool(dt.Rows[0]["Drinitis_alergica"].ToString());
                        cb_Dmedicamentosa.Checked = regresaBool(dt.Rows[0]["Dmedicamentosa"].ToString());
                        cb_Dinfecciosa.Checked = regresaBool(dt.Rows[0]["Dinfecciosa"].ToString());
                        cb_Dhiperractividad_bronquial.Checked = regresaBool(dt.Rows[0]["Dhiperractividad_bronquial"].ToString());

                        cb_Dsinusitis.Checked = regresaBool(dt.Rows[0]["Dsinusitis"].ToString());
                        cb_Dangiodema.Checked = regresaBool(dt.Rows[0]["Dangiodema"].ToString());
                        cb_Ddermatitis_atopica.Checked = regresaBool(dt.Rows[0]["Ddermatitis_atopica"].ToString());
                        cb_Dprurigo_por_insectos.Checked = regresaBool(dt.Rows[0]["Dprurigo_por_insectos"].ToString());                        
                        txt_Dalergia_a_medicamentos1.Text = dt.Rows[0]["Dalergia_a_medicamentos1"].ToString();
                        if (txt_Dalergia_a_medicamentos1.Text != "")
                        {
                            cb_Dalergia_a_medicamentos.Checked = regresaBool(dt.Rows[0]["Dalergia_a_medicamentos"].ToString());
                        }                        
                        txt_Dalergia_a_alimentos1.Text = dt.Rows[0]["Dalergia_a_alimentos1"].ToString();
                        if (txt_Dalergia_a_alimentos1.Text!="")
                        {
                            cb_Dalergia_a_alimentos.Checked = regresaBool(dt.Rows[0]["Dalergia_a_alimentos"].ToString());
                        }
                        cb_Durticaria.Checked = regresaBool(dt.Rows[0]["Durticaria"].ToString());
                        if (!cb_Durticaria.Checked)
                        {
                            ddl_Dnivel_de_urticaria.Enabled = false;
                        }
                        else {
                            ddl_Dnivel_de_urticaria.Enabled = true;
                            ddl_Dnivel_de_urticaria.SelectedValue = dt.Rows[0]["Dnivel_de_urticaria"].ToString();
                        }
                       
                        cb_Dasma_bronquial.Checked = regresaBool(dt.Rows[0]["Dasma_bronquial"].ToString());

                        if (!cb_Dasma_bronquial.Checked)
                        {
                            ddl_Dnivel_de_asma.Enabled = false;
                        }
                        else 
                        {
                            ddl_Dnivel_de_asma.Enabled = true;
                            ddl_Dnivel_de_asma.SelectedValue = dt.Rows[0]["Dnivel_de_asma"].ToString();
                        }
                        
                                           
                    }
                    else { 
                        cargaralergicoa(expediente);                        
                        ddl_Dnivel_de_urticaria.Enabled = false;
                        ddl_Dnivel_de_asma.Enabled = false;
                        cb_Dalergia_a_medicamentos.Checked = false;
                        txt_Dalergia_a_medicamentos1.ReadOnly = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //lb_error.Text = ex.Message;
        }
    }
    
    //Gaurdar Informacion
    public void guardar_Diagnostico0_Historia(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string Drinitis_alergica = regresabit(cb_Drinitis_alergica.Checked);
                string Dmedicamentosa = regresabit(cb_Dmedicamentosa.Checked);
                string Dinfecciosa = regresabit(cb_Dinfecciosa.Checked);
                string Dhiperractividad_bronquial = regresabit(cb_Dhiperractividad_bronquial.Checked);

                string Dsinusitis = regresabit(cb_Dsinusitis.Checked);
                string Dangiodema = regresabit(cb_Dangiodema.Checked);
                string Ddermatitis_atopica = regresabit(cb_Ddermatitis_atopica.Checked);
                string Dprurigo_por_insectos = regresabit(cb_Dprurigo_por_insectos.Checked);

                string Dalergia_a_medicamentos = regresabit(cb_Dalergia_a_medicamentos.Checked);
                string Dalergia_a_medicamentos1 = txt_Dalergia_a_medicamentos1.Text;

                string Dalergia_a_alimentos = regresabit(cb_Dalergia_a_alimentos.Checked);
                string Dalergia_a_alimentos1 = txt_Dalergia_a_alimentos1.Text;

                string Durticaria = regresabit(cb_Durticaria.Checked);
                string Dnivel_de_urticaria = ddl_Dnivel_de_urticaria.SelectedValue;

                string Dasma_bronquial = regresabit(cb_Dasma_bronquial.Checked);
                string Dnivel_de_asma = ddl_Dnivel_de_asma.SelectedValue;

                Session["alergico"] = txt_Dalergia_a_alimentos1.Text + txt_Dalergia_a_medicamentos1.Text;

                consulta = " INSERT INTO Diagnostico0_Historia " +
                            " (Expediente " +
                            " ,Drinitis_alergica " +
                            " ,Dmedicamentosa " +
                            " ,Dinfecciosa " +
                            " ,Dhiperractividad_bronquial " +
                            " ,Dsinusitis " +
                            " ,Dangiodema " +
                            " ,Ddermatitis_atopica " +
                            " ,Dprurigo_por_insectos " +
                            " ,Dalergia_a_medicamentos " +
                            " ,Dalergia_a_medicamentos1 " +
                            " ,Dalergia_a_alimentos " +
                            " ,Dalergia_a_alimentos1 " +
                            " ,Durticaria " +
                            " ,Dnivel_de_urticaria " +
                            " ,Dasma_bronquial " +
                            " ,Dnivel_de_asma) " +
                            " VALUES " +
                            "(" + Expediente + " " +
                            "," + Drinitis_alergica + " " +
                            "," + Dmedicamentosa + " " +
                            "," + Dinfecciosa + " " +
                            "," + Dhiperractividad_bronquial + " " +
                            "," + Dsinusitis + " " +
                            "," + Dangiodema + " " +
                            "," + Ddermatitis_atopica + " " +
                            "," + Dprurigo_por_insectos + " " +
                            "," + Dalergia_a_medicamentos + " " +
                            ",'" + Dalergia_a_medicamentos1 + "' " +
                            "," + Dalergia_a_alimentos + " " +
                            ",'" + Dalergia_a_alimentos1 + "' " +
                            "," + Durticaria + " " +
                            "," + Dnivel_de_urticaria + " " +
                            "," + Dasma_bronquial + " " +
                            "," + Dnivel_de_asma + ") ";

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    
    //Actualizar Informacion
    public void actulizar_Diagnostico0_Historia(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string Drinitis_alergica = regresabit(cb_Drinitis_alergica.Checked);
                string Dmedicamentosa = regresabit(cb_Dmedicamentosa.Checked);
                string Dinfecciosa = regresabit(cb_Dinfecciosa.Checked);
                string Dhiperractividad_bronquial = regresabit(cb_Dhiperractividad_bronquial.Checked);

                string Dsinusitis = regresabit(cb_Dsinusitis.Checked);
                string Dangiodema = regresabit(cb_Dangiodema.Checked);
                string Ddermatitis_atopica = regresabit(cb_Ddermatitis_atopica.Checked);
                string Dprurigo_por_insectos = regresabit(cb_Dprurigo_por_insectos.Checked);

                string Dalergia_a_medicamentos = regresabit(this.cb_Dalergia_a_medicamentos.Checked);
                string Dalergia_a_medicamentos1 = txt_Dalergia_a_medicamentos1.Text;

                string Dalergia_a_alimentos = regresabit(this.cb_Dalergia_a_alimentos.Checked);
                string Dalergia_a_alimentos1 = txt_Dalergia_a_alimentos1.Text;

                string Durticaria = regresabit(cb_Durticaria.Checked);
                string Dnivel_de_urticaria = ddl_Dnivel_de_urticaria.SelectedValue;

                string Dasma_bronquial = regresabit(cb_Dasma_bronquial.Checked);
                string Dnivel_de_asma = ddl_Dnivel_de_asma.SelectedValue;

                consulta = "UPDATE Diagnostico0_Historia SET " +
                            " Drinitis_alergica = " + Drinitis_alergica + " " +
                            " ,Dmedicamentosa = " + Dmedicamentosa + " " +
                            " ,Dinfecciosa = " + Dinfecciosa + " " +
                            " ,Dhiperractividad_bronquial = " + Dhiperractividad_bronquial + " " +
                            " ,Dsinusitis = " + Dsinusitis + " " +
                            " ,Dangiodema = " + Dangiodema + " " +
                            " ,Ddermatitis_atopica = " + Ddermatitis_atopica + " " +
                            " ,Dprurigo_por_insectos = " + Dprurigo_por_insectos + " " +
                            " ,Dalergia_a_medicamentos = " + Dalergia_a_medicamentos + " " +
                            " ,Dalergia_a_medicamentos1 = '" + Dalergia_a_medicamentos1 + "' " +
                            " ,Dalergia_a_alimentos = " + Dalergia_a_alimentos + " " +
                            " ,Dalergia_a_alimentos1 = '" + Dalergia_a_alimentos1 + "' " +
                            " ,Durticaria = " + Durticaria + " " +
                            " ,Dnivel_de_urticaria = " + Dnivel_de_urticaria + " " +
                            " ,Dasma_bronquial = " + Dasma_bronquial + " " +
                            " ,Dnivel_de_asma = " + Dnivel_de_asma + " " +
                            " Where Expediente = " + Expediente;

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    
    //Ejecutar Guardado
    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {
        guardar();
    }
    //Guardar
    public void guardar()
    {
        if (Request.QueryString["exp"] != null)
        {
            string exp = Request.QueryString["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarDiagComunes(exp))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizar_Diagnostico0_Historia(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardar_Diagnostico0_Historia(exp);
            }
          
          
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarDiagComunes(exp))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizar_Diagnostico0_Historia(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardar_Diagnostico0_Historia(exp);
            }

        }
    }

    public Boolean verificarDiagComunes(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
        
            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt("select Expediente from Diagnostico0_Historia where Expediente=" + exp);
            if (dt.Rows.Count > 0)
            {
                expGuardado = true;
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expGuardado;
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

    protected void btnagregardiag_Click(object sender, EventArgs e)
    {
        try
        {
            
            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["con"] != null || Session["con"] != null)
                {
                    Response.Redirect("adddiagnosticoprin.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    protected void btninsertardiag_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/catalogos/catdiagprincipal.aspx");
    }
    protected void grid_listadiagnosticos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.grid_listadiagnosticos, "Select$" + e.Row.RowIndex);
        }
    }
    protected void grid_listadiagnosticos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try{
            string exp = "";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
            }        
            insertarantigeno_diagnostico(HttpUtility.HtmlDecode(grid_listadiagnosticos.SelectedRow.Cells[1].Text),exp);
            }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void insertarantigeno_diagnostico(string diagnostico, string expediente)
    {        
        if (diagnostico != "" && expediente != "")
        {
        string query = "INSERT INTO Diagnostico1_Historia " +
                       " (Expediente " +
                       ",Diagnostico)" +
                        " VALUES" +
                       " ("+expediente +" " +
                       ", "+diagnostico+" )";
        DataTable dt = new DataTable();
        datos d = new datos();
        dt=d.obtenerdt(query);        
        cargar_diagnosticohistoria(expediente);
        }
    }
    public void cargar_diagnosticohistoria(string exp)
    {
        string query = "SELECT dh.Diagnostico as Nombre,Clave FROM Diagnostico1_Historia as d1h " +
                        " Join Diagnosticos_Historia as dh on d1h.Diagnostico=dh.Clave " +
                        " Where Expediente=" +exp +" order by dh.Diagnostico ";
        DataTable dt = new DataTable();
        datos d = new datos();
        dt = d.obtenerdt(query);
        grid_diagnosticospaciente.DataSource = dt;
        grid_diagnosticospaciente.DataBind();
    }
    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
            guardarCerrar();
        }
    }

    protected void grid_diagnosticospaciente_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string prueba = grid_diagnosticospaciente.Rows[index].Cells[1].Text;
            string query = "";
            string exp = "0";
            if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
            query = "DELETE FROM Diagnostico1_Historia WHERE Expediente = " + exp + " and Diagnostico=" + prueba + "";
            datos d = new datos();
            d.obtenerdt(query);
            //data_pruebasrealizadas_temp.DataBind();
            cargar_diagnosticohistoria(exp);
        }
    }

    //txt_Dalergia_a_medicamentos1
    public void cargaralergicoa(string expediente)
    {
        datos d = new datos();
        DataTable dt = new DataTable();
        string query = "";
        query = "select Dalergia_a_alimentos1 from Diagnostico0_Historia Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
        string alergico = "";

        if (dt.Rows.Count > 0 &&  !string.IsNullOrEmpty( dt.Rows[0][0].ToString() ))
        {
            cb_Dalergia_a_alimentos.Checked = true;
            this.txt_Dalergia_a_alimentos1.Text = dt.Rows[0][0].ToString();
        }
        else
        {
            cb_Dalergia_a_alimentos.Checked = false;
            this.txt_Dalergia_a_alimentos1.Text = "";
        }

      
        // ahora se ponen las alergias a los medicamentos que esta en la parte de antropo
            query = "select * from Medio_Ambiente Where Expediente=" + expediente;
            dt = d.obtenerdt(query);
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
                if (dt.Rows[0]["Amotros"].ToString() == "1") { alergico = alergico + dt.Rows[0]["Amotros1"].ToString().ToUpper(); }
                if (alergico != "")
                {
                    cb_Dalergia_a_medicamentos.Checked = true;
                    txt_Dalergia_a_medicamentos1.ReadOnly = false;
                }                     
        }
        
        Session.Add("alergico", alergico);        
        txt_Dalergia_a_medicamentos1.Text = alergico;
    }

    protected void cb_Dalergia_a_alimentos_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dalergia_a_alimentos.Checked)
        {
            txt_Dalergia_a_alimentos1.Enabled = true;
            txt_Dalergia_a_alimentos1.Focus();
        }
        else {
            txt_Dalergia_a_alimentos1.Text = "";
            txt_Dalergia_a_alimentos1.Enabled = false;
            // quito del visor las alergias a alimentos
            if (Request.QueryString["exp"] != null)
            {
                string exp = Request.QueryString["exp"].ToString();

                cargaralergicoa1(exp);
            }
        }
    }

    // para actualizar el visor al cambiar el checkbox de alergia a alimentos

    public void cargaralergicoa1(string expediente)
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

   // sin alimentos
        TextBox txt_alegicoVisora = (TextBox)Page.Master.FindControl("txt_alegicoVisor");
        txt_alegicoVisora.Text = alergico;
    }

}