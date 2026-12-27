<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="antecedentespatologicos.aspx.cs" Inherits="antecedentespatologicos" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" type="text/css" href="css/tab.css" />
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>    
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <div style="display:none"><asp:TextBox ID="txtotrosmedicamentosmas" runat="server" Width="180px" CssClass="textos" TextMode="MultiLine" Height="60px" /> </div>
    <div  id="tabcentro">
    <cc1:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
        CssClass="ajax__tab_yuitabview-theme" Height="630px" Width="93%">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Antecedetes patológicos">
        <ContentTemplate>
            <div ><!--Incicia GENERALES-->
                <div id="enfermedades">
                    Enfermedades
                    <asp:CheckBoxList ID="cblPrurito1" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cblPrurito1_SelectedIndexChanged">
                        <asp:ListItem>Ninguna</asp:ListItem>
                        <asp:ListItem>Varicela</asp:ListItem>
                        <asp:ListItem>Sarampión</asp:ListItem>
                        <asp:ListItem>Rubeola </asp:ListItem>
                        <asp:ListItem>Parotiditis</asp:ListItem>
                        <asp:ListItem>Hepatitis tipo A</asp:ListItem>
                        <asp:ListItem>Hepatitis tipo B</asp:ListItem>
                        <asp:ListItem>Dengue</asp:ListItem>
                        <asp:ListItem>COVID</asp:ListItem>
                        <asp:ListItem>Influenza</asp:ListItem>
                    </asp:CheckBoxList>                               
                   
                    <asp:CheckBoxList ID="cbliebreotras" runat="server" AutoPostBack="True"  onselectedindexchanged="cbliebreotras_SelectedIndexChanged">
                        <asp:ListItem>Fiebre Tifoidea</asp:ListItem>
                        <asp:ListItem>Otras enfermedades</asp:ListItem>                    
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="txtotrasenfer" runat="server"  Width="150px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>    
                <div id="cirugias">
                    Cirugías
                    <asp:CheckBoxList ID="cblcirugias" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cblcirugias_SelectedIndexChanged">
                        <asp:ListItem>Ninguna</asp:ListItem>
                        <asp:ListItem>Adenoides</asp:ListItem>
                        <asp:ListItem>Amigdalas</asp:ListItem>
                        <asp:ListItem>D. Cornetes</asp:ListItem>
                        <asp:ListItem>Rinoplastia</asp:ListItem>
                        <asp:ListItem>Apéndice</asp:ListItem>
                        <asp:ListItem>Otras cirugías</asp:ListItem>
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="txtotrscirugias" runat="server"  Width="150px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Medio ambiente">
        <ContentTemplate>
            <div ><!--Inicia GENERALES-->
                <div id="maguarderia">
                    <asp:CheckBox ID="cbguarderia" runat="server" Text="Guardería" CssClass="labels"/>
                </div>
                <div id="mafumadora">
                    <asp:Label ID="Label9" runat="server" Text="Fumador paciente" CssClass="labels"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rblfomador" AutoPostBack="true" OnSelectedIndexChanged="rblfomador_IndexChanged" runat="server">                        
                        <asp:ListItem>No</asp:ListItem>                 
                        <asp:ListItem>Si</asp:ListItem>       
                    </asp:RadioButtonList>
                    <asp:Label ID="Label10" runat="server" Text="Cantidad de cigarros" CssClass="labels"></asp:Label><br />
                    <asp:TextBox ID="txtcantidad" runat="server"  Width="50px" CssClass="textos" /><br />
                    <asp:Label ID="Label11" runat="server" Text="descripción" CssClass="labels"></asp:Label><br />
                    <asp:TextBox ID="txtdescripcion" runat="server"  Width="140px" CssClass="textos" Height="40px" TextMode="MultiLine"/>
               </div>
                <div id="mafumadores">
                    <asp:Label ID="Label1" runat="server" Text="Fumadores" CssClass="labels"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rbltipoevo" runat="server">
                        <asp:ListItem>Ninguno</asp:ListItem>
                        <asp:ListItem>Padre</asp:ListItem>
                        <asp:ListItem>Madre</asp:ListItem>
                        <asp:ListItem>Ambos</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <div id="maplantas">
                    <asp:Label ID="Label2" runat="server" Text="Plantas" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBox ID="cbnotiene" runat="server" Text="No tiene" AutoPostBack="true" oncheckedchanged="cbnotiene_CheckedChanged" />
                    <asp:CheckBox ID="cbhojas" runat="server" Text="Hojas" AutoPostBack="true" oncheckedchanged="cbhojas_CheckedChanged" />
                    <asp:CheckBox ID="cbflores" runat="server" Text="Flores" AutoPostBack="true" oncheckedchanged="cbflores_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtplantas" runat="server"  Width="170px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="maanimales">
                    <asp:Label ID="Label3" runat="server" Text="Animales" CssClass="labels"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rblanimales" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblanimales_IndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Pelo</asp:ListItem>
                        <asp:ListItem>Pluma</asp:ListItem>
                        <asp:ListItem>Ambos</asp:ListItem>
                    </asp:RadioButtonList>
                    <div id="maanimales2">
                        <asp:CheckBox ID="cbperro" runat="server" Text="Perro" Enabled="false" />
                        <asp:CheckBox ID="cbgato" runat="server" Text="Gato" Enabled="false" />
                        <asp:CheckBox ID="cbpelootro" runat="server" Text="Otro" Enabled="false" AutoPostBack="true" OnCheckedChanged="cbpelootro_CheckedChanged"/>
                        <asp:TextBox ID="txtpelootro" runat="server" CssClass="textos" Width="100px" Enabled="false" />
                    </div>
                </div> 
                <div id="mainfecciones">                    
                    <asp:CheckBox ID="cbinfecciones" runat="server" Text="Infecciones" AutoPostBack="true" oncheckedchanged="cbinfecciones_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtinfecciones" runat="server" TextMode="MultiLine" Width="200px" Height="70px" CssClass="textos"/>                    
                </div>
                <div id="maalmohada">
                    <asp:Label ID="Label4" runat="server" Text="Almohada" CssClass="labels"></asp:Label>
                    <br />
                    <asp:RadioButtonList ID="rbalmohada" runat="server" AutoPostBack="true" onselectedindexchanged="rbalmohada_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Delcrón</asp:ListItem>
                        <asp:ListItem>Plumas</asp:ListItem>
                        <asp:ListItem>Pochota</asp:ListItem>
                        <asp:ListItem>Hule espuma</asp:ListItem>
                        <asp:ListItem>Otro</asp:ListItem>
                    </asp:RadioButtonList>                    
                    <asp:TextBox ID="txtalmohadaotro" ReadOnly="true" runat="server"  Width="180px" CssClass="textos" TextMode="MultiLine" Height="60px" />
                </div>
                <div id="maventilacion">
                    <asp:Label ID="Label5" runat="server" Text="Ventilación" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cblventilzacion" runat="server" AutoPostBack="true" onselectedindexchanged="cblventilzacion_SelectedIndexChanged">
                        <asp:ListItem>Normal</asp:ListItem>
                        <asp:ListItem>Ventilador</asp:ListItem>
                        <asp:ListItem>Aire acondicionado</asp:ListItem>                        
                    </asp:CheckBoxList>                
                </div>
                <div id="macondiexternas">
                    <asp:Label ID="Label6" runat="server" Text="Condición externa" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cblcondiexternas" runat="server">
                        <asp:ListItem>Normal</asp:ListItem>
                        <asp:ListItem>Humedad</asp:ListItem>
                        <asp:ListItem>Polvo en casa</asp:ListItem>                        
                    </asp:CheckBoxList>                
                </div>
                <div id="mareccionacon">
                    <asp:Label ID="Label7" runat="server" Text="Reaccion con" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cblreccionacon" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cblreccionacon_SelectedIndexChanged">
                        <asp:ListItem>Sin reaccion</asp:ListItem>
                        <asp:ListItem>Ejercicio</asp:ListItem>
                        <asp:ListItem>Emociones</asp:ListItem>
                        <asp:ListItem>Cambios de temperatura</asp:ListItem>
                        <asp:ListItem>Infecciones</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:TextBox ID="txtrecconotros" ReadOnly="true" runat="server"  Width="180px" CssClass="textos" TextMode="MultiLine" Height="60px" />               
                </div>            
                <div id="maalergicoamedi">
                    <asp:Label ID="Label8" runat="server" Text="Alergico a medicamentos" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cblalergicoamedic"  runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cblalergicoamedic_SelectedIndexChanged">
                        <asp:ListItem>No</asp:ListItem>
                        <asp:ListItem>Penicilina</asp:ListItem>
                        <asp:ListItem>Sulfas</asp:ListItem>
                        <asp:ListItem>Macrolidos</asp:ListItem>
                        <asp:ListItem>ASA</asp:ListItem>
                        <asp:ListItem>Dipirona</asp:ListItem>
                        <asp:ListItem>Aminoglocúcidos</asp:ListItem>
                        <asp:ListItem>Medios de c.</asp:ListItem>
                        <asp:ListItem>Anestesicos</asp:ListItem>
                        <asp:ListItem>AINES</asp:ListItem>
                        <asp:ListItem>Quinolonas</asp:ListItem>
                        <asp:ListItem>Otros medicamentos</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:TextBox ID="txtalergicomedicotros" runat="server"   Width="180px" CssClass="textos" TextMode="MultiLine" Height="60px" />               
                </div>
                <div id="mcasatecho">
                    <asp:Label ID="Label12" runat="server" Text="Casa tipo de techo" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cbtipotecho" runat="server">
                        <asp:ListItem>Lamina zing</asp:ListItem>
                        <asp:ListItem>Lamina de asbesto</asp:ListItem>
                        <asp:ListItem>Concreto</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:TextBox ID="txttipotecho" runat="server"  Width="180px" CssClass="textos" TextMode="MultiLine" Height="60px" />               
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
    </cc1:TabContainer>
    </div>

      

   
    </ContentTemplate>
    </asp:UpdatePanel>    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>


