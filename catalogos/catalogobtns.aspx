<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catalogobtns.aspx.cs" Inherits="catalogobtns" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div align="center">
        <h3>Permisos de Tipos de Usuarios</h3>
    </div>
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

        <table style="width: 100%;">
            <tr>
                <td colspan="2">
                    <asp:Label ID="Label7" runat="server" BorderStyle="None" Font-Size="Smaller" 
                        
                        Text="Nota: El Tipo de Usuario Recepción no aplica en esta lista, ya que tiene sus propios permisos preconfigurados." 
                        ForeColor="#000099"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label1" runat="server" Text="Tipo de Usuario"></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="Label2" runat="server" Text="Permisos de Menu"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" rowspan="2">
                   <asp:ListBox ID="lstTipousuario" runat="server" CssClass="mGrid" 
                        DataSourceID="DSTipoUsuarios" DataTextField="TipoUsuario" 
                        DataValueField="idTipoUsuario" Height="134px" Width="160px" 
                        AutoPostBack="True"></asp:ListBox>
                    <br />
                    <br />
                    <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>

                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                    <ProgressTemplate>
                        <img src="../images/loading.gif" /> Cargando...</ProgressTemplate>
                    </asp:UpdateProgress>

                    &nbsp;
                    <asp:SqlDataSource ID="DSTipoUsuarios" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        SelectCommand="SELECT idTipoUsuario, TipoUsuario FROM Tbl__TiposUsuarios WHERE (TipoUsuario &lt;&gt; 'RECEPCIÓN') ORDER BY idTipoUsuario">
                    </asp:SqlDataSource>

                </td>
                <td valign="top" align="left">
                    <asp:GridView ID="gvMenus" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataKeyNames="idMenuUsuario" DataSourceID="DSMenus" AllowSorting="true">
                        <Columns>
                            <asp:BoundField DataField="idMenuUsuario" HeaderText="idMenuUsuario" 
                                InsertVisible="False" ReadOnly="True" SortExpression="idMenuUsuario" 
                                Visible="False" />
                            <asp:TemplateField HeaderText="Permiso" SortExpression="permiso">
                                <EditItemTemplate>
                                    <asp:CheckBox ID="CheckBox1" runat="server" Checked='<%# Bind("permiso") %>' />
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPermiso" runat="server" AutoPostBack="True" 
                                        Checked='<%# Bind("permiso") %>' oncheckedchanged="chkPermiso_CheckedChanged" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Menu" SortExpression="Menu">
                                <EditItemTemplate>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Bind("Menu") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Bind("Menu") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Submenu" SortExpression="Submenu">
                                <EditItemTemplate>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Bind("Submenu") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Bind("Submenu") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Submenu2" SortExpression="Submenu2">
                                <EditItemTemplate>
                                    <asp:Label ID="Label6" runat="server" Text='<%# Bind("Submenu2") %>'></asp:Label>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%# Bind("Submenu2") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td>
                    &nbsp;
                    <asp:SqlDataSource ID="DSMenus" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        SelectCommand="SELECT MU.idMenuUsuario, M.Menu, M.Submenu, M.Submenu2, MU.permiso FROM Tbl_MenusTipoUsuarios AS MU INNER JOIN Tbl_Menus AS M ON MU.idmenu = M.idmenu WHERE (MU.idTipoUsuario = @idTipoUsuario) ORDER BY M.Menu, M.idMenu" 
                        UpdateCommand="UPDATE Tbl_MenusTipoUsuarios SET permiso = @permiso WHERE (idMenuUsuario = @idMenuUsuario)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="lstTipousuario" Name="idTipoUsuario" 
                                PropertyName="SelectedValue" />
                        </SelectParameters>
                        <UpdateParameters>
                            <asp:Parameter Name="permiso" />
                            <asp:Parameter Name="idMenuUsuario" />
                        </UpdateParameters>
                    </asp:SqlDataSource>
                </td>
            </tr>
        </table>
       </ContentTemplate>
        </asp:UpdatePanel>
    
    </div>
</asp:Content>

