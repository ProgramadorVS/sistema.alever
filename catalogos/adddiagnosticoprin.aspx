<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="adddiagnosticoprin.aspx.cs" Inherits="adddiagnosticoprin" %>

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
            <asp:Label ID="Label16" runat="server" Text="Agregar diagnositico principal" Width="200px"></asp:Label>
            <br />
            <asp:Label ID="Label1" runat="server" Text="Descripcion:" Width="100px"></asp:Label>
            <asp:TextBox ID="txtdiagnostico" runat="server" CssClass="textos" 
                Height="25px" Width="200px" MaxLength="100"></asp:TextBox><br />
            <asp:Button ID="btn_guardar" runat="server" Text="Guardar" CssClass="boton" 
                onclick="btn_guardar_Click" />
            <asp:Button ID="btn_regresar" runat="server" Text="Regresar" CssClass="boton" 
                onclick="btn_regresar_Click" />
        </div>
        <div>
            <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
        </div>
    </div>
</asp:Content>

