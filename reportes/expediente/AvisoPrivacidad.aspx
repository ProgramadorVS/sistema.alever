<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="AvisoPrivacidad.aspx.cs" Inherits="AvisoPrivacidad" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
    
     
    <div align="center"><br />
       <asp:Label ID="lblPaciente" runat="server" Text="Paciente:"  CssClass="labels"></asp:Label>&nbsp;&nbsp;&nbsp;
             <asp:Button ID="BtnAviso" runat="server" Text="Aviso de Privacidad" 
            onclick="BtnAviso_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Button ID="BtnConsenti"
            runat="server" Text="Consentimiento" onclick="BtnConsenti_Click" />
    <br />
     <br />
      
             <br />
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="800px" Width="730px" BackColor="White"  >

        <LocalReport ReportPath="informes\expediente\AvisoPrivacidad2.rdlc" 
            EnableExternalImages="True">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_firma" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
    <div id="datos">
        <asp:SqlDataSource ID="datos_firma" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Expediente], [Nombre],  [Padre], [Madre], Responsable,CONVERT(VARCHAR(10), FechaFirma, 103) FechaFirma FROM [V_InformacionFirmaAvisos] WHERE (Borrado=0 AND [Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="Expediente" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
        
</asp:Content>

