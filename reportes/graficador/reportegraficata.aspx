<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicagraf.master" AutoEventWireup="true" CodeFile="reportegraficata.aspx.cs" Inherits="reportegraficata" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <br />   
    <br />
    <br />   
    <br />
    <div align="center" >
        <%--<h3>Rango de fecha</h3><br />
        <h4>Periodo</h4><br />
        <asp:Label ID="Label2" runat="server" Text="Tipo de dosis:" Width="140px"></asp:Label>
        <asp:DropDownList ID="ddldosis" runat="server">
            <asp:ListItem Value=""></asp:ListItem>            
            <asp:ListItem Value="Allpyral">Allpyral</asp:ListItem>
            <asp:ListItem Value="Alergoide">Alergoide</asp:ListItem>            
        </asp:DropDownList>
        <asp:Label ID="Label16" runat="server" Text="Del:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtfinicio" runat="server" CssClass="textos" Width="80px"></asp:TextBox>--%>
        <%--<cc1:CalendarExtender ID="CalendarExtender11" runat="server" 
            DaysModeTitleFormat="MMMM,yyyy" Format="dd/MM/yyyy"
            TodaysDateFormat="dd/MM/yyyy"
            Enabled="True" TargetControlID="txtfinicio" CssClass="cal_Theme1">
        </cc1:CalendarExtender>--%>
        <%--<asp:Label ID="Label1" runat="server" Text="Al:" Width="50px"></asp:Label>
        <asp:TextBox ID="txtffinal" runat="server" CssClass="textos" Width="80px"></asp:TextBox>--%>
        <%--<cc1:CalendarExtender ID="CalendarExtender1" runat="server" 
            DaysModeTitleFormat="MMMM,yyyy" Format="dd/MM/yyyy"
            TodaysDateFormat="dd/MM/yyyy"
            Enabled="True" TargetControlID="txtffinal" CssClass="cal_Theme1">
        </cc1:CalendarExtender><br />--%>
        <%--<asp:Button ID="btngenerar" runat="server" Text="Generar reporte" 
            CssClass="boton" onclick="btngenerar_Click" ></asp:Button>
        <asp:Button ID="btnregresar" runat="server" Text="Regresar" CssClass="boton" 
            onclick="btnregresar_Click" ></asp:Button>
        <asp:Panel ID="Panel1" runat="server">--%>
            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
                    Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
                    
                    Height="650px" Width="800px">
                <LocalReport ReportPath="informes\graficador\repgraficata.rdlc">            
                    <DataSources>
                        <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet1" />
                        <rsweb:ReportDataSource DataSourceId="SqlDataSource1" Name="DataSet2" />
                    </DataSources>
                </LocalReport>
            </rsweb:ReportViewer>
        </asp:Panel>        
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            
            
            
            
            
            
            SelectCommand="SELECT [Peso_Talla], [Tension_Arterial] FROM [Notas_Evolucion] WHERE ([Expediente] = @Expediente) order by NFecha">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
</asp:Content>



