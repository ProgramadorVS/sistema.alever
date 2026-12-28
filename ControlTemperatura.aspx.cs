using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ControlTemperatura : System.Web.UI.Page
{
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
        // Se ejecuta antes de upCaptura.OnInit; evita error en Recepción (masterclinicaingreso.master)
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

        // Despacho de PDF en nueva pestaña sin afectar la ventana principal
        if (!IsPostBack && Request.QueryString["pdf"] == "1")
        {
            DespacharPdfDesdeQueryString();
            return;
        }

        txtFechaSemana.Attributes["type"] = "date";

        if (!IsPostBack)
        {
            CargarCombosRefrigeradores();
            txtFechaSemana.Text = DateTime.Today.ToString("yyyy-MM-dd");
            RenderizarMatrizSemanal(null, false);
        }
    }

    private void DespacharPdfDesdeQueryString()
    {
        int idRef;
        DateTime fIni;
        DateTime fFin;

        if (!int.TryParse(Request.QueryString["ref"], out idRef) ||
            !DateTime.TryParseExact(Request.QueryString["ini"], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fIni) ||
            !DateTime.TryParseExact(Request.QueryString["fin"], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fFin))
        {
            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("Parámetros inválidos para generar el PDF.");
            Response.End();
            return;
        }

        if (fIni > fFin)
        {
            DateTime tmp = fIni;
            fIni = fFin;
            fFin = tmp;
        }

        ControlTemperaturaDAL dal = new ControlTemperaturaDAL();
        byte[] pdfBytes = dal.GenerarPdfControlTemperatura(idRef, fIni, fFin);

        string nombreArchivo = string.Format("ControlTemperatura_Ref{0}_{1}_{2}.pdf",
            idRef, fIni.ToString("yyyyMMdd"), fFin.ToString("yyyyMMdd"));

        Response.Clear();
        Response.ContentType = "application/pdf";
        Response.AddHeader("Content-Disposition", "inline; filename=" + nombreArchivo);
        Response.BinaryWrite(pdfBytes);
        Response.End();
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

    private void CargarCombosRefrigeradores()
    {
        ControlTemperaturaDAL dal = new ControlTemperaturaDAL();

        DataTable dtActivos = dal.ObtenerRefrigeradores(true);
        ddlRefrigerador.DataSource = dtActivos;
        ddlRefrigerador.DataTextField = "DescripcionCompleta";
        ddlRefrigerador.DataValueField = "idRefrigerador";
        ddlRefrigerador.DataBind();

        DataTable dtTodos = dal.ObtenerRefrigeradores(false);
        ddlRefPdf.DataSource = dtTodos;
        ddlRefPdf.DataTextField = "DescripcionCompleta";
        ddlRefPdf.DataValueField = "idRefrigerador";
        ddlRefPdf.DataBind();
    }

    private DateTime ObtenerFechaSeleccionada()
    {
        DateTime f;
        if (DateTime.TryParseExact(txtFechaSemana.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out f))
        {
            return f;
        }
        return DateTime.Today;
    }

    protected void ddlRefrigerador_SelectedIndexChanged(object sender, EventArgs e)
    {
        RenderizarMatrizSemanal(null, false);
    }

    protected void txtFechaSemana_TextChanged(object sender, EventArgs e)
    {
        RenderizarMatrizSemanal(null, false);
    }

    protected void btnSemAnt_Click(object sender, EventArgs e)
    {
        DateTime nueva = ObtenerFechaSeleccionada().AddDays(-7);
        txtFechaSemana.Text = nueva.ToString("yyyy-MM-dd");
        RenderizarMatrizSemanal(null, false);
    }

    protected void btnSemSig_Click(object sender, EventArgs e)
    {
        DateTime nueva = ObtenerFechaSeleccionada().AddDays(7);
        txtFechaSemana.Text = nueva.ToString("yyyy-MM-dd");
        RenderizarMatrizSemanal(null, false);
    }

    protected void btnHoy_Click(object sender, EventArgs e)
    {
        txtFechaSemana.Text = DateTime.Today.ToString("yyyy-MM-dd");
        RenderizarMatrizSemanal(null, false);
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string mensaje = null;
        bool esError = false;

        try
        {
            if (string.IsNullOrEmpty(ddlRefrigerador.SelectedValue))
            {
                mensaje = "Debe seleccionar un refrigerador activo antes de guardar.";
                esError = true;
            }
            else
            {
                int idRef = Convert.ToInt32(ddlRefrigerador.SelectedValue);
                int idUsuario = Session["Registro"] != null ? Convert.ToInt32(Session["Registro"]) : 0;

                List<ControlTemperaturaDAL.TomaTemperaturaItem> listaTemps = ParsearTemperaturas(hfPayloadTemps.Value);
                List<ControlTemperaturaDAL.ObservacionDiaItem> listaObs = ParsearObservaciones(hfPayloadObs.Value);

                ControlTemperaturaDAL dal = new ControlTemperaturaDAL();
                dal.GuardarSemana(idRef, idUsuario, listaTemps, listaObs);

                mensaje = "Temperaturas y observaciones guardadas correctamente (" + DateTime.Now.ToString("HH:mm:ss") + ").";
                esError = false;
            }
        }
        catch (Exception ex)
        {
            mensaje = "Error al guardar: " + ex.Message;
            esError = true;
        }

        RenderizarMatrizSemanal(mensaje, esError);
    }

    private List<ControlTemperaturaDAL.TomaTemperaturaItem> ParsearTemperaturas(string payload)
    {
        List<ControlTemperaturaDAL.TomaTemperaturaItem> lista = new List<ControlTemperaturaDAL.TomaTemperaturaItem>();
        if (string.IsNullOrEmpty(payload)) return lista;

        string[] registros = payload.Split(new string[] { "~~" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string reg in registros)
        {
            string[] partes = reg.Split('|');
            if (partes.Length >= 3)
            {
                DateTime fecha;
                int idHor;
                if (DateTime.TryParseExact(partes[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha) &&
                    int.TryParse(partes[1], out idHor))
                {
                    decimal? temp = null;
                    string sVal = partes[2].Trim();
                    if (!string.IsNullOrEmpty(sVal))
                    {
                        decimal parsed;
                        if (decimal.TryParse(sVal, NumberStyles.Any, CultureInfo.InvariantCulture, out parsed))
                        {
                            temp = parsed;
                        }
                    }

                    ControlTemperaturaDAL.TomaTemperaturaItem item = new ControlTemperaturaDAL.TomaTemperaturaItem();
                    item.Fecha = fecha;
                    item.IdHorario = idHor;
                    item.Temperatura = temp;
                    lista.Add(item);
                }
            }
        }
        return lista;
    }

    private List<ControlTemperaturaDAL.ObservacionDiaItem> ParsearObservaciones(string payload)
    {
        List<ControlTemperaturaDAL.ObservacionDiaItem> lista = new List<ControlTemperaturaDAL.ObservacionDiaItem>();
        if (string.IsNullOrEmpty(payload)) return lista;

        string[] registros = payload.Split(new string[] { "~~" }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string reg in registros)
        {
            int sep = reg.IndexOf('|');
            if (sep > 0)
            {
                string sFecha = reg.Substring(0, sep);
                string texto = reg.Substring(sep + 1);
                DateTime fecha;
                if (DateTime.TryParseExact(sFecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
                {
                    ControlTemperaturaDAL.ObservacionDiaItem item = new ControlTemperaturaDAL.ObservacionDiaItem();
                    item.Fecha = fecha;
                    item.Observaciones = texto;
                    lista.Add(item);
                }
            }
        }
        return lista;
    }

    private void RenderizarMatrizSemanal(string mensaje, bool esError)
    {
        if (!string.IsNullOrEmpty(mensaje))
        {
            lblMensaje.Visible = true;
            lblMensaje.Text = HttpUtility.HtmlEncode(mensaje);
            lblMensaje.CssClass = esError ? "status-msg status-err" : "status-msg status-ok";
        }
        else
        {
            lblMensaje.Visible = false;
            lblMensaje.Text = "";
        }

        ControlTemperaturaDAL dal = new ControlTemperaturaDAL();

        // 1. Cargar rangos activos para leyenda y script de semaforización en cliente
        DataTable dtRangos = dal.ObtenerRangos(true);
        StringBuilder sbLeyenda = new StringBuilder();
        StringBuilder sbJs = new StringBuilder();
        sbJs.Append("<script type=\"text/javascript\">rangosTemp = [");

        for (int i = 0; i < dtRangos.Rows.Count; i++)
        {
            DataRow rr = dtRangos.Rows[i];
            string desc = rr["Descripcion"].ToString();
            decimal tMin = Convert.ToDecimal(rr["TempMin"]);
            decimal tMax = Convert.ToDecimal(rr["TempMax"]);
            string bg = rr["ColorFondo"].ToString();
            string fg = rr["ColorTexto"].ToString();

            sbLeyenda.AppendFormat("<span class=\"legend-chip\" style=\"background-color:{0};color:{1};\">{2}</span>",
                HttpUtility.HtmlAttributeEncode(bg),
                HttpUtility.HtmlAttributeEncode(fg),
                HttpUtility.HtmlEncode(desc));

            if (i > 0) sbJs.Append(",");
            sbJs.AppendFormat(CultureInfo.InvariantCulture,
                "{{min:{0},max:{1},bg:'{2}',fg:'{3}',desc:'{4}'}}",
                tMin, tMax,
                bg.Replace("'", ""),
                fg.Replace("'", ""),
                desc.Replace("'", "\\'"));
        }
        sbJs.Append("];</script>");
        litLeyendaRangos.Text = sbLeyenda.ToString();
        litScriptRangos.Text = sbJs.ToString();

        // 2. Validar refrigerador seleccionado
        if (string.IsNullOrEmpty(ddlRefrigerador.SelectedValue))
        {
            lblInfoSemana.Text = "Sin refrigeradores activos";
            litTablaCaptura.Text = "<div style='padding:20px;text-align:center;color:#64748b;'>No hay refrigeradores activos. Dé de alta uno en Catálogos.</div>";
            return;
        }

        int idRef = Convert.ToInt32(ddlRefrigerador.SelectedValue);
        DateTime fechaRef = ObtenerFechaSeleccionada();
        DateTime lunes = ControlTemperaturaDAL.ObtenerLunesDeSemana(fechaRef);
        DateTime domingo = lunes.AddDays(6);

        DataRow drRef = dal.ObtenerRefrigeradorPorId(idRef);
        string refTexto = drRef != null
            ? "REFRIGERADOR N° " + drRef["Numero"].ToString() + " - " + drRef["Nombre"].ToString()
            : "REFRIGERADOR N° " + idRef.ToString();

        lblInfoSemana.Text = HttpUtility.HtmlEncode(refTexto + "  |  Semana del " + lunes.ToString("dd/MM/yyyy") + " al " + domingo.ToString("dd/MM/yyyy"));

        // 3. Cargar horarios ACTIVOS
        DataTable dtHorarios = dal.ObtenerHorarios(true);
        if (dtHorarios.Rows.Count == 0)
        {
            litTablaCaptura.Text = "<div style='padding:20px;text-align:center;color:#64748b;'>No hay horarios activos configurados en el catálogo.</div>";
            return;
        }

        // 4. Cargar datos guardados de la semana
        DataTable dtTemps = dal.ObtenerTemperaturasRango(idRef, lunes, domingo);
        DataTable dtObs = dal.ObtenerObservacionesRango(idRef, lunes, domingo);

        Dictionary<string, string> mapTemps = new Dictionary<string, string>();
        foreach (DataRow r in dtTemps.Rows)
        {
            DateTime f = Convert.ToDateTime(r["Fecha"]);
            int idH = Convert.ToInt32(r["idHorario"]);
            string key = f.ToString("yyyy-MM-dd") + "|" + idH.ToString();
            mapTemps[key] = Convert.ToDecimal(r["Temperatura"]).ToString("0.0", CultureInfo.InvariantCulture);
        }

        Dictionary<string, string> mapObs = new Dictionary<string, string>();
        foreach (DataRow r in dtObs.Rows)
        {
            DateTime f = Convert.ToDateTime(r["Fecha"]);
            mapObs[f.ToString("yyyy-MM-dd")] = r["Observaciones"] != DBNull.Value ? r["Observaciones"].ToString() : "";
        }

        // 5. Construir tabla HTML semanal emulando el formato físico
        string[] dias = new string[] { "LUNES", "MARTES", "MIÉRCOLES", "JUEVES", "VIERNES", "SÁBADO", "DOMINGO" };
        StringBuilder sb = new StringBuilder();

        sb.Append("<table class=\"temp-table\">");
        sb.Append("<thead><tr><th class=\"col-label\">HORARIO</th>");
        for (int d = 0; d < 7; d++)
        {
            sb.AppendFormat("<th>{0}</th>", dias[d]);
        }
        sb.Append("</tr></thead><tbody>");

        // Fila FECHA
        sb.Append("<tr class=\"row-fecha\"><td class=\"row-label\">FECHA</td>");
        for (int d = 0; d < 7; d++)
        {
            DateTime dia = lunes.AddDays(d);
            string cssHoy = dia.Date == DateTime.Today ? " class=\"today-col\"" : "";
            sb.AppendFormat("<td{0}>{1}</td>", cssHoy, dia.ToString("dd/MM/yyyy"));
        }
        sb.Append("</tr>");

        // Filas por cada Horario Activo
        foreach (DataRow rh in dtHorarios.Rows)
        {
            int idH = Convert.ToInt32(rh["idHorario"]);
            string etiqueta = rh["Etiqueta"].ToString();

            sb.AppendFormat("<tr><td class=\"row-label\">{0}</td>", HttpUtility.HtmlEncode(etiqueta));
            for (int d = 0; d < 7; d++)
            {
                DateTime dia = lunes.AddDays(d);
                string fIso = dia.ToString("yyyy-MM-dd");
                string key = fIso + "|" + idH.ToString();
                string val = mapTemps.ContainsKey(key) ? mapTemps[key] : "";

                sb.AppendFormat(
                    "<td><input type=\"text\" class=\"temp-input\" maxlength=\"6\" placeholder=\"°C\" data-fecha=\"{0}\" data-horario=\"{1}\" value=\"{2}\" oninput=\"aplicarColorCelda(this);\" /></td>",
                    fIso, idH, HttpUtility.HtmlAttributeEncode(val));
            }
            sb.Append("</tr>");
        }

        // Fila Observaciones
        sb.Append("<tr><td class=\"row-label\">Observaciones</td>");
        for (int d = 0; d < 7; d++)
        {
            DateTime dia = lunes.AddDays(d);
            string fIso = dia.ToString("yyyy-MM-dd");
            string obs = mapObs.ContainsKey(fIso) ? mapObs[fIso] : "";

            sb.AppendFormat(
                "<td><textarea class=\"obs-input\" maxlength=\"300\" placeholder=\"Notas...\" data-fecha=\"{0}\">{1}</textarea></td>",
                fIso, HttpUtility.HtmlEncode(obs));
        }
        sb.Append("</tr>");

        sb.Append("</tbody></table>");
        litTablaCaptura.Text = sb.ToString();
    }
}