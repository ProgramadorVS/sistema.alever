<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catpacientes.aspx.cs" Inherits="catpacientes" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div>
       
        <div id="catpacientes">
            <h2>Pacientes</h2>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                    <div id="error">
       * Solo Podrá eliminar a los pacientes que NO se hayan usado antes
            <asp:Label ID="lb_error" runat="server" Text="" ForeColor="Red"></asp:Label>
        </div> 
            <asp:Panel ID="Panel1" runat="server" Height="500px" ScrollBars="Vertical" Width="99%" BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:GridView ID="gvpacientes" runat="server" Width="85%"
                    CssClass="mGrid" DataKeyNames="Expediente" 
                    AllowPaging="True" 
                    AllowSorting="True" AutoGenerateColumns="False" DataSourceID="DSPacientes" 
                    PageSize="16" onrowdeleted="gvpacientes_RowDeleted" >
                    <Columns>
                        <asp:TemplateField ShowHeader="False">
                            <ItemTemplate>
                                 <asp:ImageButton ID="ImageButton2" runat="server"  CommandName="Delete"  ImageUrl="../images/eliminarvacuna.png" ToolTip="Eliminar paciente (Solo si es NUEVO)"/>
    <cc1:ConfirmButtonExtender ID="Button1_ConfirmButtonExtender" runat="server"
ConfirmText="Seguro que desea eliminar el Paciente. OJO: Solo se podrá Eliminar si es NUEVO sin ninguna consulta" Enabled="True" TargetControlID="ImageButton2"> </cc1:ConfirmButtonExtender>
                                
                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Expediente" HeaderText="Expediente" 
                            InsertVisible="False" ReadOnly="True" SortExpression="Expediente" />
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" 
                            SortExpression="Nombre" />
                        <asp:BoundField DataField="Sexo" HeaderText="Sexo" ReadOnly="True" 
                            SortExpression="Sexo" />
                        <asp:BoundField DataField="Ingreso" HeaderText="Ingreso" ReadOnly="True" 
                            SortExpression="Ingreso" />
                        <asp:BoundField DataField="Nacimiento" HeaderText="Nacimiento" ReadOnly="True" 
                            SortExpression="Nacimiento" />
                        <asp:BoundField DataField="Ciudad" HeaderText="Ciudad" 
                            SortExpression="Ciudad" />
                    </Columns>
                </asp:GridView>                
                <asp:SqlDataSource ID="DSPacientes" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    DeleteCommand="DELETE FROM Datos_generales WHERE (Expediente = @Expediente)" 
                    SelectCommand="SELECT Expediente, Nombre, (CASE Sexo WHEN 1 THEN 'HOMBRE' WHEN 0 THEN 'MUJER' END) AS Sexo, CONVERT (varchar, tFing, 103) AS Ingreso, CONVERT (varchar, tFnac, 103) AS Nacimiento, Ciudad FROM Datos_generales ORDER BY Expediente DESC">
                    <DeleteParameters>
                        <asp:Parameter Name="Expediente" />
                    </DeleteParameters>
                </asp:SqlDataSource>
            </asp:Panel>

            </ContentTemplate>
            </asp:UpdatePanel>
        </div>        
    </div>
</asp:Content>

