<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="archivomuerto.aspx.cs" Inherits="archivomuerto" EnableEventValidation="false"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
             
        <ContentTemplate>
    <div id="archivomuerto">
                
          
        <table width="100%">
        <tr> <td colspan="2">
         <h1>Archivo Muerto</h1></td></tr>
                <tr>
                    <td valign="top">
         
                       <div id="div1">
            
            <asp:Label ID="lbnombrepinactivo" runat="server" Text="Nombre de paciente:"></asp:Label>
            <asp:TextBox ID="txtnombreinactivo" runat="server" Width="220px" CssClass="textos" 
                               AutoPostBack="True" ></asp:TextBox>
            <asp:ImageButton ID="ibtnbuscarinactivo" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="ibtnbuscarinactivo_Click" />
            <h1>Pacientes Inactivos<asp:SqlDataSource ID="DSActivos" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    
                    
                    
                    SelectCommand="SELECT DG.Expediente, DG.Nombre, DG.Borrado AS Activo, CAST(C.Consulta AS date) AS Consulta, CAST(V.Vacuna AS date) AS Vacuna, DG.tFing FROM Datos_generales AS DG LEFT OUTER JOIN V_UltimaConsulta AS C ON DG.Expediente = C.Expediente LEFT OUTER JOIN V_UltimaVacuna AS V ON DG.Expediente = V.Expediente WHERE (DG.Borrado = 0) AND (DG.Nombre LIKE @Nombre + '%') ORDER BY DG.Nombre">
                <SelectParameters>
                    <asp:ControlParameter ControlID="txtnombreactivo" DefaultValue="%" 
                        Name="Nombre" PropertyName="Text" />
                </SelectParameters>
                </asp:SqlDataSource>
                <asp:SqlDataSource ID="DSInActivos" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    
                    
                    
                    SelectCommand="SELECT DG.Expediente, DG.Nombre, DG.Borrado AS Activo, CAST(C.Consulta AS date) AS Consulta, CAST(V.Vacuna AS date) AS Vacuna, DG.tFing FROM Datos_generales AS DG LEFT OUTER JOIN V_UltimaVacuna AS V ON DG.Expediente = V.Expediente LEFT OUTER JOIN V_UltimaConsulta AS C ON DG.Expediente = C.Expediente WHERE (DG.Borrado = 1) AND (DG.Nombre LIKE @Nombre + '%') ORDER BY DG.Nombre">
                    <SelectParameters>
                        <asp:ControlParameter ControlID="txtnombreinactivo" DefaultValue="%" 
                            Name="Nombre" PropertyName="Text" />
                    </SelectParameters>
                </asp:SqlDataSource>
                           </h1>
            <asp:Label ID="bltotalpacientesinactivos" runat="server" Text=""></asp:Label>
            <asp:Panel ID="Panel1" runat="server" Height="350px" ScrollBars="Vertical" Width="555px" 
            BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:GridView ID="gvpacienteinactivo" runat="server" Width="100%" AutoGenerateColumns="False"                              
                    CssClass="mGrid" DataKeyNames="Expediente"    AllowPaging="True" 
                    PageSize="100" AllowSorting="True" DataSourceID="DSInActivos" >
                    <Columns>                            
                        <asp:BoundField DataField="Expediente" HeaderText="Exp." 
                            SortExpression="Expediente" ControlStyle-Width="38px" Visible="false">
                        <ControlStyle Width="38px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" 
                            ControlStyle-Width="190px">
                        <ControlStyle Width="190px" />
                        </asp:BoundField>                        
                        <asp:TemplateField AccessibleHeaderText="Borrado" HeaderText="Arch." 
                            SortExpression="Borrado" ItemStyle-HorizontalAlign="Center" ControlStyle-Width="38px">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectioninactivo" runat="server" Checked='<%# Bind("Activo") %>' HeaderText="Borrado" />
                            </ItemTemplate>
                            <ControlStyle Width="38px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                          <asp:BoundField DataField="tFing" HeaderText="Ingreso" SortExpression="tFing" 
                            DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>  
                        <asp:BoundField DataField="Consulta" HeaderText="Consulta" 
                            SortExpression="Consulta" DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>                   
                           <asp:BoundField DataField="Vacuna" HeaderText="Vacuna" 
                            SortExpression="Vacuna" DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>   
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
 
                    </td>
      
                    <td  valign="top">
                    
                       <div id="div2">  
            <asp:Label ID="lbnombrepactivo" runat="server" Text="Nombre de paciente:"></asp:Label>
            <asp:TextBox ID="txtnombreactivo" runat="server" Width="220px" CssClass="textos" 
                               AutoPostBack="True" ontextchanged="txtnombreactivo_TextChanged"></asp:TextBox>
            <asp:ImageButton ID="ibtnbuscaractivo" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="ibtnbuscaractivo_Click" />
            <h1>Pacientes Activos</h1>
            <asp:Label ID="bltotalpacientesactivos" runat="server" Text=""></asp:Label>
            <asp:Panel ID="Panel2" runat="server" Height="350px" ScrollBars="Vertical" Width="555px" 
            BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">                
                <asp:GridView ID="gvpacienteactivo" runat="server" Width="100%" AutoGenerateColumns="False"                      
                    CssClass="mGrid" DataKeyNames="Expediente"    AllowPaging="True" 
                    PageSize="100" AllowSorting="True" DataSourceID="DSActivos"  >
                    <Columns>                            
                        <asp:BoundField DataField="Expediente" HeaderText="Exp." 
                            SortExpression="Expediente" ControlStyle-Width="38px" Visible="false">
                        <ControlStyle Width="38px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" 
                            ControlStyle-Width="190px">
                        <ControlStyle Width="190px" />
                        </asp:BoundField>                        
                        <asp:TemplateField AccessibleHeaderText="Borrado" HeaderText="Arch." 
                            SortExpression="Borrado" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSelectionactivo" runat="server" Checked='<%# Bind("Activo") %>' HeaderText="Borrado" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                       
                        <asp:BoundField DataField="tFing" HeaderText="Ingreso" SortExpression="tFing" 
                            DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>  
                        <asp:BoundField DataField="Consulta" HeaderText="Consulta" 
                            SortExpression="Consulta" DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>                   
                           <asp:BoundField DataField="Vacuna" HeaderText="Vacuna" 
                            SortExpression="Vacuna" DataFormatString="{0:dd/MM/yyyy}" >
                        </asp:BoundField>      
                    </Columns>
                </asp:GridView>              
            </asp:Panel>
         
        </div>
      
                    </td>
                </tr>
              
                <tr>
                    <td>
                         <asp:Label ID="bltotal" runat="server" Text=""></asp:Label> 
                         
                    </td>
                  
                   
                    <td  valign="top">
                      
                         <div >
         <table>
         <tr>
         
         <td> <asp:Button ID="btnactulizar" runat="server" Text="Guardar" CssClass="boton" 
                onclick="btnactulizar_Click" Width="150px" />
                  <cc1:ConfirmButtonExtender  runat="server" ConfirmText="Seguro que desea guardar los cambios?" TargetControlID="btnactulizar" ID="ValidaEnvia"></cc1:ConfirmButtonExtender>
                </td>
         <td>   <asp:Button ID="btnregresar" runat="server" Text="Regresar" CssClass="boton" onclick="btnregresar_Click" Width="150px" /></td>
         <td> <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                           <ProgressTemplate>
                               <img src="../images/loading.gif" /> Cargando...
                           </ProgressTemplate>
                    </asp:UpdateProgress></td>
         </tr>
         </table>
           
               
         
        
        </div>
         
                    </td>
                </tr>
                <tr>
                <td></td>
                <td>  
                 <div>        
        <asp:Label ID="lb_error" runat="server" Text=""></asp:Label>
       </div> </td>
       </tr>
            </table>
       
        
      
     
    </div>     
    
     </ContentTemplate>
        </asp:UpdatePanel> 
   
</asp:Content>


