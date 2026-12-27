<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catdiagconsulta.aspx.cs" Inherits="catdiagconsulta" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <div align="center">
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Diagnosticos de Consultas</h3>
        <asp:FormView ID="FormView1" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both" Width="474px" Height="88px">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Diagnostico:
                <asp:TextBox ID="DiagnosticoTextBox" runat="server" 
                    Text='<%# Bind("Diagnostico") %>' CssClass="textos" Width="300px"/>
                <br />
                <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                    CommandName="Update" Text="Actualizar" />
                &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" />
            </EditItemTemplate>
            <EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <EmptyDataTemplate>
                <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </EmptyDataTemplate>
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
            <InsertItemTemplate>
                Diagnostico:
                <asp:TextBox ID="DiagnosticoTextBox" runat="server" 
                    Text='<%# Bind("Diagnostico") %>' CssClass="textos" Width="300px"/>
                <br />
                <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" 
                    CommandName="Insert" Text="Insertar" />
                &nbsp;<asp:LinkButton ID="InsertCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" />
            </InsertItemTemplate>
            <ItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Diagnostico:
                <asp:Label ID="DiagnosticoLabel" runat="server" 
                    Text='<%# Bind("Diagnostico") %>' />
                <br />
                <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                    CommandName="Edit" Text="Editar" />
                &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                    CommandName="Delete" Text="Eliminar" />
                <asp:ConfirmButtonExtender ID="DeleteButton_ConfirmButtonExtender" 
                    runat="server" ConfirmText="Seguro que desea Eliminar el Diagnostico?" 
                    TargetControlID="DeleteButton">
                </asp:ConfirmButtonExtender>
                &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </ItemTemplate>
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <RowStyle ForeColor="#000066" />
        </asp:FormView>
        <asp:Panel ID="Panel1" runat="server" Width="800px" Height="400px" 
            ScrollBars="Vertical">
            <asp:GridView ID="gvdiagconsultas" runat="server" Width="119%" 
                AutoGenerateColumns="False" CssClass="mGrid" 
                DataKeyNames="Clave" DataSourceID="datos_diagconsultas" 
                AllowSorting="True">
                <Columns>
                    <asp:TemplateField ShowHeader="False">
                        <ItemTemplate>
                            <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" 
                                CommandName="Select" Text="Seleccionar"></asp:LinkButton>
                            <asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" 
                                CommandName="Delete" Text="Eliminar"></asp:LinkButton>
                            <asp:ConfirmButtonExtender ID="LinkButton2_ConfirmButtonExtender" 
                                runat="server" ConfirmText="Seguro que desea Eliminar el diagnostico?" 
                                TargetControlID="LinkButton2">
                            </asp:ConfirmButtonExtender>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                        ReadOnly="True" SortExpression="Clave" />
                    <asp:BoundField DataField="Diagnostico" HeaderText="Diagnostico" 
                        SortExpression="Diagnostico" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="datos_diagconsultas" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Diagnosticos_secundarios] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Diagnosticos_secundarios] ([Diagnostico]) VALUES (@Diagnostico)" 
                SelectCommand="SELECT [Clave], [Diagnostico] FROM [Diagnosticos_secundarios] ORDER BY [Clave]" 
                
                UpdateCommand="UPDATE [Diagnosticos_secundarios] SET [Diagnostico] = @Diagnostico WHERE [Clave] = @Clave" 
                ondeleted="datos_diagconsultas_Deleted">
                <DeleteParameters>
                    <asp:Parameter Name="Clave" Type="Int32" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="Diagnostico" Type="String" />
                </InsertParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Diagnostico" Type="String" />
                    <asp:Parameter Name="Clave" Type="Int32" />
                </UpdateParameters>
            </asp:SqlDataSource>
        </asp:Panel>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Diagnosticos_secundarios] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Diagnosticos_secundarios] ([Diagnostico]) VALUES (@Diagnostico)" 
            SelectCommand="SELECT [Clave], [Diagnostico] FROM [Diagnosticos_secundarios] WHERE ([Clave] = @Clave)" 
            
            
            UpdateCommand="UPDATE [Diagnosticos_secundarios] SET [Diagnostico] = @Diagnostico WHERE [Clave] = @Clave" 
            ondeleted="SqlDataSource1_Deleted" oninserted="SqlDataSource1_Inserted" 
            onupdated="SqlDataSource1_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Diagnostico" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvdiagconsultas" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Diagnostico" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </div>
    
</asp:Content>

