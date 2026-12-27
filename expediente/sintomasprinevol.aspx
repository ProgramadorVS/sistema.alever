<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="sintomasprinevol.aspx.cs" Inherits="sintomasprinevol" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">    
    <script src="../js/jsclinica.js" type="text/javascript"></script>
    <script src="../js/jquery-1.6.2.min.js" type="text/javascript"></script>
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <script type = "text/javascript">        
        function Validate() {            
            var CHK = document.getElementById("<%=cblprurito.ClientID%>");
            var checkbox = CHK.getElementsByTagName("input");            
            aler('hola');
            if (checkbox[0].checked) {
                for (var i = 1; i < checkbox.length; i++) {
                    checkbox[i].checked                
                }
            }
        }
        function checkme(chkbox) {
            var rbldolor = document.getElementByID('<%=rbldolor.ClientID%>');
            if (chkbox.checked) {
                aler('hi');
                rbldolor.disabled = false;
            }
            else {
                rbldolor.disabled = true;
            }
        } 
</script>    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <div id="tabcentro">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <cc1:tabcontainer ID="TabContainer1" runat="server" ActiveTabIndex="0" CssClass="ajax__tab_yuitabview-theme" Height="530px" Width="1000px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Síntomas Principales">
        <ContentTemplate>
            <div>
                <div id="tipoevo">
                    Tiempo de Evolucion:
                    <asp:TextBox ID="txttiempoevolucion" runat="server" Width="100px" onkeypress="javascript:return ValidNum(event);"
                        CssClass="textos" MaxLength="10"/>
                </div>
                <div id="rinorreas">
                    Rinorreas
                    <br />
                    <asp:RadioButtonList ID="rblrinorreas" runat="server" CssClass="CheckBoxConEstilo">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Hialina</asp:ListItem>
                        <asp:ListItem>Mucosa</asp:ListItem>
                        <asp:ListItem>Purulenta</asp:ListItem>
                    </asp:RadioButtonList>
               </div>
                <div id="estornudos">
                    Estornudos
                    <asp:RadioButtonList ID="rblestornudos" runat="server">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Salva</asp:ListItem>
                        <asp:ListItem>Esporádicos</asp:ListItem>                    
                    </asp:RadioButtonList>
                </div>
                <div id="prurito">
                    Prurito
                    <br />                    
                    <asp:CheckBoxList ID="cblprurito" runat="server" AutoPostBack="True" 
                        OnSelectedIndexChanged="cblprurito_SelectedIndexChanged" >
                        <asp:ListItem >No tiene</asp:ListItem>
                        <asp:ListItem>Nasal</asp:ListItem>
                        <asp:ListItem>Otico</asp:ListItem>
                        <asp:ListItem>Ocular</asp:ListItem>
                        <asp:ListItem>Piel</asp:ListItem>
                        <asp:ListItem>Paladar</asp:ListItem>
                    </asp:CheckBoxList>               

                </div> 
                <div id="tos">
                    Tos
                    <br />
                    <asp:RadioButtonList ID="rbltos" runat="server">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Seca</asp:ListItem>
                        <asp:ListItem>Esporádica</asp:ListItem>
                        <asp:ListItem>Continua</asp:ListItem>
                        <asp:ListItem>Broncoespasmo</asp:ListItem>
                        <asp:ListItem>Flemosa</asp:ListItem>                    
                    </asp:RadioButtonList>
                </div>
                <div id="ojos">
                    Ojos
                    <br />
                    <asp:CheckBoxList ID="cblojos" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cblojos_SelectedIndexChanged">
                        <asp:ListItem >Normales</asp:ListItem>
                        <asp:ListItem>Prurito</asp:ListItem>
                        <asp:ListItem>Lagrimeo</asp:ListItem>
                        <asp:ListItem>Fotofobia</asp:ListItem>
                        <asp:ListItem>Secrecion</asp:ListItem>
                    </asp:CheckBoxList>
                </div>
                <div id="oidos">
                    Oídos
                    <br />
                    <asp:RadioButtonList ID="rbloidos" runat="server">
                        <asp:ListItem>Normales</asp:ListItem>
                        <asp:ListItem>Otalgia</asp:ListItem>
                        <asp:ListItem>Hipoacucia</asp:ListItem>                                      
                    </asp:RadioButtonList>
                    <asp:CheckBox ID="cbotros" runat="server" Text="Otros" AutoPostBack="True" oncheckedchanged="cbotros_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtosecrecion" runat="server" ReadOnly="True" Width="150px" 
                        CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>            
                <div id="cefalea">
                    Cefalea
                    <br />
                    <asp:RadioButtonList ID="rblcefalea" runat="server">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Frontal</asp:ListItem>
                        <asp:ListItem>Coronal</asp:ListItem>                                      
                        <asp:ListItem>Universal</asp:ListItem>                                      
                    </asp:RadioButtonList>
                </div>
                <div id="abdomen">
                    Abdomen
                    <br />                
                    <asp:CheckBox ID="cbdolor" runat="server" Text="Dolor" 
                        oncheckedchanged="cbdolor_CheckedChanged" AutoPostBack="True" />
                    <br />
                    <asp:RadioButtonList ID="rbldolor" Enabled="False" runat="server">
                        <asp:ListItem>Cólico</asp:ListItem>
                        <asp:ListItem>Continuo</asp:ListItem>                    
                    </asp:RadioButtonList>
                    <asp:CheckBox ID="cbdolor2" runat="server" Text="Rel. con alimentos" 
                        AutoPostBack="True" oncheckedchanged="cbdolor2_CheckedChanged" />
                    <br />
                    <asp:CheckBoxList ID="cbldolor2" Enabled="False" runat="server">
                        <asp:ListItem>Antes</asp:ListItem>
                        <asp:ListItem>Durante</asp:ListItem>
                        <asp:ListItem>Después</asp:ListItem>                    
                    </asp:CheckBoxList>
                </div>
                <div id="piel">
                    Piel
                    <br />
                    <asp:CheckBoxList ID="cblpiel" runat="server" AutoPostBack="True" onselectedindexchanged="cblpiel_SelectedIndexChanged">
                        <asp:ListItem >Normal</asp:ListItem>
                        <asp:ListItem>Pústula</asp:ListItem>
                        <asp:ListItem>Pápula</asp:ListItem> 
                        <asp:ListItem>Ronchas</asp:ListItem>
                        <asp:ListItem>Rash</asp:ListItem>
                        <asp:ListItem>Eczema</asp:ListItem>
                        <asp:ListItem>Púrpura</asp:ListItem>                   
                    </asp:CheckBoxList>
                    
                    <asp:CheckBox ID="cbotrospiel" runat="server" Text="Otros" AutoPostBack="True" oncheckedchanged="cbotrospiel_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtotorspiel" runat="server" Width="150px" ReadOnly="True" 
                        CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Evolución">
        <ContentTemplate>
            <div>
                <div id="tipodeevo">
                    Tipo de evolución
                    <br />
                    <asp:RadioButtonList ID="rbltipoevo" runat="server">
                        <asp:ListItem>Igual</asp:ListItem>
                        <asp:ListItem>Disminuye</asp:ListItem>
                        <asp:ListItem>Aumenta</asp:ListItem>                    
                    </asp:RadioButtonList>
               </div>
                <div id="hospprevias">
                    Hosp. previas
                    <asp:RadioButtonList ID="dblhospprevias" runat="server" AutoPostBack="True" OnSelectedIndexChanged="dblhospprevias_IndexChanged">
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem>Si</asp:ListItem>                    
                    </asp:RadioButtonList>
                    <asp:TextBox ID="txthospitalisacion" runat="server" ReadOnly="true"  Width="50px" CssClass="textos"  />
                </div>
                <div id="medicamentos">
                <div >
                    Medicamentos
                    <br />
                    <asp:CheckBoxList ID="cblmedicamentos" runat="server"
                        AutoPostBack="True" 
                        onselectedindexchanged="cblmedicamentos_SelectedIndexChanged">
                        <asp:ListItem>Ninguno</asp:ListItem>
                        <asp:ListItem>Beta 2</asp:ListItem>
                        <asp:ListItem>Xantinas</asp:ListItem>                                         
                    </asp:CheckBoxList>                    
                </div>
                <div id="medianti">
                    <asp:CheckBox ID="cbantihistaminico" runat="server" Text="Antihistamínicos" Width="200px" AutoPostBack="true" OnCheckedChanged="cbantihistaminico_CheckedChanged"/>
                    <div>
                        &nbsp;<asp:CheckBox ID="cbh1" runat="server" Text="H1" AutoPostBack="true" OnCheckedChanged="cbh1_CheckedChanged"/><br />
                        &nbsp;<asp:CheckBox ID="cbh2" runat="server" Text="H2" AutoPostBack="true" OnCheckedChanged="cbh2_CheckedChanged"/><br />
                        &nbsp;<asp:CheckBox ID="cbh3" runat="server" Text="H3" AutoPostBack="true" OnCheckedChanged="cbh3_CheckedChanged"/><br />
                    </div>
                </div>
                <div id="mediotros">                    
                    <asp:CheckBox ID="cbotrosmedicamentos" runat="server" Text="Otros Medicamentos" AutoPostBack="True" oncheckedchanged="cbotrosmedicamentos_CheckedChanged"/><br />
                    <asp:TextBox ID="txtmedicamentos" runat="server" ReadOnly="true"  Width="170px" CssClass="textos" TextMode="MultiLine" Height="60px" />
                </div> 
                </div>         

                <div id="antibioticos">
                    <div>
                    Antibióticos
                    <br />                
                    <asp:CheckBoxList ID="cblantibioticos" runat="server"
                        AutoPostBack="True" 
                        onselectedindexchanged="cblantibioticos_SelectedIndexChanged">
                        <asp:ListItem>Ninguno</asp:ListItem>
                        <asp:ListItem>Sulfas</asp:ListItem>
                        <asp:ListItem>Penicilina</asp:ListItem>
                        <asp:ListItem>Cefalosporina</asp:ListItem>
                    </asp:CheckBoxList>
                    </div>
                <div id="antibioticos1">
                    <asp:CheckBox ID="cbotrapen" runat="server" Text="Otra penicilina" AutoPostBack="true" OnCheckedChanged="cbotrapen_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtantibioticos" runat="server" ReadOnly="true" Width="150px" CssClass="textos"/>
                    <br />
                    <asp:CheckBox ID="cbmacrolido" runat="server" Text="Macrolido" AutoPostBack="true" OnCheckedChanged="cbmacrolido_CheckedChanged"/>
                    <br />
                    <asp:CheckBox ID="cbamino" runat="server" Text="Aminoglocúcidos" AutoPostBack="true" OnCheckedChanged="cbamino_CheckedChanged"/>
                    <%--<asp:CheckBox ID="cbamino" runat="server" Text="Quinolonas" AutoPostBack="true" OnCheckedChanged="cbamino_CheckedChanged"/>--%>
                </div > 
                <div id="antibioticoso">                    
                    <asp:CheckBox ID="cbotrosantibioticos" runat="server" Text="Otros antibioticos" AutoPostBack="true" OnCheckedChanged="cbotrosantibioticos_CheckedChanged"/><br />
                    <asp:TextBox ID="txtotroantibioticos" runat="server" ReadOnly="true"  Width="170px" CssClass="textos" TextMode="MultiLine" Height="60px" />
                </div>
                </div>
                <div id="antiflamatorios">
                    Antiflamatorios
                    <br />
                    <asp:RadioButtonList ID="rblantifla" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblantifla_IndexChanged">
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem>Esteroideos</asp:ListItem>                    
                    </asp:RadioButtonList>
                    <asp:CheckBoxList ID="cblantifla" Enabled="false" runat="server">
                        <asp:ListItem>Sistemicos</asp:ListItem>
                        <asp:ListItem>Inhalados</asp:ListItem>
                        <asp:ListItem>Tópicos</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:CheckBox ID="cbotrosantiflamatorios" Enabled="false" runat="server" Text="Otros antiflamatorios" AutoPostBack="true" OnCheckedChanged="cbotrosantiflamatorios_CheckedChanged"/><br />
                    <asp:TextBox ID="txtotrosanti" runat="server" ReadOnly="true"  Width="170px" CssClass="textos" TextMode="MultiLine" Height="60px" />
                </div>
                <div id="preventivos">
                    Preventivos
                    <br />
                    <asp:CheckBoxList ID="cblpreventivos" runat="server"
                        AutoPostBack="True" 
                        onselectedindexchanged="cblpreventivos_SelectedIndexChanged">
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem>Cromoglicato</asp:ListItem>
                        <asp:ListItem>Nedocromilo</asp:ListItem>
                        <asp:ListItem>Antileucotrienos</asp:ListItem>
                        <asp:ListItem>Ketotifeno</asp:ListItem>
                    </asp:CheckBoxList>                
                    <div id="otrosmedi">
                    <asp:CheckBox ID="cbotrosmedi" runat="server" Text="Otros Medicamentos" AutoPostBack="true" OnCheckedChanged="cbotrosmedi_CheckedChanged"/>
                    <br />
                    <asp:TextBox ID="txtotrosmedica" runat="server" ReadOnly="true"  Width="250px" CssClass="textos" TextMode="MultiLine" Height="100px" />
                </div>
                </div>            
                <div id="inmunoterapia">
                    <asp:Label ID="Label1" runat="server" Text="Inmunoterapia" CssClass="labels"></asp:Label>
                    <br/>
                    <asp:CheckBox ID="cbInmunoTerSi" runat="server" Text="Si" AutoPostBack="True" oncheckedchanged="cbInmunoTerSi_CheckedChanged" />
                    <asp:CheckBox ID="cbInmunoTerNo" runat="server" Text="No" AutoPostBack="True" oncheckedchanged="cbInmunoTerNo_CheckedChanged" />
                    <br/>
                    <asp:TextBox ID="txtInmunoterapia" runat="server" Width="180px" MaxLength="200" ReadOnly="True" CssClass="textos" TextMode="MultiLine" Height="80px" />
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
    </cc1:tabcontainer>
    </ContentTemplate>
    </asp:UpdatePanel>    
    </div>
    
    <div id="datos">
        <asp:SqlDataSource ID="data_sintomas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Sintomas_principales] WHERE [Expediente] = @Expediente" 
            InsertCommand="INSERT INTO [Sintomas_principales] ([Expediente], [TiempoEvolucion], [Rno_tiene], [Rhialina], [Rmucosa], [Rpurulenta], [Eno_tiene], [Esalva], [Eesporadicos], [Pno_tiene], [Pnasal], [Potico], [Pocular], [Ppiel], [Ppaladar], [Tno_tiene], [Tseca], [Tesporadica], [Tcontinua], [Tbroncoespasmo], [Tflemosa], [Onormales], [Oprurito], [Olagrimeo], [Ofotofobia], [Osecrecion], [Oinormales], [Oiotalgia], [Oihipoacucia], [Oiotros], [Oiotros1], [Cno_tiene], [Cfrontal], [Ccoronal], [Cuniversal], [Adolor], [Acolico], [Acontinuo], [Arelacion_alimentos], [Aantes], [Adurante], [Adespues], [Pnormal], [Ppustula], [Ppapula], [Pronchas], [Prash], [Peczema], [Ppurpura], [Potros], [Potros1]) VALUES (@Expediente, @TiempoEvolucion, @Rno_tiene, @Rhialina, @Rmucosa, @Rpurulenta, @Eno_tiene, @Esalva, @Eesporadicos, @Pno_tiene, @Pnasal, @Potico, @Pocular, @Ppiel, @Ppaladar, @Tno_tiene, @Tseca, @Tesporadica, @Tcontinua, @Tbroncoespasmo, @Tflemosa, @Onormales, @Oprurito, @Olagrimeo, @Ofotofobia, @Osecrecion, @Oinormales, @Oiotalgia, @Oihipoacucia, @Oiotros, @Oiotros1, @Cno_tiene, @Cfrontal, @Ccoronal, @Cuniversal, @Adolor, @Acolico, @Acontinuo, @Arelacion_alimentos, @Aantes, @Adurante, @Adespues, @Pnormal, @Ppustula, @Ppapula, @Pronchas, @Prash, @Peczema, @Ppurpura, @Potros, @Potros1)" 
            SelectCommand="SELECT [Expediente], [TiempoEvolucion], [Rno_tiene], [Rhialina], [Rmucosa], [Rpurulenta], [Eno_tiene], [Esalva], [Eesporadicos], [Pno_tiene], [Pnasal], [Potico], [Pocular], [Ppiel], [Ppaladar], [Tno_tiene], [Tseca], [Tesporadica], [Tcontinua], [Tbroncoespasmo], [Tflemosa], [Onormales], [Oprurito], [Olagrimeo], [Ofotofobia], [Osecrecion], [Oinormales], [Oiotalgia], [Oihipoacucia], [Oiotros], [Oiotros1], [Cno_tiene], [Cfrontal], [Ccoronal], [Cuniversal], [Adolor], [Acolico], [Acontinuo], [Arelacion_alimentos], [Aantes], [Adurante], [Adespues], [Pnormal], [Ppustula], [Ppapula], [Pronchas], [Prash], [Peczema], [Ppurpura], [Potros], [Potros1] FROM [Sintomas_principales] WHERE ([Expediente] = @Expediente)" 
        
            UpdateCommand="UPDATE [Sintomas_principales] SET [TiempoEvolucion] = @TiempoEvolucion, [Rno_tiene] = @Rno_tiene, [Rhialina] = @Rhialina, [Rmucosa] = @Rmucosa, [Rpurulenta] = @Rpurulenta, [Eno_tiene] = @Eno_tiene, [Esalva] = @Esalva, [Eesporadicos] = @Eesporadicos, [Pno_tiene] = @Pno_tiene, [Pnasal] = @Pnasal, [Potico] = @Potico, [Pocular] = @Pocular, [Ppiel] = @Ppiel, [Ppaladar] = @Ppaladar, [Tno_tiene] = @Tno_tiene, [Tseca] = @Tseca, [Tesporadica] = @Tesporadica, [Tcontinua] = @Tcontinua, [Tbroncoespasmo] = @Tbroncoespasmo, [Tflemosa] = @Tflemosa, [Onormales] = @Onormales, [Oprurito] = @Oprurito, [Olagrimeo] = @Olagrimeo, [Ofotofobia] = @Ofotofobia, [Osecrecion] = @Osecrecion, [Oinormales] = @Oinormales, [Oiotalgia] = @Oiotalgia, [Oihipoacucia] = @Oihipoacucia, [Oiotros] = @Oiotros, [Oiotros1] = @Oiotros1, [Cno_tiene] = @Cno_tiene, [Cfrontal] = @Cfrontal, [Ccoronal] = @Ccoronal, [Cuniversal] = @Cuniversal, [Adolor] = @Adolor, [Acolico] = @Acolico, [Acontinuo] = @Acontinuo, [Arelacion_alimentos] = @Arelacion_alimentos, [Aantes] = @Aantes, [Adurante] = @Adurante, [Adespues] = @Adespues, [Pnormal] = @Pnormal, [Ppustula] = @Ppustula, [Ppapula] = @Ppapula, [Pronchas] = @Pronchas, [Prash] = @Prash, [Peczema] = @Peczema, [Ppurpura] = @Ppurpura, [Potros] = @Potros, [Potros1] = @Potros1 WHERE [Expediente] = @Expediente">
            <DeleteParameters>
                <asp:Parameter Name="Expediente" Type="Int32" />
            </DeleteParameters>
            <InsertParameters>
                <asp:Parameter Name="Expediente" Type="Int32" />
                <asp:Parameter Name="TiempoEvolucion" Type="Int32" />
                <asp:Parameter Name="Rno_tiene" Type="Boolean" />
                <asp:Parameter Name="Rhialina" Type="Boolean" />
                <asp:Parameter Name="Rmucosa" Type="Boolean" />
                <asp:Parameter Name="Rpurulenta" Type="Boolean" />
                <asp:Parameter Name="Eno_tiene" Type="Boolean" />
                <asp:Parameter Name="Esalva" Type="Boolean" />
                <asp:Parameter Name="Eesporadicos" Type="Boolean" />
                <asp:Parameter Name="Pno_tiene" Type="Byte" />
                <asp:Parameter Name="Pnasal" Type="Byte" />
                <asp:Parameter Name="Potico" Type="Byte" />
                <asp:Parameter Name="Pocular" Type="Byte" />
                <asp:Parameter Name="Ppiel" Type="Byte" />
                <asp:Parameter Name="Ppaladar" Type="Byte" />
                <asp:Parameter Name="Tno_tiene" Type="Boolean" />
                <asp:Parameter Name="Tseca" Type="Boolean" />
                <asp:Parameter Name="Tesporadica" Type="Boolean" />
                <asp:Parameter Name="Tcontinua" Type="Boolean" />
                <asp:Parameter Name="Tbroncoespasmo" Type="Boolean" />
                <asp:Parameter Name="Tflemosa" Type="Boolean" />
                <asp:Parameter Name="Onormales" Type="Byte" />
                <asp:Parameter Name="Oprurito" Type="Byte" />
                <asp:Parameter Name="Olagrimeo" Type="Byte" />
                <asp:Parameter Name="Ofotofobia" Type="Byte" />
                <asp:Parameter Name="Osecrecion" Type="Byte" />
                <asp:Parameter Name="Oinormales" Type="Boolean" />
                <asp:Parameter Name="Oiotalgia" Type="Boolean" />
                <asp:Parameter Name="Oihipoacucia" Type="Boolean" />
                <asp:Parameter Name="Oiotros" Type="Byte" />
                <asp:Parameter Name="Oiotros1" Type="String" />
                <asp:Parameter Name="Cno_tiene" Type="Boolean" />
                <asp:Parameter Name="Cfrontal" Type="Boolean" />
                <asp:Parameter Name="Ccoronal" Type="Boolean" />
                <asp:Parameter Name="Cuniversal" Type="Boolean" />
                <asp:Parameter Name="Adolor" Type="Byte" />
                <asp:Parameter Name="Acolico" Type="Boolean" />
                <asp:Parameter Name="Acontinuo" Type="Boolean" />
                <asp:Parameter Name="Arelacion_alimentos" Type="Byte" />
                <asp:Parameter Name="Aantes" Type="Byte" />
                <asp:Parameter Name="Adurante" Type="Byte" />
                <asp:Parameter Name="Adespues" Type="Byte" />
                <asp:Parameter Name="Pnormal" Type="Byte" />
                <asp:Parameter Name="Ppustula" Type="Byte" />
                <asp:Parameter Name="Ppapula" Type="Byte" />
                <asp:Parameter Name="Pronchas" Type="Byte" />
                <asp:Parameter Name="Prash" Type="Byte" />
                <asp:Parameter Name="Peczema" Type="Byte" />
                <asp:Parameter Name="Ppurpura" Type="Byte" />
                <asp:Parameter Name="Potros" Type="Byte" />
                <asp:Parameter Name="Potros1" Type="String" />
            </InsertParameters>
            <SelectParameters>
                <asp:QueryStringParameter DefaultValue="-1" Name="Expediente" 
                    QueryStringField="exp" Type="Int32" />
            </SelectParameters>
            <UpdateParameters>
                <asp:Parameter Name="TiempoEvolucion" Type="Int32" />
                <asp:Parameter Name="Rno_tiene" Type="Boolean" />
                <asp:Parameter Name="Rhialina" Type="Boolean" />
                <asp:Parameter Name="Rmucosa" Type="Boolean" />
                <asp:Parameter Name="Rpurulenta" Type="Boolean" />
                <asp:Parameter Name="Eno_tiene" Type="Boolean" />
                <asp:Parameter Name="Esalva" Type="Boolean" />
                <asp:Parameter Name="Eesporadicos" Type="Boolean" />
                <asp:Parameter Name="Pno_tiene" Type="Byte" />
                <asp:Parameter Name="Pnasal" Type="Byte" />
                <asp:Parameter Name="Potico" Type="Byte" />
                <asp:Parameter Name="Pocular" Type="Byte" />
                <asp:Parameter Name="Ppiel" Type="Byte" />
                <asp:Parameter Name="Ppaladar" Type="Byte" />
                <asp:Parameter Name="Tno_tiene" Type="Boolean" />
                <asp:Parameter Name="Tseca" Type="Boolean" />
                <asp:Parameter Name="Tesporadica" Type="Boolean" />
                <asp:Parameter Name="Tcontinua" Type="Boolean" />
                <asp:Parameter Name="Tbroncoespasmo" Type="Boolean" />
                <asp:Parameter Name="Tflemosa" Type="Boolean" />
                <asp:Parameter Name="Onormales" Type="Byte" />
                <asp:Parameter Name="Oprurito" Type="Byte" />
                <asp:Parameter Name="Olagrimeo" Type="Byte" />
                <asp:Parameter Name="Ofotofobia" Type="Byte" />
                <asp:Parameter Name="Osecrecion" Type="Byte" />
                <asp:Parameter Name="Oinormales" Type="Boolean" />
                <asp:Parameter Name="Oiotalgia" Type="Boolean" />
                <asp:Parameter Name="Oihipoacucia" Type="Boolean" />
                <asp:Parameter Name="Oiotros" Type="Byte" />
                <asp:Parameter Name="Oiotros1" Type="String" />
                <asp:Parameter Name="Cno_tiene" Type="Boolean" />
                <asp:Parameter Name="Cfrontal" Type="Boolean" />
                <asp:Parameter Name="Ccoronal" Type="Boolean" />
                <asp:Parameter Name="Cuniversal" Type="Boolean" />
                <asp:Parameter Name="Adolor" Type="Byte" />
                <asp:Parameter Name="Acolico" Type="Boolean" />
                <asp:Parameter Name="Acontinuo" Type="Boolean" />
                <asp:Parameter Name="Arelacion_alimentos" Type="Byte" />
                <asp:Parameter Name="Aantes" Type="Byte" />
                <asp:Parameter Name="Adurante" Type="Byte" />
                <asp:Parameter Name="Adespues" Type="Byte" />
                <asp:Parameter Name="Pnormal" Type="Byte" />
                <asp:Parameter Name="Ppustula" Type="Byte" />
                <asp:Parameter Name="Ppapula" Type="Byte" />
                <asp:Parameter Name="Pronchas" Type="Byte" />
                <asp:Parameter Name="Prash" Type="Byte" />
                <asp:Parameter Name="Peczema" Type="Byte" />
                <asp:Parameter Name="Ppurpura" Type="Byte" />
                <asp:Parameter Name="Potros" Type="Byte" />
                <asp:Parameter Name="Potros1" Type="String" />
                <asp:Parameter Name="Expediente" Type="Int32" />
            </UpdateParameters>
        </asp:SqlDataSource>
    </div>
    <%--<div id="barralateralguardar">
        <asp:ImageButton ID="ibtn_guardar" runat="server" Width="40px" 
                CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" 
                onclick="ibtn_guardar_Click"/>
    </div>--%>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>
