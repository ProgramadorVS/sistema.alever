<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaingreso1.master" AutoEventWireup="true" CodeFile="repcomposicion.aspx.cs" Inherits="repcomposicion" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="js/tab.js"></script>    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="updActulizar" runat="server" UpdateMode="conditional">
	    <ContentTemplate>
		    <asp:Timer ID="Timer1" runat="server" OnTick="timer_Ticked" Interval="20000"></asp:Timer>
		    <asp:Label ID="lblActualizar" runat="server" Text=""></asp:Label>
            <div>
                <div>
                    <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
                </div>
                <rsweb:ReportViewer ID="ReportViewer1" runat="server" Font-Names="Verdana" 
                    Font-Size="8pt" InteractiveDeviceInfos="(Colección)" 
                     
                    Height="21.59cm" Width="30cm" Font-Overline="True">
                    <LocalReport ReportPath="informes\repcomposicion.rdlc">
                        <DataSources>
                            <rsweb:ReportDataSource DataSourceId="datos_compo" Name="DataSet1" />
                        </DataSources>
                    </LocalReport>
                </rsweb:ReportViewer>    
                <asp:SqlDataSource ID="datos_compo" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT pc.Nombre,Frasco, ClaveAntigeno
                                    ,Concentracion, Dosis, Reaccion, af.Vacuna 
                                    ,dg.Nombre,dg.Expediente,fv.Vacuna,
                                    CASE fv.Acuosa WHEN 1 THEN 'ACUOSA' ELSE '' END  as v1,
                                    CASE fv.Alergoide WHEN 1 THEN 'ALERGOIDE' ELSE '' END as v1,
                                    CASE fv.Allpyral WHEN 1 THEN 'ALLPYRAL' ELSE '' END as v3,
                                    CASE fv.Nasal WHEN 1 THEN 'NASAL' ELSE '' END as v4,
                                    CASE fv.Oral WHEN 1 THEN 'ORAL' ELSE '' END as v5,
                                    fv.tipovacuna1 as v7, fv.tipovacuna2 as v6
                                    FROM dbo.Antigenos_Frascos af 
                                    JOIN Frascos_Vacunas fv on af.Vacuna=fv.Vacuna 
                                    JOIN Pruebas_Cutaneas pc on af.ClaveAntigeno=pc.Clave
                                    Join Datos_generales dg on fv.Expediente=dg.Expediente
                                    Where af.Vacuna=@Vacuna">

                    <SelectParameters>
                        <asp:SessionParameter Name="Vacuna" SessionField="vac_composicion" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </div>
	    </ContentTemplate>
	    <Triggers>		    
		    <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
	    </Triggers>
    </asp:UpdatePanel>    
</asp:Content>



