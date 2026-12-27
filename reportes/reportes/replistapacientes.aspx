<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="replistapacientes.aspx.cs" Inherits="replistapacientes" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h1>Listado Total de Pacientes</h1>
    
    Seleccione el rango de fechas que desea mostrar<br />
&nbsp;<table>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Status:"></asp:Label>
                </td>
                <td>
        <asp:DropDownList ID="ddlstatus" runat="server" Height="24px" Width="181px" 
                        AutoPostBack="True">            
            <asp:ListItem Value="%">Todos</asp:ListItem>
            <asp:ListItem Value="Activo">Activo</asp:ListItem>
            <asp:ListItem Value="Archivo Muerto">Archivo Muerto</asp:ListItem>            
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
                    FileName="ReporteConsulta" GridViewID="GV_Vacunas">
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
    DataSourceID="SqlDataSource1" onload="GV_Vacunas_Load" Width="99%" 
      
   >
        <Columns>
            <dx:GridViewDataTextColumn FieldName="Expediente" VisibleIndex="0" Width="80px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Nombre" 
                VisibleIndex="1">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn Caption="Fecha Nacimiento" FieldName="tFnac" 
                VisibleIndex="2" Width="80px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataDateColumn Caption="Fecha Ingreso" FieldName="tFing" 
                VisibleIndex="3" Width="80px">
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataTextColumn Caption="Dirección" FieldName="Direccion" 
                VisibleIndex="4">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Teléfono" FieldName="Telefono" 
                VisibleIndex="5" Width="80px">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Empresa" VisibleIndex="6">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Status" FieldName="estatus" ReadOnly="True" 
                VisibleIndex="11" Width="90px">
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
        <SettingsBehavior ConfirmDelete="True" />

<SettingsBehavior ConfirmDelete="True"></SettingsBehavior>

        <SettingsPager PageSize="15">
        </SettingsPager>
        <SettingsEditing EditFormColumnCount="1" />
        <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" />
        <SettingsText CommandCancel="Cancelar" CommandClearFilter="Limpiar Filtro" 
            CommandDelete="Borrar" CommandEdit="Editar" CommandUpdate="Guardar" 
            ConfirmDelete="Seguro que desea eliminar la Vacuna?" EmptyDataRow="Sin Datos" />

<SettingsEditing EditFormColumnCount="1"></SettingsEditing>

<Settings ShowFilterRow="True" ShowFilterRowMenu="True"></Settings>

<SettingsText ConfirmDelete="Seguro que desea eliminar la Vacuna?" 
            EmptyDataRow="Sin Datos" CommandEdit="Editar" CommandDelete="Borrar" 
            CommandCancel="Cancelar" CommandUpdate="Guardar" 
            CommandClearFilter="Limpiar Filtro"></SettingsText>

<SettingsDetail ShowDetailRow="True" ShowDetailButtons="False"></SettingsDetail>

    </dx:ASPxGridView>
    <br />
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"            
            
            
        SelectCommand="SELECT * FROM [Vista_Pacienes] WHERE ([estatus] LIKE '%' + @estatus + '%')">
            <SelectParameters>
                <asp:ControlParameter ControlID="ddlstatus" Name="estatus" 
                    PropertyName="SelectedValue" Type="String" />
            </SelectParameters>
        </asp:SqlDataSource>
        
 
       </asp:Content>

