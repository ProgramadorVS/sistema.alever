<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master"  AutoEventWireup="true" CodeFile="consultas.aspx.cs" Inherits="consultas" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" ValidateRequest="false"  %>
<%@ MasterType  virtualPath="~/master/masterclinicaexp.master"%>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <script language="JavaScript" type="text/jscript">
        function CallPrint(strid) {
            var f = new Date();
            var folio = '';
            var nombre = '';
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=750,height=500,status=0');
            WinPrint.document.write('<html><head><title></title>');
            WinPrint.document.write('</head><body onLoad="self.print();self.close();">');
            WinPrint.document.write('<img src=images/logoclinica.png height="75" width="73" style="position: absolute; left:182px; top:4px;">');
            WinPrint.document.write('<div style="position: absolute; left:32px; top:4px; font-size:0.08em;">');
            WinPrint.document.write('' + prtContent.innerHTML + '');
            WinPrint.document.write('</div>');
            WinPrint.document.write('</body></html>');
            WinPrint.document.close();
            WinPrint.focus();
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function urlcambiar(add) {
            var url = window.location.href;
            window.location.href = url + add;   
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponerreceta2(valor) {                
            var texto = document.getElementById('<%= txtRecTrata2.ClientID %>');
            texto.value = valor;                
        }            
    </script>
    <script language="JavaScript" type="text/jscript">
        function validar(valor) {
            var texto = document.getElementById('<%= txtRecTrata2.ClientID %>');
            texto.value = valor;
        }            
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">   
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager> 
    
  
    <div id="tabcentro">
    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>    --%>
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>    
    <cc1:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
            CssClass="ajax__tab_yuitabview-theme" Height="550px" Width="1000px">
   
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Notas de evolucion">
        <ContentTemplate>
            <br />
            <br />
            <div>    
                <asp:Label ID="Label22" runat="server" Text="Sintomas que presenta:" CssClass="labels"></asp:Label>

                <br />
                <asp:TextBox ID="txt_sintomas" runat="server" TextMode="MultiLine" CssClass="textos" Height="100px" Width="400px"></asp:TextBox>

            </div>
        
            <div>
                <asp:Label ID="Label24" runat="server" Text="Recibió inhaloterapia " CssClass="labels"></asp:Label>

                <asp:CheckBox ID="cb_recibio" runat="server" />

                <br />
            </div>
            <div>
                <asp:Label ID="Label31" runat="server" Text="Exploración física " CssClass="labels"></asp:Label>

                <div id="exploracionfisica">
                    <div>
                        <asp:Label ID="Label25" runat="server" Text="Peso" Width="50px" CssClass="labels"></asp:Label>

                        <asp:Label ID="Label26" runat="server" Text="Talla" Width="70px" CssClass="labels"></asp:Label>

                        <asp:Label ID="Label27" runat="server" Text="T. arterial" Width="110px" CssClass="labels"></asp:Label>

                        <asp:Label ID="Label28" runat="server" Text="Temp." Width="50px" CssClass="labels"></asp:Label>

                    </div>
                    <div>
                        <asp:TextBox ID="txt_peso" runat="server" Width="45px" CssClass="textos"></asp:TextBox>

                        <asp:TextBox ID="txt_talla" runat="server" Width="45px" CssClass="textos"></asp:TextBox>

                        <asp:TextBox ID="txt_arterial1" runat="server" Width="45px" CssClass="textos" ToolTip="Sistolica"></asp:TextBox>

                         /
                        <asp:TextBox ID="txt_arterial2" runat="server" Width="45px" CssClass="textos" ToolTip="Diastolica"></asp:TextBox>

                        <asp:TextBox ID="txt_temp" runat="server" Width="45px" CssClass="textos"></asp:TextBox>

                    </div>
                </div>
            </div>
            <div id="consultas_notas">
                <asp:Label ID="Label29" runat="server" Text="Notas acerca de la exploración física " CssClass="labels"></asp:Label>



                <br />
                <asp:TextBox ID="txt_notas" runat="server" TextMode="MultiLine" CssClass="textos" Height="180px" Width="400px"></asp:TextBox>



            </div>
            <div id="consultas_diagnosticos_principales">
              
              <table>
              <tr>
               <td>
                  <asp:Label ID="Label14" runat="server" Text="Diag. Consultas" CssClass="labels"></asp:Label>
                <br />
                <asp:TextBox ID="txt_diagnosticoConsultas" runat="server" TextMode="MultiLine" CssClass="textos" Height="180px" Width="250px"></asp:TextBox>

              </td>
              <td>
                  <asp:Label ID="Label30" runat="server" Text="Diag. Principales" CssClass="labels"></asp:Label>
                <br />
                <asp:TextBox ID="txt_diagnostico" runat="server" TextMode="MultiLine" CssClass="textos" Height="180px" Width="255px"></asp:TextBox>

              </td>
             
              </tr>
              </table>
              
             


            </div>        
            <div id="consulta_diagnosticos">
            <table>
            
            <tr>
            <td>
             <br />
                <asp:Label ID="Label23" runat="server" Text="Diagnósticos Consulta:" CssClass="labels"></asp:Label>



                <br />
                <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical" Width="350px">
                    <asp:GridView ID="gvdiagnosticosec" runat="server" 
                        onrowdatabound="gvdiagnosticosec_RowDataBound" ShowHeader="False" CssClass="mGrid"
                        onselectedindexchanged="gvdiagnosticosec_SelectedIndexChanged"></asp:GridView>

                </asp:Panel>
            </td>
              <td valign="bottom">
               <asp:Button ID="btn_agregar" runat="server" Text="Alta Diag. Consulta" CssClass="boton" onclick="btn_agregar_Click"/>
                            </td>
            </tr>
            </table>

            </div>
        
</ContentTemplate>
        


</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Exámenes">
        <ContentTemplate>
        <br />
           
        <div>
            <cc1:TabContainer ID="TabContainer2" runat="server" Height="450px" Width="100%">
                <cc1:TabPanel ID="TabPanel6" HeaderText=" Laboratorio " runat="server">
                    <ContentTemplate>
                        <br />
                        <asp:Label ID="Label1" runat="server" Text="Exámenes de laboratorio"></asp:Label>
                        <br />
                        <asp:Panel ID="Panel4" runat="server" Height="150px" ScrollBars="Vertical" Width="400px">
                            <asp:GridView ID="gvexalabsLab" runat="server" Width="100%" 
                                onrowdatabound="gvexalabsLab_RowDataBound"
                                onselectedindexchanged="gvexalabsLab_SelectedIndexChanged"
                                ShowHeader="False"
                                CssClass="mGrid" >
                            </asp:GridView>
                        </asp:Panel>
                        <asp:Button ID="btnagregarexalab" runat="server" Text="Agregar examen" CssClass="boton" onclick="btnagregarexalab_Click"/>
                        <%--<asp:Button ID="btninsertarexalab" runat="server" Text="Insertar exámenes" CssClass="boton" />--%>
                        <br />
                        <asp:Label ID="Label2" runat="server" Text="Grupos de Exámenes de laboratorio"></asp:Label>
                        <br />
                        <asp:Panel ID="Panel5" runat="server" Height="150px" ScrollBars="Vertical" Width="400px">
                            <asp:GridView ID="gvgruposlab" runat="server"
                                Width="100%" 
                                onrowdatabound="gvgruposlab_RowDataBound"
                                onselectedindexchanged="gvgruposlab_SelectedIndexChanged"
                                ShowHeader="False"
                                CssClass="mGrid" >                                
                            </asp:GridView>
                        </asp:Panel>
                        <div id="listaderecha">
                            <br />
                            <asp:Label ID="Label6" runat="server" Text="Lista de laboratorio"></asp:Label>
                            <br />
                            <asp:Panel ID="Panel9" runat="server" Height="100px" ScrollBars="Vertical" Width="490px">
                                <asp:GridView ID="gvlistalablab" runat="server" Width="100%"
                                    AutoGenerateColumns="false" DataKeyNames="Direccion" 
                                    onrowdatabound="gvlistalablab_RowDataBound"
                                    onselectedindexchanged="gvlistalablab_SelectedIndexChanged"
                                    ShowHeader="False"
                                    CssClass="mGrid" >
                                    <Columns>
                                        <asp:BoundField DataField="Empresa" HeaderText="Empresa" 
                                            SortExpression="Empresa" />  
                                    </Columns> 
                                </asp:GridView>
                            </asp:Panel>
                            <asp:Button ID="btnagregarlablab" runat="server" Text="Agregar laboratorio" CssClass="boton" onclick="btnagregarlablab_Click"/>
                            <br />
                            <asp:Label ID="Label7" runat="server" Text="Solicitud de examenes"></asp:Label>
                            <br />
                            <%--<asp:Panel ID="Panel10" runat="server" Height="140px" ScrollBars="Vertical" Width="350px">--%>
                            <asp:TextBox ID="txtsoliciexalab" runat="server"  TextMode="MultiLine" Height="130px" Width="490px" Font-Size="Larger"></asp:TextBox>
                            <%--</asp:Panel>--%>
                            <br />
                            <br />
                            
                        </div>
                    </ContentTemplate>
                </cc1:TabPanel>
                <cc1:TabPanel ID="TabPanel7" HeaderText=" Gabinete " runat="server">
                <ContentTemplate>
                        <br />
                        <asp:Label ID="Label3" runat="server" Text="Exámenes de gabinete"></asp:Label>
                        <br />
                        <asp:Panel ID="Panel6" runat="server" Height="150px" ScrollBars="Vertical" Width="400px">                            
                            <asp:GridView ID="gvexalabsgabi" runat="server" 
                                Width="100%" 
                                onrowdatabound="gvexalabsgabi_RowDataBound"
                                onselectedindexchanged="gvexalabsgabi_SelectedIndexChanged"
                                ShowHeader="False"
                                CssClass="mGrid" >                                
                            </asp:GridView>
                        </asp:Panel>
                        <asp:Button ID="btnagregarexagabi" runat="server" Text="Agregar examen" CssClass="boton" onclick="btnagregarexagabi_Click"/>
                        <%--<asp:Button ID="btninsertarexagabi" runat="server" Text="Insertar exámenes" CssClass="boton"/>--%>
                        <br />
                        <asp:Label ID="Label4" runat="server" Text="Grupos de Exámenes de laboratorio"></asp:Label>
                        <br />
                        <asp:Panel ID="Panel7" runat="server" Height="150px" ScrollBars="Vertical" Width="400px">
                            <asp:GridView ID="gvgruposgabi" runat="server" AutoGenerateColumns="False" 
                                Width="100%"  
                                onrowdatabound="gvgruposgabi_RowDataBound"
                                onselectedindexchanged="gvgruposgabi_SelectedIndexChanged"
                                ShowHeader="False"
                                CssClass="mGrid" >
                                <Columns>         
                                    <asp:BoundField DataField="NombreGrupo" SortExpression="NombreGrupo">                                                                
                                    <HeaderStyle BorderStyle="None" BorderWidth="0px" Height="0px" Width="0px" />
                                    </asp:BoundField>                           
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                        <div id="listaderecha">
                            <br />
                            <asp:Label ID="Label9" runat="server" Text="Lista de laboratorio"></asp:Label>
                            <br />
                            <asp:Panel ID="Panel2" runat="server" Height="100px" ScrollBars="Vertical" Width="490px">
                                <asp:GridView ID="gvlistalabgab" runat="server" AutoGenerateColumns="False" 
                                    Width="100%" DataKeyNames="Direccion" 
                                    onrowdatabound="gvlistalabgab_RowDataBound"
                                    onselectedindexchanged="gvlistalabgab_SelectedIndexChanged"
                                    ShowHeader="False"
                                    CssClass="mGrid" >
                                    <Columns>
                                        <asp:BoundField DataField="Empresa" HeaderText="Empresa" 
                                            SortExpression="Empresa" />  
                                    </Columns>                                  
                                </asp:GridView>                                
                            </asp:Panel>
                            <asp:Button ID="btnagregarlabbag" runat="server" Text="Agregar laboratorio" CssClass="boton" onclick="btnagregarlablab_Click"/>
                            <br />
                            <asp:Label ID="Label10" runat="server" Text="Solicitud de examenes"></asp:Label>
                            <br />
                            <%--<asp:Panel ID="Panel3" runat="server" Height="140px" ScrollBars="Vertical" Width="350px">--%>
                                <asp:TextBox ID="txtsoliciexagab" runat="server" TextMode="MultiLine" Height="130px" Width="490px" Font-Size="Larger"></asp:TextBox>                            
                                <%--</asp:Panel> --%>
                            <%--<br />--%>
                            <br />
                            <%--<asp:Label ID="Label11" runat="server" Text="Resultado de examenes"></asp:Label>
                            <br />
                            <asp:Panel ID="Panel12" runat="server" Height="120px" ScrollBars="Vertical" Width="350px">                    
                                <asp:TextBox ID="txtresulexagab" runat="server" TextMode="MultiLine" Height="95px" Width="320px"></asp:TextBox>
                            </asp:Panel>--%>
                        </div>
                    </ContentTemplate>
                </cc1:TabPanel>
                <cc1:TabPanel ID="TabPanel8" HeaderText=" Otros " runat="server">
                    <ContentTemplate>
                        <br />
                        <asp:Label ID="Label5" runat="server" Text="Otros exámenes"></asp:Label>
                        <br />
                        <asp:Panel ID="Panel8" runat="server" Height="350px" ScrollBars="Vertical" Width="400px">
                            <asp:GridView ID="gvexalabsotro" runat="server" 
                                Width="100%" 
                                onrowdatabound="gvexalabsotro_RowDataBound"
                                onselectedindexchanged="gvexalabsotro_SelectedIndexChanged"
                                ShowHeader="False"
                                CssClass="mGrid" >
                                
                            </asp:GridView>
                        </asp:Panel>
                        <asp:Button ID="btnagregarexaotro" runat="server" Text="Agregar examen" CssClass="boton" onclick="btnagregarexaotro_Click"/>
                        <%--<asp:Button ID="btninsertarexaotro" runat="server" Text="Insertar exámenes" CssClass="boton"/>--%>
                        <br />
                        <div id="listaderecha">
                            <br />
                            <asp:Label ID="Label12" runat="server" Text="Lista de laboratorio"></asp:Label>
                            <br />
                            <asp:Panel ID="Panel13" runat="server" Height="100px" ScrollBars="Vertical" Width="490px">
                                <asp:GridView ID="gvgruposotro" runat="server"
                                    Width="100%" AutoGenerateColumns="false" DataKeyNames="Direccion" 
                                    onrowdatabound="gvgruposotro_RowDataBound"
                                    onselectedindexchanged="gvgruposotro_SelectedIndexChanged"
                                    ShowHeader="False"
                                    CssClass="mGrid"> 
                                    <Columns>
                                        <asp:BoundField DataField="Empresa" HeaderText="Empresa" 
                                            SortExpression="Empresa" />  
                                    </Columns> 
                                </asp:GridView>
                            </asp:Panel>
                            <asp:Button ID="btnagregarlabotro" runat="server" Text="Agregar laboratorio" CssClass="boton" onclick="btnagregarlablab_Click"/>
                            <br />
                            <asp:Label ID="Label13" runat="server" Text="Solicitud de examenes" ></asp:Label>
                            <br />
                            <%--<asp:Panel ID="Panel14" runat="server" Height="140px" ScrollBars="Vertical" Width="350px">--%> 
                                <asp:TextBox ID="txtsoliciexaotro" runat="server" TextMode="MultiLine" Height="130px" Width="490px" Font-Size="Larger"></asp:TextBox>
                            <%--</asp:Panel>--%>
                            <br />
                            <br />
                            <%--<asp:Label ID="Label14" runat="server" Text="Resultado de examenes"></asp:Label>
                            <br />
                            <asp:Panel ID="Panel15" runat="server" Height="120px" ScrollBars="Vertical" Width="350px"> 
                                <asp:TextBox ID="txtresulexaotro" runat="server" TextMode="MultiLine" Height="95px" Width="320px"></asp:TextBox>
                            </asp:Panel>--%>
                        </div>
                    </ContentTemplate>
                </cc1:TabPanel>                
            </cc1:TabContainer>
            <div id="resultadoexamenes">
                <asp:Label ID="Label8" runat="server" Text="Resultado de examenes"></asp:Label>
                <br />
                <%--<asp:Panel ID="Panel11" runat="server" Height="120px" ScrollBars="Vertical" Width="350px"> --%>
                <asp:TextBox ID="txtresulexalab" runat="server" TextMode="MultiLine" Height="120px" Width="490px" Font-Size="Larger"></asp:TextBox>
                <%--<asp:TextBox ID="txtresulexalab" runat="server" CssClass="textos" TextMode="MultiLine" Height="95px" Width="490px" Font-Size="Larger"></asp:TextBox>--%>
                <%--</asp:Panel>--%>
            </div>
        </div>        
        
</ContentTemplate>
        


</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="Vacunas">
        <ContentTemplate>
            <div>

                
                <div id="tipovacunabtn">
                    <asp:Button ID="btngrabarvacunas" runat="server" Text="Nueva " CssClass="boton" onclick="btngrabarvacunas_Click" Width="110px"/>
                    <asp:Button ID="btncancelarvacunas" runat="server" Text="Cancelar" CssClass="boton" onclick="btncancelarvacunas_Click" Width="110px" Enabled="False" />
                </div>
                <div id="tipovacuna">
                    <asp:Label ID="Label15" runat="server" Text="Tipo de vacuna"></asp:Label>
                    <br />
                    <asp:CheckBox ID="cbAcuosa" runat="server" Text="Acuosa" Width="100px" 
                        Enabled="False" />                    
                    <asp:CheckBox ID="cbOral" runat="server" Enabled="False" Text="Oral" 
                        Width="100px"/>
                    <asp:CheckBox ID="cbNasal" runat="server" Text="Nasal" Enabled="False" 
                        Width="100px"/>
                    <asp:CheckBox ID="cbTipovacuna1" runat="server" Enabled="False"/>
                    <asp:TextBox ID="txttipovacuna1" ReadOnly="True" runat="server" 
                        CssClass="textos" MaxLength="20" Width="80px"></asp:TextBox>
                    <br />
                    <asp:CheckBox ID="cbAlergoide" runat="server" Enabled="False" Text="Alergoide" 
                        Width="100px"/>
                    <asp:CheckBox ID="cbAllpyral" runat="server" Enabled="False" Text="Allpyral" 
                        Width="100px"/>
                    <asp:CheckBox ID="cbTipovacuna2" runat="server" Enabled="False"/>
                    <asp:TextBox ID="txttipocavuna2" ReadOnly="True" runat="server" 
                        CssClass="textos" MaxLength="20" Width="80px"></asp:TextBox>

                </div>
                <div id="tipovacunatxt">
                    <asp:Label ID="Label16" runat="server" Text="Fecha" Width="40px"></asp:Label>
                    <asp:TextBox ID="txtfechevacunas" runat="server" CssClass="textos" 
                        ReadOnly="True" Width="100px"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label17" runat="server" Text="Frasco" Width="40px"></asp:Label>
                    <asp:TextBox ID="txtfrascovacunas" runat="server" CssClass="textos" 
                        ReadOnly="True" Width="100px"></asp:TextBox>
                </div>

              

                <div id="imprimirvacuna">
                    <asp:Button ID="btnimprimirfolio" runat="server" Text="Guardar Vacuna" Enabled="False" CssClass="boton" onclick="btnguardarimprimirfolio_Click"  Width="150px"/> <br />
                    <asp:Button ID="btnimprimirvacuna" runat="server" Text="Imprimir Vacuna" Enabled="False" CssClass="boton" onclick="ibtn_imprime_Click" OnClientClick="if(!confirm('Esta seguro de imprimir la vacuna seleccionada?, ESTO QUITARÁ LA VACUNA EN RECEPCIÓN')){return false;};" Width="150px"/>
                    <div id="d1"><asp:Label ID="lbfolio" runat="server" ></asp:Label></asp:Label></div>
                </div>
             
            </div>
           
            <div id="antigenos">
                <asp:Label ID="Label18" runat="server" Text="Antigenos"></asp:Label>
                <asp:Panel ID="Panel16" runat="server" Height="360px" ScrollBars="Vertical" Width="200px">
                    <asp:GridView ID="gvantigenovacunas" runat="server" Width="400px" 
                        ShowHeader="False" CssClass="mGrid" AutoGenerateColumns="False"
                        onrowdatabound="gvantigenovacunas_RowDataBound"                          
                        onselectedindexchanged='gvantigenovacunas_SelectedIndexChanged' Enabled="False">
                        <Columns>
                            <asp:BoundField DataField="Clave" SortExpression="Clave" HeaderText="Clave" 
                                ReadOnly="True">
                            <ItemStyle Width="30px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Nombre" SortExpression="Nombre" HeaderText="Nombre" ReadOnly="True"/>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>                
            </div>            
            <div id="composicion">
                <div align="center">  
                    <asp:Label ID="Label19" runat="server" Text="Composición de la vacuna"></asp:Label>
                </div>
                <asp:Panel ID="Panel17" runat="server" Height="360px" ScrollBars="Vertical" Width="750px">
                    <asp:GridView ID="gvcompsicionvacuna" runat="server" AutoGenerateColumns="False" 
                        Width="100%" CssClass="mGrid" 
                        onrowcommand="gvcompsicionvacuna_RowCommand">  
                        <EmptyDataTemplate>                          
                                <tr>
                                    <th scope="col" >Clave</th>
                                    <th scope="col" >Nombre del antígeno</th>
                                    <th scope="col" >Concentración</th>
                                    <th scope="col" >Dosis</th>
                                    <th scope="col" >Reacción</th>
                                    <th scope="col" >&nbsp;</th>
                                </tr>                          
                        </EmptyDataTemplate>                      
                        <Columns>
                            <asp:BoundField DataField="Clave" SortExpression="Clave" HeaderText="Clave" 
                                ReadOnly="True">
                            <ItemStyle Width="80px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Nombre" SortExpression="Nombre" 
                                HeaderText="Nombre del antígeno" ReadOnly="True">
                            <ItemStyle Width="300px" />
                            </asp:BoundField>
                            <asp:TemplateField HeaderText="Concentración">
                            <ItemTemplate>
                                <asp:TextBox ID="txtconcentracion" Width="70px" MaxLength="10" runat="server" Text='<%# Bind("Concentracion") %>'></asp:TextBox>
                            </ItemTemplate>
                                <ItemStyle Width="100px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Dosis">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtDosis" Width="70px" MaxLength="10" runat="server" Text='<%# Bind("Dosis") %>'></asp:TextBox>
                            </ItemTemplate>
                                <ItemStyle Width="80px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reacción">
                            <ItemTemplate>
                                <asp:TextBox ID="TxtReaccion" Width="70px" MaxLength="4" runat="server" Text='<%# Bind("Reaccion") %>'></asp:TextBox>
                            </ItemTemplate>
                                <ItemStyle Width="80px" />
                            </asp:TemplateField>
                            <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="ibtnguardar" ToolTip="Guardar dosis y reacción del antigeno" runat="server" ImageUrl="~/images/saveantigeno.png" CommandName="guardar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                            </ItemTemplate>                        
                            </asp:TemplateField>                            
                            <asp:TemplateField>
                            <ItemTemplate>
                                <asp:ImageButton ID="ibtneliminar" ToolTip="Eliminar dosis y reacción del antigeno" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                            </ItemTemplate>                        
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="di1" style="display:none; font-size:10px;" >
                <asp:Panel ID="pnl1" runat="server" Height="50px" Width="200px">
                    <asp:Label ID="lbfoliovacuna" runat="server" Text="Fecha" Width="200px" style="font-size:12px;font-family:Arial;"></asp:Label>
                    <br />
                    <asp:Label ID="lbnombre" runat="server" Width="250px" 
                        style="font-size:10px;font-weight:bold;font-family:Arial;"></asp:Label>
                    <br />
                    <asp:Label ID="lbfechavacuna" runat="server" Text="Cad: 00/00/2013 - 00/00/2013" Width="250px" style="font-size:10px;font-weight:bold;font-family:Arial;"></asp:Label>
                    <br />
                    <asp:Label ID="lbnombretxt" runat="server" Text="¡Mantengase en refigeración!" Width="250px" style="font-size:10px;font-family:Arial;"></asp:Label>
                </asp:Panel>
            </div>
        
         
</ContentTemplate>        
    


</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel4" runat="server" HeaderText="Tratamiento de Vacunas">
        <ContentTemplate>
            <br />
            <br />
            <br />  
            <div>
                <asp:Label ID="Label20" runat="server" Text="Cantidad de frascos:" Width="200px"></asp:Label>
                <asp:Label ID="lbNoFracos" runat="server" Width="100px" ></asp:Label>
                <asp:Label ID="Label21" runat="server" Text="Cantidad de dosis:" wh="200px"></asp:Label>
                <asp:Label ID="lbNoAllpyral" runat="server" Width="100px"></asp:Label>
                <asp:Label ID="Label32" runat="server" Text="Vacunas totales:" Width="200px"></asp:Label>
                <asp:Label ID="lbNoTotales" runat="server" Width="100px"></asp:Label>
            </div>
            <div style="overflow:hidden; width: 1000px; height:34px">               
                <table class="mGrid">
                    <tr>
                        <th width='115'>Fecha</th>
                        <th width='64'>Folio</th>
                        <th width='64'>Tipo</th>
                        <th width='95'>Antigeno</th>
                        <th width='500'>Nombre</th>
                        <th width='90'>Concentracion</th>
                        <th width='55'>Dosis</th>
                        <th width='70'>Reaccion</th>                        
                    </tr>
                </table>
            </div>
            <div style="overflow:auto; width:1000px; height:400px">                
                <%--<asp:Panel ID="Panel18" runat="server" Height="430px" ScrollBars="Vertical" Width="1000px">--%>
                    <%--<table class="mGrid" Width="1100px">                        
                        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                    </table>--%>
                <asp:GridView ID="gvFrascos" runat="server" Width="100%" CssClass="mGrid" AutoGenerateColumns="false" ShowHeader="false">
                    <Columns>
                        <asp:BoundField DataField="Fecha" SortExpression="Fecha" HeaderText="Fecha" ItemStyle-Width="100px" ReadOnly="True"/>
                        <asp:BoundField DataField="Folio" SortExpression="Folio" HeaderText="Folio" ItemStyle-Width="75px" ReadOnly="True"/>
                        <asp:BoundField DataField="Tipo" SortExpression="Tipo" HeaderText="Tipo" ItemStyle-Width="75px" ReadOnly="True"/>
                        <asp:BoundField DataField="Antigeno" SortExpression="Antigeno" HeaderText="Antigeno" ItemStyle-Width="110px" ReadOnly="True"/>
                        <asp:BoundField DataField="Nombre" SortExpression="Nombre" HeaderText="Nombre" ItemStyle-Width="400px" ReadOnly="True"/>
                        <asp:BoundField DataField="Concentracion" SortExpression="Concentracion" HeaderText="Concentracion" ItemStyle-Width="90px" ReadOnly="True"/>
                        <asp:BoundField DataField="Dosis" SortExpression="Dosis" HeaderText="Dosis" ItemStyle-Width="80px" ReadOnly="True"/>
                        <asp:BoundField DataField="Reaccion" SortExpression="Reaccion" HeaderText="Reaccion" ItemStyle-Width="80px" ReadOnly="True"/>
                    </Columns>                                            
                </asp:GridView>
                <%--</asp:Panel>--%>
            </div>        
        
</ContentTemplate>
    
</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel5" runat="server" HeaderText="Receta">
            <HeaderTemplate>
                Receta
            
</HeaderTemplate>
            
<ContentTemplate>
                <br />
  
                <div id="rmedicamentos">
                    <asp:Label ID="Label33" runat="server" Text="Medicamentos:"></asp:Label>
                    <asp:Panel ID="Panel19" runat="server" Height="220px" ScrollBars="Vertical" Width="610px">
                        <asp:GridView ID="gvMedicamentos" runat="server" 
                            onrowdatabound="gvMedicamentos_RowDataBound"
                            onselectedindexchanged='gvMedicamentos_SelectedIndexChanged'
                            Width="1100px" 
                            ShowHeader="False"
                            CssClass="mGrid2">
                        </asp:GridView>
                    </asp:Panel>
                </div>
                <div id="rpendientespaciente">
                    <asp:Label ID="Label34" runat="server" Text="Pendientes del paciente:"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtpedientespaciente" runat="server" TextMode="MultiLine" CssClass="textos" Height="150px" Width="340px"></asp:TextBox>
                </div>
                <br />
                <div id="rtratamiento">
                    <asp:Label ID="Label35" runat="server" Text="Tratamiento:"></asp:Label>
                    <br />                
                    <asp:TextBox ID="txtRecTrata" runat="server" TextMode="MultiLine" CssClass="textosnormal" Height="120px" Width="650px" onkeyup="ponerreceta2(this.value);"></asp:TextBox>
                </div>
                <div id="rtratamiento2">
                    <asp:Label ID="Label11" runat="server" Text="Tratamiento(2° receta):"></asp:Label>
                    <br />                
                    <asp:TextBox ID="txtRecTrata2" runat="server" TextMode="MultiLine" CssClass="textosnormal" Height="120px" Width="650px"></asp:TextBox>
                </div>



                <div id="rimprimir">
                    <asp:Label ID="Label36" runat="server" Text="Imprimir:"></asp:Label>
                    <br />
                    <asp:CheckBox ID="cbreceta" runat="server" Checked="True" 
                        Text="Imprimir receta"  />
                    <br />
                    <asp:CheckBox ID="cbImprimidoble" runat="server" Text="Imprimir doble receta" 
                       />
                    <br />
                    <asp:CheckBox ID="cbExaLab" runat="server" Text="Solicitud de exámenes de laboratorio" />
                    <br />
                    <asp:CheckBox ID="cbExaGab" runat="server" Text="Solicitud de exámenes de gabineta" />
                    <br />
                    <asp:CheckBox ID="cbExaOtros" runat="server" Text="Solicitud de exámenes Otros" />
                    <br />


                    <div id="rformatos">
                        <asp:Button ID="btnRecFormImprimir" runat="server" Text="Imprimir" Width="150px" CssClass="boton" onclick="btnRecFormImprimir_Click" />
                    </div>                
                </div>            
            
</ContentTemplate>
        
</cc1:TabPanel>
    </cc1:TabContainer>    
   
    </div>    
    <%--<div id="barralateralguardar"></div>    --%>
    <div id="datos">
        <asp:SqlDataSource ID="datos_notasevolucion" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"            
            
            SelectCommand="SELECT * FROM [Vista_Receta_Medica] WHERE (([Expediente] = @Expediente) AND ([NFecha] = @NFecha))">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
                <asp:SessionParameter Name="NFecha" SessionField="con" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>        
    </div>    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ibtn_guardar" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>

