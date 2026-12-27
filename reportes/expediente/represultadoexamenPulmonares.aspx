<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="represultadoexamenPulmonares.aspx.cs" Inherits="represultadoexamenPulmonares" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    
    <div align="center" >
   
        
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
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
                        <asp:Label ID="Label2" runat="server" Text="Pruebas de Funcionamiento Pulmonar" 
                               Font-Size="Large"></asp:Label>
                           <br />
                           <asp:SqlDataSource ID="DSFecha" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
                               
                            SelectCommand="SELECT CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura FROM Vista_Resultados_Examenes AS V WHERE (Expediente = @Expediente) ORDER BY FechaCaptura">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
            </SelectParameters>
        </asp:SqlDataSource>
                           <asp:Label ID="lblFecha" runat="server" Text="Fecha de Examen: "></asp:Label>


                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="950px">
        <LocalReport ReportPath="informes\expediente\represultadoexamenPulmonares.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_resultadoexa" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    <asp:SqlDataSource ID="datos_resultadoexa" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        
                            
                            SelectCommand="SELECT Expediente, Nombre, Exp, saturacion_02, saturacion_CO, P_fvc, P_fve1, P_fv3, P_fef50, P_fv1_fvc, Po_fvc, Po_fve1, Po_fv3, Po_fef50, Po_fv1_fvc, feno, P_fvcporcen AS Bhemoglobina, P_fve1porcen AS Bhemoglobina1, P_fv3porcen AS Bleucositos, P_fef50porcen AS Beoscinofilos, Po_fvcporcen AS Lige1, Po_fve1porcen AS Liga, Po_fv3porcen AS Liga1, Po_fef50porcen AS Ligg, Po_fv1_fvcporcen, ResulNormalAnormal, ResulObstruccion, ResulRestriccion, P_fv1_fvcporcen, FechaCaptura FROM Vista_Resultados_Examenes WHERE (Expediente = @Expediente) AND (FechaCaptura = @FechaCaptura)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
            <asp:QueryStringParameter Name="FechaCaptura" QueryStringField="FechaCaptura" />
        </SelectParameters>
    </asp:SqlDataSource>
            </td>
            
        </tr>
      
        
    </table>

</asp:Content>



