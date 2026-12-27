<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repantecedentespatologicos.aspx.cs" Inherits="repantecedentespatologicos" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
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
        <LocalReport ReportPath="informes\expediente\repantecedentespatologicos.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_antecedentespato" Name="DataSet1" />
                
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>

    <div id=datos>
        <asp:SqlDataSource ID="datos_antecedentespato" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT * FROM [Vista_Antecedestes_Patologicos] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        
    </div>
</asp:Content>



