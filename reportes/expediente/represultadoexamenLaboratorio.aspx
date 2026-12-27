<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="represultadoexamenLaboratorios.aspx.cs" Inherits="represultadoexamenLaboratorios" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    
    <div align="center" >
     
        <table style="width: 100%;">
            <tr>
                <td valign="top">
                     <asp:Label ID="Label1" runat="server" Text="Fecha de Examen"> </asp:Label>    
                     <br />
                     <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
                         DataSourceID="DSFecha" DataTextField="FechaCaptura" 
                         DataValueField="FechaCaptura" 
                         onselectedindexchanged="ListBox1_SelectedIndexChanged"></asp:ListBox>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Reporte de Examenes de Laboratorios" 
                               Font-Size="Large"></asp:Label>
                           <br />
                           <asp:SqlDataSource ID="DSFecha" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
                               
                        SelectCommand="SELECT CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura FROM Vista_Resultados_ExamenesLaboratorios AS V WHERE (Expediente = @Expediente) ORDER BY FechaCaptura">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
            </SelectParameters>
        </asp:SqlDataSource>
                           <asp:Label ID="lblFecha" runat="server" Text="Fecha de Examen: "></asp:Label>
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="950px">
        <LocalReport ReportPath="informes\expediente\represultadoexamenLaboratorio.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_resultadoexa" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    
         <asp:SqlDataSource ID="datos_resultadoexa" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
          
                               SelectCommand="SELECT Expediente, Nombre, Exp, Bhemoglobina, Bhemoglobina1, Bleucositos, Bleucositos1, Beoscinofilos, Beoscinofilos1, Bneutros, Bneutros1, Botras_alteraciones, Botras_alteraciones1, Cno_tiene, Cascaris, Ctricocefalos, Camibas, Cguiardia, Cuncinaria, Cotros, Cotros1, Enormal, Einfeccion, Eeritrocituria, Ealbuminaria, Eotro, Eotro1, CitologiaNasal, Lige, Lige1, Liga, Liga1, Ligm, Ligm1, Ligg, Ligg1, Lsubtipos, Lnotas_igg, Rnegativas, Rpositivas, Rotros, Lotros_estudios, Lotros_estudios1, FechaCaptura, CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura1 FROM Vista_Resultados_ExamenesLaboratorios AS V WHERE (FechaCaptura = @FechaCaptura) AND (Expediente = @Expediente)">
        <SelectParameters>
            
            <asp:QueryStringParameter Name="FechaCaptura" QueryStringField="FechaCaptura" />
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
        </SelectParameters>
    </asp:SqlDataSource>
         <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
                </td>
                
            </tr>
          
        </table>
        

    </div>
   

 

</asp:Content>



