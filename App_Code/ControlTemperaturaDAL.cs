using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

/// <summary>
/// Capa de acceso a datos y generador de PDF para el módulo de Control de Temperatura de Refrigeradores.
/// Compatible con .NET Framework 4.0 y SQL Server.
/// </summary>
public class ControlTemperaturaDAL
{
    private readonly string _connString;

    public ControlTemperaturaDAL()
    {
        _connString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
    }

    #region Clases DTO

    public class TomaTemperaturaItem
    {
        public DateTime Fecha { get; set; }
        public int IdHorario { get; set; }
        public decimal? Temperatura { get; set; }
    }

    public class ObservacionDiaItem
    {
        public DateTime Fecha { get; set; }
        public string Observaciones { get; set; }
    }

    #endregion

    #region Catálogos

    public DataTable ObtenerRefrigeradores(bool soloActivos)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT idRefrigerador, Numero, Nombre, Ubicacion, Activo, " +
                     "(Numero + ' - ' + Nombre) AS DescripcionCompleta " +
                     "FROM dbo.Tbl_Refrigeradores ";
        if (soloActivos)
        {
            sql += "WHERE Activo = 1 ";
        }
        sql += "ORDER BY Activo DESC, Numero ASC";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            da.Fill(dt);
        }
        return dt;
    }

    public DataRow ObtenerRefrigeradorPorId(int idRefrigerador)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT idRefrigerador, Numero, Nombre, Ubicacion, Activo " +
                     "FROM dbo.Tbl_Refrigeradores WHERE idRefrigerador = @idRefrigerador";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.Add("@idRefrigerador", SqlDbType.Int).Value = idRefrigerador;
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public DataTable ObtenerHorarios(bool soloActivos)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT idHorario, Etiqueta, Orden, Activo FROM dbo.Tbl_HorariosTemperatura ";
        if (soloActivos)
        {
            sql += "WHERE Activo = 1 ";
        }
        sql += "ORDER BY Orden ASC, idHorario ASC";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            da.Fill(dt);
        }
        return dt;
    }

    public DataTable ObtenerRangos(bool soloActivos)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT idRango, Descripcion, TempMin, TempMax, ColorFondo, ColorTexto, Orden, Activo " +
                     "FROM dbo.Tbl_RangosTemperatura ";
        if (soloActivos)
        {
            sql += "WHERE Activo = 1 ";
        }
        sql += "ORDER BY Orden ASC, TempMin ASC";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
        {
            da.Fill(dt);
        }
        return dt;
    }

    #endregion

    #region Consultas y Guardado de Captura

    public DataTable ObtenerTemperaturasRango(int idRefrigerador, DateTime fechaInicio, DateTime fechaFin)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT c.idControl, c.idRefrigerador, c.Fecha, c.idHorario, h.Etiqueta, h.Orden, h.Activo AS HorarioActivo, " +
                     "c.Temperatura, c.idUsuario, c.stamp " +
                     "FROM dbo.Tbl_ControlTemperatura c " +
                     "INNER JOIN dbo.Tbl_HorariosTemperatura h ON c.idHorario = h.idHorario " +
                     "WHERE c.idRefrigerador = @idRefrigerador AND c.Fecha BETWEEN @FechaInicio AND @FechaFin " +
                     "ORDER BY c.Fecha ASC, h.Orden ASC, c.idHorario ASC";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.Add("@idRefrigerador", SqlDbType.Int).Value = idRefrigerador;
            cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
            cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = fechaFin.Date;
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    public DataTable ObtenerObservacionesRango(int idRefrigerador, DateTime fechaInicio, DateTime fechaFin)
    {
        DataTable dt = new DataTable();
        string sql = "SELECT idObservacion, idRefrigerador, Fecha, Observaciones, idUsuario, stamp " +
                     "FROM dbo.Tbl_ControlTemperaturaObs " +
                     "WHERE idRefrigerador = @idRefrigerador AND Fecha BETWEEN @FechaInicio AND @FechaFin " +
                     "ORDER BY Fecha ASC";

        using (SqlConnection con = new SqlConnection(_connString))
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.Add("@idRefrigerador", SqlDbType.Int).Value = idRefrigerador;
            cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
            cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = fechaFin.Date;
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    public void GuardarSemana(int idRefrigerador, int idUsuario, List<TomaTemperaturaItem> tomas, List<ObservacionDiaItem> observaciones)
    {
        using (SqlConnection con = new SqlConnection(_connString))
        {
            con.Open();
            using (SqlTransaction tran = con.BeginTransaction())
            {
                try
                {
                    // 1. Guardar o actualizar temperaturas
                    foreach (TomaTemperaturaItem item in tomas)
                    {
                        if (item.Temperatura.HasValue)
                        {
                            string sqlUpsert =
                                "IF EXISTS (SELECT 1 FROM dbo.Tbl_ControlTemperatura WHERE idRefrigerador = @idRef AND Fecha = @Fecha AND idHorario = @idHor) " +
                                "BEGIN " +
                                "   UPDATE dbo.Tbl_ControlTemperatura " +
                                "   SET Temperatura = @Temp, idUsuario = @idUsr, stamp = GETDATE() " +
                                "   WHERE idRefrigerador = @idRef AND Fecha = @Fecha AND idHorario = @idHor; " +
                                "END " +
                                "ELSE " +
                                "BEGIN " +
                                "   INSERT INTO dbo.Tbl_ControlTemperatura (idRefrigerador, Fecha, idHorario, Temperatura, idUsuario, stamp) " +
                                "   VALUES (@idRef, @Fecha, @idHor, @Temp, @idUsr, GETDATE()); " +
                                "END";

                            using (SqlCommand cmd = new SqlCommand(sqlUpsert, con, tran))
                            {
                                cmd.Parameters.Add("@idRef", SqlDbType.Int).Value = idRefrigerador;
                                cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = item.Fecha.Date;
                                cmd.Parameters.Add("@idHor", SqlDbType.Int).Value = item.IdHorario;
                                SqlParameter pTemp = cmd.Parameters.Add("@Temp", SqlDbType.Decimal);
                                pTemp.Precision = 5;
                                pTemp.Scale = 2;
                                pTemp.Value = item.Temperatura.Value;
                                cmd.Parameters.Add("@idUsr", SqlDbType.Int).Value = idUsuario;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Si el usuario limpió una celda existente, se elimina el registro puntual
                            string sqlDelete =
                                "DELETE FROM dbo.Tbl_ControlTemperatura " +
                                "WHERE idRefrigerador = @idRef AND Fecha = @Fecha AND idHorario = @idHor";

                            using (SqlCommand cmd = new SqlCommand(sqlDelete, con, tran))
                            {
                                cmd.Parameters.Add("@idRef", SqlDbType.Int).Value = idRefrigerador;
                                cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = item.Fecha.Date;
                                cmd.Parameters.Add("@idHor", SqlDbType.Int).Value = item.IdHorario;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // 2. Guardar o actualizar observaciones diarias
                    foreach (ObservacionDiaItem obs in observaciones)
                    {
                        string texto = (obs.Observaciones ?? string.Empty).Trim();
                        if (texto.Length > 300)
                        {
                            texto = texto.Substring(0, 300);
                        }

                        if (!string.IsNullOrEmpty(texto))
                        {
                            string sqlUpsertObs =
                                "IF EXISTS (SELECT 1 FROM dbo.Tbl_ControlTemperaturaObs WHERE idRefrigerador = @idRef AND Fecha = @Fecha) " +
                                "BEGIN " +
                                "   UPDATE dbo.Tbl_ControlTemperaturaObs " +
                                "   SET Observaciones = @Obs, idUsuario = @idUsr, stamp = GETDATE() " +
                                "   WHERE idRefrigerador = @idRef AND Fecha = @Fecha; " +
                                "END " +
                                "ELSE " +
                                "BEGIN " +
                                "   INSERT INTO dbo.Tbl_ControlTemperaturaObs (idRefrigerador, Fecha, Observaciones, idUsuario, stamp) " +
                                "   VALUES (@idRef, @Fecha, @Obs, @idUsr, GETDATE()); " +
                                "END";

                            using (SqlCommand cmd = new SqlCommand(sqlUpsertObs, con, tran))
                            {
                                cmd.Parameters.Add("@idRef", SqlDbType.Int).Value = idRefrigerador;
                                cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = obs.Fecha.Date;
                                cmd.Parameters.Add("@Obs", SqlDbType.NVarChar, 300).Value = texto;
                                cmd.Parameters.Add("@idUsr", SqlDbType.Int).Value = idUsuario;
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string sqlDeleteObs =
                                "DELETE FROM dbo.Tbl_ControlTemperaturaObs " +
                                "WHERE idRefrigerador = @idRef AND Fecha = @Fecha";

                            using (SqlCommand cmd = new SqlCommand(sqlDeleteObs, con, tran))
                            {
                                cmd.Parameters.Add("@idRef", SqlDbType.Int).Value = idRefrigerador;
                                cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = obs.Fecha.Date;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }

    #endregion

    #region Utilidades de Fechas y Colores

    public static DateTime ObtenerLunesDeSemana(DateTime fecha)
    {
        int diff = ((int)fecha.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return fecha.Date.AddDays(-diff);
    }

    private BaseColor ParseHexColor(string hex, BaseColor fallback)
    {
        try
        {
            if (string.IsNullOrEmpty(hex)) return fallback;
            string clean = hex.Trim().TrimStart('#');
            if (clean.Length == 6)
            {
                int r = int.Parse(clean.Substring(0, 2), NumberStyles.HexNumber);
                int g = int.Parse(clean.Substring(2, 2), NumberStyles.HexNumber);
                int b = int.Parse(clean.Substring(4, 2), NumberStyles.HexNumber);
                return new BaseColor(r, g, b);
            }
        }
        catch { }
        return fallback;
    }

    #endregion

    #region Generación de PDF (iTextSharp)

    public byte[] GenerarPdfControlTemperatura(int idRefrigerador, DateTime fechaInicio, DateTime fechaFin)
    {
        DataRow drRef = ObtenerRefrigeradorPorId(idRefrigerador);
        string numRef = drRef != null ? drRef["Numero"].ToString() : idRefrigerador.ToString();
        string nomRef = drRef != null ? drRef["Nombre"].ToString() : string.Empty;

        DateTime lunesInicio = ObtenerLunesDeSemana(fechaInicio);
        DateTime lunesFin = ObtenerLunesDeSemana(fechaFin);
        DateTime domingoFin = lunesFin.AddDays(6);

        DataTable dtTemps = ObtenerTemperaturasRango(idRefrigerador, lunesInicio, domingoFin);
        DataTable dtObs = ObtenerObservacionesRango(idRefrigerador, lunesInicio, domingoFin);
        DataTable dtHorariosActivos = ObtenerHorarios(true);
        DataTable dtRangos = ObtenerRangos(true);

        // Indexar temperaturas por "yyyyMMdd|idHorario"
        Dictionary<string, decimal> mapTemps = new Dictionary<string, decimal>();
        foreach (DataRow r in dtTemps.Rows)
        {
            DateTime f = Convert.ToDateTime(r["Fecha"]);
            int idH = Convert.ToInt32(r["idHorario"]);
            string key = f.ToString("yyyyMMdd") + "|" + idH.ToString();
            mapTemps[key] = Convert.ToDecimal(r["Temperatura"]);
        }

        // Indexar observaciones por "yyyyMMdd"
        Dictionary<string, string> mapObs = new Dictionary<string, string>();
        foreach (DataRow r in dtObs.Rows)
        {
            DateTime f = Convert.ToDateTime(r["Fecha"]);
            mapObs[f.ToString("yyyyMMdd")] = r["Observaciones"] != DBNull.Value ? r["Observaciones"].ToString() : string.Empty;
        }

        using (MemoryStream ms = new MemoryStream())
        {
            Document doc = new Document(PageSize.LETTER, 24f, 24f, 22f, 22f);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            Font fontTitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10f, BaseColor.BLACK);
            Font fontSubtitulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9f, BaseColor.BLACK);
            Font fontHeader = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7.5f, BaseColor.BLACK);
            Font fontCelda = FontFactory.GetFont(FontFactory.HELVETICA, 7.5f, BaseColor.BLACK);
            Font fontObs = FontFactory.GetFont(FontFactory.HELVETICA, 6.5f, BaseColor.DARK_GRAY);

            // Encabezado oficial idéntico al formato físico
            Paragraph p1 = new Paragraph("CENTRO INTEGRAL DE ASMA Y ALERGIA ALEVER", fontTitulo);
            p1.Alignment = Element.ALIGN_CENTER;
            p1.SpacingAfter = 1f;
            doc.Add(p1);

            Paragraph p2 = new Paragraph("CONTROL DE TEMPERATURA DE REFRIGERADORES", fontSubtitulo);
            p2.Alignment = Element.ALIGN_CENTER;
            p2.SpacingAfter = 2f;
            doc.Add(p2);

            string textoRef = "REFRIGERADOR N° " + numRef + (string.IsNullOrEmpty(nomRef) ? "" : " (" + nomRef + ")");
            Paragraph p3 = new Paragraph(textoRef, fontSubtitulo);
            p3.Alignment = Element.ALIGN_CENTER;
            p3.SpacingAfter = 8f;
            doc.Add(p3);

            string[] diasSemana = new string[] { "LUNES", "MARTES", "MIÉRCOLES", "JUEVES", "VIERNES", "SÁBADO", "DOMINGO" };
            float[] anchos = new float[] { 15f, 12.14f, 12.14f, 12.14f, 12.14f, 12.14f, 12.14f, 12.16f };

            DateTime semanaActual = lunesInicio;
            bool esPrimeraSemana = true;

            while (semanaActual <= lunesFin)
            {
                DateTime finSemana = semanaActual.AddDays(6);

                // Determinar los horarios a mostrar en esta semana:
                // 1) Todos los horarios que tengan capturas en esta semana (activos o inactivos)
                // 2) Si no hay capturas en esta semana, los horarios activos actuales
                Dictionary<int, KeyValuePair<int, string>> horariosSemana = new Dictionary<int, KeyValuePair<int, string>>();
                foreach (DataRow r in dtTemps.Rows)
                {
                    DateTime f = Convert.ToDateTime(r["Fecha"]);
                    if (f >= semanaActual && f <= finSemana)
                    {
                        int idH = Convert.ToInt32(r["idHorario"]);
                        if (!horariosSemana.ContainsKey(idH))
                        {
                            int orden = Convert.ToInt32(r["Orden"]);
                            string etiq = r["Etiqueta"].ToString();
                            horariosSemana[idH] = new KeyValuePair<int, string>(orden, etiq);
                        }
                    }
                }

                // Agregar también horarios activos para que la tabla siempre tenga la estructura completa si la semana está en curso
                foreach (DataRow rh in dtHorariosActivos.Rows)
                {
                    int idH = Convert.ToInt32(rh["idHorario"]);
                    if (!horariosSemana.ContainsKey(idH))
                    {
                        int orden = Convert.ToInt32(rh["Orden"]);
                        string etiq = rh["Etiqueta"].ToString();
                        horariosSemana[idH] = new KeyValuePair<int, string>(orden, etiq);
                    }
                }

                List<KeyValuePair<int, KeyValuePair<int, string>>> listaHorarios =
                    new List<KeyValuePair<int, KeyValuePair<int, string>>>(horariosSemana);
                listaHorarios.Sort(delegate (KeyValuePair<int, KeyValuePair<int, string>> a, KeyValuePair<int, KeyValuePair<int, string>> b)
                {
                    int cmp = a.Value.Key.CompareTo(b.Value.Key);
                    return cmp != 0 ? cmp : a.Key.CompareTo(b.Key);
                });

                PdfPTable tabla = new PdfPTable(8);
                tabla.WidthPercentage = 100f;
                tabla.SetWidths(anchos);
                tabla.KeepTogether = true;
                tabla.SpacingAfter = 7f;

                // Encabezado de días solo en la primera semana (igual al formato físico)
                if (esPrimeraSemana)
                {
                    PdfPCell cVacia = new PdfPCell(new Phrase("", fontHeader));
                    cVacia.Border = Rectangle.NO_BORDER;
                    tabla.AddCell(cVacia);

                    for (int d = 0; d < 7; d++)
                    {
                        PdfPCell cDia = new PdfPCell(new Phrase(diasSemana[d], fontHeader));
                        cDia.HorizontalAlignment = Element.ALIGN_CENTER;
                        cDia.VerticalAlignment = Element.ALIGN_MIDDLE;
                        cDia.BackgroundColor = new BaseColor(238, 242, 246);
                        cDia.Padding = 3f;
                        tabla.AddCell(cDia);
                    }
                    esPrimeraSemana = false;
                }

                // Fila FECHA
                PdfPCell cLblFecha = new PdfPCell(new Phrase("FECHA", fontHeader));
                cLblFecha.Padding = 2.5f;
                cLblFecha.BackgroundColor = new BaseColor(248, 249, 250);
                tabla.AddCell(cLblFecha);

                for (int d = 0; d < 7; d++)
                {
                    DateTime dia = semanaActual.AddDays(d);
                    PdfPCell cFecha = new PdfPCell(new Phrase(dia.ToString("dd/MM/yyyy"), fontCelda));
                    cFecha.HorizontalAlignment = Element.ALIGN_CENTER;
                    cFecha.VerticalAlignment = Element.ALIGN_MIDDLE;
                    cFecha.Padding = 2.5f;
                    tabla.AddCell(cFecha);
                }

                // Filas de Horarios
                foreach (KeyValuePair<int, KeyValuePair<int, string>> hor in listaHorarios)
                {
                    int idH = hor.Key;
                    string etiqueta = hor.Value.Value;

                    PdfPCell cLblHor = new PdfPCell(new Phrase(etiqueta, fontHeader));
                    cLblHor.Padding = 2.5f;
                    cLblHor.BackgroundColor = new BaseColor(248, 249, 250);
                    tabla.AddCell(cLblHor);

                    for (int d = 0; d < 7; d++)
                    {
                        DateTime dia = semanaActual.AddDays(d);
                        string key = dia.ToString("yyyyMMdd") + "|" + idH.ToString();
                        string textoTemp = "";
                        BaseColor bgColor = BaseColor.WHITE;
                        BaseColor txtColor = BaseColor.BLACK;

                        if (mapTemps.ContainsKey(key))
                        {
                            decimal val = mapTemps[key];
                            textoTemp = val.ToString("0.0", CultureInfo.InvariantCulture) + " °C";

                            foreach (DataRow rr in dtRangos.Rows)
                            {
                                decimal tMin = Convert.ToDecimal(rr["TempMin"]);
                                decimal tMax = Convert.ToDecimal(rr["TempMax"]);
                                if (val >= tMin && val <= tMax)
                                {
                                    bgColor = ParseHexColor(rr["ColorFondo"].ToString(), BaseColor.WHITE);
                                    txtColor = ParseHexColor(rr["ColorTexto"].ToString(), BaseColor.BLACK);
                                    break;
                                }
                            }
                        }

                        Font fTemp = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 7.5f, txtColor);
                        PdfPCell cVal = new PdfPCell(new Phrase(textoTemp, fTemp));
                        cVal.HorizontalAlignment = Element.ALIGN_CENTER;
                        cVal.VerticalAlignment = Element.ALIGN_MIDDLE;
                        cVal.BackgroundColor = bgColor;
                        cVal.Padding = 2.5f;
                        tabla.AddCell(cVal);
                    }
                }

                // Fila Observaciones
                PdfPCell cLblObs = new PdfPCell(new Phrase("Observaciones", fontHeader));
                cLblObs.Padding = 2.5f;
                cLblObs.BackgroundColor = new BaseColor(248, 249, 250);
                tabla.AddCell(cLblObs);

                for (int d = 0; d < 7; d++)
                {
                    DateTime dia = semanaActual.AddDays(d);
                    string keyObs = dia.ToString("yyyyMMdd");
                    string txtObs = mapObs.ContainsKey(keyObs) ? mapObs[keyObs] : "";
                    PdfPCell cObs = new PdfPCell(new Phrase(txtObs, fontObs));
                    cObs.Padding = 2.5f;
                    cObs.MinimumHeight = 14f;
                    tabla.AddCell(cObs);
                }

                doc.Add(tabla);
                semanaActual = semanaActual.AddDays(7);
            }

            doc.Close();
            return ms.ToArray();
        }
    }

    #endregion
}