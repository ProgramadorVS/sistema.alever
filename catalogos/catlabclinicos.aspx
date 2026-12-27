<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catlabclinicos.aspx.cs" Inherits="catlabclinicos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <br />
    <br />
   
    <div align="center">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Laboratorios Clinico</h3>
        <asp:FormView ID="fvlaboratorio" runat="server" CellPadding="4" 
            DataKeyNames="Clave" DataSourceID="dato_laboratorios" ForeColor="#333333" 
            Height="100px" Width="600px">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Empresa:
                <asp:TextBox ID="EmpresaTextBox" runat="server" Text='<%# Bind("Empresa") %>' CssClass="textos" Width="400px"/>
                <br />
                Direccion:
                <asp:TextBox ID="DireccionTextBox" runat="server" 
                    Text='<%# Bind("Direccion") %>' CssClass="textos" Width="400px"/>
                <br />
                <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                    CommandName="Update" Text="Actualizar" />
                &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" />
            </EditItemTemplate>
            <EditRowStyle BackColor="#999999" />
            <EmptyDataTemplate>
                <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </EmptyDataTemplate>
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <InsertItemTemplate>
                Empresa:
                <asp:TextBox ID="EmpresaTextBox" runat="server" Text='<%# Bind("Empresa") %>' CssClass="textos" Width="400px"/>
                <br />
                Direccion:
                <asp:TextBox ID="DireccionTextBox" runat="server" 
                    Text='<%# Bind("Direccion") %>' CssClass="textos" Width="400px"/>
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
                Empresa:
                <asp:Label ID="EmpresaLabel" runat="server" Text='<%# Bind("Empresa") %>' />
                <br />
                Direccion:
                <asp:Label ID="DireccionLabel" runat="server" Text='<%# Bind("Direccion") %>' />
                <br />
                <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                    CommandName="Edit" Text="Editar" />
                &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                    CommandName="Delete" Text="Eliminar" />
                &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </ItemTemplate>
            <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
        </asp:FormView>
        <asp:SqlDataSource ID="dato_laboratorios" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Laboratorios] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Laboratorios] ([Empresa], [Direccion]) VALUES (@Empresa, @Direccion)" 
            SelectCommand="SELECT [Clave], [Empresa], [Direccion] FROM [Laboratorios] WHERE ([Clave] = @Clave) ORDER BY [Clave]" 
            
            UpdateCommand="UPDATE [Laboratorios] SET [Empresa] = @Empresa, [Direccion] = @Direccion WHERE [Clave] = @Clave" 
            ondeleted="dato_laboratorios_Deleted" oninserted="dato_laboratorios_Inserted" 
            onupdated="dato_laboratorios_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Direccion" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvlaboratios" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Direccion" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:GridView ID="gvlaboratios" runat="server" 
            AutoGenerateColumns="False" CssClass="mGrid" DataKeyNames="Clave" 
            DataSourceID="dato_labs">
            <Columns>
                <asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" />
                <asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                    ReadOnly="True" SortExpression="Clave" />
                <asp:BoundField DataField="Empresa" HeaderText="Empresa" 
                    SortExpression="Empresa" />
                <asp:BoundField DataField="Direccion" HeaderText="Direccion" 
                    SortExpression="Direccion" />
            </Columns>
        </asp:GridView>
        <asp:SqlDataSource ID="dato_labs" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Laboratorios] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Laboratorios] ([Empresa], [Direccion]) VALUES (@Empresa, @Direccion)" 
            SelectCommand="SELECT [Clave], [Empresa], [Direccion] FROM [Laboratorios] ORDER BY [Empresa]" 
            
            UpdateCommand="UPDATE [Laboratorios] SET [Empresa] = @Empresa, [Direccion] = @Direccion WHERE [Clave] = @Clave" 
            ondeleted="dato_labs_Deleted">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Direccion" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Direccion" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

