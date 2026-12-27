<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repcarnetvacunasii.aspx.cs" Inherits="repcarnetvacunasii" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%>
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
        <LocalReport ReportPath="informes\expediente\repcarnetvacunasii.rdlc">
            <DataSources>
                <rsweb:ReportDataSource DataSourceId="datos_BCG" Name="dsvBDG" />
                <rsweb:ReportDataSource DataSourceId="datos_PDT" Name="dsvDPT" />
                <rsweb:ReportDataSource DataSourceId="datos_HIPDT" Name="dsvHI_DPT" />
                <rsweb:ReportDataSource DataSourceId="datos_HITB" Name="dsvHI_TB" />
                <rsweb:ReportDataSource DataSourceId="datos_Hepatitis" Name="dsvHTA" />
                <rsweb:ReportDataSource DataSourceId="dato_htb" Name="dsvHTB" />
                <rsweb:ReportDataSource DataSourceId="dato_influenza" Name="dsvInfluenzad" />
                <rsweb:ReportDataSource DataSourceId="datos_Meninjitis" Name="dsvMeningitis" />
                <rsweb:ReportDataSource DataSourceId="datos_Neumococ" Name="dsvNeumococod" />
                <rsweb:ReportDataSource DataSourceId="datos_Otras" Name="dsvOtras_Vacunasd" />
                <rsweb:ReportDataSource DataSourceId="dato_paperas" Name="dsvPaperas" />
                <rsweb:ReportDataSource DataSourceId="datos_Papiloma" Name="dsvPapiloma" />
                <rsweb:ReportDataSource DataSourceId="datos_Polio" Name="dsvPolio" />
                <rsweb:ReportDataSource DataSourceId="dato_pdt" Name="dsvPPD" />
                <rsweb:ReportDataSource DataSourceId="datos_Rotavirus" Name="dsvRotavirus" />
                <rsweb:ReportDataSource DataSourceId="dato_rubeola" Name="dsvRubeola" />
                <rsweb:ReportDataSource DataSourceId="dato_Sarampion" Name="dsvSarampion" />
                <rsweb:ReportDataSource DataSourceId="datos_TesoideTetanico" Name="dsvToxoide_Tetanicod" />
                <rsweb:ReportDataSource DataSourceId="datos_generales" Name="dsvDatos" />
                <rsweb:ReportDataSource DataSourceId="datos_SRP" Name="DataSet1" />
                <rsweb:ReportDataSource DataSourceId="datos_denge" Name="dsvDenge" />
                <rsweb:ReportDataSource DataSourceId="dato_varicela" Name="dsvVaricela" />
            </DataSources>
        </LocalReport>
    </rsweb:ReportViewer>    
        <asp:SqlDataSource ID="dato_varicela" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT V10 as Fecha,Edad1 as Edad FROM [Varicela] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_Sarampion" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [Sarampion] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_rubeola" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [Rubeola] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_pdt" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [DPT] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_paperas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [Paperas] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_influenza" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [Influenzad] WHERE ([expediente] = @expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_htb" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT * FROM [Hepatitis_Tipo_B] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>

    <div id="datos">
        <asp:SqlDataSource ID="datos_fichaingreso" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Expediente], [Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing] FROM [Datos_generales] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>       
    </div>

    <asp:SqlDataSource ID="datos_Polio" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Polio] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_PDT" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [DPT] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_BCG" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [BCG] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_HIPDT" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Haemophilus_Influenza_DPT] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_HITB" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Haemophilus_Influenzae_Tipo_B] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Neumococ" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Neumococod] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Meninjitis" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Meningitis] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Papiloma" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Papiloma] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Rotavirus" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Rotavirus] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Hepatitis" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Hepatitis_Tipo_A] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_TesoideTetanico" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Toxoide_Tetanicod] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_Otras" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Otras_Vacunasd] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_generales" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        
        SelectCommand="SELECT * FROM [Vista_Ficha_Ingreso] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="datos_SRP" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        
        
        
        SelectCommand="SELECT * FROM [Sarampion_Ruebola_Paperas] WHERE ([Expediente] = @Expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="datos_denge" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        
        
        SelectCommand="SELECT * FROM [Denge] WHERE ([expediente] = @expediente)">
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
    </asp:SqlDataSource>

</asp:Content>




