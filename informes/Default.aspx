<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="informes_Default" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head >
    <title>Printing Barcode Labels to Thermal Printers from ASP.NET</title>   
    
<style type="text/css">

#pdf 
{
    width:400px;
    height:200px;
    border: 4px solid #ccc;
}

h3
{
    font-family: Sans-Serif, Arial, Tahoma;
    
}
    
fieldset
{
    font-family: Sans-Serif, Arial, Tahoma;
    font-size: 12px;    
    
}    

</style>
 
</head>
<body>
    <form id="Form2" runat="server">
    <h3>ThermalLabel SDK - Print from client side to thermal printer</h3>
    
    <table>
        <tr>
            <td valign="top">
                <fieldset>
                    <legend>Fill the form:</legend>
                    <br />
                    Product Name:&nbsp;<asp:TextBox ID="TextBox1" runat="server" Text="Sample Product"></asp:TextBox>
                    <br />
                    Product Code:&nbsp;<asp:TextBox ID="TextBox2" runat="server" Text="ABCD12345"></asp:TextBox>
                    <br />                    
                    Printer DPI:&nbsp;<asp:DropDownList ID="DropDownList1" runat="server">
                        <asp:ListItem Text="203" Selected="True"></asp:ListItem> 
                        <asp:ListItem Text="300" ></asp:ListItem> 
                        <asp:ListItem Text="600" ></asp:ListItem> 
                    </asp:DropDownList>
                    <br />
                    <br />
                    <asp:Button ID="Button1" runat="server" Text="Refresh Preview" />
                </fieldset>
            </td>
            <td>
                <div id="pdf">
                    <asp:Literal ID="pdfViewer" runat="server"></asp:Literal>
                </div>            
            </td>
        </tr>
    </table>
    
    </form>
</body>
</html>
													
