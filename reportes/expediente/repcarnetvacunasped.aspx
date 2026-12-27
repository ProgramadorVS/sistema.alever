<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repcarnetvacunasped.aspx.cs" Inherits="repcarnetvacunasped" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <br />    
    
    <div align="center" >
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="950px">
        <LocalReport ReportPath="informes\expediente\repcarnetvacunaspediatricas.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
       
    </div>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT [Nombre]
      ,[IdVacuna]
      ,[Expediente]
      ,[Tipo]
      ,[Estatus]
      ,[Alever]
      ,Convert(varchar,[Fecha],103) as Fecha
      ,[Edad]
      ,[Descripcion]
      ,[NombreVacuna]
      ,[DescripcionVacuna] FROM [Vista_Carnet_Vacunacion_Pediatrica] WHERE ([Expediente] = @Expediente) order by Tipo desc">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
</asp:Content>




