<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="represultadoexamen.aspx.cs" Inherits="represultadoexamen" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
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
         
        Height="650px" Width="950px">
        <LocalReport ReportPath="informes\expediente\represultadoexamen.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_resultadoexa" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    <asp:SqlDataSource ID="datos_resultadoexa" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT Expediente, Nombre, Exp, Bhemoglobina, Bhemoglobina1, Bleucositos, Bleucositos1, Beoscinofilos, Beoscinofilos1, Bneutros, Bneutros1, Botras_alteraciones, Botras_alteraciones1, Cno_tiene, Cascaris, Ctricocefalos, Camibas, Cguiardia, Cuncinaria, Cotros, Cotros1, Enormal, Einfeccion, Eeritrocituria, Ealbuminaria, Eotro, Eotro1, CitologiaNasal, Lige, Lige1, Liga, Liga1, Ligm, Ligm1, Ligg, Ligg1, Lsubtipos, Lnotas_igg, Rnegativas, Rpositivas, Rotros, Lotros_estudios, Lotros_estudios1, Lanormal, Laadenoiditis, Laobstructiva, Lano_obstrutiva, Sno_tiene, Scmto_de_cornetes, Ssenos_velados, Squiste, Spolipos, Sdesviacion_septal, Sotros, Sotros1, Tnormal, Tsobredistencion, Tbronquitis, Tneumonia, Tcuerpo_extraño, Tderrame, Tatelectasia, Tcardiomegalia, Tpulmonar, Gotros_estudios, Gotros_estudios1, saturacion_02, saturacion_CO, P_fvc, P_fve1, P_fv3, P_fef50, P_fv1_fvc, Po_fvc, Po_fve1, Po_fv3, Po_fef50, Po_fv1_fvc, feno FROM dbo.Vista_Resultados_Examenes
                        Where Expediente=@Expediente">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
        </SelectParameters>
    </asp:SqlDataSource>
        
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>

    <div id=datos>
        
    </div>

</asp:Content>



