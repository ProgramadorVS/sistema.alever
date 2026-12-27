<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="replistadocumentos.aspx.cs" Inherits="replistadocumentos" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845DCD8080CC91" namespace="Microsoft.Reporting.WebForms" tagprefix="rsweb" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h1>Listado Total de Documentos</h1>
   
<table>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Status:"></asp:Label>
                </td>
                <td>
        <asp:DropDownList ID="ddlstatus" runat="server" Height="24px" Width="80px" 
                        AutoPostBack="True">            
            <asp:ListItem Value="%">Todos</asp:ListItem>
            <asp:ListItem Value="SI">Si</asp:ListItem>
            <asp:ListItem Value="NO">No</asp:ListItem>            
        </asp:DropDownList>
                </td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    <dx:ASPxButton ID="btnActualizar" runat="server" onclick="btnActualizar_Click" 
                        Text="Actualizar">
                    </dx:ASPxButton>
                </td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    <table>
            <tr>
                <td>
                    <dx:ASPxButton ID="btnxls" runat="server" onclick="btnxls_Click" 
                        Text="Exportar XLS" ForeColor="#009933">
                    </dx:ASPxButton>
                </td>
                <td>
                    <dx:ASPxButton ID="btnXLSX" runat="server" onclick="btnXLSX_Click" 
                        Text="Exportar XLSX" ForeColor="#009933">
                    </dx:ASPxButton>
                </td>
                 <dx:ASPxGridViewExporter ID="gridExport" runat="server" 
                    FileName="ReporteDocumentos" GridViewID="GV_Vacunas">
                </dx:ASPxGridViewExporter>
            </tr>
           
        </table></td>
            </tr>
            <tr>
                <td colspan="8">
                    
        
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad Pacientes: " Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
        
                </td> 
              
            </tr>
        </table>
     
    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
    <dx:ASPxGridView ID="GV_Vacunas" runat="server" AutoGenerateColumns="False" 
    DataSourceID="SqlDataSource1"  Width="99%" KeyFieldName="Expediente" ClientInstanceName="myGridView" >
        <Columns>
            <dx:GridViewCommandColumn ShowSelectCheckbox="false" VisibleIndex="0">
            </dx:GridViewCommandColumn>
            <dx:GridViewDataTextColumn FieldName="Expediente" VisibleIndex="1" Visible="false"
                ReadOnly="True" ExportWidth="100" Width="100px">
                <HeaderStyle HorizontalAlign="Center" Wrap="True" />
                <CellStyle HorizontalAlign="Center" Wrap="False">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Nombre" 
                VisibleIndex="2">
                <CellStyle Wrap="True">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="firmado" ReadOnly="True" 
                VisibleIndex="3" Width="50px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn FieldName="FechaFirma" 
                VisibleIndex="4" Width="60px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn FieldName="Firmante" 
                VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Padre" 
                VisibleIndex="6">
            </dx:GridViewDataTextColumn>

            <dx:GridViewDataTextColumn FieldName="Madre" VisibleIndex="7">
            </dx:GridViewDataTextColumn>

             <dx:GridViewDataTextColumn  VisibleIndex="8" Caption="Aviso">
           
            <DataItemTemplate>
                <a href='<%# GetUrlAviso(Eval("Expediente").ToString(),Eval("Nombre").ToString()) %>'>
                    <img src='../../images/imprimirinfo.png' alt="Aviso de Privacidad" width="20px" height="20px" />
                </a>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>

         <dx:GridViewDataTextColumn  VisibleIndex="9" Caption="Consen.">
           
            <DataItemTemplate>
                <a href='<%# GetUrlConsentimiento(Eval("Expediente").ToString(),Eval("Nombre").ToString()) %>'>
                    <img src='../../images/81.png' alt="Consentimiento" width="20px" height="20px" />
                </a>
            </DataItemTemplate>
        </dx:GridViewDataTextColumn>

        </Columns>
          <GroupSummary>
            <dx:ASPxSummaryItem FieldName="Expediente" SummaryType="Count" Tag="Cuenta" 
               />
        </GroupSummary>
         <TotalSummary>
             <dx:ASPxSummaryItem FieldName="Expediente" SummaryType="Count" Tag="Cuenta" 
               />
        </TotalSummary>
        <SettingsBehavior  AllowFocusedRow="True" 
            AllowSelectByRowClick="True" AllowSelectSingleRowOnly="True" />

        <SettingsPager PageSize="10">
        </SettingsPager>
        <SettingsEditing EditFormColumnCount="1" />
        <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" />
        <SettingsText CommandCancel="Cancelar" CommandClearFilter="Limpiar Filtro" 
            CommandDelete="Borrar" CommandEdit="Editar" CommandUpdate="Guardar" 
            ConfirmDelete="Seguro que desea eliminar la Vacuna?" EmptyDataRow="Sin Datos" />

<SettingsEditing EditFormColumnCount="1"></SettingsEditing>

<Settings ShowFilterRow="True" ShowFilterRowMenu="True"></Settings>

<SettingsText ConfirmDelete="Eliminar?" 
            EmptyDataRow="Sin Datos" CommandEdit="Editar" CommandDelete="Borrar" 
            CommandCancel="Cancelar" CommandUpdate="Guardar" 
            CommandClearFilter="Limpiar Filtro"></SettingsText>

<SettingsDetail ShowDetailRow="True" ShowDetailButtons="False"></SettingsDetail>

    </dx:ASPxGridView>
    <br />
    
     <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"            
            
            
        SelectCommand="SELECT     Expediente, Nombre, firmado, FechaFirma, Firmante, Padre, Madre FROM  V_DocumentosFirmados WHERE     (firmado LIKE '%' + @firmado + '%') ORDER BY Nombre">
            <SelectParameters>
                <asp:ControlParameter ControlID="ddlstatus" Name="firmado" 
                    PropertyName="SelectedValue" Type="String" />
            </SelectParameters>
        </asp:SqlDataSource>
    
      
        
 
       </asp:Content>

