<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repsintomaspricipales.aspx.cs" Inherits="repsintomaspricipales" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <div align="center" >
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)"         
         
        Height="650px" Width="850px">        
        <LocalReport ReportPath="informes\expediente\repsintomaspricipales.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_sintomas" Name="dssientimasprici" />
                <rsweb:ReportDataSource DataSourceId="datos_sintomas" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
    <asp:SqlDataSource ID="datos_sintomas" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
        SelectCommand="SELECT * FROM [Vista_Sintoma_Principales] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    </div>
</asp:Content>

