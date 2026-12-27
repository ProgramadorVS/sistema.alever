<%@ Page Language="C#" AutoEventWireup="true" CodeFile="testing.aspx.cs" Inherits="testing" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
      <table    cellpadding="0" cellspacing="0" border="0">
                        <tr>
                        <td> <asp:Label ID="Label7" runat="server" Text="Expediente:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="tbexpeidente" runat="server" Width="100px" CssClass="textos"/></td>
                            <td>
                             <asp:Label ID="Label11" runat="server" Text="Fec. Ingreso:" Width="120px" CssClass="labels"></asp:Label>
                           <asp:TextBox ID="tbfecharegistro" runat="server" Width="110px" CssClass="textos"/>
                            </td></tr>

                            <tr>
                            <td>
                             <asp:Label ID="Label8" runat="server" Text="Nombre:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="tbnombre" runat="server" Width="380px" CssClass="textos"/>
                           
                           
                           </td>
                            </tr>


                             <tr>
                            <td>
                                <table    cellpadding="0" cellspacing="0" border="0">
                        <tr>
                        <td>  <asp:Label ID="Label9" runat="server" Text="Sexo:"  CssClass="labels"></asp:Label>                                        </td>
                        <td>  <asp:RadioButtonList ID="rblsexo" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="True">F</asp:ListItem>
                        <asp:ListItem Value="False">M</asp:ListItem>
                    </asp:RadioButtonList>   
                        </td>
                        
                        </tr></table>   </td>
                            <td>
                              <asp:Label ID="Label10" runat="server" Text="Edad Visita:" Width="110px" 
                              CssClass="labels"></asp:Label>
                               <asp:TextBox ID="tbedad" runat="server" Width="110px" CssClass="textoslower"/>
                            </td>
                            </tr>
                            </table>
    
    </div>
    <asp:GridView ID="GridView1" runat="server" onrowdeleted="GridView1_RowDeleted">
    </asp:GridView>
    </form>
</body>
</html>
