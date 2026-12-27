<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicarep.master" AutoEventWireup="true" CodeFile="cuentausuario.aspx.cs" Inherits="cuentausuario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <br />
    <br />
    <br />
    <br />
    <br />
    <br />
    <div align="center">
        <h3>Cuenta de usuarios</h3>
        <br />
        <asp:Label ID="Label1" runat="server" Text="Contraseña nueva:" Width="200px"></asp:Label>
        <asp:TextBox ID="txtpass" runat="server" CssClass="textos" TextMode="Password" Height="25px" Width="200px"></asp:TextBox>
        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                ErrorMessage="Es requerido" ControlToValidate="txtpass" ValidationGroup="user">*</asp:RequiredFieldValidator><br /> 
        <asp:Label ID="Label2" runat="server" Text="Repetir contraseña:" Width="200px"></asp:Label>
        <asp:TextBox ID="txtpass2" runat="server" CssClass="textos" TextMode="Password" Height="25px" Width="200px"></asp:TextBox>
        <asp:CompareValidator ID="CompareValidator1" runat="server" 
                ErrorMessage="Las contraseñas no conincide" ControlToCompare="txtpass2" ControlToValidate="txtpass" ValidationGroup="user">*</asp:CompareValidator>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="user"/>
        <br /> 
        <asp:Button ID="btn_guardar" runat="server" Text="Guardar" CssClass="boton" onclick="btn_guardar_Click" Width="150px" ValidationGroup="user"/>
        <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="boton" onclick="btn_regresar_Click" Width="150px"/>
        <div><asp:Label ID="lb_error" runat="server" Text="" Width="200px"></asp:Label></div>
    </div>
</asp:Content>

