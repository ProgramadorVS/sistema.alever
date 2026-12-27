<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="replistatipopaciente.aspx.cs" Inherits="replistatipopaciente" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    
    <div align="center" >
        <h3>Rango de fecha</h3>
        <asp:Label ID="Label2" runat="server" Text="Tipo de paciente:" Width="140px" Height="30px"></asp:Label>
        <asp:DropDownList ID="ddltipopaciente" runat="server" >                        
        </asp:DropDownList>
        
        <asp:Label ID="Label16" runat="server" Text="Del:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtfinicio" runat="server" CssClass="textos" Width="100px" Height="30px"></asp:TextBox>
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
        <asp:TextBox ID="txtffinal" runat="server" CssClass="textos" Width="100px" Height="30px"></asp:TextBox>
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
        <div >
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad de Pacientes: " 
                Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
        </div>
        <asp:Panel ID="Panel1" runat="server">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
                    Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
                    
                    Height="650px" Width="800px">
                <LocalReport ReportPath="informes\reportes\replistatipopacientes.rdlc">            
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet1" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </asp:Panel>        
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT * FROM [Vista_Pacienes] WHERE (([tFing] &gt;= Convert(date,@tFing,103)) AND ([tFing] &lt;= Convert(date,@tFing2,103)))">
            <SelectParameters>
                <asp:ControlParameter ControlID="txtfinicio" Name="tFing" 
                    PropertyName="Text" DbType="String" />
                <asp:ControlParameter ControlID="txtffinal" Name="tFing2" 
                    PropertyName="Text" DbType="String" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Empresa] FROM [Tipo_paciente] group by Empresa">
        </asp:SqlDataSource>
    </div>
</asp:Content>



