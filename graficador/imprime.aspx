<%@ Page Language="C#" AutoEventWireup="true" CodeFile="imprime.aspx.cs" Inherits="graficador_imprime" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script type="text/javascript" src='<%= Page.ResolveUrl("~/js/jquery-1.6.2.min.js") %>' ></script>
    <script type="text/javascript" src="../js/jscharts.js"></script>
    <link href="../css/styleprincipal.css" rel="stylesheet" type="text/css" runat="server"/>
    <script type="text/javascript" src="../js/highcharts.js"></script>
    <script type="text/javascript" src="../js/modules/exporting.js"></script>
 
    <script type="text/javascript">
        function imprime() {
           setTimeout("abrir()", 5000);
        }
        function abrir() {
             self.print();
           
        }





    </script>
</head>
<body onLoad="imprime()">
    <form id="form1" runat="server" >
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
    <div id="forPrintPreview">
    <table>
            <tr>
                <td  valign="top" style="height: 350px">
                     <div align="center" >
    

        <asp:Literal ID="Literal2" runat="server" ></asp:Literal>
        <div id="graph" align="center" style="height:100%; width:100%">Cargando grafica... </div>
          <asp:Literal ID="Literal1" runat="server"></asp:Literal>   
       
    </div>
                </td>
                <td  valign="top" rowspan="2">
                    <asp:GridView ID="gvtencionarterial" runat="server"
                        GridLines="None"
                        AllowPaging="True"
                        CssClass="mGrid"
                        PagerStyle-CssClass="pgr"
                        AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                        DataSourceID="datos_tencionarterial" AutoGenerateColumns="False"
                        Width="300px" Font-Size="7pt">
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>                        
                                <asp:BoundField DataField="edadactual" HeaderText="Edad" 
                                    SortExpression="edadactual" ItemStyle-Width="120px" >
<ItemStyle Width="120px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" 
                                    SortExpression="edadactualdecimal" Visible="False" />
                                <asp:BoundField DataField="sistolica" HeaderText="Sist." 
                                    SortExpression="sistolica" ItemStyle-HorizontalAlign="Center" >                    
<ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="diastolica" HeaderText="Diast." 
                                    SortExpression="diastolica" ItemStyle-HorizontalAlign="Center" >                    
<ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:BoundField>
                            </Columns>
                        <PagerStyle CssClass="pgr"></PagerStyle>
                    </asp:GridView>
                <asp:GridView ID="gvembarquesconfirmados" runat="server"
                    GridLines="None"
                    AllowPaging="True"
                    CssClass="mGrid"
                    PagerStyle-CssClass="pgr"
                    AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                    DataSourceID="datos_grafica" AutoGenerateColumns="False" Font-Size="7pt" 
                        Width="180px" >
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>                        
                            <asp:BoundField DataField="edadactual" HeaderText="Edad" 
                                SortExpression="edadactual" ItemStyle-Width="120px">
<ItemStyle Width="120px"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" 
                                SortExpression="edadactualdecimal" ItemStyle-Width="110px" 
                                Visible="False" >
<ItemStyle Width="110px"></ItemStyle>
                            </asp:BoundField>
                            <asp:BoundField DataField="peso" HeaderText="Peso" SortExpression="peso" 
                                ItemStyle-Width="60px" >                    
<ItemStyle Width="60px"></ItemStyle>
                            </asp:BoundField>
                        </Columns>
                    <PagerStyle CssClass="pgr"></PagerStyle>
                </asp:GridView>
                    <asp:GridView ID="gvtalla" runat="server"
                        GridLines="None"
                        AllowPaging="True"
                        CssClass="mGrid"
                        PagerStyle-CssClass="pgr"
                        AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                        DataSourceID="datos_talla" AutoGenerateColumns="False" Font-Size="7pt" Width="180px"
                        >
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>                        
                                <asp:BoundField DataField="edadactual" HeaderText="Edad" 
                                    SortExpression="edadactual" ItemStyle-Width="120px">
                                <ControlStyle Width="150px" />
<ItemStyle Width="120px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" 
                                    SortExpression="edadactualdecimal" ItemStyle-Width="110px" 
                                    Visible="False" >
<ItemStyle Width="110px"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField DataField="talla" HeaderText="Talla" SortExpression="talla" 
                                    ItemStyle-Width="60px" >                    
<ItemStyle Width="60px"></ItemStyle>
                                </asp:BoundField>
                            </Columns>
                        <PagerStyle CssClass="pgr"></PagerStyle>
                    </asp:GridView>
                </td>
              </tr>
              <tr>
         
               <td    valign="top" style="width:750px">
                 <div align="center" >   
                 <br />     
                 <br /> 
                 <br /> <br />     
                 <br /> 
                 <br /> 
                <asp:Panel ID="pnlpeso" runat="server">
                <asp:SqlDataSource ID="datos_grafica" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    SelectCommand="SELECT [Expediente], [peso], [edadactual],edadactualdecimal FROM [Notas_Evolucion] WHERE ([Expediente] = @Expediente) order by NFecha">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                            Type="Int32" />
                    </SelectParameters>
                </asp:SqlDataSource>        
                </asp:Panel>
                <asp:Panel ID="pnltalla" runat="server">                
                    <asp:SqlDataSource ID="datos_talla" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        SelectCommand="SELECT [Expediente], [talla], [edadactual],edadactualdecimal FROM [Notas_Evolucion] WHERE ([Expediente] = @Expediente) order by NFecha">
                        <SelectParameters>
                            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                                Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>            
                </asp:Panel>
                <asp:Panel ID="pnltencion" runat="server">            
                    <asp:SqlDataSource ID="datos_tencionarterial" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        SelectCommand="SELECT [Expediente], sistolica,diastolica, [edadactual],edadactualdecimal FROM [Notas_Evolucion] WHERE ([Expediente] = @Expediente) order by NFecha">
                        <SelectParameters>
                            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                                Type="Int32" />
                        </SelectParameters>
                    </asp:SqlDataSource>                        
                </asp:Panel>
            </div>   
               </td>
              
            </tr>
           
           
        </table>   
        </div>
    </form>
</body>
</html>
