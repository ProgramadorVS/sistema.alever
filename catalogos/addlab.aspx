<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="addlab.aspx.cs" Inherits="addlab" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <div align="center" >
        <div >
            <asp:Label ID="Label16" runat="server" Text="Agregar laboratorio" Width="300px"></asp:Label>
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
            <asp:Button ID="btn_guardar" runat="server" Text="Guardar" CssClass="boton" Width="200px"
                onclick="btn_guardar_Click" />
            <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="boton" Width="200px"
                onclick="btn_regresar_Click" />
        </div>
        <div>
            <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>

