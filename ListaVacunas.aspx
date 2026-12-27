<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="ListaVacunas.aspx.cs" Inherits="ListaVacunas" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h1>Listado de Vacunas</h1>
    
    Seleccione el rango de fechas que desea mostrar<br />
&nbsp;<table>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Del"></asp:Label>
                </td>
                <td>
                 
                    <dx:ASPxDateEdit ID="txtDel" runat="server" Width="100px">
                        <ValidationSettings SetFocusOnError="True">
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </td>
                <td>
                    <asp:Label ID="Label2" runat="server" Text="Al"></asp:Label>
                </td>
                <td>
                    <dx:ASPxDateEdit ID="txtAl" runat="server" Width="100px">
                        <ValidationSettings SetFocusOnError="True">
                        </ValidationSettings>
                    </dx:ASPxDateEdit>
                </td>
                <td>
                    <dx:ASPxButton ID="btnActualizar" runat="server" Text="Actualizar" 
                        onclick="btnActualizar_Click">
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
                    FileName="ReporteVacunas" GridViewID="GV_Vacunas">
                </dx:ASPxGridViewExporter>
            </tr>
           
        </table></td>
            </tr>
            <tr>
                <td colspan="5">
                    
        
          
                    
        
                </td> 
              
                <td>
                    
        
                    &nbsp;</td> 
              
                <td>
                    
        
                    &nbsp;</td> 
              
                <td>
                      &nbsp;</td> 
              
            </tr>
        </table>
     
    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>

    <table>
    <tr>
    <td>  <asp:Label ID="lbcantidad" runat="server" Text="Cantidad Vacunas: " Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label>
            <asp:Label ID="lbcount" runat="server" Font-Bold="True" Font-Size="Medium" 
                ForeColor="Black"></asp:Label></td>
    </tr>
      <tr>
    <td>
        <dx:ASPxGridView ID="GV_Vacunas" runat="server" AutoGenerateColumns="False"  
    DataSourceID="DSVacunas" KeyFieldName="Vacuna" 
        ondetailrowexpandedchanged="GV_Vacunas_DetailRowExpandedChanged"    
        onhtmlrowprepared="GV_Vacunas_HtmlRowPrepared" 
        onrowdeleted="GV_Vacunas_RowDeleted"  
            ClientInstanceName="GV_Vacunas" 
            OnCustomButtonCallback="GV_Vacunas_CustomButtonCallback" OnHtmlDataCellPrepared="GV_Vacunas_HtmlDataCellPrepared">



      
        <Columns>
     <dx:GridViewCommandColumn Caption="Editar" name="Editar"  VisibleIndex="0"  >
        
            <CustomButtons>
                <dx:GridViewCommandColumnCustomButton ID="CustomEdit" Text="Editar">
                    <Image Url="~/images/editar.png" />
                </dx:GridViewCommandColumnCustomButton>
               
            </CustomButtons>
        </dx:GridViewCommandColumn>

            <dx:GridViewDataTextColumn  name="CustomDelete" Caption="Borrar" VisibleIndex="1"  >
                    <DataItemTemplate>
                        <center>
                        <img id="xx" src="images/eliminarvacuna.png" alt="Borrar" style="cursor: pointer;" onclick="OnLinkClick('<%# Container.KeyValue.ToString() %>', '<%# Container.VisibleIndex.ToString() %>');" name="CustomDelete" />
                   </center>
                    </DataItemTemplate>
                  <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
                </dx:GridViewDataTextColumn>



            <dx:GridViewDataTextColumn FieldName="Vacuna" ReadOnly="True" VisibleIndex="2" 
                Width="50px" SortIndex="0" SortOrder="Ascending">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>

                <CellStyle HorizontalAlign="Center">
                </CellStyle>
            </dx:GridViewDataTextColumn>
             <dx:GridViewDataCheckColumn Caption="Recepción" FieldName="Recepcion" 
                 VisibleIndex="3" Width="50px">
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn FieldName="Expediente" ReadOnly="True" 
                VisibleIndex="5" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>

                <CellStyle HorizontalAlign="Center">
                </CellStyle>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Nombre" VisibleIndex="6">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataTextColumn>
            <dx:GridViewDataDateColumn FieldName="TFecha" VisibleIndex="7" Caption="Fecha" 
                Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataDateColumn>
            <dx:GridViewDataCheckColumn FieldName="Acuosa" VisibleIndex="8" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataCheckColumn FieldName="Allpyral" VisibleIndex="9" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataCheckColumn FieldName="Alergoide" VisibleIndex="10" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataCheckColumn FieldName="Oral" VisibleIndex="11" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataCheckColumn>
            <dx:GridViewDataCheckColumn FieldName="Nasal" VisibleIndex="12" Width="50px">
                <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
            </dx:GridViewDataCheckColumn>
           
            <dx:GridViewDataTextColumn Caption="Observaciones" FieldName="observaciones" 
                VisibleIndex="13">
            </dx:GridViewDataTextColumn>
           
             <dx:GridViewDataTextColumn FieldName="NombreUsuario" VisibleIndex="4">
                 <EditFormSettings Visible="False" />
