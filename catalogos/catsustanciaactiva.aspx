<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catsustanciaactiva.aspx.cs" Inherits="catsustanciaactiva" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div align="center">
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Sistancia acrtiva</h3>
        <asp:FormView ID="FormView1" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both" Width="491px" Height="85px">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Sustancia activa:
                <asp:TextBox ID="Sustancia_activaTextBox" runat="server" 
                    Text='<%# Bind("Sustancia_activa") %>' CssClass="textos" Width="350px"/>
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
                Sustancia activa:
                <asp:TextBox ID="Sustancia_activaTextBox" runat="server" 
                    Text='<%# Bind("Sustancia_activa") %>' CssClass="textos" Width="350px"/>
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
                Sustancia activa:
                <asp:Label ID="Sustancia_activaLabel" runat="server" 
                    Text='<%# Bind("Sustancia_activa") %>' />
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
        <asp:Panel ID="Panel1" runat="server" Width="800px" Height="410px" 
            ScrollBars="Vertical">
            <asp:GridView ID="gvsusatanciaactiva" runat="server" 
                AutoGenerateColumns="False" CssClass="mGrid" DataKeyNames="Clave" 
                DataSourceID="dato_sistancias" Width="100%">
                <Columns>
                    <asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" />
                    <asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                        ReadOnly="True" SortExpression="Clave" />
                    <asp:BoundField DataField="Sustancia_activa" HeaderText="Sustancia_activa" 
                        SortExpression="Sustancia_activa" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="dato_sistancias" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Sustancia_Activa] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Sustancia_Activa] ([Sustancia_activa]) VALUES (@Sustancia_activa)" 
                SelectCommand="SELECT [Clave], [Sustancia_activa] FROM [Sustancia_Activa] ORDER BY [Clave]"                 
                UpdateCommand="UPDATE [Sustancia_Activa] SET [Sustancia_activa] = @Sustancia_activa WHERE [Clave] = @Clave" 
                ondeleted="dato_sistancias_Deleted">
                <DeleteParameters>
                    <asp:Parameter Name="Clave" Type="Int32" />
                </DeleteParameters>
                <InsertParameters>
                    <asp:Parameter Name="Sustancia_activa" Type="String" />
                </InsertParameters>
                <UpdateParameters>
                    <asp:Parameter Name="Sustancia_activa" Type="String" />
                    <asp:Parameter Name="Clave" Type="Int32" />
                </UpdateParameters>
            </asp:SqlDataSource>
        </asp:Panel>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Sustancia_Activa] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Sustancia_Activa] ([Sustancia_activa]) VALUES (@Sustancia_activa)" 
            SelectCommand="SELECT [Clave], [Sustancia_activa] FROM [Sustancia_Activa] WHERE ([Clave] = @Clave) ORDER BY [Clave]" 
            UpdateCommand="UPDATE [Sustancia_Activa] SET [Sustancia_activa] = @Sustancia_activa WHERE [Clave] = @Clave" 
            ondeleted="SqlDataSource1_Deleted" oninserted="SqlDataSource1_Inserted" 
            onupdated="SqlDataSource1_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Sustancia_activa" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvsusatanciaactiva" Name="Clave" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Sustancia_activa" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </div>
</asp:Content>

