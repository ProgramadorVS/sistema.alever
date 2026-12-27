<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="expediente.aspx.cs" Inherits="expediente" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
   
   
    <div>
   
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
            <ContentTemplate>

            <div id="paciente" >   
            

             <table  cellpadding="0" cellspacing="0" border="0">
                        <tr>
                        <td> 
                        <asp:Label ID="Label7" runat="server" Text="Expediente:" Width="110px" CssClass="labels"></asp:Label>
                        <asp:TextBox ID="tbexpeidente" runat="server" Width="100px" CssClass="textos"/></td>
                            <td>
                             <asp:Label ID="Label11" runat="server" Text="Ingreso:" Width="110px" CssClass="labels"></asp:Label>
                           <asp:TextBox ID="tbfecharegistro" runat="server" Width="110px" CssClass="textos"/>
                            </td></tr>

                            <tr>
                            <td colspan="3">
                             <asp:Label ID="Label8" runat="server" Text="Nombre:" Width="110px" CssClass="labels"></asp:Label>
                            <asp:TextBox ID="tbnombre" runat="server" Width="380px" CssClass="textos" 
                                    ReadOnly="True"/>
                            </td>
                            </tr>


                             <tr>
                            <td>
                                   <table   width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                        <td>  <asp:Label ID="Label9" runat="server" Text="Sexo:"  CssClass="labels"></asp:Label>                                        </td>
                        <td> 
                         <asp:Label ID="Label31" runat="server" Text="" width="10px" CssClass="labels"></asp:Label>
                        </td>
                        <td> <asp:RadioButtonList ID="rblsexo" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="False">F</asp:ListItem>
                        <asp:ListItem Value="True">M</asp:ListItem>
                    </asp:RadioButtonList>   
                        </td>
                        </tr></table>
                             
                          
                            </td>
                            <td>
                              
                            </td>
                            </tr>
                            </table>

                 <div id="rblexpsexo">
                                         
                </div>
                <div>
                    <asp:Label ID="Label22" runat="server" Text="Padre:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="padreTextBox" runat="server" Width="380px" CssClass="textos" 
                        ReadOnly="True"/>
                </div>
                <div>
                    <asp:Label ID="Label24" runat="server" Text="Madre:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="madreTextBox" runat="server" Width="380px" CssClass="textos" 
                        ReadOnly="True"/>
                </div>

                 <div>
                    <asp:Label ID="Label29" runat="server" Text="Firma Docs.:" Width="110px" 
                        CssClass="labels"></asp:Label>
                    <asp:TextBox ID="ResponsableTextBox" runat="server" Width="233px" 
                         CssClass="textos" ReadOnly="True"/>   
                     <asp:TextBox ID="AvisosFirmadosTextBox" runat="server" Width="30px" CssClass="textos" ReadOnly="True"></asp:TextBox>
                       <asp:TextBox ID="FechaFirmaTextBox" runat="server" Width="93px" CssClass="textos" ReadOnly="True"></asp:TextBox>
                          
                </div>


                <div>
                    <asp:Label ID="Label26" runat="server" Text="Conyuge:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="conyugeTextBox" runat="server" Width="380px" CssClass="textos" 
                        ReadOnly="True"/>
                </div>
                
                <div>   
                    <asp:Label ID="Label14" runat="server" Text="Dirección:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="fnacimientoTextBox" runat="server" CssClass="textos" 
                        Width="380px" ReadOnly="True" />
                </div>
                
                <div>
                    <asp:Label ID="Label18" runat="server" Text="Pais:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="estadoTextBox" runat="server" CssClass="textos" Width="200px" 
                        ReadOnly="True" />
                </div>
                
                <div>
                    <asp:Label ID="Label20" runat="server" Text="Teléfono:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="tbtelefono" runat="server" CssClass="textos" Width="150px" 
                        ReadOnly="True" />
                    <asp:TextBox ID="tbtelefonoa" runat="server" CssClass="textos" Width="150px" 
                        ReadOnly="True" />
                </div>

                <div>
                     <asp:Label ID="Label27" runat="server" Text="Whatsapp:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="txt_whatsapp" runat="server" CssClass="textos" Width="150px" 
                        ReadOnly="True" />

                </div>

                <div>
                    <asp:Label ID="Label6" runat="server" Text="E-mail:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="tbemail" runat="server" class="lowercase" Width="380px" 
                        ReadOnly="True" />                    
                </div>
                <div>
                    <asp:Label ID="Label28" runat="server" Text="Recomienda:" Width="110px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="recomiendaTextBox" runat="server" Width="380px" 
                        CssClass="textos" ReadOnly="True"/>
                </div>
               
                <div>
                    <table style="width: 100%;" cellpadding="0" cellspacing="0" >
                        <tr>
                            <td>
                                 &nbsp;</td>
                            <td>
                            
                            </td>
                           
                        </tr>
             
                   
                    </table>
                   
                                  
                </div>
                
            </div>

            <div id="referenciales">
                         
                <div>
                    <table style="width: 100%;"   cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td style="margin-left: 40px">
                              <asp:Label ID="Label21" runat="server" Text="Fecha Consul.:" CssClass="labels" 
                                    Width="130px"></asp:Label>
                           <asp:TextBox ID="txtConsulta" runat="server" Width="110px" CssClass="textos" 
                                    ReadOnly="True"/>
                            </td>
                             <td >
                           
                             <asp:Label ID="Label10" runat="server" Text="Edad Visita:" Width="130px" 
                              CssClass="labels"></asp:Label>
                               <asp:TextBox ID="tbedad" runat="server" Width="110px" CssClass="textoslower" 
                                     ReadOnly="True"/>
                            </td>
                            </tr>
                            <tr>
                            <td>
                             <asp:Label ID="Label13" runat="server" Text="Fecha Nac.:" Width="130px" 
                                    CssClass="labels"></asp:Label>
                    <asp:TextBox ID="fregistroTextBox" runat="server" CssClass="textos" Width="110px" 
                                    ReadOnly="True" />
                            </td>
                            <td>
                            
                    <asp:Label ID="Label12" runat="server" Text="Edad Actual:" Width="130px" 
                        CssClass="labels"></asp:Label>
                    <asp:TextBox ID="tbedadActual" runat="server" Width="110px" CssClass="textoslower" 
                                    ReadOnly="True"/>
              
                            </td>
                        </tr>
            
                    </table>
                    
                </div>
                <div>
                    <asp:Label ID="Label19" runat="server" Text="Ocupación:" Width="130px" 
                        CssClass="labels"></asp:Label>
                    <asp:TextBox ID="paisTextBox" runat="server" CssClass="textos" Width="370px" 
                        ReadOnly="True" />
                </div>     
                <div>
                    <asp:Label ID="Label23" runat="server" Text="Ocupación Pa:" Width="130px" 
                        CssClass="labels"></asp:Label>
                    <asp:TextBox ID="ocupacionpTextBox" runat="server" Width="370px" 
                        CssClass="textos" ReadOnly="True"/>
                </div> 
                
                <div>
                    <asp:Label ID="Label25" runat="server" Text="Ocupación Ma:" Width="130px" 
                        CssClass="labels"></asp:Label>
                    <asp:TextBox ID="ocupacionmTextBox" runat="server" Width="370px" 
                        CssClass="textos" ReadOnly="True"/>
                </div>                
          
                <div>                    
                    <asp:Label ID="Label15" runat="server" Text="Ciudad:" Width="130px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="direccionTextBox" runat="server" CssClass="textos" 
                        Width="370px" ReadOnly="True" />
                </div>
                <div>
                    <asp:Label ID="Label17" runat="server" Text="Estado:" Width="130px" CssClass="labels"></asp:Label>                    
                    <asp:TextBox ID="cpTextBox" runat="server" CssClass="textos" Width="230px" />
                
                    <asp:Label ID="Label16" runat="server" Text="C.P.:" Width="45px" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="ciudadTextBox" runat="server" CssClass="textos" Width="80px" 
                        ReadOnly="True" />
                </div>
                 <div>
                    <asp:Label ID="Label33" runat="server" Text="Doctor:" Width="130px" CssClass="labels"></asp:Label>                    
                    <asp:TextBox ID="txtDoctor" runat="server" CssClass="textos" Width="370px" 
                         BackColor="Honeydew" ReadOnly="True" />
                
                   
                </div>

            </div>

            <div id="pendiente">
                <div>
                <asp:Label ID="Label1" runat="server" Text="Pendiente de Consulta" CssClass="labels"></asp:Label><br />
                <asp:TextBox ID="txt_pediente_consulta"  runat="server" CssClass="textosMultiLine"  Width="500px" Height="70px" TextMode="MultiLine"  ReadOnly="true" />                
                </div>
                <div>
                <asp:Label ID="Label2" runat="server" Text="Motivos de la Consulta" CssClass="labels"></asp:Label><br />
                <asp:TextBox ID="txt_motivos_consulta" runat="server" CssClass="textosMultiLine"  Width="500px" Height="70px" TextMode="MultiLine" ReadOnly="true" />
                </div>
                <div>
                <table>
                <tr>
                  <td>
                  <asp:Label ID="Label32" runat="server" Text="Diag. Consulta" CssClass="labels"></asp:Label><br />
                <asp:TextBox ID="txt_diagnosticoConsultas" runat="server" CssClass="textosMultiLine"  Width="245px" Height="70px" TextMode="MultiLine" ReadOnly="true" />              
                </td>
                <td>
                 <asp:Label ID="Label3" runat="server" Text="Diag. Principales" CssClass="labels"></asp:Label><br />
                <asp:TextBox ID="txt_diagnostico" runat="server" CssClass="textosMultiLine"  Width="245px" Height="70px" TextMode="MultiLine" ReadOnly="true" />              
                </td>
              
                </tr>
                </table>
               
               
                </div>
                <div>
                <asp:Label ID="Label4" runat="server" Text="Tratamiento" CssClass="labels"></asp:Label><br />
                <asp:TextBox ID="txt_tratamiento" runat="server" CssClass="textosMultiLine"  Width="500px" Height="70px" TextMode="MultiLine" ReadOnly="true" />               
                </div>                
            </div>
             
            <div id="busqueda">  
                <asp:Label ID="Label5" runat="server" Text="Buscar Paciente" CssClass="labels"></asp:Label>
                <div>
                    <asp:TextBox ID="text_nombre" runat="server" Width="300px" CssClass="textos"></asp:TextBox>                    
                </div>                
                <div id="buscar">
                    <asp:ImageButton ID="imgbtn_busca" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="imgbtn_busca_Click" />    
                  
                </div>
                  
            </div> 

           
       </ContentTemplate>
            </asp:UpdatePanel>      
            <div id="pacientes">                
                <asp:Panel ID="Panel1" runat="server" Height="300px" Width="350px" ScrollBars="Vertical">
                    <asp:UpdatePanel ID="upnl_princiapl" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%" >
                    <ContentTemplate>
                   
                    <asp:GridView ID="grid_pacientes" runat="server" AutoGenerateColumns="False" Width="400px"
                        DataSourceID="data_pacientes" CssClass="mGrid" onrowdatabound="grid_pacientes_RowDataBound" 
                        ShowHeader="False" DataKeyNames="Expediente" onselectedindexchanged="grid_pacientes_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" />
                        </Columns>
                    </asp:GridView>
                    </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </div>

            <div id="consultas" >
                <asp:Panel ID="Panel6" runat="server" Height="300px" Width="130px" ScrollBars="Vertical">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%" >
                    <ContentTemplate>
                   
                    <asp:GridView ID="gvconsultas" runat="server" AutoGenerateColumns="False" Width="100%"
                        DataSourceID="data_notasevolucion" CssClass="mGrid" 
                        ShowHeader="False"                         
                        DataKeyNames="NFecha" onrowdatabound="gvconsultas_RowDataBound" 
                        onselectedindexchanged="gvconsultas_SelectedIndexChanged">
                        <Columns>                            
                            <asp:BoundField DataField="TFecha" HeaderText="TFecha" SortExpression="TFecha" />                            
                        </Columns>
                    </asp:GridView>
                  
                      
                          </ContentTemplate>
                    </asp:UpdatePanel>
                </asp:Panel>
            </div>            

    </div>
    <br />

    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Medium" ForeColor="#CC3300"></asp:Label></div>    
    <div id="datos">
        <asp:SqlDataSource ID="data_paciente" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT Top(400) [Expediente], [Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta],[pendiente] FROM [Datos_generales] WHERE ([Expediente] = @Expediente)" 
            onselected="data_paciente_Selected">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" Name="Expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_referenciales" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"
            
            SelectCommand="SELECT [Expediente], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono] FROM [Datos_referenciales] WHERE ([Expediente] = @Expediente)" 
            onselected="data_referenciales_Selected">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" 
                    Name="Expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_motivoconsul" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT [expediente], [descripcion], [tipo], [fecha], [datos] FROM [consulta] WHERE [tipo] = @tipo AND [expediente] = @expediente" 
            onselected="data_motivoconsul_Selected">
            <SelectParameters>
                <asp:Parameter DefaultValue="1" Name="tipo" Type="String" />
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" 
                    Name="expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_diagnostico" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT [expediente], [descripcion], [tipo], [fecha], [datos] FROM [consulta] WHERE ([tipo] = @tipo) AND ([expediente] = @expediente)" 
            onselected="data_diagnostico_Selected">
            <SelectParameters>
                <asp:Parameter DefaultValue="3" Name="tipo" Type="String" />
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" 
                    Name="expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_tratamiento" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT [expediente], [descripcion], [tipo], [fecha], [datos] FROM [consulta] WHERE (([tipo] = @tipo) AND ([expediente] = @expediente))" 
            onselected="data_tratamiento_Selected">
            <SelectParameters>
                <asp:Parameter DefaultValue="4" Name="tipo" Type="String" />
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" 
                    Name="expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>        
        <asp:SqlDataSource ID="data_pacientes" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            
            SelectCommand="SELECT TOP(50) [Expediente], [Nombre] FROM [Datos_generales] WHERE Borrado=0 and Nombre like '%' + @Nombre +'%' ORDER BY Nombre" 
            onselected="data_pacientes_Selected">
            <SelectParameters>
                <asp:ControlParameter ControlID="text_nombre" DefaultValue="%" Name="Nombre" 
                    PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_notasevolucion" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            
            SelectCommand="SELECT Notas_Evolucion.Expediente, Notas_Evolucion.NFecha, CONVERT (nvarchar, Notas_Evolucion.TFecha, 103) AS TFecha, Usuarios.NombreUsuario FROM Notas_Evolucion LEFT OUTER JOIN Usuarios ON Notas_Evolucion.Registro = Usuarios.Registro WHERE (Notas_Evolucion.Expediente = @Expediente) ORDER BY Notas_Evolucion.NFecha DESC" 
            onselected="data_notasevolucion_Selected">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" Name="Expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
    </div>
</asp:Content>

