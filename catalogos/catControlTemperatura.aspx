<%@ Page Title="Catálogos - Control de Temperatura" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catControlTemperatura.aspx.cs" Inherits="catalogos_catControlTemperatura" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style type="text/css">
        /* =====================================================================
           ESTILOS MODERNOS Y RESPONSIVOS ENCAPSULADOS (SIN DEVEXPRESS)
           ===================================================================== */
        .mod-temp-wrapper {
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            color: #1e293b;
            max-width: 1220px;
            margin: 16px auto 30px auto;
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
        .btn-ir-captura {
            display: inline-block;
            padding: 9px 16px;
            border-radius: 8px;
            background: #2e7d32;
            color: #ffffff !important;
            text-decoration: none;
            font-size: 13px;
            font-weight: 600;
            box-shadow: 0 2px 6px rgba(46, 125, 50, 0.25);
            transition: background 0.2s ease;
        }
        .btn-ir-captura:hover {
            background: #1b5e20;
        }

        .mod-info {
            background: #f0fdf4;
            border: 1px solid #bbf7d0;
            border-left: 4px solid #2e7d32;
            color: #166534;
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            margin-bottom: 18px;
            line-height: 1.45;
        }

        /* Pestañas modernas */
        .tabs-bar {
            display: flex;
            flex-wrap: wrap;
            gap: 4px;
            border-bottom: 1px solid #e2e8f0;
            margin-bottom: 18px;
        }
        .tab-btn {
            background: transparent;
            border: none;
            border-bottom: 3px solid transparent;
            padding: 10px 18px;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 14px;
            font-weight: 600;
            color: #64748b;
            cursor: pointer;
            transition: all 0.2s ease;
        }
        .tab-btn:hover {
            color: #1b5e20;
            background: #f8fafc;
            border-radius: 8px 8px 0 0;
        }
        .tab-btn.active {
            color: #1b5e20;
            border-bottom: 3px solid #2e7d32;
        }

        .toolbar-tab {
            display: flex;
            flex-wrap: wrap;
            align-items: center;
            justify-content: space-between;
            gap: 10px;
            margin-bottom: 14px;
        }
        .toolbar-tab h2 {
            margin: 0;
            font-size: 16px;
            font-weight: 600;
            color: #1e293b;
        }

        /* Botones modernos */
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
            transition: background 0.18s ease;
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
        .btn-sec {
            background: #f1f5f9;
            color: #334155;
            border: 1px solid #cbd5e1;
        }
        .btn-sec:hover {
            background: #e2e8f0;
        }

        /* Botón Editar con ícono SVG */
        .btn-icon-edit {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            width: 32px;
            height: 32px;
            border-radius: 8px;
            border: 1px solid #cbd5e1;
            background: #f8fafc;
            color: #1b5e20 !important;
            cursor: pointer;
            transition: all 0.18s ease;
            text-decoration: none;
        }
        .btn-icon-edit:hover {
            background: #2e7d32;
            border-color: #2e7d32;
            color: #ffffff !important;
            transform: translateY(-1px);
            box-shadow: 0 2px 6px rgba(46, 125, 50, 0.28);
        }

        /* Tablas modernas */
        .grid-wrapper {
            width: 100%;
            overflow-x: auto;
            border: 1px solid #e2e8f0;
            border-radius: 10px;
        }
        .modern-grid {
            width: 100%;
            border-collapse: collapse;
            font-size: 13px;
            background: #ffffff;
        }
        .modern-grid th {
            background: #f8fafc;
            border-bottom: 2px solid #e2e8f0;
            padding: 11px 10px;
            color: #334155;
            font-weight: 700;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 0.3px;
            text-align: left;
        }
        .modern-grid td {
            padding: 9px 10px;
            border-bottom: 1px solid #f1f5f9;
            color: #1e293b;
            vertical-align: middle;
        }
        .modern-grid tr:hover td {
            background-color: #f8fafc;
        }
        .text-center { text-align: center !important; }
        .text-right { text-align: right !important; }

        .badge-activo {
            display: inline-block;
            padding: 3px 10px;
            border-radius: 12px;
            font-size: 11.5px;
            font-weight: 700;
        }
        .badge-si {
            background: #dcfce7;
            color: #166534;
        }
        .badge-no {
            background: #f1f5f9;
            color: #64748b;
        }
        .color-preview {
            display: inline-block;
            padding: 4px 12px;
            border-radius: 16px;
            font-size: 12px;
            font-weight: 700;
            border: 1px solid rgba(0, 0, 0, 0.12);
            min-width: 82px;
            text-align: center;
        }
        .color-swatch {
            display: inline-block;
            width: 16px;
            height: 16px;
            border-radius: 4px;
            border: 1px solid rgba(0,0,0,0.2);
            vertical-align: middle;
            margin-right: 6px;
        }

        /* Mensajes */
        .status-msg {
            padding: 10px 14px;
            border-radius: 8px;
            font-size: 13px;
            font-weight: 600;
            margin-bottom: 14px;
            display: block;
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

        /* Modal nativo alineado */
        .modal-backdrop-custom {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(15, 23, 42, 0.55);
            z-index: 9990;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 16px;
        }
        .modal-dialog-custom {
            background: #ffffff;
            border-radius: 12px;
            width: 100%;
            max-width: 470px;
            box-shadow: 0 20px 45px rgba(15, 23, 42, 0.3);
            overflow: hidden;
            font-family: 'Segoe UI', Tahoma, sans-serif;
        }
        .modal-header-custom {
            background: linear-gradient(135deg, #1b5e20 0%, #2e7d32 100%);
            color: #ffffff;
            padding: 13px 18px;
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .modal-header-custom h3 {
            margin: 0;
            font-size: 15px;
            font-weight: 600;
        }
        .modal-body-custom {
            padding: 18px 22px;
        }
        .form-row {
            display: flex;
            align-items: center;
            gap: 12px;
            margin-bottom: 12px;
        }
        .form-row label {
            width: 140px;
            min-width: 140px;
            text-align: right;
            font-size: 13px;
            font-weight: 600;
            color: #334155;
        }
        .form-row .form-field {
            flex: 1;
            display: flex;
            align-items: center;
            gap: 8px;
        }
        .form-control {
            width: 100%;
            height: 36px;
            padding: 6px 10px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            background: #ffffff;
            color: #1e293b;
            font-family: 'Segoe UI', Tahoma, sans-serif;
            font-size: 13px;
            outline: none;
        }
        .form-control:focus {
            border-color: #2e7d32;
            box-shadow: 0 0 0 2px rgba(46, 125, 50, 0.18);
        }
        .color-picker-input {
            width: 44px;
            height: 36px;
            padding: 2px;
            border: 1px solid #cbd5e1;
            border-radius: 6px;
            cursor: pointer;
            background: #ffffff;
        }
        .modal-footer-custom {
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
            .mod-temp-wrapper { padding: 0 8px; margin-top: 10px; }
            .mod-card { padding: 12px; }
            .mod-header h1 { font-size: 17px; }
            .form-row { flex-direction: column; align-items: stretch; gap: 4px; }
            .form-row label { width: 100%; text-align: left; }
        }
    </style>
    <script type="text/javascript">
        function sincronizarColor(picker, hexInputId) {
            var txt = document.getElementById(hexInputId);
            if (txt) {
                txt.value = picker.value.toUpperCase();
            }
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
                    <h1>Catálogos de Control de Temperatura</h1>
                    <p>Administración de refrigeradores, horarios de toma y rangos de color</p>
                </div>
                <asp:HyperLink ID="hlIrCaptura" runat="server" NavigateUrl="~/ControlTemperatura.aspx" CssClass="btn-ir-captura">
                    Ir a Captura y Reporte PDF
                </asp:HyperLink>
            </div>

            <div class="mod-info">
                <strong>Nota:</strong> Para proteger el histórico de temperaturas, los refrigeradores y horarios no se eliminan físicamente; solo se desactivan (<strong>Activo = Desmarcado</strong>). Los horarios inactivos dejan de mostrarse en la captura diaria, pero se conservan en los reportes históricos.
            </div>

            <asp:UpdatePanel ID="upCatalogos" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <asp:Label ID="lblMensaje" runat="server" Visible="false"></asp:Label>

                    <%-- PESTAÑAS --%>
                    <div class="tabs-bar">
                        <asp:Button ID="btnTabRef" runat="server" Text="Refrigeradores" CssClass="tab-btn active" OnClick="btnTabRef_Click" CausesValidation="False" />
                        <asp:Button ID="btnTabHor" runat="server" Text="Horarios de Toma" CssClass="tab-btn" OnClick="btnTabHor_Click" CausesValidation="False" />
                        <asp:Button ID="btnTabRan" runat="server" Text="Rangos y Colores" CssClass="tab-btn" OnClick="btnTabRan_Click" CausesValidation="False" />
                    </div>

                    <%-- =====================================================
                         PESTAÑA 1: REFRIGERADORES
                         ===================================================== --%>
                    <asp:Panel ID="pnlTabRef" runat="server" Visible="true">
                        <div class="toolbar-tab">
                            <h2>Catálogo de Refrigeradores</h2>
                            <asp:Button ID="btnNuevoRef" runat="server" Text="+ Nuevo Refrigerador" CssClass="btn-mod btn-primary" OnClick="btnNuevoRef_Click" CausesValidation="False" />
                        </div>
                        <div class="grid-wrapper">
                            <asp:GridView ID="gvRefrigeradores" runat="server" AutoGenerateColumns="False" CssClass="modern-grid"
                                DataKeyNames="idRefrigerador" GridLines="None" EmptyDataText="No hay refrigeradores registrados."
                                OnRowCommand="gvRefrigeradores_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Editar" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtnEditRef" runat="server" CommandName="EditarRef" CommandArgument='<%# Eval("idRefrigerador") %>'
                                                CssClass="btn-icon-edit" ToolTip="Editar refrigerador" CausesValidation="False">
                                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                                    <path d="M12 20h9"></path>
                                                    <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"></path>
                                                </svg>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Numero" HeaderText="N° Refrigerador" ItemStyle-Width="140px" />
                                    <asp:BoundField DataField="Nombre" HeaderText="Nombre / Descripción" />
                                    <asp:BoundField DataField="Ubicacion" HeaderText="Ubicación" />
                                    <asp:TemplateField HeaderText="Activo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="90px">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("Activo")) ? "badge-activo badge-si" : "badge-activo badge-no" %>'>
                                                <%# Convert.ToBoolean(Eval("Activo")) ? "Sí" : "No" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <%-- =====================================================
                         PESTAÑA 2: HORARIOS DE TOMA
                         ===================================================== --%>
                    <asp:Panel ID="pnlTabHor" runat="server" Visible="false">
                        <div class="toolbar-tab">
                            <h2>Catálogo de Horarios de Toma</h2>
                            <asp:Button ID="btnNuevoHor" runat="server" Text="+ Nuevo Horario" CssClass="btn-mod btn-primary" OnClick="btnNuevoHor_Click" CausesValidation="False" />
                        </div>
                        <div class="grid-wrapper">
                            <asp:GridView ID="gvHorarios" runat="server" AutoGenerateColumns="False" CssClass="modern-grid"
                                DataKeyNames="idHorario" GridLines="None" EmptyDataText="No hay horarios registrados."
                                OnRowCommand="gvHorarios_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Editar" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtnEditHor" runat="server" CommandName="EditarHor" CommandArgument='<%# Eval("idHorario") %>'
                                                CssClass="btn-icon-edit" ToolTip="Editar horario" CausesValidation="False">
                                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                                    <path d="M12 20h9"></path>
                                                    <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"></path>
                                                </svg>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Etiqueta" HeaderText="Horario" />
                                    <asp:BoundField DataField="Orden" HeaderText="Orden" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="110px" />
                                    <asp:TemplateField HeaderText="Activo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="90px">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("Activo")) ? "badge-activo badge-si" : "badge-activo badge-no" %>'>
                                                <%# Convert.ToBoolean(Eval("Activo")) ? "Sí" : "No" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <%-- =====================================================
                         PESTAÑA 3: RANGOS Y COLORES
                         ===================================================== --%>
                    <asp:Panel ID="pnlTabRan" runat="server" Visible="false">
                        <div class="toolbar-tab">
                            <h2>Rangos de Temperatura y Semaforización</h2>
                            <asp:Button ID="btnNuevoRan" runat="server" Text="+ Nuevo Rango" CssClass="btn-mod btn-primary" OnClick="btnNuevoRan_Click" CausesValidation="False" />
                        </div>
                        <div class="grid-wrapper">
                            <asp:GridView ID="gvRangos" runat="server" AutoGenerateColumns="False" CssClass="modern-grid"
                                DataKeyNames="idRango" GridLines="None" EmptyDataText="No hay rangos registrados."
                                OnRowCommand="gvRangos_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="Editar" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="70px">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbtnEditRan" runat="server" CommandName="EditarRan" CommandArgument='<%# Eval("idRango") %>'
                                                CssClass="btn-icon-edit" ToolTip="Editar rango" CausesValidation="False">
                                                <svg viewBox="0 0 24 24" width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                                                    <path d="M12 20h9"></path>
                                                    <path d="M16.5 3.5a2.121 2.121 0 0 1 3 3L7 19l-4 1 1-4L16.5 3.5z"></path>
                                                </svg>
                                            </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                                    <asp:BoundField DataField="TempMin" HeaderText="Temp. Mín (°C)" DataFormatString="{0:0.00}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right" ItemStyle-Width="115px" />
                                    <asp:BoundField DataField="TempMax" HeaderText="Temp. Máx (°C)" DataFormatString="{0:0.00}" HeaderStyle-CssClass="text-right" ItemStyle-CssClass="text-right" ItemStyle-Width="115px" />
                                    <asp:TemplateField HeaderText="Color Fondo" ItemStyle-Width="115px">
                                        <ItemTemplate>
                                            <span class="color-swatch" style='<%# "background-color:" + Eval("ColorFondo") + ";" %>'></span>
                                            <%# Eval("ColorFondo") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Color Texto" ItemStyle-Width="115px">
                                        <ItemTemplate>
                                            <span class="color-swatch" style='<%# "background-color:" + Eval("ColorTexto") + ";" %>'></span>
                                            <%# Eval("ColorTexto") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vista Previa" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="115px">
                                        <ItemTemplate>
                                            <span class="color-preview" style='<%# "background-color:" + Eval("ColorFondo") + "; color:" + Eval("ColorTexto") + ";" %>'>
                                                4.5 °C
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="Orden" HeaderText="Orden" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="75px" />
                                    <asp:TemplateField HeaderText="Activo" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center" ItemStyle-Width="75px">
                                        <ItemTemplate>
                                            <span class='<%# Convert.ToBoolean(Eval("Activo")) ? "badge-activo badge-si" : "badge-activo badge-no" %>'>
                                                <%# Convert.ToBoolean(Eval("Activo")) ? "Sí" : "No" %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </asp:Panel>

                    <%-- =====================================================
                         MODAL 1: REFRIGERADOR
                         ===================================================== --%>
                    <asp:Panel ID="pnlModalRef" runat="server" Visible="false" CssClass="modal-backdrop-custom">
                        <div class="modal-dialog-custom">
                            <div class="modal-header-custom">
                                <h3><asp:Label ID="lblTituloModalRef" runat="server" Text="Datos del Refrigerador"></asp:Label></h3>
                            </div>
                            <div class="modal-body-custom">
                                <asp:HiddenField ID="hfIdRef" runat="server" Value="0" />
                                <asp:Label ID="lblErrRef" runat="server" Visible="false" CssClass="status-msg status-err"></asp:Label>

                                <div class="form-row">
                                    <label>N° Refrigerador:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRefNumero" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Nombre:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRefNombre" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Ubicación:</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRefUbicacion" runat="server" CssClass="form-control" MaxLength="150"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Activo:</label>
                                    <div class="form-field">
                                        <asp:CheckBox ID="chkRefActivo" runat="server" Checked="true" />
                                    </div>
                                </div>

                                <div class="modal-footer-custom">
                                    <asp:Button ID="btnCancelarRef" runat="server" Text="Cancelar" CssClass="btn-mod btn-sec" OnClick="btnCancelarModal_Click" CausesValidation="False" />
                                    <asp:Button ID="btnGuardarRef" runat="server" Text="Guardar" CssClass="btn-mod btn-primary" OnClick="btnGuardarRef_Click" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <%-- =====================================================
                         MODAL 2: HORARIO
                         ===================================================== --%>
                    <asp:Panel ID="pnlModalHor" runat="server" Visible="false" CssClass="modal-backdrop-custom">
                        <div class="modal-dialog-custom">
                            <div class="modal-header-custom">
                                <h3><asp:Label ID="lblTituloModalHor" runat="server" Text="Horario de Toma"></asp:Label></h3>
                            </div>
                            <div class="modal-body-custom">
                                <asp:HiddenField ID="hfIdHor" runat="server" Value="0" />
                                <asp:Label ID="lblErrHor" runat="server" Visible="false" CssClass="status-msg status-err"></asp:Label>

                                <div class="form-row">
                                    <label>Horario:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtHorEtiqueta" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Orden:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtHorOrden" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Activo:</label>
                                    <div class="form-field">
                                        <asp:CheckBox ID="chkHorActivo" runat="server" Checked="true" />
                                    </div>
                                </div>

                                <div class="modal-footer-custom">
                                    <asp:Button ID="btnCancelarHor" runat="server" Text="Cancelar" CssClass="btn-mod btn-sec" OnClick="btnCancelarModal_Click" CausesValidation="False" />
                                    <asp:Button ID="btnGuardarHor" runat="server" Text="Guardar" CssClass="btn-mod btn-primary" OnClick="btnGuardarHor_Click" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <%-- =====================================================
                         MODAL 3: RANGO Y COLORES
                         ===================================================== --%>
                    <asp:Panel ID="pnlModalRan" runat="server" Visible="false" CssClass="modal-backdrop-custom">
                        <div class="modal-dialog-custom">
                            <div class="modal-header-custom">
                                <h3><asp:Label ID="lblTituloModalRan" runat="server" Text="Rango de Temperatura"></asp:Label></h3>
                            </div>
                            <div class="modal-body-custom">
                                <asp:HiddenField ID="hfIdRan" runat="server" Value="0" />
                                <asp:Label ID="lblErrRan" runat="server" Visible="false" CssClass="status-msg status-err"></asp:Label>

                                <div class="form-row">
                                    <label>Descripción:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanDesc" runat="server" CssClass="form-control" MaxLength="80"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Temp. Mín (°C):*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanMin" runat="server" CssClass="form-control" MaxLength="7"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Temp. Máx (°C):*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanMax" runat="server" CssClass="form-control" MaxLength="7"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Color Fondo:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanColorFondoPicker" runat="server" CssClass="color-picker-input"></asp:TextBox>
                                        <asp:TextBox ID="txtRanColorFondo" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Color Texto:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanColorTextoPicker" runat="server" CssClass="color-picker-input"></asp:TextBox>
                                        <asp:TextBox ID="txtRanColorTexto" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Orden:*</label>
                                    <div class="form-field">
                                        <asp:TextBox ID="txtRanOrden" runat="server" CssClass="form-control" MaxLength="2"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="form-row">
                                    <label>Activo:</label>
                                    <div class="form-field">
                                        <asp:CheckBox ID="chkRanActivo" runat="server" Checked="true" />
                                    </div>
                                </div>

                                <div class="modal-footer-custom">
                                    <asp:Button ID="btnCancelarRan" runat="server" Text="Cancelar" CssClass="btn-mod btn-sec" OnClick="btnCancelarModal_Click" CausesValidation="False" />
                                    <asp:Button ID="btnGuardarRan" runat="server" Text="Guardar" CssClass="btn-mod btn-primary" OnClick="btnGuardarRan_Click" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

    <%-- LOADING MODAL (AJAX UPDATEPROGRESS) --%>
    <asp:UpdateProgress ID="upProgressCat" runat="server" AssociatedUpdatePanelID="upCatalogos" DisplayAfter="100">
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