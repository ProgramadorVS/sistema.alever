<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="antecedentesherencia.aspx.cs" Inherits="antecedentesherencia" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">         
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <script language="javascript" type="text/javascript">
        // This Script is used to maintain Grid Scroll on Partial Postback
        var scrollTop;
        //Register Begin Request and End Request 
        Sys.WebForms.PageRequestManager.getInstance().add_beginRequest(BeginRequestHandler);
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        //Get The Div Scroll Position
        Function BeginRequestHandler(sender, args) 
        {
        var m = document.getElementById('tabcentro');
        scrollTop=m.scrollTop;
        }
        //Set The Div Scroll Position
        function EndRequestHandler(sender, args)
        {
        var m = document.getElementById('tabcentro');
        m.scrollTop = scrollTop;
        } 
    </script>
    <script language="javascript" type="text/javascript">
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_beginRequest(beginRequest);
        function beginRequest() {
            prm._scrollPosition = null;
        }        
    </script>
    
    <script language="javascript" type="text/javascript">
         onPageLoading : function(sender, args) {

             // get a list of the panels that are going to

             // be updated

             var updatedPanels = args.get_panelsUpdating();

             if(updatedPanels && updatedPanels.length > 0){

  

                 // clear the array

                 Array.clear(this._elements); 

  

                 // find all elements with the 

                 // and remember the scroll position 

                 for(var i = 0; i < updatedPanels.length; i++) {

                     Array.forEach($majax.getElementsByClassName('maintain-scroll', null, updatedPanels[i]),

                     function(e){

                         if(e.id) {

                             Array.add(this._elements, { "id":e.id, "x": e.scrollLeft, "y":e.scrollTop });

                         }

                     }, this); 

                 }

             }

         },

  

         onPageLoaded : function(sender, args) {

  

             var updatedPanels = args.get_panelsUpdated();

             if(updatedPanels && updatedPanels.length > 0){

                 // find all elements with the 

                 // and remember the scroll position 

                 for(var i = 0; i < updatedPanels.length; i++) {

                     Array.forEach(this._elements, function(e){

                         var element = $get(e.id, updatedPanels[i]);

                         if(element) {

                             element.scrollLeft = e.x;

                             element.scrollTop = e.y;

                         }

                     }, this);

                 }

             } 

         }
    </script>

    <script language="JavaScript" type="text/jscript">
        function ponerpeso(valor) {
            var texto = document.getElementById('<%= ddlpesocaimientos.ClientID %>');
            if (valor < 2.5) {
                texto.value = "Hipotrófico"
            }
            if (valor > 2.5 && valor < 3.5) {
                texto.value = "Eutrófico"
            }
            if (valor > 3.5) {
                texto.value = "Hipetrófico"
            }
            if (valor =="" || valor == null || valor ==NaN) {
                texto.value = ""
            }

        } 
    </script>
    <link rel="stylesheet" type="text/css" href="css/tab.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        

    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div  id="tabcentro">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>    
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <cc1:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" CssClass="ajax__tab_yuitabview-theme" Height="560px" Width="1000px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Antecedentes Heredo Familiares">
        <ContentTemplate>
            <div style="overflow:auto;">
                <div id="padre">                                        
                    <asp:Label ID="Label22" runat="server" Text="Padre:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cbPrurito1" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbPrurito1_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Rinitis</asp:ListItem>
                        <asp:ListItem>Urticaria</asp:ListItem>
                        <asp:ListItem>Asma </asp:ListItem>
                        <asp:ListItem>Angiodema </asp:ListItem>
                        <asp:ListItem>Medicamentos</asp:ListItem>
                        <asp:ListItem>A alimentos</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="OsecrecionTextBox" runat="server" ReadOnly="True" 
                        Width="150px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="madre">
                    <asp:Label ID="Label10" runat="server" Text="Madre:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cbMadre" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbMadre_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Rinitis</asp:ListItem>
                        <asp:ListItem>Urticaria</asp:ListItem>
                        <asp:ListItem>Asma </asp:ListItem>
                        <asp:ListItem>Angiodema </asp:ListItem>
                        <asp:ListItem>Medicamentos</asp:ListItem>
                        <asp:ListItem>A alimentos</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="txtOtrosMadre" runat="server" ReadOnly="True"  Width="150px" 
                        CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="ambos">
                    <asp:Label ID="Label11" runat="server" Text="Ambos:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cbAmbos" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbAmbos_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Rinitis</asp:ListItem>
                        <asp:ListItem>Urticaria</asp:ListItem>
                        <asp:ListItem>Asma </asp:ListItem>
                        <asp:ListItem>Angiodema </asp:ListItem>
                        <asp:ListItem>Medicamentos</asp:ListItem>
                        <asp:ListItem>A alimentos</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="txtAmbosOtros" runat="server" ReadOnly="True" Width="150px" 
                        CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="otrof">
                    <asp:Label ID="Label12" runat="server" Text="Otro familiar:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtOtroFamiliar" runat="server" ReadOnly="True" Width="250px" 
                        CssClass="textos"/>                
                    <asp:CheckBoxList ID="cbOtroFamiliar" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbOtroFamiliar_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Rinitis</asp:ListItem>
                        <asp:ListItem>Urticaria</asp:ListItem>
                        <asp:ListItem>Asma </asp:ListItem>
                        <asp:ListItem>Angiodema </asp:ListItem>
                        <asp:ListItem>Medicamentos</asp:ListItem>
                        <asp:ListItem>A alimentos</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>                               
                    <asp:TextBox ID="txtOtroFamiliarOtro" runat="server" ReadOnly="True" Width="150px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="otrosant">
                    <asp:Label ID="Label13" runat="server" Text="Otros antecedentes heredofamiliares:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBoxList ID="cbOtrosantecendeshere" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbOtrosantecendeshere_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Diabeticos</asp:ListItem>
                        <asp:ListItem>Hipertensos</asp:ListItem>
                        <asp:ListItem>Tuberculosis </asp:ListItem>
                        <asp:ListItem>Fibrosis quistica </asp:ListItem>
                        <asp:ListItem>Otros antecedentes heredofamiliares</asp:ListItem>                    
                    </asp:CheckBoxList>   
                     
                    <asp:TextBox ID="txtOotros_heredo_familiares1" runat="server" ReadOnly="True"  
                        Width="350px" CssClass="textos" TextMode="MultiLine" Height="50px" />

                    <div id="otrosant1">
                    <asp:CheckBox ID="cbOcardiacos" runat="server" ReadOnly="true" 
                        Text="Cardiacos"  Width="120px" AutoPostBack="True" 
                        oncheckedchanged="cbOcardiacos_CheckedChanged"/>
                    <asp:TextBox ID="txtOcardiacos" runat="server"  Width="150px" CssClass="textos"/>
                    <br />
                    <asp:CheckBox ID="cbOrenales" runat="server" ReadOnly="true" Text="Renales" 
                        Width="120px" AutoPostBack="True" oncheckedchanged="cbOrenales_CheckedChanged"/>
                    <asp:TextBox ID="txtOrenales" runat="server"  Width="150px" CssClass="textos"/>
                    <br />
                    <asp:CheckBox ID="cbOcongenitas" runat="server" ReadOnly="true" 
                        Text="E. Congenitas" Width="120px" AutoPostBack="True" 
                        oncheckedchanged="cbOcongenitas_CheckedChanged"/>
                    <asp:TextBox ID="txtOcongenitas" runat="server"  Width="150px" CssClass="textos"/>
                  
                    </div>
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Antecedentes Perinatales">        
        <ContentTemplate>
            <div>
                <div id="a">
                    <asp:Label ID="Label1" runat="server" Text="Antecedentes de la madre" CssClass="labels"></asp:Label>
                    <br />
                    <asp:Label ID="Label9" runat="server" Text="Gesta:" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="txtagesta" runat="server"  Width="50px" CssClass="textos" />
                    <asp:RadioButtonList ID="rblamenaza" runat="server">
                        <asp:ListItem>Embarazo normal</asp:ListItem>
                        <asp:ListItem>Amenaza de aborto</asp:ListItem>
                    </asp:RadioButtonList>
                    <%--<asp:CheckBoxList ID="rblamenaza" runat="server" AutoPostBack="true" >
                        <asp:ListItem>Embarazo normal</asp:ListItem>
                        <asp:ListItem>Amenaza de aborto</asp:ListItem>                        
                    </asp:CheckBoxList>--%>
                    <asp:RadioButtonList ID="cbaembarzo" runat="server">
                        <asp:ListItem>Parto normal</asp:ListItem>
                        <asp:ListItem>Forceps</asp:ListItem>
                        <asp:ListItem>Cesarea</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:CheckBoxList ID="cbaembarzo1" runat="server" AutoPostBack="true" onselectedindexchanged="cbaembarzo_SelectedIndexChanged">                        
                        <asp:ListItem>Hipoxia neonatal</asp:ListItem>
                        <asp:ListItem>Embarazo multiple</asp:ListItem>
                    </asp:CheckBoxList>
                    <asp:TextBox ID="txtembarazogmelar" runat="server" MaxLength="2"  CssClass="textos" ReadOnly="true" Width="40px" />
                </div>
                <div id="antecpesos">
                    <asp:Label ID="Label2" runat="server" Text="Peso al nacer:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:TextBox ID="txtnacimientos" runat="server" CssClass="textos" onkeyup="ponerpeso(this.value)" Height="20px" Width="50px" />
                    <asp:Label ID="Label3" runat="server" Text="Kgs:" CssClass="labels"></asp:Label>
                    <br />
                    <asp:TextBox ID="ddlpesocaimientos" runat="server"  CssClass="textos" Height="20px" Width="150px" Enabled="true" />
                </div>
                <div id="d">
                    <asp:Label ID="Label4" runat="server" Text="DX Perinatal" CssClass="labels"></asp:Label>
                    <br />
                    <%--<asp:CheckBoxList ID="cbd" runat="server">
                        <asp:ListItem>Prematuro</asp:ListItem>
                        <asp:ListItem>Maduro</asp:ListItem>
                        <asp:ListItem>Postmaduro</asp:ListItem>                        
                    </asp:CheckBoxList>--%>
                    <asp:RadioButtonList ID="cbd" runat="server">
                        <asp:ListItem>Prematuro</asp:ListItem>
                        <asp:ListItem>Maduro</asp:ListItem>
                        <asp:ListItem>Postmaduro</asp:ListItem>                         
                    </asp:RadioButtonList>                                                   
                </div>
                <div id="n">
                    <asp:Label ID="Label5" runat="server" Text="Neonato inmediato" CssClass="labels"></asp:Label>
                    <br />                    
                    <asp:CheckBoxList ID="cbn" runat="server" AutoPostBack="true" onselectedindexchanged="cbn_SelectedIndexChanged">
                        <asp:ListItem>Normal</asp:ListItem>
                        <asp:ListItem>Ictericia</asp:ListItem>
                        <asp:ListItem>Fototerapia</asp:ListItem>
                        <asp:ListItem>Exanguineo</asp:ListItem>
                        <asp:ListItem>Incubadora</asp:ListItem>
                        <asp:ListItem>Infeccion</asp:ListItem>
                        <asp:ListItem>Insuficiencia respiratoria</asp:ListItem>                        
                    </asp:CheckBoxList>                               
                    <asp:CheckBox ID="cbnotros" runat="server" Text="Otros" AutoPostBack="true" OnCheckedChanged="cbnotros_CheckedChanged" />
                    <br />
                    <asp:TextBox ID="txtnotros" runat="server"  Width="150px" ReadOnly="true" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
                <div id="antecalimentacion">
                    <asp:Label ID="Label6" runat="server" Text="Alim. al seno marterno" CssClass="labels" Width="190px"></asp:Label>                                                     
                    <asp:DropDownList id="ddlalimentacion_al_seno" runat="server" Width="180px">
                        <asp:ListItem Value="1">NO</asp:ListItem>
                        <asp:ListItem Value="2">De 1 a 4 meses</asp:ListItem>
                        <asp:ListItem Value="3">De 4 a 6 meses</asp:ListItem>
                        <asp:ListItem Value="4">Más de 6 meses</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    <asp:Label ID="Label7" runat="server" Text="Inicios de ablactación" CssClass="labels" Width="190px"></asp:Label>
                    <asp:DropDownList id="ddlinicios_de_ablactacion" runat="server" Width="180px">
                        <asp:ListItem Value="1">NO</asp:ListItem>
                        <asp:ListItem Value="2">Antes de 1 mese</asp:ListItem>
                        <asp:ListItem Value="3">De 4 a 6 Meses</asp:ListItem>
                        <asp:ListItem Value="4">Más de 6 Meses</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div id="antemas">
                    <asp:CheckBox ID="cberge" runat="server" Text="Erge" Width="300px"/>
                    <br />
                    <asp:CheckBox ID="cbintolerancia" runat="server" Text="Intolerancia a la leche" Width="300px" />
                </div>
                <div id="antecnormal">
                    <asp:Label ID="Label8" runat="server" Text="Desarrollo psicomotor" CssClass="labels"></asp:Label>
                    <br />
                    <asp:CheckBox ID="cbDnorma" runat="server" Text="Normal" AutoPostBack="true" OnCheckedChanged="cbDnorma_CheckedChanged" />
                    <asp:CheckBox ID="cbDanormal" runat="server" Text="Anormal" AutoPostBack="true" OnCheckedChanged="cbDanormal_CheckedChanged" /><br />
                    <asp:TextBox ID="txtDanormal_razon" runat="server"  Width="150px" CssClass="textos" TextMode="MultiLine" Height="50px" />
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
    </cc1:TabContainer>       
    </ContentTemplate>
    </asp:UpdatePanel>   
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>

