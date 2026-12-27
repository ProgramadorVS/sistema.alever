<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="graficador.aspx.cs" Inherits="graficador" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="../js/jscharts.js"></script>
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
 
     <div id="barraherramientasgrafi">
            <div id="Div2">  
            
                <table >
                    <tr>
                        <td align="center">
                        <center>
                            <asp:ImageButton ID="ibtn_peso" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/peso.png" ToolTip="Peso AÑO" onclick="ibtn_peso_Click"/>&nbsp;&nbsp;&nbsp;
                       </center>
                        </td>
                     <td align="center">
                        <center>
                            <asp:ImageButton ID="ibtn_pesom" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/peso.png" ToolTip="Peso MES" onclick="ibtn_pesom_Click"/>&nbsp;&nbsp;&nbsp;
                       </center>
                        </td>
                       <td align="center">
                       <center>
                           <asp:ImageButton ID="ibtn_talla" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/talla.png" ToolTip="Talla AÑO" onclick="ibtn_talla_Click" />&nbsp;&nbsp;&nbsp;
                      </center>
                        </td>
                          <td align="center">
                       <center>
                           <asp:ImageButton ID="ibtn_tallam" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/talla.png" ToolTip="Talla MES" onclick="ibtn_tallam_Click" />&nbsp;&nbsp;&nbsp;
                      </center>
                        </td>

                      <td align="center">
                      <center>
                           <asp:ImageButton ID="ibtn_ta" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/ta.png" ToolTip="Grafica de T/A" onclick="ibtn_ta_Click"/>&nbsp;&nbsp;&nbsp;
                       </center>
                        </td>
                        
                       <td align="center">
                         <center>
                          <asp:ImageButton ID="ibtn_imp" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/imprimirinfo.png" ToolTip="Imprimir Grafica" onclick="lbtn_generarreporte_Click"/>&nbsp;&nbsp;&nbsp;
                        </center>
                        </td>
                      
                                         <td align="center">
                                           <center>
                                              <asp:ImageButton ID="ibtn_zoom1" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/zoom.png" ToolTip="Zoom 1/4" onclick="ibtn_zoom1_Click"/>&nbsp;&nbsp;&nbsp;
                      </center>
                        </td>
                       <td align="center">
                         <center>
                         <asp:ImageButton ID="ibtn_zoom2" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/zoom.png" ToolTip="Zoom 2/4" onclick="ibtn_zoom2_Click"/>&nbsp;&nbsp;&nbsp;
                         </center>
                        </td>
                        
                     <td align="center">
                       <center>
                        <asp:ImageButton ID="ibtn_zoom3" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/zoom.png" ToolTip="Zoom 3/4" onclick="ibtn_zoom3_Click"/>&nbsp;&nbsp;&nbsp;
                         </center>
                        </td>

                        
                        <td align="center">
                          <center>
                          <asp:ImageButton ID="ibtn_zoom4" runat="server" Width="35px" 
                    CssClass="ibuton" ImageUrl="~/images/zoom.png" ToolTip="Grafica completa" onclick="ibtn_zoom4_Click"/>&nbsp;&nbsp;&nbsp;
                          </center>
                        </td>
                        
                        <td align="center">
                          <center>
                          <asp:ImageButton ID="ibtn_visor" runat="server" Width="35px" CssClass="ibuton" 
                    ImageUrl="~/images/visor.png" ToolTip="Regresar al visor" onclick="ibtn_visor_Click"  OnClientClick="if(!confirm('Esta seguro que desea regresar al Visor')){return false;};"  />&nbsp;&nbsp;&nbsp;
                          </center>
                        </td>

                    </tr>
                    <tr>
                         <td align="center">
                          Peso AÑO |
                        </td>
                         <td align="center">
                          Peso MES |
                        </td>
                       <td align="center">
                           Talla AÑO |
                        </td>
                            <td align="center">
                           Talla MES |
                        </td>
                        <td align="center">
                          T/A |
                        </td>
                         <td align="center">
                          Imprimir |
                        </td>
                        <td align="center">
                         1/4 |
                        </td>
                        <td align="center">
                       2/4 |
                        </td>
                        
                        <td align="center">
                        3/4 |
                        </td>

                        
                         <td align="center">
                          Completa |
                        </td>
                        
                         <td align="center">
                         Visor
                        </td>
                    </tr>
                   
                </table>
               
                
              
                      
           
               
                 
              
             
                
            </div> 
        </div>
     
     
     <br />
     <br />
     <br />
     <br />
     <br />

     <div id="grafi">

      <table >
            <tr>
                <td  valign="top" style="width: 750px">
                     <div align="center" >
    

        <asp:Literal ID="Literal2" runat="server" ></asp:Literal>
        <div id="graph" align="center" style="height:90%; width:90%">No Existen Datos que mostrar...</div>
          <asp:Literal ID="Literal1" runat="server"></asp:Literal>
           
    </div>
                </td>
               <td   valign="top">
                 <div id="Div1"  runat="server" >        
                <asp:Panel ID="pnlpeso" runat="server">
                <asp:GridView ID="gvembarquesconfirmados" runat="server"
                    GridLines="None"
                    AllowPaging="True"
                    CssClass="mGrid"
                    PagerStyle-CssClass="pgr"
                    AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                    DataSourceID="datos_grafica" AutoGenerateColumns="False"
                   >
                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>                        
                            <asp:BoundField DataField="edadactual" HeaderText="Edad" 
                                SortExpression="edadactual" ItemStyle-Width="120px">
                            <ItemStyle Width="120px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" 
                                SortExpression="edadactualdecimal" ItemStyle-Width="110px" Visible="False" >
                            <ItemStyle Width="110px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="peso" HeaderText="Peso" SortExpression="peso" 
                                ItemStyle-Width="60px" >                    
                            <ItemStyle Width="60px" />
                            </asp:BoundField>
                        </Columns>
                    <PagerStyle CssClass="pgr"></PagerStyle>
                </asp:GridView>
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
                    <asp:GridView ID="gvtalla" runat="server"
                        GridLines="None"
                        AllowPaging="True"
                        CssClass="mGrid"
                        PagerStyle-CssClass="pgr"
                        AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                        DataSourceID="datos_talla" AutoGenerateColumns="False"
                       >
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>                        
                                <asp:BoundField DataField="edadactual" HeaderText="Edad" SortExpression="edadactual" ItemStyle-Width="120px"/>
                                <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" SortExpression="edadactualdecimal"  ItemStyle-Width="110px" Visible="False"  />
                                <asp:BoundField DataField="talla" HeaderText="Talla" SortExpression="talla"  ItemStyle-Width="60px" />                    
                            </Columns>
                        <PagerStyle CssClass="pgr"></PagerStyle>
                    </asp:GridView>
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
                    <asp:GridView ID="gvtencionarterial" runat="server"
                        GridLines="None"
                        AllowPaging="True"
                        CssClass="mGrid"
                        PagerStyle-CssClass="pgr"
                        AlternatingRowStyle-CssClass="alt" PageSize="1000" 
                        DataSourceID="datos_tencionarterial" AutoGenerateColumns="False"
                        Width="370px">
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>                        
                                <asp:BoundField DataField="edadactual" HeaderText="Edad" SortExpression="edadactual" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="edadactualdecimal" HeaderText="Edad Años" SortExpression="edadactualdecimal"  Visible="False"  />
                                <asp:BoundField DataField="sistolica" HeaderText="Sist." SortExpression="sistolica"  ItemStyle-HorizontalAlign="Center"/>                    
                                <asp:BoundField DataField="diastolica" HeaderText="Diast." SortExpression="diastolica"  ItemStyle-HorizontalAlign="Center"/>                    
                            </Columns>
                        <PagerStyle CssClass="pgr"></PagerStyle>
                    </asp:GridView>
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
    
</asp:Content>

