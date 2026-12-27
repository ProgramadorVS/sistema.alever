<%@ Page Language="C#" AutoEventWireup="true" CodeFile="upt.aspx.cs" Inherits="upt1_EdadConsulta" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        
        <table style="width:100%;">
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Recordar Primero Ejecutar el Script de Actualizacion"></asp:Label>
                </td>
                <td>
    
        <asp:Button ID="btnEdadConsulta" runat="server" Text="Componer Edad Consulta" 
                        onclick="btnEdadConsulta_Click" Enabled="False" />
    
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnResultadosTablas" runat="server" 
                        Text="Componer Edad Resultados (Tablas)" 
                        onclick="btnResultadosTablas_Click" Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
              
                    <asp:Button ID="btnComponerFechasVacunas" runat="server" 
                        onclick="btnComponerFechasVacunas_Click" Text="Componer Fechas Vacunas" 
                        Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnTA" runat="server" onclick="Button1_Click" 
                        Text="Componer Sistolica/Diastolica" Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnDWH" runat="server" onclick="btnDWH_Click" Text="DWH" 
                        Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnDWHTextos" runat="server" onclick="btnDWHTextos_Click" 
                        Text="DWH_TEXTOS" Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnVacunasTotales" runat="server" 
                        onclick="btnVacunasTotales_Click" Text="VacunasTotales" Enabled="False" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Button ID="btnBandera" runat="server" onclick="btnBandera_Click" 
                        Text="bandera Frascos" />
                </td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
                <td>
                    <asp:Label ID="lblerror" runat="server" ForeColor="Red" Text="Label"></asp:Label>
                </td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server">
           <ProgressTemplate>
                <img src="images/loading.gif" />Espere un Momento
           </ProgressTemplate>
            </asp:UpdateProgress>

    </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
