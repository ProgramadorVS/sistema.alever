<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repfichaingreso.aspx.cs" Inherits="repfichaingreso" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
   
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
    <div align="center">
    <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
        Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
         
        Height="650px" Width="820px">
        <LocalReport ReportPath="informes\expediente\repficheingreso.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_vfichaingreso" Name="DataSet1" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
    <div id="datos">
        <asp:SqlDataSource ID="datos_vfichaingreso" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Expediente], [Nombre], [tSexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [telfonopersona], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono] FROM [Vista_Ficha_Ingreso] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
        
</asp:Content>

