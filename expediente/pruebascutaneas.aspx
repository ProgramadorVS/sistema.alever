<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="pruebascutaneas.aspx.cs" Inherits="pruebascutaneas" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">        
    <style type="text/css">
        .style1
        {
            width: 729px;
        }
        .style2
        {
            width: 708px;
        }
    </style>
    <script type="text/javascript">
        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
        //    if (charCode > 31 && (charCode < 48 || charCode > 57))
        //        return true;

            //    return false;

            // las lineas de arriba eran para que pudiera capturar todo menos numeros
            // ahora es numeros y diagonal
            return true;
           // if (charCode == 47) { // diagonal.
          //      return true;
         //   } else if (charCode >= 48 && charCode <= 57) { // is a number.
         //       return true;
         //   } else if (charCode == 8) {//o backspace
         //       return true;
        //    } else { // other keys.
        //       return false;
            //    }
        }     
  </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div  id="tabcentro"><!--Incicia GENERALES-->
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>  --%>  
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <table style="width: 100%;">
    <tr>
        <td class="style2">
            <asp:Label ID="Label1" runat="server" Text="Ordenes de pruebas cutaneas:"></asp:Label>
        </td>        
        <td>
            &nbsp;
        </td>
    </tr>
    <tr>
        <td valign="top" class="style2">
            <asp:Panel ID="Panel2" runat="server" Height="150px" ScrollBars="Vertical" Width="700px">
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
                <ContentTemplate>
                <asp:GridView ID="gvpruebascutaenas" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="data_pruebas_cutaneas" Width="100%" 
                    ShowHeader="False"
                    CssClass="mGrid" onrowdatabound="gvpruebascutaenas_RowDataBound" 
                    onselectedindexchanged="gvpruebascutaenas_SelectedIndexChanged">
                    <Columns>                            
                        <asp:BoundField DataField="Nombre" SortExpression="Nombre" HeaderText="Nombre">                            
                        </asp:BoundField>
                        <asp:BoundField DataField="Clave" HeaderText="Clave" SortExpression="Clave" />                                
                    </Columns>
                </asp:GridView>                
                </ContentTemplate>
                </asp:UpdatePanel>
                <asp:SqlDataSource ID="data_pruebas_cutaneas" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT [Nombre], [Clave], [Normal], [Adicional], [Alimentos] FROM [Pruebas_Cutaneas] order by Clave desc ">
                </asp:SqlDataSource>
            </asp:Panel>
            <br />
        </td>        
        <td>
            <asp:Button ID="btnagregarantigeno" runat="server" Text="Agregar Antígeno" 
                Height="30px" Width="150px" CssClass="boton" 
                onclick="btnagregarantigeno_Click" />
        </td>
    </tr>
    <tr>
        <td class="style2">
           <asp:Panel ID="Panel1" runat="server" Height="150px" ScrollBars="Vertical" Width="700px">
                <asp:UpdatePanel ID="UpdatePanel3" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
                <ContentTemplate>
                <asp:GridView ID="gvantigeno" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="data_pruebasrealizadas_temp" Width="100%"                     
                    CssClass="mGrid"                      
                    onrowcommand="gvantigeno_RowCommand">
                    <Columns> 
                        <asp:BoundField DataField="TFecha" HeaderText="TFecha" 
                            SortExpression="TFecha" ItemStyle-Width="100px"/>
                        <asp:BoundField DataField="Clave" HeaderText="Clave" 
                            SortExpression="Clave" ItemStyle-Width="50px"/>                                
                        <asp:BoundField DataField="Nombre" HeaderText="Pruebas a realizar" 
                            SortExpression="Nombre" />
                        <asp:TemplateField >
                        <ItemTemplate>
                            <asp:ImageButton ID="ibtagremar" runat="server" ImageUrl="~/images/selec.png" CommandName="agregar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                        </ItemTemplate>                        
                        </asp:TemplateField>
                        <asp:TemplateField >
                        <ItemTemplate>
                            <asp:ImageButton ID="ibtneliminartemp" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                        </ItemTemplate>                        
                        </asp:TemplateField>                         
                    </Columns>
                </asp:GridView>
                
                </ContentTemplate>
                </asp:UpdatePanel>
                <asp:SqlDataSource ID="data_pruebasrealizadas_temp" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT [Expediente], NFecha,p.Clave, [Nombre], Convert(varchar,[TFecha],103) TFecha FROM Ordenes_Pruebas_Cutaneas r
                                    INNER JOIN Pruebas_Cutaneas p on r.Prueba=p.Clave
                                    WHERE ([Expediente] = @Expediente) Order by p.Clave">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />                        
                    </SelectParameters>
                </asp:SqlDataSource>
            </asp:Panel>
           <br />             
        </td>       
        <td>
            <asp:Button ID="btnpruebanormales" runat="server" Text="Pruebas normales" 
                Height="30px" Width="160px" CssClass="boton" onclick="btnpruebanormales_Click"/>
            <br />
            <asp:Button ID="btnpruebaadicionales" runat="server" Text="Pruebas adicionales" 
                Height="30px" Width="160px" CssClass="boton" 
                onclick="btnpruebaadicionales_Click"/>
            <br />
            <asp:Button ID="btnpruebasalimentos" runat="server" Text="Pruebas alimentos" 
                Height="30px" Width="160px" CssClass="boton" 
                onclick="btnpruebasalimentos_Click"/>
        </td>
    </tr>
    <tr>
        <td class="style2">
           <asp:Panel ID="Panel3" runat="server" Height="150px" ScrollBars="Vertical" Width="700px">
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
                <ContentTemplate>
                <asp:GridView ID="gvpruebasrealizadas" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="data_pruebasrealizadas" Width="100%"                     
                    CssClass="mGrid" onrowdatabound="gvpruebasrealizadas_RowDataBound" 
                    onselectedindexchanged="gvpruebasrealizadas_SelectedIndexChanged" 
                    DataKeyNames="Clave" onrowupdating="gvpruebasrealizadas_RowUpdating" 
                    onrowcommand="gvpruebasrealizadas_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="TFecha" HeaderText="Fecha" 
                            SortExpression="TFecha" ItemStyle-Width="80px" ReadOnly="True">                                                                                                    
                        <ItemStyle Width="80px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Clave" HeaderText="Clave" 
                            SortExpression="Clave" InsertVisible="False" ReadOnly="True" 
                            ItemStyle-Width="50px">
                        <ItemStyle Width="50px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre de la prueba" 
                            SortExpression="Nombre" ItemStyle-Width="300px" ReadOnly="True">                    
                        <ItemStyle Width="300px" />
                        </asp:BoundField>
                        <%--<asp:BoundField DataField="Reacción" HeaderText="Reacción" SortExpression="Reacción" ItemStyle-Width="80px" />--%>                        
                        <asp:TemplateField HeaderText="Reacción">
                        <ItemTemplate>
                            <asp:TextBox ID="TxtReaccion" Width="70px" MaxLength="5" runat="server" 
                                onkeypress="return isNumberKey(event)" Text='<%# Bind("Reacción") %>'></asp:TextBox>
                        </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField>                        
                        <ItemTemplate>
                            <asp:ImageButton ID="ibtnguardar" runat="server" ImageUrl="~/images/saveantigeno.png" CommandName="guardar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                        </ItemTemplate>                        
                        </asp:TemplateField>--%> 
                        <asp:TemplateField>                        
                        <ItemTemplate>
                            <asp:ImageButton ID="ibtneliminar" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                        </ItemTemplate>                        
                        </asp:TemplateField>                 
                    </Columns>
                </asp:GridView>                
                </ContentTemplate>
                </asp:UpdatePanel>
                <asp:SqlDataSource ID="data_pruebasrealizadas" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT [Expediente], [NFecha],p.Clave, [Nombre], [Reacción], Convert(varchar,TFecha,103) as TFecha FROM Registro_Pruebas_Cutaneas r
                                    INNER JOIN Pruebas_Cutaneas p on r.Prueba=p.Clave
                                    WHERE ([Expediente] = @Expediente) Order by Convert(date,[TFecha],103) desc,Nombre" 
                    UpdateCommand="UPDATE Registro_Pruebas_Cutaneas
                                    SET Reacción = @Reaccion     
                                    WHERE Expediente=@Expediente and Prueba=@Prueba">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />                
                    </SelectParameters>
                    <UpdateParameters>                        
                        <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
                        <asp:Parameter Name="Reaccion" DefaultValue="-1" Type="String" />
                        <asp:Parameter Name="Prueba" Type="Int32"/>
                    </UpdateParameters>
                </asp:SqlDataSource>
            </asp:Panel>            
        </td>       
        <td>
            &nbsp;
        </td>
    </tr>
    </table>    
    <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
    </div>

    <asp:SqlDataSource ID="data_diagnosticosec" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT [Clave], [Diagnostico] FROM [Diagnosticos_secundarios]"></asp:SqlDataSource>

    <%--<div id="barralateralguardar">
        <asp:ImageButton ID="ibtn_guardar" runat="server" Width="40px" 
                CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" 
                onclick="ibtn_guardar_Click"/>
    </div>--%>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>
