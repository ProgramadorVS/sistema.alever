<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="represultadoexamenGabinete.aspx.cs" Inherits="represultadoexamenGabinete" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <table style="width: 100%;">
        <tr>
            <td valign="top">
                  <asp:Label ID="Label1" runat="server" Text="Fecha de Examen"> </asp:Label>    
                     <br />
                     <asp:ListBox ID="ListBox1" runat="server" AutoPostBack="True" 
                         DataSourceID="DSFecha" DataTextField="FechaCaptura" 
                         DataValueField="FechaCaptura" 
                      onselectedindexchanged="ListBox1_SelectedIndexChanged"  ></asp:ListBox>
            </td>
               <td>



                <div align="center" >
                  <asp:Label ID="Label2" runat="server" Text="Reporte de Examenes de Gabinete" 
                               Font-Size="Large"></asp:Label>
                                   <br />
                                   <asp:Label ID="lblFecha" runat="server" Text="Fecha de Examen: "></asp:Label>
                           <br />
                           <asp:SqlDataSource ID="DSFecha" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT  Convert(varchar,FechaCaptura,103) as FechaCaptura FROM Vista_Resultados_ExamenesLaboratorios AS V WHERE (Expediente = @Expediente) ORDER BY FechaCaptura">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
            </SelectParameters>
        </asp:SqlDataSource>

    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="950px">
        <LocalReport ReportPath="informes\expediente\represultadoexamenGabinete.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_resultadoexa" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    
        
    </div>
    <asp:SqlDataSource ID="datos_resultadoexa" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        
                       SelectCommand="SELECT Expediente, Nombre, Exp, Lanormal, Laadenoiditis, Laobstructiva, Lano_obstrutiva, Sno_tiene, Scmto_de_cornetes, Ssenos_velados, Squiste, Spolipos, Sdesviacion_septal, Sotros, Sotros1, Tnormal, Tsobredistencion, Tbronquitis, Tneumonia, Tcuerpo_extraño, Tderrame, Tatelectasia, Tcardiomegalia, Tpulmonar, Gotros_estudios, Gotros_estudios1, saturacion_02, saturacion_CO, P_fvc, P_fve1, P_fv3, P_fef50, P_fv1_fvc, Po_fvc, Po_fve1, Po_fv3, Po_fef50, Po_fv1_fvc, feno, FechaCaptura FROM Vista_Resultados_ExamenesGabinetes WHERE (Expediente = @Expediente) AND (FechaCaptura = @FechaCaptura)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" />
            <asp:QueryStringParameter DefaultValue="" Name="FechaCaptura" 
                QueryStringField="FechaCaptura" />
        </SelectParameters>
    </asp:SqlDataSource>
            </td>
        </tr>
      
       
    </table>
  
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>

    <div id=datos>
        
    </div>

</asp:Content>



