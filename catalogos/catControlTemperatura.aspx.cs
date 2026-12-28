using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class catalogos_catControlTemperatura : System.Web.UI.Page
{
    private string ConnString
    {
        get { return ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString; }
    }

    protected void Page_PreInit(object sender, EventArgs e)
    {
        RestaurarSesionDesdeCookieSiAplica();

        bool esRecepcion = (Session["idTipoUsuario"] != null && Session["idTipoUsuario"].ToString() == "7") ||
                           (Session["Recepcion"] != null && Session["Recepcion"].ToString().Equals("True", StringComparison.OrdinalIgnoreCase));

        if (esRecepcion)
        {
            this.MasterPageFile = "~/master/masterclinicaingreso.master";
        }
        else
        {
            this.MasterPageFile = "~/master/masterclinica.master";
        }
    }

    protected void phScriptManager_Init(object sender, EventArgs e)
    {
        // Se ejecuta antes de upCatalogos.OnInit; evita error en Recepción (masterclinicaingreso.master)
        if (ScriptManager.GetCurrent(this.Page) == null)
        {
            ScriptManager sm = new ScriptManager();
            sm.ID = "ScriptManagerDinamico";
            phScriptManager.Controls.Add(sm);
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        ValidarSesionYPermisos();

        txtHorEtiqueta.Attributes["placeholder"] = "Ej. 10HRS, 20.30HRS";
        txtRanColorFondoPicker.Attributes["type"] = "color";
        txtRanColorTextoPicker.Attributes["type"] = "color";
        txtRanColorFondoPicker.Attributes["onchange"] = "sincronizarColor(this, '" + txtRanColorFondo.ClientID + "');";
        txtRanColorTextoPicker.Attributes["onchange"] = "sincronizarColor(this, '" + txtRanColorTexto.ClientID + "');";

        if (!IsPostBack)
        {
            CargarTodosLosGrids();
        }
    }

    private void RestaurarSesionDesdeCookieSiAplica()
    {
        if (Session["Registro"] == null)
        {
            HttpCookie myCookie = Request.Cookies["clinica"];
            if (myCookie != null && myCookie.Values["0"] != null)
            {
                Session["Registro"] = myCookie.Values["0"].ToString();
                Session["Cuenta"] = myCookie.Values["1"].ToString();
                Session["Password"] = myCookie.Values["2"].ToString();
                Session["idTipoUsuario"] = myCookie.Values["3"].ToString();
                Session["TipoUsuario"] = myCookie.Values["4"].ToString();
                Session["Recepcion"] = myCookie.Values["5"].ToString();
            }
        }
    }

    private void ValidarSesionYPermisos()
    {
        if (Session["Registro"] == null)
        {
            Response.Redirect("~/default.aspx", true);
            return;
        }

        string idTipo = Session["idTipoUsuario"] != null ? Session["idTipoUsuario"].ToString() : "";
        if (idTipo != "1" && idTipo != "7")
        {
            Response.Redirect("~/default.aspx", true);
        }
    }

    private void CargarTodosLosGrids()
    {
        ControlTemperaturaDAL dal = new ControlTemperaturaDAL();

        gvRefrigeradores.DataSource = dal.ObtenerRefrigeradores(false);
        gvRefrigeradores.DataBind();

        gvHorarios.DataSource = dal.ObtenerHorarios(false);
        gvHorarios.DataBind();

        gvRangos.DataSource = dal.ObtenerRangos(false);
        gvRangos.DataBind();
    }

    private void MostrarMensaje(string texto, bool esError)
    {
        lblMensaje.Visible = !string.IsNullOrEmpty(texto);
        lblMensaje.Text = HttpUtility.HtmlEncode(texto ?? "");
        lblMensaje.CssClass = esError ? "status-msg status-err" : "status-msg status-ok";
    }

    private void CerrarModales()
    {
        pnlModalRef.Visible = false;
        pnlModalHor.Visible = false;
        pnlModalRan.Visible = false;
        lblErrRef.Visible = false;
        lblErrHor.Visible = false;
        lblErrRan.Visible = false;
    }

    #region Navegación de Pestañas

    protected void btnTabRef_Click(object sender, EventArgs e)
    {
        ActivarPestana(0);
    }

    protected void btnTabHor_Click(object sender, EventArgs e)
    {
        ActivarPestana(1);
    }

    protected void btnTabRan_Click(object sender, EventArgs e)
    {
        ActivarPestana(2);
    }

    private void ActivarPestana(int indice)
    {
        MostrarMensaje(null, false);
        CerrarModales();

        pnlTabRef.Visible = (indice == 0);
        pnlTabHor.Visible = (indice == 1);
        pnlTabRan.Visible = (indice == 2);

        btnTabRef.CssClass = (indice == 0) ? "tab-btn active" : "tab-btn";
        btnTabHor.CssClass = (indice == 1) ? "tab-btn active" : "tab-btn";
        btnTabRan.CssClass = (indice == 2) ? "tab-btn active" : "tab-btn";
    }

    protected void btnCancelarModal_Click(object sender, EventArgs e)
    {
        CerrarModales();
    }

    #endregion

    #region CRUD Refrigeradores

    protected void btnNuevoRef_Click(object sender, EventArgs e)
    {
        MostrarMensaje(null, false);
        CerrarModales();
        lblTituloModalRef.Text = "Nuevo Refrigerador";
        hfIdRef.Value = "0";
        txtRefNumero.Text = "";
        txtRefNombre.Text = "";
        txtRefUbicacion.Text = "";
        chkRefActivo.Checked = true;
        pnlModalRef.Visible = true;
    }

    protected void gvRefrigeradores_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditarRef")
        {
            MostrarMensaje(null, false);
            CerrarModales();
            int id = Convert.ToInt32(e.CommandArgument);
            ControlTemperaturaDAL dal = new ControlTemperaturaDAL();
            DataRow dr = dal.ObtenerRefrigeradorPorId(id);
            if (dr != null)
            {
                lblTituloModalRef.Text = "Editar Refrigerador";
                hfIdRef.Value = dr["idRefrigerador"].ToString();
                txtRefNumero.Text = dr["Numero"].ToString();
                txtRefNombre.Text = dr["Nombre"].ToString();
                txtRefUbicacion.Text = dr["Ubicacion"] != DBNull.Value ? dr["Ubicacion"].ToString() : "";
                chkRefActivo.Checked = Convert.ToBoolean(dr["Activo"]);
                pnlModalRef.Visible = true;
            }
        }
    }

    protected void btnGuardarRef_Click(object sender, EventArgs e)
    {
        string numero = txtRefNumero.Text.Trim();
        string nombre = txtRefNombre.Text.Trim();
        string ubicacion = txtRefUbicacion.Text.Trim();
        bool activo = chkRefActivo.Checked;
        int id = Convert.ToInt32(hfIdRef.Value);

        if (string.IsNullOrEmpty(numero) || string.IsNullOrEmpty(nombre))
        {
            lblErrRef.Visible = true;
            lblErrRef.Text = "El número y nombre del refrigerador son obligatorios.";
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(ConnString))
            {
                string sql = id == 0
                    ? "INSERT INTO dbo.Tbl_Refrigeradores (Numero, Nombre, Ubicacion, Activo, stamp) VALUES (@Numero, @Nombre, @Ubicacion, @Activo, GETDATE())"
                    : "UPDATE dbo.Tbl_Refrigeradores SET Numero = @Numero, Nombre = @Nombre, Ubicacion = @Ubicacion, Activo = @Activo, stamp = GETDATE() WHERE idRefrigerador = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Numero", SqlDbType.NVarChar, 20).Value = numero;
                    cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@Ubicacion", SqlDbType.NVarChar, 150).Value = ubicacion;
                    cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                    if (id > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            CerrarModales();
            CargarTodosLosGrids();
            MostrarMensaje("Refrigerador guardado correctamente.", false);
        }
        catch (SqlException ex)
        {
            lblErrRef.Visible = true;
            lblErrRef.Text = (ex.Number == 2627 || ex.Number == 2601)
                ? "Ya existe un refrigerador con ese número."
                : "Error al guardar: " + ex.Message;
        }
    }

    #endregion

    #region CRUD Horarios

    protected void btnNuevoHor_Click(object sender, EventArgs e)
    {
        MostrarMensaje(null, false);
        CerrarModales();
        lblTituloModalHor.Text = "Nuevo Horario de Toma";
        hfIdHor.Value = "0";
        txtHorEtiqueta.Text = "";
        txtHorOrden.Text = (gvHorarios.Rows.Count + 1).ToString();
        chkHorActivo.Checked = true;
        pnlModalHor.Visible = true;
    }

    protected void gvHorarios_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditarHor")
        {
            MostrarMensaje(null, false);
            CerrarModales();
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand("SELECT idHorario, Etiqueta, Orden, Activo FROM dbo.Tbl_HorariosTemperatura WHERE idHorario = @id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    lblTituloModalHor.Text = "Editar Horario de Toma";
                    hfIdHor.Value = dr["idHorario"].ToString();
                    txtHorEtiqueta.Text = dr["Etiqueta"].ToString();
                    txtHorOrden.Text = dr["Orden"].ToString();
                    chkHorActivo.Checked = Convert.ToBoolean(dr["Activo"]);
                    pnlModalHor.Visible = true;
                }
            }
        }
    }

    protected void btnGuardarHor_Click(object sender, EventArgs e)
    {
        string etiqueta = txtHorEtiqueta.Text.Trim();
        int orden;
        bool activo = chkHorActivo.Checked;
        int id = Convert.ToInt32(hfIdHor.Value);

        if (string.IsNullOrEmpty(etiqueta))
        {
            lblErrHor.Visible = true;
            lblErrHor.Text = "La etiqueta del horario es obligatoria (Ej. 10HRS).";
            return;
        }
        if (!int.TryParse(txtHorOrden.Text.Trim(), out orden) || orden < 1)
        {
            lblErrHor.Visible = true;
            lblErrHor.Text = "El orden debe ser un número entero mayor a 0.";
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(ConnString))
            {
                string sql = id == 0
                    ? "INSERT INTO dbo.Tbl_HorariosTemperatura (Etiqueta, Orden, Activo, stamp) VALUES (@Etiqueta, @Orden, @Activo, GETDATE())"
                    : "UPDATE dbo.Tbl_HorariosTemperatura SET Etiqueta = @Etiqueta, Orden = @Orden, Activo = @Activo, stamp = GETDATE() WHERE idHorario = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Etiqueta", SqlDbType.NVarChar, 20).Value = etiqueta;
                    cmd.Parameters.Add("@Orden", SqlDbType.Int).Value = orden;
                    cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                    if (id > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            CerrarModales();
            CargarTodosLosGrids();
            MostrarMensaje("Horario guardado correctamente.", false);
        }
        catch (Exception ex)
        {
            lblErrHor.Visible = true;
            lblErrHor.Text = "Error al guardar: " + ex.Message;
        }
    }

    #endregion

    #region CRUD Rangos y Colores

    protected void btnNuevoRan_Click(object sender, EventArgs e)
    {
        MostrarMensaje(null, false);
        CerrarModales();
        lblTituloModalRan.Text = "Nuevo Rango de Temperatura";
        hfIdRan.Value = "0";
        txtRanDesc.Text = "";
        txtRanMin.Text = "";
        txtRanMax.Text = "";
        txtRanColorFondo.Text = "#D4EDDA";
        txtRanColorFondoPicker.Text = "#D4EDDA";
        txtRanColorTexto.Text = "#155724";
        txtRanColorTextoPicker.Text = "#155724";
        txtRanOrden.Text = (gvRangos.Rows.Count + 1).ToString();
        chkRanActivo.Checked = true;
        pnlModalRan.Visible = true;
    }

    protected void gvRangos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "EditarRan")
        {
            MostrarMensaje(null, false);
            CerrarModales();
            int id = Convert.ToInt32(e.CommandArgument);

            using (SqlConnection con = new SqlConnection(ConnString))
            using (SqlCommand cmd = new SqlCommand("SELECT idRango, Descripcion, TempMin, TempMax, ColorFondo, ColorTexto, Orden, Activo FROM dbo.Tbl_RangosTemperatura WHERE idRango = @id", con))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    lblTituloModalRan.Text = "Editar Rango de Temperatura";
                    hfIdRan.Value = dr["idRango"].ToString();
                    txtRanDesc.Text = dr["Descripcion"].ToString();
                    txtRanMin.Text = Convert.ToDecimal(dr["TempMin"]).ToString("0.00", CultureInfo.InvariantCulture);
                    txtRanMax.Text = Convert.ToDecimal(dr["TempMax"]).ToString("0.00", CultureInfo.InvariantCulture);
                    string bg = dr["ColorFondo"].ToString();
                    string fg = dr["ColorTexto"].ToString();
                    txtRanColorFondo.Text = bg;
                    txtRanColorFondoPicker.Text = bg;
                    txtRanColorTexto.Text = fg;
                    txtRanColorTextoPicker.Text = fg;
                    txtRanOrden.Text = dr["Orden"].ToString();
                    chkRanActivo.Checked = Convert.ToBoolean(dr["Activo"]);
                    pnlModalRan.Visible = true;
                }
            }
        }
    }

    protected void btnGuardarRan_Click(object sender, EventArgs e)
    {
        string desc = txtRanDesc.Text.Trim();
        string bg = txtRanColorFondo.Text.Trim();
        string fg = txtRanColorTexto.Text.Trim();
        decimal tMin, tMax;
        int orden;
        bool activo = chkRanActivo.Checked;
        int id = Convert.ToInt32(hfIdRan.Value);

        if (string.IsNullOrEmpty(desc))
        {
            lblErrRan.Visible = true;
            lblErrRan.Text = "La descripción es obligatoria.";
            return;
        }
        if (!decimal.TryParse(txtRanMin.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out tMin) ||
            !decimal.TryParse(txtRanMax.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out tMax))
        {
            lblErrRan.Visible = true;
            lblErrRan.Text = "Capture valores numéricos válidos para Temp. Mín y Temp. Máx.";
            return;
        }
        if (tMin > tMax)
        {
            lblErrRan.Visible = true;
            lblErrRan.Text = "La Temperatura Mínima no puede ser mayor que la Temperatura Máxima.";
            return;
        }
        if (!int.TryParse(txtRanOrden.Text.Trim(), out orden) || orden < 1)
        {
            lblErrRan.Visible = true;
            lblErrRan.Text = "El orden debe ser un número entero mayor a 0.";
            return;
        }
        if (string.IsNullOrEmpty(bg)) bg = "#D4EDDA";
        if (string.IsNullOrEmpty(fg)) fg = "#155724";

        try
        {
            using (SqlConnection con = new SqlConnection(ConnString))
            {
                string sql = id == 0
                    ? "INSERT INTO dbo.Tbl_RangosTemperatura (Descripcion, TempMin, TempMax, ColorFondo, ColorTexto, Orden, Activo, stamp) VALUES (@Descripcion, @TempMin, @TempMax, @ColorFondo, @ColorTexto, @Orden, @Activo, GETDATE())"
                    : "UPDATE dbo.Tbl_RangosTemperatura SET Descripcion = @Descripcion, TempMin = @TempMin, TempMax = @TempMax, ColorFondo = @ColorFondo, ColorTexto = @ColorTexto, Orden = @Orden, Activo = @Activo, stamp = GETDATE() WHERE idRango = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, 80).Value = desc;
                    SqlParameter pMin = cmd.Parameters.Add("@TempMin", SqlDbType.Decimal);
                    pMin.Precision = 5; pMin.Scale = 2; pMin.Value = tMin;
                    SqlParameter pMax = cmd.Parameters.Add("@TempMax", SqlDbType.Decimal);
                    pMax.Precision = 5; pMax.Scale = 2; pMax.Value = tMax;
                    cmd.Parameters.Add("@ColorFondo", SqlDbType.NVarChar, 10).Value = bg;
                    cmd.Parameters.Add("@ColorTexto", SqlDbType.NVarChar, 10).Value = fg;
                    cmd.Parameters.Add("@Orden", SqlDbType.Int).Value = orden;
                    cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;
                    if (id > 0) cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            CerrarModales();
            CargarTodosLosGrids();
            MostrarMensaje("Rango guardado correctamente.", false);
        }
        catch (Exception ex)
        {
            lblErrRan.Visible = true;
            lblErrRan.Text = "Error al guardar: " + ex.Message;
        }
    }

    #endregion
}