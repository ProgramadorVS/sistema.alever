<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catpaciente.aspx.cs" Inherits="catpaciente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
        DataKeyNames="Expediente" DataSourceID="SqlDataSource1">
        <Columns>
            <asp:BoundField DataField="Expediente" HeaderText="Expediente" 
                InsertVisible="False" ReadOnly="True" SortExpression="Expediente" />
            <asp:BoundField DataField="Nombre" HeaderText="Nombre" 
                SortExpression="Nombre" />
            <asp:CheckBoxField DataField="Sexo" HeaderText="Sexo" SortExpression="Sexo" />
            <asp:BoundField DataField="tFing" HeaderText="tFing" SortExpression="tFing" />
            <asp:BoundField DataField="tFnac" HeaderText="tFnac" SortExpression="tFnac" />
            <asp:BoundField DataField="Direccion" HeaderText="Direccion" 
                SortExpression="Direccion" />
            <asp:BoundField DataField="Ciudad" HeaderText="Ciudad" 
                SortExpression="Ciudad" />
            <asp:BoundField DataField="cp" HeaderText="cp" SortExpression="cp" />
            <asp:BoundField DataField="Estado" HeaderText="Estado" 
                SortExpression="Estado" />
            <asp:BoundField DataField="Pais" HeaderText="Pais" SortExpression="Pais" />
            <asp:BoundField DataField="Ocupacion" HeaderText="Ocupacion" 
                SortExpression="Ocupacion" />
            <asp:BoundField DataField="Telefono" HeaderText="Telefono" 
                SortExpression="Telefono" />
            <asp:BoundField DataField="Bip" HeaderText="Bip" SortExpression="Bip" />
            <asp:BoundField DataField="email" HeaderText="email" SortExpression="email" />
            <asp:BoundField DataField="TipoPaciente" HeaderText="TipoPaciente" 
                SortExpression="TipoPaciente" />
            <asp:BoundField DataField="Edad0" HeaderText="Edad0" SortExpression="Edad0" />
            <asp:BoundField DataField="Edad1" HeaderText="Edad1" SortExpression="Edad1" />
            <asp:BoundField DataField="nFing" HeaderText="nFing" SortExpression="nFing" />
            <asp:BoundField DataField="nFnac" HeaderText="nFnac" SortExpression="nFnac" />
            <asp:CheckBoxField DataField="Borrado" HeaderText="Borrado" 
                SortExpression="Borrado" />
            <asp:BoundField DataField="pendienteconsulta" HeaderText="pendienteconsulta" 
                SortExpression="pendienteconsulta" />
            <asp:CheckBoxField DataField="pendiente" HeaderText="pendiente" 
                SortExpression="pendiente" />
            <asp:CheckBoxField DataField="nuevoing" HeaderText="nuevoing" 
                SortExpression="nuevoing" />
        </Columns>
    </asp:GridView>
    <asp:SqlDataSource ID="SqlDataSource1" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT * FROM [Datos_generales]"></asp:SqlDataSource>
</asp:Content>

