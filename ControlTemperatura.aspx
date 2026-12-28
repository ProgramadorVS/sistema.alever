<%@ Page Title="Control de Temperatura de Refrigeradores" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="ControlTemperatura.aspx.cs" Inherits="ControlTemperatura" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style type="text/css">
        /* =====================================================================
           ESTILOS MODERNOS Y RESPONSIVOS ENCAPSULADOS (SIN DEVEXPRESS)
           ===================================================================== */
        .mod-temp-wrapper {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #1e293b;
            max-width: 1260px;
            margin: 16px auto 32px auto;
            padding: 0 14px;
            box-sizing: border-box;
        }
        .mod-temp-wrapper * {
            box-sizing: border-box;
        }

        /* Tarjeta principal */
        .mod-card {
            background: #ffffff;
            border-radius: 12px;
            box-shadow: 0 4px 18px rgba(15, 23, 42, 0.08);
            border: 1px solid #e2e8f0;
            padding: 20px;
        }
        .mod-header {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
            padding-bottom: 14px;
            margin-bottom: 16px;
            border-bottom: 1px solid #e2e8f0;
        }
        .mod-header h1 {
            margin: 0;
            font-size: 20px;
            font-weight: 700;
            color: #0f172a;
        }
        .mod-header p {
            margin: 3px 0 0 0;
            font-size: 13px;
            color: #64748b;
        }
        .header-actions {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            align-items: center;
        }
        .btn-link-cat {
            display: inline-block;
            padding: 8px 14px;
            border-radius: 8px;
            background: #f1f5f9;
            color: #1e293b !important;
            border: 1px solid #cbd5e1;
            text-decoration: none;
            font-size: 13px;
            font-weight: 600;
            transition: background 0.2s ease;
        }
        .btn-link-cat:hover {
            background: #e2e8f0;
        }

        /* Barra de filtros */
        .filter-bar {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            justify-content: space-between;
            gap: 14px;
            background: #f8fafc;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
            padding: 14px 16px;
            margin-bottom: 16px;
        }
        .filter-group {
            display: flex;
            flex-wrap: wrap;
            align-items: flex-end;
            gap: 12px;
        }
        .field-box {
            display: flex;
            flex-direction: column;
            gap: 4px;
        }
        .field-box label {
            font-size: 12px;
            font-weight: 700;
            color: #475569;
            text-transform: uppercase;
            letter-spacing: 0.3px;
        }
        .week-nav {
            display: flex;
            align-items: center;
            gap: 6px;
            flex-wrap: wrap;
        }
        .action-buttons {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            align-items: center;
        }

        /* Controles modernos nativos */
        .form-control {
            height: 36px;
            padding: 6px 10px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            background: #ffffff;
            color: #1e293b;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 13px;
            outline: none;
            transition: border-color 0.15s ease, box-shadow 0.15s ease;
        }
        .form-control:focus {
            border-color: #2e7d32;
            box-shadow: 0 0 0 2px rgba(46, 125, 50, 0.18);
        }
        .btn-mod {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            height: 36px;
            padding: 0 16px;
            border-radius: 8px;
            border: none;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 13px;
            font-weight: 600;
            cursor: pointer;
            transition: background 0.18s ease, transform 0.1s ease;
            text-decoration: none;
        }
        .btn-primary {
            background: #2e7d32;
            color: #ffffff;
            box-shadow: 0 2px 5px rgba(46, 125, 50, 0.25);
        }
        .btn-primary:hover {
            background: #1b5e20;
        }
        .btn-pdf {
            background: #1d4ed8;
            color: #ffffff;
            box-shadow: 0 2px 5px rgba(29, 78, 216, 0.25);
        }
        .btn-pdf:hover {
            background: #1e40af;
        }
        .btn-sec {
            background: #ffffff;
            color: #1e293b;
            border: 1px solid #cbd5e1;
            padding: 0 12px;
        }
        .btn-sec:hover {
            background: #f1f5f9;
        }

        /* Pie de captura (Botón Guardar + Mensaje) */
        .save-footer {
            margin-top: 16px;
            display: flex;
            flex-direction: column;
            align-items: flex-end;
            gap: 10px;
        }
        .status-msg {
            width: 100%;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 600;
            display: block;
            text-align: center;
        }
        .status-ok {
            background: #ecfdf5;
            border: 1px solid #a7f3d0;
            color: #065f46;
        }
        .status-err {
            background: #fef2f2;
            border: 1px solid #fecaca;
            color: #991b1b;
        }

        /* Leyenda de rangos */
        .legend-bar {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            gap: 8px;
            margin-bottom: 14px;
            font-size: 12px;
            color: #475569;
        }
        .legend-chip {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 4px 10px;
            border-radius: 14px;
            font-weight: 700;
            border: 1px solid rgba(0, 0, 0, 0.12);
        }

        /* Encabezado tipo formato oficial */
        .sheet-header {
            text-align: center;
            padding: 12px 10px;
            border: 1px solid #cbd5e1;
            border-bottom: none;
            border-radius: 10px 10px 0 0;
            background: #f8fafc;
        }
        .sheet-header .clinic-name {
            font-size: 15px;
            font-weight: 800;
            color: #0f172a;
            letter-spacing: 0.4px;
        }
        .sheet-header .sheet-title {
            font-size: 13px;
            font-weight: 700;
            color: #334155;
            margin-top: 2px;
        }
        .sheet-header .sheet-ref {
            font-size: 13px;
            font-weight: 700;
            color: #1b5e20;
            margin-top: 4px;
        }

        /* Tabla semanal responsiva */
        .table-responsive {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #cbd5e1;
            border-radius: 0 0 10px 10px;
        }
        .temp-table {
            width: 100%;
            min-width: 820px;
            border-collapse: collapse;
            background: #ffffff;
        }
        .temp-table th,
        .temp-table td {
            border: 1px solid #cbd5e1;
            padding: 7px 6px;
            text-align: center;
            vertical-align: middle;
        }
        .temp-table thead th {
            background: #1b5e20;
            color: #ffffff;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: 0.4px;
            padding: 10px 6px;
        }
        .temp-table thead th.col-label {
            background: #14532d;
            width: 120px;
        }
        .temp-table td.row-label {
            background: #f1f5f9;
            font-weight: 700;
            font-size: 12.5px;
            color: #1e293b;
            text-align: left;
            padding-left: 12px;
            white-space: nowrap;
        }
        .temp-table tr.row-fecha td {
            background: #f8fafc;
            font-weight: 700;
            font-size: 12.5px;
            color: #334155;
        }
        .temp-table tr.row-fecha td.today-col {
            background: #dcfce7;
            color: #14532d;
        }
        .temp-input {
            width: 100%;
            max-width: 92px;
            padding: 7px 6px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            text-align: center;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 14px;
            font-weight: 700;
            color: #0f172a;
            background: #ffffff;
            transition: border-color 0.15s ease, box-shadow 0.15s ease;
        }
        .temp-input:focus {
            outline: none;
            border-color: #2e7d32;
            box-shadow: 0 0 0 2px rgba(46, 125, 50, 0.22);
        }
        .obs-input {
            width: 100%;
            min-height: 54px;
            padding: 6px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 12px;
            color: #1e293b;
            resize: vertical;
        }
        .obs-input:focus {
            outline: none;
            border-color: #2e7d32;
            box-shadow: 0 0 0 2px rgba(46, 125, 50, 0.18);
        }

        /* Modal PDF nativo */
        .modal-backdrop-custom {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(15, 23, 42, 0.55);
            z-index: 9998;
            align-items: center;
            justify-content: center;
            padding: 16px;
        }
        .modal-backdrop-custom.open {
            display: flex;
        }
        .modal-dialog-custom {
            background: #ffffff;
            border-radius: 12px;
            width: 100%;
            max-width: 440px;
            box-shadow: 0 20px 45px rgba(15, 23, 42, 0.3);
            overflow: hidden;
            font-family: 'Segoe UI', Tahoma, sans-serif;
        }
        .modal-header-custom {
            background: linear-gradient(135deg, #1b5e20 0%, #2e7d32 100%);
            color: #ffffff;
            padding: 14px 18px;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .modal-header-custom h3 {
            margin: 0;
            font-size: 15px;
            font-weight: 600;
        }
        .modal-close-btn {
            background: transparent;
            border: none;
            color: #ffffff;
            font-size: 20px;
            line-height: 1;
            cursor: pointer;
            padding: 0 4px;
        }
        .modal-body-custom {
            padding: 18px 20px;
        }
        .pdf-form-row {
            display: flex;
            flex-direction: column;
            gap: 5px;
            margin-bottom: 12px;
        }
        .pdf-form-row label {
            font-size: 12.5px;
            font-weight: 600;
            color: #334155;
        }
        .pdf-quick-btns {
            display: flex;
            gap: 8px;
            margin-bottom: 14px;
        }
        .pdf-footer {
            display: flex;
            justify-content: flex-end;
            gap: 8px;
            margin-top: 16px;
            padding-top: 12px;
            border-top: 1px solid #e2e8f0;
        }

        /* Loading overlay (UpdateProgress) */
        .loading-overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(15, 23, 42, 0.45);
            z-index: 9999;
            display: flex;
            align-items: center;
            justify-content: center;
        }
        .loading-box {
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 12px;
            padding: 18px 26px;
            box-shadow: 0 12px 30px rgba(15, 23, 42, 0.25);
            display: flex;
            align-items: center;
            gap: 12px;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 14px;
            font-weight: 600;
            color: #1b5e20;
        }
        .spinner-ring {
            width: 24px;
            height: 24px;
            border: 3px solid #dcfce7;
            border-top: 3px solid #2e7d32;
            border-radius: 50%;
            animation: spinRing 0.8s linear infinite;
        }
        @keyframes spinRing {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }

        @media (max-width: 768px) {
            .mod-temp-wrapper {
                padding: 0 8px;
                margin-top: 10px;
            }
            .mod-card {
                padding: 12px;
            }
            .mod-header h1 {
                font-size: 17px;
            }
            .filter-bar {
                padding: 12px;
            }
            .save-footer {
                align-items: stretch;
            }
        }
    </style>

    <script type="text/javascript">
        var rangosTemp = [];

        function aplicarColorCelda(input) {
            var raw = (input.value || '').replace(',', '.').trim();
            if (raw === '') {
                input.style.backgroundColor = '#ffffff';
                input.style.color = '#0f172a';
                input.title = '';
                return;
            }
            var val = parseFloat(raw);
            if (isNaN(val)) {
                input.style.backgroundColor = '#fff7ed';
                input.style.color = '#9a3412';
                input.title = 'Valor numérico inválido';
                return;
            }
            var encontrado = false;
            for (var i = 0; i < rangosTemp.length; i++) {
                var r = rangosTemp[i];
                if (val >= r.min && val <= r.max) {
                    input.style.backgroundColor = r.bg;
                    input.style.color = r.fg;
                    input.title = r.desc;
                    encontrado = true;
                    break;
                }
            }
            if (!encontrado) {
                input.style.backgroundColor = '#ffffff';
                input.style.color = '#0f172a';
                input.title = '';
            }
        }

        function aplicarColoresTodas() {
            var inputs = document.querySelectorAll('.temp-input');
            for (var i = 0; i < inputs.length; i++) {
                aplicarColorCelda(inputs[i]);
            }
        }

        function prepararGuardadoSemana() {
            var inputs = document.querySelectorAll('.temp-input');
            var arrTemps = [];
            for (var i = 0; i < inputs.length; i++) {
                var inp = inputs[i];
                var fecha = inp.getAttribute('data-fecha');
                var idHor = inp.getAttribute('data-horario');
                var val = (inp.value || '').replace(',', '.').trim();
                if (val !== '' && isNaN(parseFloat(val))) {
                    alert('Valor de temperatura inválido en la fecha ' + fecha + '. Ingrese solo números (ej. 4.5).');
                    inp.focus();
                    return false;
                }
                arrTemps.push(fecha + '|' + idHor + '|' + val);
            }

            var obsInputs = document.querySelectorAll('.obs-input');
            var arrObs = [];
            for (var j = 0; j < obsInputs.length; j++) {
                var o = obsInputs[j];
                var fObs = o.getAttribute('data-fecha');
                var txt = (o.value || '').replace(/\|/g, ' ').replace(/\~\~/g, ' ').trim();
                arrObs.push(fObs + '|' + txt);
            }

            document.getElementById('<%= hfPayloadTemps.ClientID %>').value = arrTemps.join('~~');
            document.getElementById('<%= hfPayloadObs.ClientID %>').value = arrObs.join('~~');
            return true;
        }

        function parseIsoDate(iso) {
            if (!iso) return new Date();
            var p = iso.split('-');
            if (p.length !== 3) return new Date();
            return new Date(parseInt(p[0], 10), parseInt(p[1], 10) - 1, parseInt(p[2], 10));
        }

        function formatIsoDate(d) {
            var yyyy = d.getFullYear();
            var mm = ('0' + (d.getMonth() + 1)).slice(-2);
            var dd = ('0' + d.getDate()).slice(-2);
            return yyyy + '-' + mm + '-' + dd;
        }

        function abrirModalPdf() {
            var ddlMain = document.getElementById('<%= ddlRefrigerador.ClientID %>');
            var ddlPdf = document.getElementById('<%= ddlRefPdf.ClientID %>');
            if (ddlMain && ddlPdf) {
                ddlPdf.value = ddlMain.value;
            }
            setRangoPdfSemana();
            document.getElementById('modalPdf').className = 'modal-backdrop-custom open';
        }

        function cerrarModalPdf() {
            document.getElementById('modalPdf').className = 'modal-backdrop-custom';
        }

        function setRangoPdfSemana() {
            var txtFecha = document.getElementById('<%= txtFechaSemana.ClientID %>');
            var f = txtFecha ? parseIsoDate(txtFecha.value) : new Date();
            var day = f.getDay();
            var diff = (day === 0 ? -6 : 1 - day);
            var lunes = new Date(f.getFullYear(), f.getMonth(), f.getDate() + diff);
            var domingo = new Date(lunes.getFullYear(), lunes.getMonth(), lunes.getDate() + 6);
            document.getElementById('txtPdfInicio').value = formatIsoDate(lunes);
            document.getElementById('txtPdfFin').value = formatIsoDate(domingo);
        }

        function setRangoPdfMes() {
            var txtFecha = document.getElementById('<%= txtFechaSemana.ClientID %>');
            var f = txtFecha ? parseIsoDate(txtFecha.value) : new Date();
            var primero = new Date(f.getFullYear(), f.getMonth(), 1);
            var ultimo = new Date(f.getFullYear(), f.getMonth() + 1, 0);
            document.getElementById('txtPdfInicio').value = formatIsoDate(primero);
            document.getElementById('txtPdfFin').value = formatIsoDate(ultimo);
        }

        function generarPdfNuevaVentana() {
            var ddlPdf = document.getElementById('<%= ddlRefPdf.ClientID %>');
            var idRef = ddlPdf ? ddlPdf.value : '';
            if (!idRef) {
                alert('Seleccione un refrigerador para generar el PDF.');
                return;
            }
            var fIni = document.getElementById('txtPdfInicio').value;
            var fFin = document.getElementById('txtPdfFin').value;
            if (!fIni || !fFin) {
                alert('Seleccione las fechas de inicio y fin.');
                return;
            }
            var url = 'ControlTemperatura.aspx?pdf=1&ref=' + encodeURIComponent(idRef) +
                '&ini=' + encodeURIComponent(fIni) +
                '&fin=' + encodeURIComponent(fFin);
            cerrarModalPdf();
            window.open(url, '_blank');
        }

        function inicializarEventosAjax() {
            aplicarColoresTodas();
            if (typeof Sys !== 'undefined' && Sys.WebForms && Sys.WebForms.PageRequestManager) {
                var prm = Sys.WebForms.PageRequestManager.getInstance();
                prm.add_endRequest(function () {
                    aplicarColoresTodas();
                });
            }
        }

        if (window.addEventListener) {
            window.addEventListener('load', inicializarEventosAjax, false);
        } else if (window.attachEvent) {
            window.attachEvent('onload', inicializarEventosAjax);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%-- PlaceHolder para inyectar ScriptManager antes del UpdatePanel cuando la MasterPage no tiene uno (Recepción) --%>
    <asp:PlaceHolder ID="phScriptManager" runat="server" OnInit="phScriptManager_Init"></asp:PlaceHolder>

    <div class="mod-temp-wrapper">
        <div class="mod-card">
            <div class="mod-header">
                <div>
                    <h1>Control de Temperatura de Refrigeradores</h1>
                    <p>Captura diaria por horarios activos y generación de formato oficial en PDF</p>
                </div>
                <div class="header-actions">
                    <asp:HyperLink ID="hlIrCatalogos" runat="server" NavigateUrl="~/catalogos/catControlTemperatura.aspx" CssClass="btn-link-cat">
                        Administrar Catálogos
                    </asp:HyperLink>
                </div>
            </div>

            <asp:UpdatePanel ID="upCaptura" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <%-- BARRA DE FILTROS Y BOTÓN PDF --%>
                    <div class="filter-bar">
                        <div class="filter-group">
                            <div class="field-box">
                                <label>Refrigerador</label>
                                <asp:DropDownList ID="ddlRefrigerador" runat="server" CssClass="form-control" Width="260px"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlRefrigerador_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="field-box">
                                <label>Semana (Seleccione cualquier día)</label>
                                <div class="week-nav">
                                    <asp:Button ID="btnSemAnt" runat="server" Text="«" ToolTip="Semana anterior"
                                        CssClass="btn-mod btn-sec" OnClick="btnSemAnt_Click" CausesValidation="False" />
                                    <asp:TextBox ID="txtFechaSemana" runat="server" CssClass="form-control" Width="150px"
                                        AutoPostBack="True" OnTextChanged="txtFechaSemana_TextChanged"></asp:TextBox>
                                    <asp:Button ID="btnSemSig" runat="server" Text="»" ToolTip="Semana siguiente"
                                        CssClass="btn-mod btn-sec" OnClick="btnSemSig_Click" CausesValidation="False" />
                                    <asp:Button ID="btnHoy" runat="server" Text="Hoy"
                                        CssClass="btn-mod btn-sec" OnClick="btnHoy_Click" CausesValidation="False" />
                                </div>
                            </div>
                        </div>

                        <div class="action-buttons">
                            <button type="button" class="btn-mod btn-pdf" onclick="abrirModalPdf();">
                                Imprimir / PDF
                            </button>
                        </div>
                    </div>

                    <%-- CAMPOS OCULTOS PARA ENVÍO DE CAPTURA --%>
                    <asp:HiddenField ID="hfPayloadTemps" runat="server" />
                    <asp:HiddenField ID="hfPayloadObs" runat="server" />

                    <asp:Literal ID="litScriptRangos" runat="server"></asp:Literal>

                    <%-- LEYENDA DE RANGOS Y COLORES --%>
                    <div class="legend-bar">
                        <strong>Rangos:</strong>
                        <asp:Literal ID="litLeyendaRangos" runat="server"></asp:Literal>
                    </div>

                    <%-- FORMATO SEMANAL --%>
                    <div class="sheet-header">
                        <div class="clinic-name">CENTRO INTEGRAL DE ASMA Y ALERGIA ALEVER</div>
                        <div class="sheet-title">CONTROL DE TEMPERATURA DE REFRIGERADORES</div>
                        <div class="sheet-ref">
                            <asp:Label ID="lblInfoSemana" runat="server" Text=""></asp:Label>
                        </div>
                    </div>

                    <div class="table-responsive">
                        <asp:Literal ID="litTablaCaptura" runat="server"></asp:Literal>
                    </div>

                    <%-- BOTÓN GUARDAR Y MENSAJE DE ESTADO AL PIE DE LA TABLA --%>
                    <div class="save-footer">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Semana" CssClass="btn-mod btn-primary"
                            OnClientClick="return prepararGuardadoSemana();" OnClick="btnGuardar_Click" />
                        <asp:Label ID="lblMensaje" runat="server" Visible="false"></asp:Label>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

    <%-- MODAL NATIVO PARA GENERAR PDF EN NUEVA PESTAÑA --%>
    <div id="modalPdf" class="modal-backdrop-custom">
        <div class="modal-dialog-custom">
            <div class="modal-header-custom">
                <h3>Generar Reporte PDF - Control de Temperatura</h3>
                <button type="button" class="modal-close-btn" onclick="cerrarModalPdf();">&times;</button>
            </div>
            <div class="modal-body-custom">
                <div class="pdf-form-row">
                    <label>Refrigerador:</label>
                    <asp:DropDownList ID="ddlRefPdf" runat="server" CssClass="form-control" Width="100%"></asp:DropDownList>
                </div>

                <div class="pdf-quick-btns">
                    <button type="button" class="btn-mod btn-sec" onclick="setRangoPdfSemana();">Semana actual</button>
                    <button type="button" class="btn-mod btn-sec" onclick="setRangoPdfMes();">Mes actual</button>
                </div>

                <div class="pdf-form-row">
                    <label>Fecha Inicio (se agrupará desde el Lunes de esa semana):</label>
                    <input type="date" id="txtPdfInicio" class="form-control" style="width:100%;" />
                </div>

                <div class="pdf-form-row">
                    <label>Fecha Fin (se agrupará hasta el Domingo de esa semana):</label>
                    <input type="date" id="txtPdfFin" class="form-control" style="width:100%;" />
                </div>

                <div class="pdf-footer">
                    <button type="button" class="btn-mod btn-sec" onclick="cerrarModalPdf();">Cancelar</button>
                    <button type="button" class="btn-mod btn-primary" onclick="generarPdfNuevaVentana();">Abrir PDF</button>
                </div>
            </div>
        </div>
    </div>

    <%-- LOADING MODAL (AJAX UPDATEPROGRESS) --%>
    <asp:UpdateProgress ID="upProgress" runat="server" AssociatedUpdatePanelID="upCaptura" DisplayAfter="100">
        <ProgressTemplate>
            <div class="loading-overlay">
                <div class="loading-box">
                    <div class="spinner-ring"></div>
                    <span>Procesando, por favor espere...</span>
                </div>
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
</asp:Content>