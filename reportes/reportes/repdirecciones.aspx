<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="repdirecciones.aspx.cs" Inherits="repdirecciones" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h1>Listado de Pacientes y Direcciones</h1>
    
    Seleccione el rango de fechas que desea mostrar<br />
&nbsp;<table>
            <tr>
                <td>
        <asp:Label ID="Label3" runat="server" Text="Tipo de paciente:" Width="140px"></asp:Label>
        
                </td>
                <td>
        <asp:DropDownList ID="ddltipopaciente" runat="server" 
            DataSourceID="SqlDataSource2" DataTextField="Empresa" DataValueField="todos" 
           >                        
        </asp:DropDownList>
        
                </td>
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
                    FileName="ReportePacienteDireccion" GridViewID="GV_Vacunas">
                </dx:ASPxGridViewExporter>
            </tr>
           
        </table></td>
            </tr>
            <tr>
                <td>
                    
        
                    &nbsp;</td> 
              
                <td>
                    
        
                    &nbsp;</td> 
              
                <td colspan="8">
                    
        
            <asp:Label ID="lbcantidad" runat="server" Text="Cantidad consulta: " Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
                    
        
                </td> 
              
            </tr>
        </table>
     
    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
            <dx:ASPxGridView ID="GV_Vacunas" runat="server" AutoGenerateColumns="False" 
    DataSourceID="SqlDataSource1"  Width="99%" 
      
   >
        <Columns>
            <dx:GridViewDataTextColumn FieldName="Empresa" VisibleIndex="5">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Fecha Ingreso" FieldName="tFing" 
                SortIndex="0" SortOrder="Ascending" VisibleIndex="0" Width="80px">
                <PropertiesTextEdit DisplayFormatString="d">
                </PropertiesTextEdit>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Direccion" VisibleIndex="3" 
                Caption="Dirección">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Telefono" VisibleIndex="4" 
                Caption="Teléfono">
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Expediente" FieldName="Expediente" 
                VisibleIndex="1" Width="50px">
                <CellStyle HorizontalAlign="Center">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn Caption="Paciente" FieldName="Nombre" 
                ShowInCustomizationForm="True" SortIndex="1" SortOrder="Ascending" 
                VisibleIndex="2">
            </dx:GridViewDataTextColumn>
        </Columns>
          <GroupSummary>
            <dx:ASPxSummaryItem FieldName="Empresa" SummaryType="Count" Tag="Cuenta" 
               />
        </GroupSummary>
         <TotalSummary>
             <dx:ASPxSummaryItem FieldName="Empresa" SummaryType="Count" Tag="Cuenta" 
               />
        </TotalSummary>
        <SettingsBehavior ConfirmDelete="True" />

<SettingsBehavior ConfirmDelete="True"></SettingsBehavior>

        <SettingsPager PageSize="15">
        </SettingsPager>
        <SettingsEditing EditFormColumnCount="1" />
        <Settings ShowFilterRow="True" ShowFilterRowMenu="True" ShowGroupPanel="True" 
                    ShowFooter="True" />
        <SettingsText CommandCancel="Cancelar" CommandClearFilter="Limpiar Filtro" 
            CommandDelete="Borrar" CommandEdit="Editar" CommandUpdate="Guardar" 
            ConfirmDelete="Seguro que desea eliminar la Vacuna?" 
            EmptyDataRow="Sin Datos" />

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
            
            
        SelectCommand="SELECT Expediente, { fn UCASE(Nombre) } AS Nombre, tFnac, tFing, { fn UCASE(Direccion) } AS Direccion, Telefono, Empresa, Bancario, Universidad, Aseguradora, pendiente, estatus, Borrado FROM Vista_Pacienes WHERE (tFing &gt;= CONVERT (date, @tFing, 103)) AND (tFing &lt;= CONVERT (date, @tFing2, 103)) AND (Empresa LIKE '%' + @Empresa)">
            <SelectParameters>
                <asp:ControlParameter ControlID="txtfinicio" Name="tFing" 
                    PropertyName="Text" DbType="String" />
                <asp:ControlParameter ControlID="txtffinal" Name="tFing2" 
                    PropertyName="Text" DbType="String" />
                <asp:ControlParameter ControlID="ddltipopaciente" DefaultValue="" 
                    Name="Empresa" PropertyName="SelectedValue" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            
        SelectCommand="SELECT DISTINCT '%' AS todos, '[TODOS]' AS Empresa FROM Tipo_paciente UNION ALL SELECT Empresa as todos, Empresa  FROM Tipo_paciente AS Tipo_paciente_1 GROUP BY Empresa">
        </asp:SqlDataSource>
        
 
       </asp:Content>

