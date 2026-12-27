<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="represulexas.aspx.cs" Inherits="represulexas" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    

    <div align="center" >
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="870px">
        <LocalReport ReportPath="informes\consulta\represulexas.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_antecedentesmedicos" 
                    Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>   
    <div id="datos">
     
        <asp:SqlDataSource ID="datos_antecedentesmedicos" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT n.Expediente, NFecha, Convert(varchar,TFecha,103) as TFecha, sintomas, inhaloterapia, notas_de_la_exploracion, peso, talla, diastolica, sistolica, temperatura, diagnostico, tratamiento, solicitud_de_laboratorio, solicitud_de_gabinete, solicitud_de_otros, resultado_de_examenes, Peso_Talla, PCefalico, Tension_Arterial,d.Nombre FROM dbo.Notas_Evolucion n
                            join datos_generales d on n.Expediente=d.Expediente
                             Where n.Expediente=@Expediente order by NFecha desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div> 
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>

    
</asp:Content>



