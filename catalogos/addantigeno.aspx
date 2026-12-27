<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="addantigeno.aspx.cs" Inherits="addantigeno" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <div align="center" >
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <br />
        <div >
            <asp:Label ID="Label16" runat="server" Text="Agregar antígeno" Width="300px"></asp:Label>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Descripcion:" Width="200px"></asp:Label>
            <asp:TextBox ID="txtantigeno" runat="server" CssClass="textos" 
                Height="25px" Width="200px"></asp:TextBox><br />            
            <div>
                <asp:Label ID="Label2" runat="server" Text="Tipo de prueba" Width="200px"></asp:Label>
                <asp:CheckBox ID="cbNormales" runat="server" Text="Normales" Width="100px"/>
                <asp:CheckBox ID="cbAdicionales" runat="server" Text="Adicionales" Width="100px"/>
                <asp:CheckBox ID="cbAlimentos" runat="server" Text="Alimentos" Width="100px"/>
            </div>
            <asp:Button ID="btn_guardar" runat="server" Text="Guardar" CssClass="boton" 
                onclick="btn_guardar_Click" Width="150px"/>
            <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="boton" 
                onclick="btn_regresar_Click" Width="150px"/>
        </div>
        <h2>Catalogo de Antígenos</h2>
        <div id="div1">            
            <asp:Label ID="lbnombre" runat="server" Text="Buscar antígeno:"></asp:Label>
            <asp:TextBox ID="txtnombreantigeno" runat="server" Height="25px" Width="300px" CssClass="textos"></asp:TextBox>
            <asp:ImageButton ID="ibtnbus" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="ibtnbuscar_Click" />            
            <asp:Panel ID="Panel1" runat="server" Height="400px" ScrollBars="Vertical" Width="50%" 
            BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:GridView ID="gvantigenos" runat="server" Width="100%" AutoGenerateColumns="False"                              
                    CssClass="mGrid" DataKeyNames="Clave"
                     onrowcommand="gvantigenos_RowCommand" >
                    <Columns>
                        <%--<asp:CommandField ButtonType="Image" ShowDeleteButton="True" 
                            DeleteImageUrl="~/images/borrar.png" />--%>
                        <asp:TemplateField HeaderText="Eliminar">
                            <ItemTemplate>
                                <asp:ImageButton ID="imgbtn_e" runat="server" ImageUrl="~/images/borrar.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" 
                            ControlStyle-Width="220px">
                        <ControlStyle Width="220px" />
                        </asp:BoundField>
                        <asp:CheckBoxField DataField="Normal" HeaderText="Normal" 
                            SortExpression="Normal" />
                        <asp:CheckBoxField DataField="Adicional" HeaderText="Adicional" 
                            SortExpression="Adicional" />
                        <asp:CheckBoxField DataField="Alimentos" HeaderText="Alimentos" 
                            SortExpression="Alimentos" />
                        <asp:BoundField DataField="Clave" HeaderText="Clave" SortExpression="Clave" />
                        
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
        <div>
            <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>

