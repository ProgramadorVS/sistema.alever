<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catpruebascutaneas.aspx.cs" Inherits="catpruebascutaneas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <div align="center">        
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Pruebas cutaneas</h3>
        <asp:FormView ID="FormView1" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both" Width="406px">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Nombre:
                <asp:TextBox ID="NombreTextBox" runat="server" Text='<%# Bind("Nombre") %>' CssClass="textos" Width="300px"/>
                <br />
                Normal:
                <asp:CheckBox ID="NormalCheckBox" runat="server" 
                    Checked='<%# Bind("Normal") %>' />
                <br />
                Adicional:
                <asp:CheckBox ID="AdicionalCheckBox" runat="server" 
                    Checked='<%# Bind("Adicional") %>' />
                <br />
                Alimentos:
                <asp:CheckBox ID="AlimentosCheckBox" runat="server" 
                    Checked='<%# Bind("Alimentos") %>' />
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
                Nombre:
                <asp:TextBox ID="NombreTextBox" runat="server" Text='<%# Bind("Nombre") %>' CssClass="textos" Width="300px"/>
                <br />
                Normal:
                <asp:CheckBox ID="NormalCheckBox" runat="server" 
                    Checked='<%# Bind("Normal") %>' />
                <br />
                Adicional:
                <asp:CheckBox ID="AdicionalCheckBox" runat="server" 
                    Checked='<%# Bind("Adicional") %>' />
                <br />
                Alimentos:
                <asp:CheckBox ID="AlimentosCheckBox" runat="server" 
                    Checked='<%# Bind("Alimentos") %>' />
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
                Nombre:
                <asp:Label ID="NombreLabel" runat="server" Text='<%# Bind("Nombre") %>' />
                <br />
                Normal:
                <asp:CheckBox ID="NormalCheckBox" runat="server" 
                    Checked='<%# Bind("Normal") %>' Enabled="false" />
                <br />
                Adicional:
                <asp:CheckBox ID="AdicionalCheckBox" runat="server" 
                    Checked='<%# Bind("Adicional") %>' Enabled="false" />
                <br />
                Alimentos:
                <asp:CheckBox ID="AlimentosCheckBox" runat="server" 
                    Checked='<%# Bind("Alimentos") %>' Enabled="false" />
                <br />
                <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                    CommandName="Edit" Text="Editar" />
                &nbsp;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                    CommandName="Delete" Text="Eliminar" />
                &nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </ItemTemplate>
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <RowStyle ForeColor="#000066" />
        </asp:FormView>
        <asp:Panel ID="Panel1" runat="server" Width="700px" Height="350px" 
            ScrollBars="Vertical">
        <asp:GridView ID="gvpruebascut" runat="server" CssClass="mGrid" Width="100%" 
                AutoGenerateColumns="False" DataKeyNames="Clave" 
                DataSourceID="dato_pruebascut">
            <Columns>
                <asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" />
                <asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                    ReadOnly="True" SortExpression="Clave" />
                <asp:BoundField DataField="Nombre" HeaderText="Nombre" 
                    SortExpression="Nombre" />
                <asp:CheckBoxField DataField="Normal" HeaderText="Normal" 
                    SortExpression="Normal" />
                <asp:CheckBoxField DataField="Adicional" HeaderText="Adicional" 
                    SortExpression="Adicional" />
                <asp:CheckBoxField DataField="Alimentos" HeaderText="Alimentos" 
                    SortExpression="Alimentos" />
            </Columns>
        </asp:GridView>
        </asp:Panel>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Pruebas_Cutaneas] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Pruebas_Cutaneas] ([Nombre], [Normal], [Adicional], [Alimentos]) VALUES (@Nombre, @Normal, @Adicional, @Alimentos)" 
            SelectCommand="SELECT [Clave], [Nombre], [Normal], [Adicional], [Alimentos] FROM [Pruebas_Cutaneas] WHERE ([Clave] = @Clave)" 
            
            
            UpdateCommand="UPDATE [Pruebas_Cutaneas] SET [Nombre] = @Nombre, [Normal] = @Normal, [Adicional] = @Adicional, [Alimentos] = @Alimentos WHERE [Clave] = @Clave" 
            ondeleted="SqlDataSource1_Deleted" oninserted="SqlDataSource1_Inserted" 
            onupdated="SqlDataSource1_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Normal" Type="Boolean" />
                <asp:Parameter Name="Adicional" Type="Boolean" />
                <asp:Parameter Name="Alimentos" Type="Boolean" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvpruebascut" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Normal" Type="Boolean" />
                <asp:Parameter Name="Adicional" Type="Boolean" />
                <asp:Parameter Name="Alimentos" Type="Boolean" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_pruebascut" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Pruebas_Cutaneas] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Pruebas_Cutaneas] ([Nombre], [Normal], [Adicional], [Alimentos]) VALUES (@Nombre, @Normal, @Adicional, @Alimentos)" 
            SelectCommand="SELECT [Clave], [Nombre], [Normal], [Adicional], [Alimentos] FROM [Pruebas_Cutaneas] ORDER BY [Clave]" 
            
            UpdateCommand="UPDATE [Pruebas_Cutaneas] SET [Nombre] = @Nombre, [Normal] = @Normal, [Adicional] = @Adicional, [Alimentos] = @Alimentos WHERE [Clave] = @Clave" 
            ondeleted="dato_pruebascut_Deleted">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Normal" Type="Boolean" />
                <asp:Parameter Name="Adicional" Type="Boolean" />
                <asp:Parameter Name="Alimentos" Type="Boolean" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Normal" Type="Boolean" />
                <asp:Parameter Name="Adicional" Type="Boolean" />
                <asp:Parameter Name="Alimentos" Type="Boolean" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        
    </div>
</asp:Content>

