<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaingreso.master" AutoEventWireup="true" CodeFile="reparchivomuertoing.aspx.cs" Inherits="reparchivomuertoing" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <script language="JavaScript" type="text/jscript">
        function calendarShown(sender, args) {
            sender._popupBehavior._element.style.zIndex = 10005;
        }
    </script>
    <script type="text/javascript">
        function hacerScrollHorizontal() {
            var PanelEncabezado = document.getElementById("Panel1");
            Panelinmovilscroll.top = Panelscroll.top;
            //var PanelScroll = document.getElementById("PanelScroll");
            //PanelEncabezado.scrollLeft = PanelScroll.scrollLeft;
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function CallPrint(strid) {
            var f = new Date();
            var folio = '';
            var nombre = '';
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=750,height=500,status=0');
            WinPrint.document.write('<html><head><title></title>');
            WinPrint.document.write('</head><body onLoad="self.print();self.close();">');
            WinPrint.document.write('<img src=images/logoclinica.png height="75" width="73" style="position: absolute; left:182px; top:4px;">');
            WinPrint.document.write('<div style="position: absolute; left:32px; top:4px; font-size:0.08em;">');
            WinPrint.document.write('' + prtContent.innerHTML + '');
            WinPrint.document.write('</div>');
            WinPrint.document.write('</body></html>');
            WinPrint.document.close();
            WinPrint.focus();
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function abrir() {
            var url = 'repcomposicion.aspx?exp=' + Session("exp").toString() + '&vac=' + Session("vac").toString();
            window.open(url, 'Composición de la Vacuna', 'width=800,height=600,left=50,top=50');
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div align="center" >
        <div style="display:none">
        <h3>Rango de fecha</h3>
        <asp:Label ID="Label16" runat="server" Text="Del:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtfinicio" runat="server" CssClass="textos" Width="100px" 
            Height="30px"></asp:TextBox>
        <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtfinicio" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
        </cc1:MaskedEditExtender> 
        
        <%--<cc1:CalendarExtender ID="CalendarExtender11" runat="server" 
            DaysModeTitleFormat="MMMM,yyyy" Format="dd/MM/yyyy"
            TodaysDateFormat="dd/MM/yyyy"
            Enabled="True" TargetControlID="txtfinicio" CssClass="cal_Theme1">
        </cc1:CalendarExtender>--%>
        <asp:Label ID="Label1" runat="server" Text="Al:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtffinal" runat="server" CssClass="textos" Width="100px" 
            Height="30px"></asp:TextBox>
        <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtffinal" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
        </cc1:MaskedEditExtender>
        <%--<cc1:CalendarExtender ID="CalendarExtender1" runat="server" 
            DaysModeTitleFormat="MMMM,yyyy" Format="dd/MM/yyyy"
            TodaysDateFormat="dd/MM/yyyy"
            Enabled="True" TargetControlID="txtffinal" CssClass="cal_Theme1">
        </cc1:CalendarExtender><br />--%>
        <asp:Button ID="btngenerar" runat="server" Text="Generar reporte" 
            CssClass="boton" onclick="btngenerar_Click" ></asp:Button>
        <%--<asp:Button ID="btnregresar" runat="server" Text="Regresar" CssClass="boton" 
            onclick="btnregresar_Click" ></asp:Button>--%>
        </div>
        <div>
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad consulta: " Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
        </div>
        <asp:Panel ID="Panel1" runat="server">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
                    Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
                    
                    Height="650px" Width="900px">
                <LocalReport ReportPath="informes\reportes\reparchivomuerto.rdlc">            
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet1" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </asp:Panel>        
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Expediente], [Nombre], Convert(varchar,[Fecha],103) as Fecha FROM [Vista_Archivo_Muerto] order by Nombre">
        </asp:SqlDataSource>
    </div>    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
    
</asp:Content>



