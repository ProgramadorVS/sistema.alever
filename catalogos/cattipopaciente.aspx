<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="cattipopaciente.aspx.cs" Inherits="cattipopaciente" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" href="css/styleprincipal.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    
    <div align="center">
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Tipo de paciente</h3>
        <asp:FormView ID="FormView1" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both" Height="179px" Width="545px">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Empresa:
                <asp:TextBox ID="EmpresaTextBox" runat="server" Text='<%# Bind("Empresa") %>' CssClass="textos" Width="400px"/>
                <br />
                Bancario:
                <asp:CheckBox ID="BancarioCheckBox" runat="server" 
                    Checked='<%# Bind("Bancario") %>' />
                <br />
                Aseguradora:
                <asp:CheckBox ID="AseguradoraCheckBox" runat="server" 
                    Checked='<%# Bind("Aseguradora") %>' />
                <br />
                Universidad:
                <asp:CheckBox ID="UniversidadCheckBox" runat="server" 
                    Checked='<%# Bind("Universidad") %>' />
                <br />
                Particular:
                <asp:CheckBox ID="ParticularCheckBox" runat="server" 
                    Checked='<%# Bind("Particular") %>' />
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
                Empresa:
                <asp:TextBox ID="EmpresaTextBox" runat="server" Text='<%# Bind("Empresa") %>' CssClass="textos" Width="400px"/>
                <br />
                Bancario:
                <asp:CheckBox ID="BancarioCheckBox" runat="server" 
                    Checked='<%# Bind("Bancario") %>' />
                <br />
                Aseguradora:
                <asp:CheckBox ID="AseguradoraCheckBox" runat="server" 
                    Checked='<%# Bind("Aseguradora") %>' />
                <br />
                Universidad:
                <asp:CheckBox ID="UniversidadCheckBox" runat="server" 
                    Checked='<%# Bind("Universidad") %>' />
                <br />
                Particular:
                <asp:CheckBox ID="ParticularCheckBox" runat="server" 
                    Checked='<%# Bind("Particular") %>' />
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
                Bancario:
                <asp:CheckBox ID="BancarioCheckBox" runat="server" 
                    Checked='<%# Bind("Bancario") %>' Enabled="false" />
                <br />
                Aseguradora:
                <asp:CheckBox ID="AseguradoraCheckBox" runat="server" 
                    Checked='<%# Bind("Aseguradora") %>' Enabled="false" />
                <br />
                Universidad:
                <asp:CheckBox ID="UniversidadCheckBox" runat="server" 
                    Checked='<%# Bind("Universidad") %>' Enabled="false" />
                <br />
                Particular:
                <asp:CheckBox ID="ParticularCheckBox" runat="server" 
                    Checked='<%# Bind("Particular") %>' Enabled="false" />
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
        <asp:Panel ID="Panel1" runat="server" Width="1000px" Height="350px" 
            ScrollBars="Vertical">
            <asp:GridView ID="gvtipopaciente" runat="server" AutoGenerateColumns="False" 
            DataKeyNames="Clave" DataSourceID="dato_tipopaciente" CssClass="mGrid" 
                Width="100%" >
                <Columns>                    
                    <asp:CommandField ShowSelectButton="True" ShowDeleteButton="True" />
                    <asp:BoundField DataField="Empresa" HeaderText="Empresa" 
                    SortExpression="Empresa" />
                    <asp:CheckBoxField DataField="Bancario" HeaderText="Bancario" 
                    SortExpression="Bancario" />
                    <asp:CheckBoxField DataField="Aseguradora" HeaderText="Aseguradora" 
                    SortExpression="Aseguradora" />
                    <asp:CheckBoxField DataField="Universidad" HeaderText="Universidad" 
                    SortExpression="Universidad" />
                    <asp:CheckBoxField DataField="Particular" HeaderText="Particular" 
                    SortExpression="Particular" />
                </Columns>
            </asp:GridView>
        </asp:Panel>
        <asp:SqlDataSource ID="dato_tipopaciente" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT [Clave], [Empresa], [Bancario], [Aseguradora], [Universidad],Particular FROM [Tipo_paciente] ORDER BY [Empresa]" 
            DeleteCommand="DELETE FROM Tipo_paciente WHERE (Clave = @Clave)">
            <DeleteParameters>
                <asp:Parameter Name="Clave" />
            </DeleteParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Tipo_paciente] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Tipo_paciente] ([Empresa], [Bancario], [Aseguradora], [Universidad],Particular) VALUES (@Empresa, @Bancario, @Aseguradora, @Universidad,@Particular)" 
            SelectCommand="SELECT [Clave], [Empresa], [Bancario], [Aseguradora], [Universidad],Particular FROM [Tipo_paciente] WHERE ([Clave] = @Clave)" 
            UpdateCommand="UPDATE [Tipo_paciente] SET [Empresa] = @Empresa, [Bancario] = @Bancario, [Aseguradora] = @Aseguradora, [Universidad] = @Universidad, Particular=@Particular WHERE [Clave] = @Clave" 
            ondeleted="SqlDataSource1_Deleted" oninserted="SqlDataSource1_Inserted" 
            onupdated="SqlDataSource1_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Bancario" Type="Boolean" />
                <asp:Parameter Name="Aseguradora" Type="Boolean" />
                <asp:Parameter Name="Universidad" Type="Boolean" />
                <asp:Parameter Name="Particular" Type="Boolean" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvtipopaciente" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Empresa" Type="String" />
                <asp:Parameter Name="Bancario" Type="Boolean" />
                <asp:Parameter Name="Aseguradora" Type="Boolean" />
                <asp:Parameter Name="Universidad" Type="Boolean" />
                <asp:Parameter Name="Particular" Type="Boolean" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </div>
    
</asp:Content>

