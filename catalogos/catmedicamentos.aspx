<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catmedicamentos.aspx.cs" Inherits="catmedicamentos" %>

<%@ Register assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web" tagprefix="dx" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div align="center">


       
        
        
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Medicamentos</h3>
        <asp:Panel ID="Panel1" runat="server" Width="900px" Height="450px" 
            ScrollBars="Vertical">
            <br />
            <dx:ASPxGridView ID="GV_Medicinas" runat="server" AutoGenerateColumns="False" 
                DataSourceID="dato_medicamentos" KeyFieldName="Clave" Font-Size="13pt" >
                <TotalSummary>
                    <dx:ASPxSummaryItem FieldName="Clave" ShowInColumn="Clave" 
                        ShowInGroupFooterColumn="Clave" SummaryType="Count" />
                </TotalSummary>
                <Columns>
                    <dx:GridViewCommandColumn ShowDeleteButton="True" ShowEditButton="True" ShowNewButtonInHeader="True" VisibleIndex="0">
                    </dx:GridViewCommandColumn>
        
                    <dx:GridViewDataTextColumn FieldName="Clave" ReadOnly="True" VisibleIndex="1" Caption="Clave" Width="10px" HeaderStyle-Wrap="false" CellStyle-HorizontalAlign="Center">
                        <EditFormSettings Visible="False" />
                       
                        <HeaderStyle Wrap="False" />
                        <CellStyle HorizontalAlign="Center">
                        </CellStyle>
                       
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="sustancia_ID" Visible="False" 
                        VisibleIndex="2">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="medicina" 
                        VisibleIndex="3" Caption="Medicina">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Height="78px" Text='<%# Bind("medicina") %>' TextMode="MultiLine" Width="600px"></asp:TextBox>
                        </EditItemTemplate>
                    </dx:GridViewDataTextColumn>
                </Columns>
                <SettingsBehavior ConfirmDelete="True" />
                <SettingsPager NumericButtonCount="100" PageSize="100">
                </SettingsPager>
                <Settings ShowFilterRow="True" ShowFilterRowMenu="True" 
                    ShowFilterRowMenuLikeItem="True" ShowFooter="True" />
                <SettingsPopup>
                    <HeaderFilter MinHeight="140px">
                    </HeaderFilter>
                </SettingsPopup>
                <SettingsText ConfirmDelete="Esta seguro que desea borrar el medicamento?" />
            </dx:ASPxGridView>
            <asp:SqlDataSource ID="dato_medicamentos" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Medicamentos] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Medicamentos] ( [sustancia_ID], [medicina]) VALUES ( 1, @medicina)" 
                SelectCommand="SELECT [Clave], [sustancia_ID], [medicina] as medicina FROM [Medicamentos] ORDER BY [medicina]"                 
                
                UpdateCommand="UPDATE [Medicamentos] SET [medicina] = @medicina WHERE [Clave] = @Clave" 
              
              >
                <DeleteParameters>
                    <asp:Parameter Name="Clave" Type="Int32" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="medicina" Type="String" />
                </InsertParameters>
                <UpdateParameters>
                    <asp:Parameter Name="medicina" Type="String" />
                    <asp:Parameter Name="Clave" Type="Int32" />
                </UpdateParameters>
            </asp:SqlDataSource>
        </asp:Panel>
      


    </div>
</asp:Content>

