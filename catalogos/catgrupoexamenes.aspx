<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catgrupoexamenes.aspx.cs" Inherits="catgrupoexamenes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .mGrid
        {}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <br />
    <br />
    <br />
    <br />       
    <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
    <asp:Panel ID="Panel1" runat="server" Height="580px" ScrollBars="Vertical">    
    <div align="center">
        <div id="grupoexagab">
        <h2>Grupo Examenes Gabinestes</h2>
        <asp:FormView ID="FormView1" runat="server" AllowPaging="True" Width="350px"
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both">
            <EditItemTemplate>
                Clave:
                <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                <br />
                Nombre Grupo:
                <asp:TextBox ID="NombreGrupoTextBox" runat="server" 
                    Text='<%# Bind("NombreGrupo") %>' CssClass="textos" Width="300px"/>
                <br />
                <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                    CommandName="Update" Text="Actualizar" />
                &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" />
            </EditItemTemplate>
            <EmptyDataTemplate>
                <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </EmptyDataTemplate>
            <EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
            <InsertItemTemplate>
                Clave:
                <asp:TextBox ID="ClaveTextBox" runat="server" 
                    Text='<%# Bind("Clave") %>' CssClass="textos" Width="300px"/>
                <br />
                Nombre Grupo:
                <asp:TextBox ID="NombreGrupoTextBox" runat="server" 
                    Text='<%# Bind("NombreGrupo") %>' CssClass="textos" Width="300px"/>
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
                Nombre Grupo:
                <asp:Label ID="NombreGrupoLabel" runat="server" 
                    Text='<%# Bind("NombreGrupo") %>' />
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
        <asp:GridView ID="gvgrupoexamenes" runat="server" AllowPaging="True" 
                AutoGenerateColumns="False" CssClass="mGrid" DataKeyNames="Clave" 
                DataSourceID="dato_grupoexamenes" Width="350px" 
                onselectedindexchanged="gvgrupoexamenes_SelectedIndexChanged">
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="Clave" HeaderText="Clave" ReadOnly="True" 
                    SortExpression="Clave" />
                <asp:BoundField DataField="NombreGrupo" HeaderText="NombreGrupo" 
                    SortExpression="NombreGrupo" />
            </Columns>
        </asp:GridView>
        <div>
            <h4>Agregar examen al grupo seleccionado</h4>
            <div>
                <asp:Label ID="Label7" runat="server" Text="Grupo:" Width="110px" CssClass="labels"></asp:Label>
                <asp:Label ID="lbgrupoexagab" runat="server" Text="" Width="110px" CssClass="labels"></asp:Label>
                <asp:Label ID="lbnogrupoexagab" runat="server" Text="" Width="110px" CssClass="labels"></asp:Label>
            </div>
            <div>
                <asp:Label ID="Label1" runat="server" Text="Examen:" Width="110px" CssClass="labels"></asp:Label>
                <asp:DropDownList ID="ddlexamenes" runat="server" DataSourceID="datos_exagab" 
                    DataTextField="Examen" DataValueField="Clave" Width="200px" CssClass="textos" >
                </asp:DropDownList>
                <asp:Button ID="btnguardarexagab" runat="server" Text="Guardar" CssClass="boton" onclick="btnguardarexagab_Click" Width="150px" />              
            </div>
            <h4>Examen en el grupo seleccionado</h4>
            <asp:GridView ID="gvexaengruposgab" runat="server" AllowPaging="True" 
                    AutoGenerateColumns="False" CssClass="mGrid" DataKeyNames="Clave" 
                    DataSourceID="datos_exagrupoexagab" Width="350px">
                <Columns>
                    <asp:CommandField ShowDeleteButton="True" />
                    <asp:BoundField DataField="Examen" HeaderText="Examen" SortExpression="Examen" />
                </Columns>
            </asp:GridView>
        </div>                    
        <asp:SqlDataSource ID="datos_exagab" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Gabinete] 
                            Where Clave not in (
                                            SELECT g.Examen FROM Examenes_Gabinete_Grupo g
                                                        Where g.Grupo=@Grupo
                            )
                            ORDER BY [Clave]">
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgrupoexamenes" Name="Grupo" 
                    PropertyName="SelectedValue" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="datos_exagrupoexagab" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Examenes_Gabinete_Grupo] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Examenes_Gabinete_Grupo] ([Grupo], [Examen]) VALUES (@Grupo, @Examen)" 
            SelectCommand="SELECT g.Clave, e.Examen FROM Examenes_Gabinete_Grupo g
                            JOIN Examenes_Gabinete e on g.Examen=e.Clave
                            Where g.Grupo=@Grupo
                            ORDER BY Clave" 
            
                UpdateCommand="UPDATE [Examenes_Gabinete_Grupo] SET [Grupo] = @Grupo, [Examen] = @Examen WHERE [Clave] = @Clave" 
                ondeleted="datos_exagrupoexagab_Deleted">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Grupo" Type="Int32" />
                <asp:Parameter Name="Examen" Type="Int32" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgrupoexamenes" Name="Grupo" 
                    PropertyName="SelectedValue" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Grupo" Type="Int32" />
                <asp:Parameter Name="Examen" Type="Int32" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_grupoexamenes" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Grupos_Gabinete] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Grupos_Gabinete] ([Clave], [NombreGrupo]) VALUES (@Clave, @NombreGrupo)" 
            SelectCommand="SELECT [Clave], [NombreGrupo] FROM [Grupos_Gabinete] ORDER BY [Clave]" 
            UpdateCommand="UPDATE [Grupos_Gabinete] SET [NombreGrupo] = @NombreGrupo WHERE [Clave] = @Clave">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
                <asp:Parameter Name="NombreGrupo" Type="String" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="NombreGrupo" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource1" runat="server"  
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Grupos_Gabinete] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Grupos_Gabinete] ([Clave], [NombreGrupo]) VALUES (@Clave, @NombreGrupo)" 
            SelectCommand="SELECT [Clave], [NombreGrupo] FROM [Grupos_Gabinete] WHERE ([Clave] = @Clave)"
            UpdateCommand="UPDATE [Grupos_Gabinete] SET [NombreGrupo] = @NombreGrupo WHERE [Clave] = @Clave" 
            ondeleted="SqlDataSource1_Deleted" oninserted="SqlDataSource1_Inserted" 
                onupdated="SqlDataSource1_Updated">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
                <asp:Parameter Name="NombreGrupo" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgrupoexamenes" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="NombreGrupo" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        </div >
        <div id="grupoexalab">
        <h2>Grupo Examenes Laboratorio</h2>
        <asp:FormView ID="FormView2" runat="server" AllowPaging="True" Width="350px"
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource2" 
            GridLines="Both">
             <EditItemTemplate>
                 Clave:
                 <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
                 <br />
                 Nombre Grupo:
                 <asp:TextBox ID="NombreGrupoTextBox" runat="server" 
                     Text='<%# Bind("NombreGrupo") %>' CssClass="textos" Width="300px"/>
                 <br />
                 <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                     CommandName="Update" Text="Actualizar" />
                 &nbsp;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                     CausesValidation="False" CommandName="Cancel" Text="Cancelar" />
             </EditItemTemplate>
             <EmptyDataTemplate>
                <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" />
            </EmptyDataTemplate>
            <EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
             <InsertItemTemplate>
                 Clave:
                 <asp:TextBox ID="ClaveTextBox" runat="server" Text='<%# Bind("Clave") %>' CssClass="textos" Width="300px"/>
                 <br />
                 Nombre Grupo:
                 <asp:TextBox ID="NombreGrupoTextBox" runat="server" 
                     Text='<%# Bind("NombreGrupo") %>' CssClass="textos" Width="300px"/>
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
                 Nombre Grupo:
                 <asp:Label ID="NombreGrupoLabel" runat="server" 
                     Text='<%# Bind("NombreGrupo") %>' />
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
        <asp:GridView ID="gvgruposexalabs" runat="server" AutoGenerateColumns="False" CssClass="mGrid"
            DataKeyNames="Clave" DataSourceID="SqlDataSource3" Width="350px" 
            AllowPaging="True" 
            onselectedindexchanged="gvgruposexalabs_SelectedIndexChanged">
            <Columns>
                <asp:CommandField ShowSelectButton="True" />
                <asp:BoundField DataField="Clave" HeaderText="Clave" ReadOnly="True" 
                    SortExpression="Clave" />
                <asp:BoundField DataField="NombreGrupo" HeaderText="NombreGrupo" 
                    SortExpression="NombreGrupo" />
            </Columns>
        </asp:GridView>
        <div>
            <h4>Agregar examen al grupo seleccionado</h4>
            <div>
                <asp:Label ID="Label2" runat="server" Text="Grupo:" Width="110px" CssClass="labels"></asp:Label>
                <asp:Label ID="lbgrupolab" runat="server" Text="" Width="110px" CssClass="labels"></asp:Label>
                <asp:Label ID="lbnogrupolab" runat="server" Text="" Width="110px" CssClass="labels"></asp:Label>
            </div>
            <div>
                <asp:Label ID="Label5" runat="server" Text="Examen:" Width="110px" CssClass="labels"></asp:Label>
                <asp:DropDownList ID="ddlexamenlab" runat="server" DataSourceID="dato_exanogruplabs" 
                    DataTextField="Examen" DataValueField="Clave" Width="200px" CssClass="textos" >
                </asp:DropDownList>                
                <asp:Button ID="btnactulizar" runat="server" Text="Guardar" CssClass="boton" onclick="btnactulizar_Click" Width="150px" />
            </div>
            <h4>Examen en el grupo seleccionado</h4>
            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" CssClass="mGrid" 
                DataSourceID="SqlDataSource4" Width="350px" AllowPaging="True" DataKeyNames="Clave">
                <Columns>
                    <asp:CommandField ShowDeleteButton="True" />
                    <asp:BoundField DataField="Examen" HeaderText="Examen" 
                        SortExpression="Examen" />
                </Columns>
            </asp:GridView>                             
        </div>
        <asp:SqlDataSource ID="SqlDataSource2" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Grupos_Laboratorio] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Grupos_Laboratorio] ([Clave], [NombreGrupo]) VALUES (@Clave, @NombreGrupo)" 
            SelectCommand="SELECT [Clave], [NombreGrupo] FROM [Grupos_Laboratorio] WHERE ([Clave] = @Clave)"
            
                
                UpdateCommand="UPDATE [Grupos_Laboratorio] SET [NombreGrupo] = @NombreGrupo WHERE [Clave] = @Clave" 
                ondeleted="SqlDataSource2_Deleted" onupdated="SqlDataSource2_Updated" 
                oninserted="SqlDataSource2_Inserted">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
                <asp:Parameter Name="NombreGrupo" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgruposexalabs" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="NombreGrupo" Type="String" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource5" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Laboratorio] 
                            Where Examen not in (SELECT el.Examen FROM Examenes_Laboratorio_Grupo elg
                            JOIN Grupos_Laboratorio gl on elg.Grupo=gl.Clave 
                            JOIN Examenes_Laboratorio el on elg.Examen=el.Clave
                            Where elg.Grupo=@clvGrupo)">
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgruposexalabs" Name="clvGrupo" 
                    PropertyName="SelectedValue" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource4" runat="server"
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" SelectCommand="SELECT elg.Clave, el.Examen FROM Examenes_Laboratorio_Grupo elg
                JOIN Examenes_Laboratorio el on elg.Examen=el.Clave Where elg.Grupo=@clvGrupo"                 
            DeleteCommand="DELETE FROM [Examenes_Laboratorio_Grupo] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Examenes_Laboratorio_Grupo] ([Grupo], [Examen]) VALUES (@Grupo, @Examen)" 
            ondeleted="SqlDataSource4_Deleted" 
            UpdateCommand="UPDATE [Examenes_Laboratorio_Grupo] SET [Grupo] = @Grupo, [Examen] = @Examen WHERE [Clave] = @Clave">
            <DeleteParameters>
                <asp:Parameter Name="Clave" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Grupo" Type="Int32" />
                <asp:Parameter Name="Examen" Type="Int32" />
            </InsertParameters>
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgruposexalabs" Name="clvGrupo" 
                    PropertyName="SelectedValue" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="Grupo" Type="Int32" />
                <asp:Parameter Name="Examen" Type="Int32" />
                <asp:Parameter Name="Clave" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Clave], [NombreGrupo] FROM [Grupos_Laboratorio]">
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="dato_exanogruplabs" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Laboratorio]
                        Where Clave not in (
                                SELECT elg.Examen FROM Examenes_Laboratorio_Grupo elg                     
                                            Where elg.Grupo=@clvGrupo
                        )">
            <SelectParameters>
                <asp:ControlParameter ControlID="gvgruposexalabs" Name="clvGrupo" 
                    PropertyName="SelectedValue" />
            </SelectParameters>
        </asp:SqlDataSource>
        </div>
    </div>
    </asp:Panel>
</asp:Content>

