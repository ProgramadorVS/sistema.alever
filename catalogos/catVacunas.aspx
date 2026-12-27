<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catVacunas.aspx.cs" Inherits="catVacunas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .style1
        {
            width: 16px;
            height: 16px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <br />
    <br />
   
    <div align="center">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
        <h3>Catálogo de Vacunas</h3>
        <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                <ProgressTemplate>
                    <img alt="" class="style1" src="../images/loading.gif" />
                    <asp:Label ID="Label2" runat="server" 
                        Text="Espere un momento, Se estan actualizando los valores de todos los pacientes." 
                        ForeColor="#0000CC"></asp:Label>
                </ProgressTemplate>
            </asp:UpdateProgress>
        <asp:GridView ID="gvVacunas" runat="server" 
            AutoGenerateColumns="False" CssClass="mGrid" DataKeyNames="IdTipoVacuna" 
            DataSourceID="dato_Vacunas" >
            <Columns>
                <asp:CommandField ShowEditButton="True" CancelText="Cancela" 
                    DeleteText="Borrar" EditText="Cambiar" UpdateText="Modificar" />
                <asp:BoundField DataField="IdTipoVacuna" HeaderText="IdTipoVacuna" 
                    ReadOnly="True" SortExpression="IdTipoVacuna" Visible="False" />
                <asp:TemplateField HeaderText="Nombre Vacuna" SortExpression="Nombre">
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("Nombre") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("Nombre") %>'></asp:Label>
                    </EditItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Total" SortExpression="TotalVacuna">
                    <ItemTemplate>
                      <center><asp:Label ID="Label3" runat="server"  ToolTip="Total de Vacunas para tener todas"  Text='<%# Bind("TotalVacuna") %>'></asp:Label></center>  
                    </ItemTemplate>
                    <EditItemTemplate>
                     <center>   <asp:TextBox ID="TextBox3" style="text-align:center"  runat="server" width="50px"   ToolTip="Total de Vacunas para tener todas" Text='<%# Bind("TotalVacuna") %>'></asp:TextBox></center>  
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        
            
        
        <asp:SqlDataSource ID="dato_Vacunas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
           
           
            SelectCommand="SELECT [IdTipoVacuna], [Nombre], [Descripcion], [TotalVacuna] FROM [VacunaTipo] ORDER BY [IdTipoVacuna]" 
            
            UpdateCommand="UPDATE [VacunaTipo] SET [Nombre] = @Nombre, [Descripcion] = @Descripcion, [TotalVacuna] = @TotalVacuna WHERE [IdTipoVacuna] = @IdTipoVacuna" >
            <DeleteParameters>
                <asp:Parameter Name="IdTipoVacuna" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="IdTipoVacuna" Type="Int32" />
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Descripcion" Type="String" />
                <asp:Parameter Name="TotalVacuna" Type="Int32" />
            </InsertParameters>
            <UpdateParameters>
                <asp:Parameter Name="Nombre" Type="String" />
                <asp:Parameter Name="Descripcion" Type="String" />
                <asp:Parameter Name="TotalVacuna" Type="Int32" />
                <asp:Parameter Name="IdTipoVacuna" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
        </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</asp:Content>