<EditFormSettings Visible="False"></EditFormSettings>
             </dx:GridViewDataTextColumn>
              
        </Columns>
             <SettingsDetail ShowDetailRow="True" />
        <Templates>
            <DetailRow>
                <dx:ASPxGridView ID="GVDetalleVacuna" runat="server" 
                    AutoGenerateColumns="False" DataSourceID="DSDetalleVacunas" 
                    onbeforeperformdataselect="GVDetalleVacuna_BeforePerformDataSelect">
                    <Columns>
                        <dx:GridViewDataTextColumn FieldName="Frasco" Visible="False" VisibleIndex="0">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Clave" FieldName="ClaveAntigeno" 
                            VisibleIndex="1" Width="40px">
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Concetración" FieldName="Concentracion" 
                            VisibleIndex="3">
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Dosis" VisibleIndex="4">
                            <CellStyle HorizontalAlign="Center">
                            </CellStyle>
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn Caption="Reacción" FieldName="Reaccion" 
                            VisibleIndex="6">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Vacuna" Visible="False" VisibleIndex="7">
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="idFrasco" ReadOnly="True" Visible="False" 
                            VisibleIndex="5">
                            <EditFormSettings Visible="False" />
                        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="Nombre" VisibleIndex="2">
                        </dx:GridViewDataTextColumn>
                    </Columns>
                    
                            


                </dx:ASPxGridView>
                <asp:SqlDataSource ID="DSDetalleVacunas" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT Antigenos_Frascos.Frasco, Antigenos_Frascos.ClaveAntigeno, Antigenos_Frascos.Concentracion, Antigenos_Frascos.Dosis, Antigenos_Frascos.Reaccion, Antigenos_Frascos.Vacuna, Antigenos_Frascos.idFrasco, Pruebas_Cutaneas.Nombre FROM Antigenos_Frascos INNER JOIN Pruebas_Cutaneas ON Antigenos_Frascos.ClaveAntigeno = Pruebas_Cutaneas.Clave WHERE (Antigenos_Frascos.Vacuna = @Vacuna)">
                    <SelectParameters>
                        <asp:SessionParameter Name="Vacuna" SessionField="Vacuna" Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>
            </DetailRow>
        </Templates>
        <SettingsBehavior ConfirmDelete="True" />

        <SettingsPager PageSize="15">
        </SettingsPager>
        <SettingsEditing EditFormColumnCount="1" />
       
<SettingsPopup>
<HeaderFilter MinHeight="140px"></HeaderFilter>
</SettingsPopup>

        <SettingsText CommandCancel="Cancelar" CommandClearFilter="Limpiar Filtro" 
            CommandDelete="Borrar" CommandEdit="Editar" CommandUpdate="Guardar" 
            ConfirmDelete="Seguro que desea eliminar la Vacuna?" EmptyDataRow="Sin Datos" />
        
        
         <Settings ShowFilterRow="True" ShowFilterRowMenu="True" 
                ShowGroupedColumns="True" ShowGroupFooter="VisibleAlways" 
                ShowGroupPanel="True"   />

    
          <GroupSummary>
            <dx:ASPxSummaryItem FieldName="idFrasco" SummaryType="Count" Tag="Cuenta" 
               />
        </GroupSummary>
         <TotalSummary>
             <dx:ASPxSummaryItem FieldName="idFrasco" SummaryType="Count" Tag="Cuenta" 
               />
        </TotalSummary>
    </dx:ASPxGridView>

         <script type="text/javascript">
            function OnLinkClick(id, visibleIndex) {  
                if (confirm('Seguro que quieres eliminar la Vacuna? = ' + id + '?'))  
                    GV_Vacunas.DeleteRow(visibleIndex); 
            }
         </script>

    <asp:SqlDataSource ID="DSVacunas" runat="server" 
    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
    
    
        
        SelectCommand="SELECT Frascos_Vacunas.Vacuna, Datos_generales.Expediente, Datos_generales.Nombre, Frascos_Vacunas.TFecha, Frascos_Vacunas.Acuosa, Frascos_Vacunas.Glicerinada, Frascos_Vacunas.Allpyral, Frascos_Vacunas.Alergoide, Frascos_Vacunas.Oral, Frascos_Vacunas.Nasal, Frascos_Vacunas.Recepcion, Frascos_Vacunas.observaciones, Usuarios.NombreUsuario FROM Frascos_Vacunas INNER JOIN Datos_generales ON Frascos_Vacunas.Expediente = Datos_generales.Expediente INNER JOIN Usuarios ON Frascos_Vacunas.Usuario = Usuarios.Registro WHERE (Frascos_Vacunas.TFecha BETWEEN @del AND @al)" 
        DeleteCommand="DELETE FROM Frascos_Vacunas WHERE (Vacuna = @Vacuna)" 
        
        UpdateCommand="UPDATE Frascos_Vacunas SET Recepcion = @Recepcion, observaciones = @observaciones WHERE (Vacuna = @Vacuna)">
        <DeleteParameters>
            <asp:Parameter Name="Vacuna" />
        </DeleteParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="txtDel" Name="del" PropertyName="Value" />
            <asp:ControlParameter ControlID="txtAl" Name="al" PropertyName="Value" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="Recepcion" />
            <asp:Parameter Name="observaciones" />
            <asp:Parameter Name="Vacuna" />
        </UpdateParameters>
    </asp:SqlDataSource>
    </td>
    </tr>
    
    </table>
   
 
       </asp:Content>

