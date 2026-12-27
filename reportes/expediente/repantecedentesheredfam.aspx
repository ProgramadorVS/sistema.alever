<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repantecedentesheredfam.aspx.cs" Inherits="repantecedentesheredfam" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%@ Register assembly="Microsoft.ReportViewer.WebForms" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <div align="center" >
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         Height="650px" 
            Width="870px" BackColor="Silver">
        <LocalReport ReportPath="informes\expediente\repantecedentesheredfam.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_hf" Name="dtantecedenteshf" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>
    <asp:SqlDataSource ID="datos_hf" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Vista_Antecedentes_Heredofamiliares] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    </div>
</asp:Content>

