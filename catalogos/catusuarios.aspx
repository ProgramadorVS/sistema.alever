<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catusuarios.aspx.cs" Inherits="catusuarios" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style3
        {
            width: 345px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div>
        <div id="error">
            <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
        </div>


        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        
  

        <div id="formUsuario">
         
            <table>
                <tr>
                    <td align="left">
                         <h2>Nuevo Usuario</h2></td>
                    <td>
                          <h2>Listado de Usuarios</h2></td>
                </tr>
                <tr>
                    <td  valign="top" align="right" rowspan="4">
                         <table>
                <tr>
                    <td align="right">
                        <asp:Label ID="Label4" runat="server" Text="Nombre Usuario:"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtNombreUsuario" runat="server" CssClass="textos" 
                            Height="25px" Width="300px"></asp:TextBox>
                    </td>
                    <td align="left">
                       
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" 
                            ControlToValidate="txtNombreUsuario" ErrorMessage="Es requerido" ForeColor="Red" 
                            ValidationGroup="user">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                             <tr>
                                 <td align="right">
                                     <asp:Label ID="Label1" runat="server" Text="Cuenta:"></asp:Label>
                                 </td>
                                 <td>
                                     <asp:TextBox ID="txtcuenta" runat="server" CssClass="textos" Height="25px" 
                                         Width="300px"></asp:TextBox>
                                 </td>
                                 <td align="left">
                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                                         ControlToValidate="txtcuenta" ErrorMessage="Es requerido" ForeColor="Red" 
                                         ValidationGroup="user">*</asp:RequiredFieldValidator>
                                 </td>
                             </tr>
                <tr>
                    <td align="right">
                      <asp:Label ID="Label3" runat="server" Text="Password:"></asp:Label>
                    </td>
                    <td>
                                 <asp:TextBox ID="txtpass" runat="server" MaxLength="20" CssClass="textos" Height="25px" Width="100px" TextMode="Password"></asp:TextBox>
            <asp:TextBox ID="txtpass2" runat="server" MaxLength="20" CssClass="textos" Height="25px" Width="100px" TextMode="Password"></asp:TextBox>
                    </td>
                    <td align="left">
                      
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                ErrorMessage="Es requerido" ControlToValidate="txtpass" ValidationGroup="user" 
                            ForeColor="Red">*</asp:RequiredFieldValidator>
            <asp:CompareValidator ID="CompareValidator1" runat="server" 
                ErrorMessage="Las contraseñas no conincide" ControlToCompare="txtpass" 
                            ControlToValidate="txtpass2" ValidationGroup="user" ForeColor="Red">*</asp:CompareValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" align="right">
                       
                         <asp:Label ID="Label2" runat="server" Text="Tipo de cuenta"></asp:Label>

                    </td>
                    <td valign="top">
                        <asp:DropDownList ID="lstTipousuario" runat="server" CssClass="mGrid" 
                            DataSourceID="DSTipoUsuariosSelecciona" DataTextField="TipoUsuario" 
                            DataValueField="idTipoUsuario">
                        </asp:DropDownList>
                    </td>
                    <td align="left">
                        <asp:RangeValidator ID="RangeValidator1" runat="server" 
                            ControlToValidate="lstTipousuario" ErrorMessage="* " 
                            ForeColor="Red" MaximumValue="100" MinimumValue="1" Type="Integer" 
                            ValidationGroup="user"></asp:RangeValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                       
                    <asp:SqlDataSource ID="DSTipoUsuarios" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        
                        
                             SelectCommand="SELECT idTipoUsuario, TipoUsuario FROM Tbl__TiposUsuarios  ORDER BY idTipoUsuario">
                    </asp:SqlDataSource>

                    <asp:SqlDataSource ID="DSTipoUsuariosSelecciona" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        
                        
                             
                            SelectCommand="SELECT DISTINCT '0' AS idTipoUsuario, '[ Selecciona ]' AS TipoUsuario FROM Tbl__TiposUsuarios UNION ALL SELECT idTipoUsuario, TipoUsuario FROM Tbl__TiposUsuarios AS Tbl__TiposUsuarios_1 ORDER BY idTipoUsuario">
                    </asp:SqlDataSource>

                        <asp:SqlDataSource ID="DSListadoUsuarios" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                            
                            SelectCommand="SELECT Usuarios.Registro, Usuarios.Cuenta, Usuarios.Password, Usuarios.idTipoUsuario, Tbl__TiposUsuarios.TipoUsuario, Usuarios.NombreUsuario FROM Usuarios INNER JOIN Tbl__TiposUsuarios ON Usuarios.idTipoUsuario = Tbl__TiposUsuarios.idTipoUsuario" 
                            DeleteCommand="DELETE FROM Usuarios WHERE (Registro = @Registro)"                    
                            UpdateCommand="UPDATE Usuarios SET Cuenta = @Cuenta, Password = @Password, idTipoUsuario = @idTipoUsuario, NombreUsuario = @NombreUsuario WHERE (Registro = @Registro)">
                            <DeleteParameters>
                                <asp:Parameter Name="Registro" />
                            </DeleteParameters>
                            <UpdateParameters>
                                <asp:Parameter Name="Cuenta" />
                                <asp:Parameter Name="Password" />
                                <asp:Parameter Name="idTipoUsuario" />
                                <asp:Parameter Name="NombreUsuario" />
                                <asp:Parameter Name="Registro" />
                            </UpdateParameters>
                        </asp:SqlDataSource>

                    </td>
                    <td>
            <asp:Button ID="btn_guardar" runat="server" Text="Guardar" CssClass="boton" 
                Width="150px" onclick="btn_guardar_Click" ValidationGroup="user"/>
            <asp:Button ID="btn_regresar" runat="server" Text="Cancelar" CssClass="boton" 
                Width="150px" onclick="btn_regresar_Click"/>
                    </td>
                    <td>
                        &nbsp;</td>
                </tr>
                </table>
                      
                      </td>
                    <td rowspan="4" valign="top">
                        <asp:GridView ID="gvListadoUsuarios" runat="server" AutoGenerateColumns="False" 
                            CssClass="mGrid" DataKeyNames="Registro" DataSourceID="DSListadoUsuarios" 
                            AllowSorting="True">
                            <Columns>
                                <asp:TemplateField ShowHeader="False">
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" 
                                            CommandName="Update" Text="Actualizar"></asp:LinkButton>
                                        &nbsp;<asp:LinkButton ID="LinkButton2" runat="server" CausesValidation="False" 
                                            CommandName="Cancel" Text="Cancelar"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                                     <asp:ImageButton ID="ImageButton1" runat="server"  CommandName="Edit"  ImageUrl="../images/editar.png" ToolTip="Editar Usuario"/>
                                        <asp:ImageButton ID="ImageButton2" runat="server"  CommandName="Delete"  ImageUrl="../images/eliminarvacuna.png" ToolTip="Eliminar Usuario"/>
    <cc1:ConfirmButtonExtender ID="Button1_ConfirmButtonExtender" runat="server"
ConfirmText="Seguro que desea eliminar el Usuario?" Enabled="True" TargetControlID="ImageButton2"> </cc1:ConfirmButtonExtender>


                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Registro" HeaderText="Registro" 
                                    InsertVisible="False" ReadOnly="True" SortExpression="Registro" 
                                    Visible="False" />
                                <asp:BoundField DataField="NombreUsuario" HeaderText="Nombre Usuario" 
                                    SortExpression="NombreUsuario" />
                                <asp:BoundField DataField="Cuenta" HeaderText="Cuenta" 
                                    SortExpression="Cuenta" />
                                <asp:BoundField DataField="Password" HeaderText="Password" 
                                    SortExpression="Password" />
                                <asp:TemplateField HeaderText="Tipo Usuario" SortExpression="idTipoUsuario">
                                    <EditItemTemplate>
                                        <asp:DropDownList ID="comboAdd" runat="server" DataSourceID="DSTipoUsuarios" 
                                            DataTextField="TipoUsuario" DataValueField="idTipoUsuario" 
                                            SelectedValue='<%# Bind("idTipoUsuario") %>'>
                                        </asp:DropDownList>
                                    </EditItemTemplate>
                                    <ItemTemplate>
                                        <asp:DropDownList ID="ComboItem" runat="server" DataSourceID="DSTipoUsuarios" 
                                            DataTextField="TipoUsuario" DataValueField="idTipoUsuario" Enabled="False" 
                                            SelectedValue='<%# Bind("idTipoUsuario") %>'>
                                        </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                
               
                </table>
            </table>
  
           
        </div>        
    
            
        </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    
</asp:Content>

