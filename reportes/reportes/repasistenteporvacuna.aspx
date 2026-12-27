<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repasistenteporvacuna.aspx.cs" Inherits="repasistenteporvacuna" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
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
       <asp:Label ID="Label2" runat="server" Text="Tipo de frasco:" Width="140px"></asp:Label>
        <asp:DropDownList ID="ddldosis" runat="server">               
        </asp:DropDownList>
        <asp:Label ID="Label16" runat="server" Text="Del:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtfinicio" runat="server" CssClass="textos" Width="100px" Height="30px"></asp:TextBox>
        <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtfinicio" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
        </cc1:MaskedEditExtender> 
        <asp:Label ID="Label1" runat="server" Text="Al:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtffinal" runat="server" CssClass="textos" Width="100px" Height="30px"></asp:TextBox>
        <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtffinal" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
        </cc1:MaskedEditExtender> 
        <asp:Button ID="btngenerar" runat="server" Text="Generar reporte" 
            CssClass="boton" onclick="btngenerar_Click" ></asp:Button>
        <%--<asp:Button ID="btnregresar" runat="server" Text="Regresar" CssClass="boton" 
            onclick="btnregresar_Click" ></asp:Button>--%>
        <div>
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad por frascos de vacuna: " Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
        </div>
        <asp:Panel ID="Panel1" runat="server">
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
                    Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
                    
                    Height="650px" Width="800px">
                <LocalReport ReportPath="informes\reportes\repporvacuna.rdlc">            
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet1" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </asp:Panel>        
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            
            
            SelectCommand="SELECT [Vacuna], [TFecha], [Nombre], [tFnac], [Direccion], [Telefono] FROM [Vista_Por_Frasco_Vacuna] WHERE (([TFecha] &gt;= Convert(date,@TFechai,103)) AND ([TFecha] &lt;= Convert(date,@TFechaf,103)))">
            <SelectParameters>
                <asp:ControlParameter ControlID="txtfinicio" Name="TFechai" 
                    PropertyName="Text" />
                <asp:ControlParameter ControlID="txtffinal" Name="TFechaf" 
                    PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
</asp:Content>



