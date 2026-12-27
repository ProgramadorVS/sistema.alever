<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repporinhaloterapia.aspx.cs" Inherits="repporinhaloterapia" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h1>Listado de Pruebas Inhaloterapia</h1>
    
    Seleccione el rango de fechas que desea mostrar<br />
&nbsp;<table>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Del"></asp:Label>
                </td>
                <td>
                    <dx:ASPxDateEdit ID="txtfinicio" runat="server" Width="100px">
                        <ValidationSettings SetFocusOnError="True">
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Al"></asp:Label>
                </td>
                <td>
                    <dx:ASPxDateEdit ID="txtffinal" runat="server" Width="100px">
                        <ValidationSettings SetFocusOnError="True">
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </td>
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
                    FileName="ReporteInhaloterapia" GridViewID="GV_Vacunas">
                </dx:ASPxGridViewExporter>
            </tr>
           
        </table></td>
            </tr>
            <tr>
                <td colspan="8">
                    
        
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad pruebas: " Font-Bold="True" Font-Size="Medium" 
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
            <dx:GridViewDataTextColumn Caption="Fecha Prueba" FieldName="Tfecha" 
                SortIndex="0" SortOrder="Ascending" VisibleIndex="0" Width="80px">
                <PropertiesTextEdit DisplayFormatString="d">
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Paciente" FieldName="Nombre" 
                VisibleIndex="1" SortIndex="1" SortOrder="Ascending">
            </dx:GridViewDataTextColumn>
        </Columns>
          <GroupSummary>
            <dx:ASPxSummaryItem FieldName="TFecha" SummaryType="Count" Tag="Cuenta" 
               />
        </GroupSummary>
         <TotalSummary>
             <dx:ASPxSummaryItem FieldName="TFecha" SummaryType="Count" Tag="Cuenta" 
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
            
            
            
        SelectCommand="SELECT Datos_generales.Expediente, Datos_generales.Nombre, Notas_Evolucion.Tfecha, Datos_generales.Direccion, CONVERT (date, Datos_generales.tFnac, 103) AS tFnac, Datos_generales.Telefono FROM Notas_Evolucion INNER JOIN Datos_generales ON Notas_Evolucion.Expediente = Datos_generales.Expediente WHERE (Notas_Evolucion.TFecha &gt;= CONVERT (date, @fechaInicio, 103)) AND (Notas_Evolucion.TFecha &lt;= CONVERT (date, @fechaFin, 103)) AND (Notas_Evolucion.inhaloterapia = 1)">
            <SelectParameters>
                <asp:ControlParameter ControlID="txtfinicio" Name="fechaInicio" 
                    PropertyName="Text" />
                <asp:ControlParameter ControlID="txtffinal" Name="fechaFin" 
                    PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
            
 
       </asp:Content>

