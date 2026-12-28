<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaingreso.master" AutoEventWireup="true" CodeFile="ingresodepaciente.aspx.cs" Inherits="ingresodepaciente" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true" enableSessionState = "true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function calendarShown(sender, args) {
            sender._popupBehavior._element.style.zIndex = 10005;
        }
    </script>
    <script type="text/javascript">
        function hacerScrollHorizontal() {
            var PanelEncabezado = document.getElementById("Panel1");
            Panelinmovilscroll.top = Panelscroll.top;
            //var PanelScroll = document.getElementById("PanelScroll");
            //PanelEncabezado.scrollLeft = PanelScroll.scrollLeft;
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function CallPrint(strid) {
            var f = new Date();
            var folio = '';
            var nombre = '';

            var impreso = document.getElementById('<%= chkImpreso.ClientID %>');
            var frasco = document.getElementById('<%= text_frasco.ClientID %>');
            
           // alert(impreso.value);
           // alert(frasco.value);

            if (!frasco.value) {
                alert("No hay ninguna vacuna por imprimir.");

            }
            else
             { 
            

                if (impreso.value == 'SI') {
                    alert("La Vacuna ya se imprimió anteriormente. Imposible volver a imprimir.");
                 }
                else 
                 {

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
             }
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function abrir() {
            var url = 'repcomposicion.aspx?exp=' + Session("exp").toString() + '&vac=' + Session("vac").toString();
            window.open(url, 'Composición de la Vacuna', 'width=800,height=600,left=50,top=50');
        }
    </script>
       
      <script language="JavaScript" type="text/jscript">

          function ValidNum(e) {
              var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
              return ((tecla > 47 && tecla < 58) || tecla == 08 || tecla == 46 || tecla == 009 tecla == 9);
          }
      </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>        
    <div id="pagina">
        <asp:UpdatePanel ID="upnl_princiapl" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
        <ContentTemplate>        
        <div id="error1">
            <asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Medium" ForeColor="#CC3300"></asp:Label>
        </div>        
        <div id="imagen">
            <asp:Image ID="Image1" runat="server" Width="650px" 
                ImageUrl="~/images/logoclinica.png" Height="550px" />
        </div>
        <div id="nombreexp">
            <asp:Label ID="Label1" runat="server" Text="Nombre Paciente"></asp:Label>
        </div>           
        <div id="buscari">
          
        </div>
        </ContentTemplate>
        </asp:UpdatePanel>
        <div id="cliente">                
           
            
            <table style="width: 100%;">
                <tr>
                    <td>
                     
                      <asp:TextBox ID="text_nombre" runat="server" Width="320px" CssClass="textos"></asp:TextBox>   
                    </td>
                    <td>
                         <asp:ImageButton ID="imgbtn_busca" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="imgbtn_busca_Click" />                                             
                    </td>
                    
                </tr>

    
            </table>
           
           
           
            <asp:Panel ID="Panel1" runat="server" Height="225px" ScrollBars="Vertical" Width="350px" 
            BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" BorderColor="Black" BorderWidth="1px" Width="100%">
                <ContentTemplate>
                <asp:GridView ID="grid_pacientes" runat="server" AutoGenerateColumns="False" 
                    DataSourceID="data_pacientes" Width="350px" 
                    onselectedindexchanged="grid_pacientes_SelectedIndexChanged" 
                    onrowdatabound="grid_pacientes_RowDataBound" ShowHeader="False"
                    CssClass="mGrid" DataKeyNames="Expediente">
                    <Columns>                            
                        <%--<asp:BoundField DataField="Expediente" HeaderText="Expediente" SortExpression="Expediente" />--%>
                        <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre" />
                    </Columns>
                </asp:GridView>
                </ContentTemplate>
                </asp:UpdatePanel>
               
            </asp:Panel>
        </div>
        <asp:UpdatePanel ID="UpdatePanel5" runat="server" BorderColor="Black" BorderWidth="1px" Width="95%">
        <ContentTemplate> 
        <div id="fecha">
            <asp:Label ID="Label2" runat="server" Text="Expediente " Height="22px"></asp:Label>
            <br />
            <asp:Label ID="Label21" class="label" runat="server" Text="Nombre" Height="22px"></asp:Label>                                
            <br />
            <asp:Label ID="Label3" class="label" runat="server" Text="Fecha de Ingreso" Height="22px"></asp:Label>                                
            <br />
            <asp:Label ID="Label4" class="label" runat="server" Text="Fecha de Nacimiento" Height="22px"></asp:Label>                                
            <br />
            <asp:Label ID="Label5" class="label" runat="server" Text="Sexo" Height="22px"></asp:Label>                                
            <br />
            <asp:Label ID="Label6" class="label" runat="server" Text="Edad Actual" Height="22px"></asp:Label>                               
            <br />
            <asp:Label ID="Label7" class="label" runat="server" Text="Padre" Height="22px"></asp:Label>                                
            <br />
            <asp:Label ID="Label8" class="label" runat="server" Text="Madre" Height="22px"></asp:Label>                
            <br />
             <asp:Label ID="Label13" class="label" runat="server" Text="Firma Docs." Height="22px"></asp:Label>                
            <br />
            <asp:Label ID="Label22" class="label2" runat="server" Text="Última consulta" Height="22px" ></asp:Label>   
                       
        </div>            

        <div id="fechatexto">
            <asp:TextBox ID="text_expediente" runat="server" Width="60px" CssClass="textos" ReadOnly="true"></asp:TextBox>
            <br />
            <asp:TextBox ID="text_nombreide" runat="server" Width="350px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_fechaIng" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_nfechaNac" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_sexo" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_edad" runat="server" Width="100px" CssClass="textoslower" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_padre" runat="server" Width="350px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:TextBox ID="text_madre" runat="server" Width="350px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
             <asp:TextBox ID="text_Responsable" runat="server" Width="350px" CssClass="textos" ReadOnly="true"></asp:TextBox> 
              <asp:TextBox ID="text_AvisosFirmados" runat="server" Width="30px" CssClass="textos" ReadOnly="true"></asp:TextBox>
               <asp:TextBox ID="text_FechaFirma" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>           
            <br />
             <table >
                <tr>
                    <td> 
                          <asp:TextBox ID="text_ultimaconsulta" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox> 
                    </td>
                    <td>
                         <asp:Label ID="lblImpreso" runat="server" Text="Vacuna Impresa?" Width="150px"></asp:Label> <asp:TextBox ID="chkImpreso" runat="server" text="NO" Width="20px" />
                    </td>
                   
                </tr>
            </table>

            
                    
        </div>   
        <div id="crearnuevavacuna">
            <asp:Button ID="btn_agregar" runat="server" Text="Crear nueva vacuna" 
                CssClass="boton" Visible="false"
                BackColor="#FF3300" BorderColor="Red"/>            
        </div>         
        <div id="fechavacuna">                
            <asp:Label ID="Label10" runat="server" Text="Fecha" Width="50px"></asp:Label>
            <asp:TextBox ID="text_fecha" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
            <br />
            <asp:Label ID="Label11" runat="server" Text="Frasco" Width="50px"></asp:Label>
            <asp:TextBox ID="text_frasco" runat="server" Width="100px" CssClass="textos" ReadOnly="true"></asp:TextBox>            
        </div>
        <div id="checks">
            <div>
                <asp:CheckBox ID="check_acuosa" runat="server" Text=" Acuosa" Width="117px" Enabled="false"/>
               &nbsp;&nbsp; <asp:CheckBox ID="cbTipovacuna1" runat="server" Width="15px" />
                &nbsp;<asp:TextBox ID="txttipovacuna1" ReadOnly="true" runat="server" CssClass="textos" MaxLength="20" Width="100px"></asp:TextBox>
                <asp:CheckBox ID="check_oral" runat="server" Text=" Oral" Width="140px" Enabled="false" />
            </div>
            <div>
                <asp:CheckBox ID="cbTipovacuna2" runat="server" Width="15px" />
                &nbsp;<asp:TextBox ID="txttipocavuna2" ReadOnly="true" runat="server" CssClass="textos" MaxLength="20" Width="100px"></asp:TextBox>
                <asp:CheckBox ID="check_alergoide" runat="server" Text=" Alergoide" Width="117px" Enabled="false" />
                &nbsp;&nbsp;&nbsp;<asp:CheckBox ID="check_nasal" runat="server" Text=" Nasal" Width="140px"  Enabled="false"/>
            </div>
        </div>            
        <div id="buscarvacunas">
            <asp:ImageButton ID="imgBuscarVacuna" runat="server" 
                ImageUrl="~/images/search.png" Width="30px" />
        </div>
        <div id="busqueda2">
            <asp:Label ID="Label9" runat="server" Text="Nombre Vacuna"></asp:Label> 
            <br />               
            <asp:TextBox ID="text_vacunas" runat="server" Width="310px" CssClass="textos"></asp:TextBox>                            
            <asp:Panel ID="Panel2" runat="server" Height="185px" ScrollBars="Vertical" 
                Width="340px" BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:GridView ID="grid_pacientes2" runat="server" Width="400px"
                    onselectedindexchanged="grid_pacientes2_SelectedIndexChanged"
                    onrowdatabound="grid_pacientes2_RowDataBound" ShowHeader="False"
                    CssClass="mGrid" DataKeyNames="Vacuna" AutoGenerateColumns="false" >
                    <Columns>
                        <asp:BoundField DataField="Vacuna" SortExpression="Vacuna" HeaderText="Vacuna">                            
                        </asp:BoundField>                        
                        <asp:BoundField DataField="Nombre" SortExpression="Nombre" HeaderText="Nombre">                            
                        </asp:BoundField>
                        <%--<asp:BoundField DataField="" SortExpression="" HeaderText="Vacuna">                            
                        </asp:BoundField>--%>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
        <div id="vacunas">
            <asp:Panel ID="Panel3" runat="server" Height="199px" ScrollBars="Vertical" 
                Width="650px" BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px">
                <asp:GridView ID="grid_vacunas" Width="600px" runat="server" AutoGenerateColumns="false" 
                        CssClass="mGrid">
                        <Columns>
                        <asp:BoundField DataField="Clave" SortExpression="Clave" HeaderText="Clave">                            
                        </asp:BoundField>                        
                        <asp:BoundField DataField="Nombre" SortExpression="Nombre" HeaderText="Nombre">                            
                        </asp:BoundField>
                        <asp:BoundField DataField="Concentracion" SortExpression="Concentracion" HeaderText="Concentracion">                            
                        </asp:BoundField>
                        <asp:BoundField DataField="Dosis" SortExpression="Dosis" HeaderText="Dosis">                            
                        </asp:BoundField>
                        <asp:BoundField DataField="Reaccion" SortExpression="Reaccion" HeaderText="Reaccion">                            
                        </asp:BoundField>
                        <%--<asp:BoundField DataField="" SortExpression="" HeaderText="Vacuna">                            
                        </asp:BoundField>--%>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </div>
       
        <div id="imprimirvacuna" style="display:none;">
            <asp:Button ID="btnimprimirfolio" runat="server" Text="Imprimir Vacuna" CssClass="boton" OnClientClick="CallPrint('di1')" Width="150px"/>
            <div id="d1"><asp:Label ID="lbfolio" runat="server" Text="Antigenos"></asp:Label></div>
        </div>
        <div id="di1" style="display:none; font-size:10px;" >
            <asp:Panel ID="pnl1" runat="server" Height="50px" Width="200px">
                <asp:Label ID="lbfoliovacuna" runat="server" Text="0" Width="200px" style="font-size:12px;font-family:Arial;"></asp:Label>					
                <br />
                <asp:Label ID="lbnombre" runat="server" Text="" Width="160px" style="font-size:10px;font-weight:bold;font-family:Arial;"></asp:Label>
                <br />
                <asp:Label ID="lbfechavacuna" runat="server" Text="VACUNA NO VALIDA" Width="250px" style="font-size:10px;font-weight:bold;font-family:Arial;"></asp:Label>
                <br />
				<asp:Label ID="lbnombretxt" runat="server" Text="¡Mantengase en refrigeración!" Width="250px" style="font-size:10px;font-weight:bold;font-family:Arial;"></asp:Label>
            </asp:Panel>
        </div>
        </ContentTemplate>
        </asp:UpdatePanel>
    </div>               
    <asp:SqlDataSource ID="data_referenciales" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        DeleteCommand="DELETE FROM [Datos_referenciales] WHERE [Expediente] = @Expediente" 
        InsertCommand="INSERT INTO [Datos_referenciales] ([Expediente], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono],[Responsable]) VALUES 
                            (@Expediente, UPPER(@Padre), UPPER(@OcupacionPadre), UPPER(@Madre), UPPER(@OcupacionMadre), UPPER(@Conyuge), UPPER(@OcupacionConyuge), UPPER(@Recomienda), UPPER(@Domicilio), @Telefono, UPPER(@Responsable))" 
        SelectCommand="SELECT [Expediente], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono], [Responsable] FROM [Datos_referenciales] WHERE ([Expediente] = @Expediente)"         
        UpdateCommand="UPDATE [Datos_referenciales] SET [Padre] = UPPER(@Padre), [OcupacionPadre] = UPPER(@OcupacionPadre), [Madre] = UPPER(@Madre), [OcupacionMadre] = UPPER(@OcupacionMadre)
                              ,[Conyuge] = UPPER(@Conyuge), [OcupacionConyuge] = UPPER(@OcupacionConyuge), [Recomienda] = UPPER(@Recomienda), [Domicilio] = UPPER(@Domicilio), [Telefono] = @Telefono, [Responsable]=UPPER(@Responsable) WHERE [Expediente] = @Expediente">
        <DeleteParameters>
            <asp:Parameter Name="Expediente" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="Expediente" Type="Int32" />
            <asp:Parameter Name="Padre" Type="String" />
            <asp:Parameter Name="OcupacionPadre" Type="String" />
            <asp:Parameter Name="Madre" Type="String" />
            <asp:Parameter Name="OcupacionMadre" Type="String" />
            <asp:Parameter Name="Conyuge" Type="String" />
            <asp:Parameter Name="OcupacionConyuge" Type="String" />
            <asp:Parameter Name="Recomienda" Type="String" />
            <asp:Parameter Name="Domicilio" Type="String" />
            <asp:Parameter Name="Telefono" Type="String" />
            <asp:Parameter Name="Responsable" Type="String" />
        </InsertParameters>
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="Padre" Type="String" />
            <asp:Parameter Name="OcupacionPadre" Type="String" />
            <asp:Parameter Name="Madre" Type="String" />
            <asp:Parameter Name="OcupacionMadre" Type="String" />
            <asp:Parameter Name="Conyuge" Type="String" />
            <asp:Parameter Name="OcupacionConyuge" Type="String" />
            <asp:Parameter Name="Recomienda" Type="String" />
            <asp:Parameter Name="Domicilio" Type="String" />
            <asp:Parameter Name="Telefono" Type="String" />
              <asp:Parameter Name="Responsable" Type="String" />
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
     <div id="nuevopaciente" runat="server">
        <asp:Panel ID="pnlPopup" runat="server" CssClass="CajaDialogo">        
       
                    <asp:Button id="btnShowPopup" runat="server" style="display:none" />
            		<cc1:ModalPopupExtender ID="mdlPopup" runat="server" TargetControlID="btnShowPopup" PopupControlID="pnlPopup" CancelControlID="btnClose" BackgroundCssClass="modalBackground"/>
                    <asp:Label ID="Label12" runat="server" Text="Nuevo paciente" BackColor="#0066FF" ForeColor="White" Width="1020px"></asp:Label>
                    <br />
                    <br />                
                    <div align="left">    
                   <table style="width: 100%;">
        <tr>
            <td class="style1">
                Nombre:</td>
            <td class="style2">
                <asp:TextBox ID="txt_nombre" name="foco" runat="server" Width="300px" MaxLength="500" 
                    CssClass="textos"  TabIndex="1"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="alta" runat="server" ControlToValidate="txt_nombre" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>                                
                Sexo:
                </td>
            <td class="style3" >                                
                <asp:RadioButtonList ID="rbl_sexo" runat="server"  
                    RepeatDirection="Horizontal" Width="100px" CssClass="textos" TabIndex="2"
                    onclick="GetRadioButtonListSelectedValue(this);">
                    <asp:ListItem Value="FEMENINO">F</asp:ListItem>
                    <asp:ListItem Value="MASCULINO">M</asp:ListItem>
                </asp:RadioButtonList>                                                
            </td>            
            <td>
                Fecha de nacimiento:
                <asp:TextBox ID="txt_fnacimiento" runat="server" Width="100px" CssClass="textos" TabIndex="3" MaxLength="10"  ></asp:TextBox>
                <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                        Mask="99/99/9999" MaskType="Date" TargetControlID="txt_fnacimiento" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True"></cc1:MaskedEditExtender> 
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ValidationGroup="alta" runat="server" ControlToValidate="txt_fnacimiento" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>
                <br />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Direccion:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_direecion" runat="server" Width="350px" CssClass="textos" TabIndex="4" MaxLength="100"></asp:TextBox>
                 Ciudad:
                <asp:TextBox ID="txt_ciudad" runat="server" Width="150px" CssClass="textos" TabIndex="5" MaxLength="100"></asp:TextBox>
                 C.P.:
                <asp:TextBox ID="txt_cp" runat="server" Width="70px"  onkeypress="javascript:return ValidNum(event);" CssClass="textos" TabIndex="6" MaxLength="6"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" 
                    ForeColor="#CC3300" runat="server" 
                    ErrorMessage="*" ControlToValidate="txt_cp" 
                    ValidationExpression="\d{5,6}" ValidationGroup="alta"></asp:RegularExpressionValidator>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Estado:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_estado" runat="server" Width="150px" CssClass="textos" TabIndex="7" MaxLength="100"></asp:TextBox>
                &nbsp; Pais:
                <asp:TextBox ID="txt_pais" runat="server" Width="150px" CssClass="textos" TabIndex="8" MaxLength="100"></asp:TextBox>
                &nbsp;&nbsp;&nbsp; Ocupación:
                <asp:TextBox ID="txt_ocupacion" runat="server" Width="200px" CssClass="textos" TabIndex="9" MaxLength="100"></asp:TextBox>
            </td>
            <td>                
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Teléfono:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_telefono" runat="server" onkeypress="javascript:return ValidNum(event);" Width="110px" CssClass="textos" TabIndex="10" MaxLength="20"></asp:TextBox>

                <asp:RegularExpressionValidator 
                        ID="RegularExpressionValidator4" 
                        ForeColor="#CC3300" runat="server" 
                        ErrorMessage="Debe tener exactamente 10 dígitos" 
                        ControlToValidate="txt_telefono" 
                        ValidationExpression="^(\d{10})?$" 
                        ValidationGroup="alta">
                    </asp:RegularExpressionValidator>
                </td>
            </tr>

               
          <tr>
            <td class="style1">
                Teléfono2:</td>
               <td colspan="3">
                <asp:TextBox ID="txt_loc" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100"></asp:TextBox>
                      <asp:RegularExpressionValidator 
                        ID="RegularExpressionValidator2" 
                        ForeColor="#CC3300" runat="server" 
                        ErrorMessage="Debe tener exactamente 10 dígitos" 
                        ControlToValidate="txt_loc" 
                        ValidationExpression="^(\d{10})?$" 
                        ValidationGroup="alta">
                    </asp:RegularExpressionValidator>
                </td>
            </tr>

          <tr>
            <td class="style1">
                Whatsapp:</td>
               <td colspan="3">
                <asp:TextBox ID="txt_whatsapp" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100"></asp:TextBox>
                      <asp:RegularExpressionValidator 
                        ID="RegularExpressionValidator5" 
                        ForeColor="#CC3300" runat="server" 
                        ErrorMessage="Debe tener exactamente 10 dígitos" 
                        ControlToValidate="txt_whatsapp" 
                        ValidationExpression="^(\d{10})?$" 
                        ValidationGroup="alta">
                    </asp:RegularExpressionValidator>
                </td>
            </tr>



 <tr>
            <td class="style1">
                     E-mail:&nbsp; </td>
     <td>
                <asp:TextBox ID="txt_email" runat="server" Width="180px"  class="lowercase"  TabIndex="12" MaxLength="200"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" 
                    ForeColor="#CC3300" runat="server" 
                    ErrorMessage="*" ControlToValidate="txt_email" 
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ValidationGroup="alta"></asp:RegularExpressionValidator>
                    Paciente:&nbsp;
                <asp:DropDownList ID="ddl_tipo" runat="server" Width="190px" CssClass="textos" TabIndex="13"
                    DataSourceID="data_tipo" DataTextField="Empresa" DataValueField="Clave">
                </asp:DropDownList>
                    <asp:SqlDataSource ID="data_tipo" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"         
        SelectCommand="SELECT Clave,Empresa FROM Tipo_Paciente"> 
    </asp:SqlDataSource>
         </td>
     </tr>

      
        <tr>
            <td class="style1">
                Padre:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_padre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="14"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionp" runat="server" Width="250px" CssClass="textos" MaxLength="200" TabIndex="15"></asp:TextBox>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Madre:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_madre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="16"  ></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionm" runat="server" Width="250px" CssClass="textos" MaxLength="200" TabIndex="17"></asp:TextBox>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Cónyuge:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_conyuge" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="18"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionc" runat="server" Width="250px" CssClass="textos" MaxLength="200" TabIndex="19"></asp:TextBox>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
                       <tr>
                           <td class="style1">
                               Firma Docs:</td>
                           <td colspan="3">
                               <asp:TextBox ID="txtResponsable" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="20"></asp:TextBox></td>
                           <td>
                               &nbsp;</td>
                       </tr>
        <tr>
            <td class="style1">
                Recomienda:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_recomienda" runat="server" Width="300px" CssClass="textos" TabIndex="21" MaxLength="50"></asp:TextBox>
                    &nbsp;&nbsp;
                Domicilio:&nbsp;
                <asp:TextBox ID="txt_domicilior" runat="server" Width="250px" CssClass="textos" TabIndex="22" MaxLength="200"></asp:TextBox>
                    &nbsp; Teléfono:
                <asp:TextBox ID="txt_telefonor" runat="server" onkeypress="javascript:return ValidNum(event);" Width="100px" CssClass="textos" TabIndex="22" MaxLength="200"></asp:TextBox>
               
                    </td>
            <td>
                &nbsp;</td>
        </tr>
       
   
    </table>
     

                        <asp:Label ID="Label15" runat="server" Text="Medico" Width="150px"></asp:Label>                        
                        <asp:DropDownList ID="ddl_medicos" runat="server" DataSourceID="data_doctor" Width="220px" CssClass="textos"
                            DataTextField="Cuenta" DataValueField="Registro">
                        </asp:DropDownList>
                    </div>                    
                    <br />
                    <div class="footer">
                        <asp:LinkButton ID="btnAceptarEnvio" runat="server" Text="Guardar" ValidationGroup="alta" onclick="btnAceptarEnvio_Click"/>                        
                                                
                        <asp:LinkButton ID="btnClose" runat="server" Text="Cancelar" CausesValidation="false"  />
                    </div>
                    <br />
               
        </asp:Panel>
    </div>

    <div id="pacienteespera" runat="server">
        <asp:Panel ID="pnlPopupPaciente" runat="server" CssClass="CajaDialogo">        
            <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                <ContentTemplate>
                    <asp:Button id="btnShowPopupEspera" runat="server" style="display:none" />
            		<cc1:ModalPopupExtender ID="mdlPopupEspera" runat="server" TargetControlID="btnShowPopupEspera" PopupControlID="pnlPopupPaciente" CancelControlID="btnCloseEspera" BackgroundCssClass="modalBackground"/>
                    <asp:Label ID="Label16" runat="server" Text="Paciente en lista de espera" BackColor="#0066FF" ForeColor="White" Width="350px"></asp:Label>
                    <br />
                    <br />Paciente:
                    <asp:TextBox ID="txt_pacienteespera" runat="server" CssClass="textos" Width="300px"></asp:TextBox>                    
                    <br />Doctor:
                    <asp:DropDownList ID="DropDownList1" runat="server" DataSourceID="data_doctor" Width="220px" CssClass="textos"
                            DataTextField="Cuenta" DataValueField="Registro">
                    </asp:DropDownList>  
                    <br />
                    <asp:Label ID="lbmsj" runat="server" Text="" ForeColor="#CC3300" Width="350px"></asp:Label>                                                         
                    <br />
                    <div class="footer">
                        <asp:LinkButton ID="btnAceptarEspera" runat="server" Text="Guardar" CausesValidation="false" onclick="btnAceptarEspera_Click"/>                        
                                                
                        <asp:LinkButton ID="btnCloseEspera" runat="server" Text="Regresar" CausesValidation="false"/>
                    </div>                    
                    <br />
                </ContentTemplate>
            </asp:UpdatePanel>
        </asp:Panel>
    </div>

    <div id="nuevavacuna" runat="server">
        <asp:Panel ID="pnlPopupVacuna" runat="server" CssClass="CajaDialogo">        
         
                    <asp:Button id="btnShowPopupVacuna" runat="server" style="display:none" />
            		<cc1:ModalPopupExtender ID="mdlPopupVacuna" runat="server" TargetControlID="btnShowPopupVacuna" PopupControlID="pnlPopupVacuna" CancelControlID="btnCloseVacuna" BackgroundCssClass="modalBackground"/>
                    <asp:Label ID="Label17" runat="server" Text="Nueva vacuna" BackColor="#0066FF" ForeColor="White" Width="350px"></asp:Label>
                    <br />
                    <br />
                    <div align="left">
                        <asp:Label ID="Label18" runat="server" Text="Usuario" Width="100px"></asp:Label>                    
                        <asp:TextBox ID="text_usuario" runat="server" CssClass="textos" Width="250px"></asp:TextBox>                    
                        <br />                    
                        <asp:Label ID="Label19" runat="server" Text="Contraseña" Width="100px"></asp:Label>                    
                        <asp:TextBox ID="text_contra" runat="server" CssClass="textos" Width="250px" TextMode="Password"></asp:TextBox>
                    </div>
                    <br />                    
                    <div class="footer">
                        <asp:LinkButton ID="btnAceptarVacuna" runat="server" Text="Aceptar" CausesValidation="false" onclick="btnAceptarVacuna_Click"/>                        
                                                
                        <asp:LinkButton ID="btnCloseVacuna" runat="server" Text="Cancelar" CausesValidation="false"/>
                    </div>                    
                    <br />
               
        </asp:Panel>
    </div>

    <div id="listapacienteespera" align="center">
        <asp:Panel ID="pnlPoppaciente" runat="server" CssClass="CajaDialogo">            
                         
                    <asp:Button id="btnShowPopup1" runat="server" style="display:none" />
                    <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server"  TargetControlID="brnAceptarPaicent" PopupControlID="pnlPoppaciente" CancelControlID="brnClosePaicent" BackgroundCssClass="modalBackground"/>            		
                    <div align="center">
                        <asp:Label ID="Label20" runat="server" Text="Paciente en espera:"></asp:Label>
                        <div align="center">
                        <asp:Panel ID="Panel7" runat="server" Height="100%" Width="100%" ScrollBars="Vertical" HorizontalAlign="Center">
                            <div align="center">
                            <asp:GridView ID="grid_pacientesespera" runat="server" AutoGenerateColumns="False" 
                                DataSourceID="data_pacientespendientes" Width="100%" CssClass="mGrid" 
                                   Height="100%" DataKeyNames="Expediente">
                                <Columns>                                                               
                                    <asp:BoundField DataField="Expediente" SortExpression="Expediente" HeaderText="Expediente" />
                                    <asp:BoundField DataField="Nombre" SortExpression="Nombre"  HeaderText="Paciente" />
                                     <asp:BoundField DataField="NombreUsuario" SortExpression="NombreUsuario"   HeaderText="Doctor"/>
                                    
                                </Columns>
                            </asp:GridView>  
                            </div>
                        </asp:Panel>
                        </div>
                    </div>
                    <div class="footer">
                        <asp:LinkButton ID="brnAceptarPaicent" runat="server" Text="" />
                        <asp:LinkButton ID="brnClosePaicent" runat="server" Text="Cancelar" />
                    </div>
                    <br />
           
        </asp:Panel>
        <asp:SqlDataSource ID="data_pacientespendientes" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"
            
            SelectCommand="SELECT Datos_generales.Expediente, Datos_generales.Nombre, Datos_generales.nuevoing, Usuarios.NombreUsuario FROM Datos_generales INNER JOIN Usuarios ON Datos_generales.registro = Usuarios.Registro WHERE (Datos_generales.pendiente = 1) OR (Datos_generales.nuevoing = 1)">
        </asp:SqlDataSource>
    </div>

    <div id="datos">
        <asp:SqlDataSource ID="data_paciente" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT Top(200) [Expediente], [Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [telefono2], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta],[pediente] FROM [Datos_generales] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="-1" Name="Expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_pacientes" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"     
            SelectCommand="SELECT TOP(600) [Expediente], [Nombre] FROM [Datos_generales] WHERE Nombre like '%'+@Nombre+'%' AND Borrado=0 ORDER BY Nombre">
            <SelectParameters>
                <asp:ControlParameter ControlID="text_nombre" DefaultValue="%" Name="Nombre" 
                    PropertyName="Text" />
            </SelectParameters>
        </asp:SqlDataSource>    
        <asp:SqlDataSource ID="data_antecedentes" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                SelectCommand="SELECT [Expediente], [Vacuna], [Fecha], [Edad] FROM [Otras_Vacunas] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" Name="Expediente" 
                    PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_cliente" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
                SelectCommand="SELECT * from [Datos_generales] where Expediente=''"             
                
            InsertCommand="INSERT INTO Datos_generales(Expediente,Nombre, Sexo, tFing, tFnac, Direccion, Ciudad, cp, Estado, Pais, Ocupacion, Telefono,telefono2, Bip, email, TipoPaciente, Edad0, Edad1, nFing, nFnac, Borrado, pendienteconsulta, pendiente, nuevoing) VALUES (@Expediente, @Nombre, @Sexo, CONVERT (date, @tFing, 103), CONVERT (date, @tFnac, 103), @Direccion, @Ciudad, @Codigo_Postal, @Estado, @Pais, @Ocupacion, @Telefono,@telefono2, @Bip, @E, @TipoPaciente, @Edad0, @Edad1, @nFing, @nFnac, @Borrado, @pendienteconsulta, @pendiente, @nuevoing)">
                <InsertParameters>
                    <asp:Parameter Name="Expediente" Type="Int32" />
                    <asp:Parameter Name="Nombre" Type="String" />
                    <asp:Parameter Name="Sexo" />                    
                    <asp:Parameter Name="tFing" />
                    <asp:Parameter Name="tFnac" />
                    <asp:Parameter Name="Direccion" />
                    <asp:Parameter Name="Ciudad" />
                    <asp:Parameter Name="Codigo_Postal" />
                    <asp:Parameter Name="Estado" />
                    <asp:Parameter Name="Pais" />
                    <asp:Parameter Name="Ocupacion" />
                    <asp:Parameter Name="Telefono" />
                      <asp:Parameter Name="telefono2" />
                    <asp:Parameter Name="Bip" />
                    <asp:Parameter Name="E" />
                    <asp:Parameter Name="TipoPaciente" />
                    <asp:Parameter Name="Edad0" />
                    <asp:Parameter Name="Edad1" />
                    <asp:Parameter Name="nFing" />
                    <asp:Parameter Name="nFnac" />
                    <asp:Parameter Name="Borrado" />
                    <asp:Parameter Name="pendienteconsulta" />
                    <asp:Parameter Name="pendiente" />
                    <asp:Parameter Name="nuevoing" />                    
                </InsertParameters>
            </asp:SqlDataSource>    
        <asp:SqlDataSource ID="data_vacunas" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                     
                SelectCommand="SELECT top(3) [Vacuna] FROM [Frascos_Vacunas] WHERE ([Expediente] = @Expediente)">
            <SelectParameters>
                <asp:ControlParameter ControlID="grid_pacientes" DefaultValue="" 
                    Name="Expediente" PropertyName="SelectedValue" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_doctor" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT        Usuarios.Registro, Usuarios.Cuenta, Tbl__TiposUsuarios.esRecepcion
FROM            Tbl__TiposUsuarios INNER JOIN
                         Usuarios ON Tbl__TiposUsuarios.idTipoUsuario = Usuarios.idTipoUsuario
WHERE        (Tbl__TiposUsuarios.esRecepcion = 0)">            
        </asp:SqlDataSource>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">
    <div id="menu">
        <div class="horizontalcssmenu">
        <ul id="cssmenu1">
	        <li><a href="#">Archivo</a>
    	        <ul >
                    <li><asp:LinkButton ID="lbtn_nuevopaciente" runat="server" onclick="lbtn_nuevopaciente_Click" >Nuevo paciente</asp:LinkButton></li>

                      <li><asp:LinkButton ID="lbtn_modificarexp" runat="server" onclick="lbtn_modificarexp_Click">Modificar Expediente</asp:LinkButton></li>

                    <li><asp:LinkButton ID="lbtn_pacienteespera" runat="server" onclick="lbtn_pacienteespera_Click1" >Paciente en espera</asp:LinkButton></li>
                    <li><asp:LinkButton ID="lbtn_nuevavacuna" runat="server" onclick="lbtn_nuevavacuna_Click1" >Nueva vacuna</asp:LinkButton></li>
                   
                    <li><asp:LinkButton ID="lbtn_listado" runat="server" onclick="lbtn_listado_Click">Listado de pacientes en espera</asp:LinkButton></li>
                   

                  
                    <li><asp:LinkButton ID="lbtn_salir" runat="server" onclick="lbtn_salir_Click">Salir</asp:LinkButton></li>
                </ul>
            </li>            
            <li><a href="#">Reportes</a>
                <ul >
                <li><asp:LinkButton ID="lbtn_reparchivomuerto" runat="server" onclick="lbtn_reparchivomuertoing_Click" >Lista pacientes en archivo muerto</asp:LinkButton></li>
                   <li><asp:LinkButton ID="lbtn_visualizarComposicionVacuna" runat="server" onclick="ibtn_monitorcomposicion_Click" >Visualizar Composición Vacuna</asp:LinkButton></li>
          
                   
                </ul>
            </li>
            <li><a href="#">Refrigeradores</a>
                <ul>
                    <li><asp:HyperLink ID="hl_rec_controltemp" runat="server" NavigateUrl="~/ControlTemperatura.aspx">Control de Temperatura</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hl_rec_catcontroltemp" runat="server" NavigateUrl="~/catalogos/catControlTemperatura.aspx">Catálogos de Refrigeradores</asp:HyperLink></li>
                </ul>
            </li>
        </ul>
        </div>
        <div id="bievenida">
            <asp:Label ID="lbbienvanido" runat="server" Text="Bienvenid@:"></asp:Label>
            <asp:Label ID="lbsecion" runat="server" Font-Bold="True"></asp:Label>
            <%--<asp:LinkButton ID="lbtncerrasecion" runat="server" onclick="lbtncerrasecion_Click" >[Cerrar sesión]</asp:LinkButton>--%>
            <asp:LinkButton ID="LinkButton1" runat="server" onclick="lbtncerrasecion_Click"   OnClientClick="if(!confirm('Esta seguro que desea cerrar Sessión?')){return false;};"><img alt="" src="images/logout.png" style="height: 18px; width: 18px" /></asp:LinkButton>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder3" Runat="Server">
 
    <div id="barraherramientas">
        <asp:ImageButton ID="ibtn_nuevopaciente" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/nuevopaciente.png" ToolTip="Nuevo Paciente" onclick="ibtn_nuevopaciente_Click" />
        <asp:ImageButton ID="ibtn_pacienteespera" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/pacienteespera.png" ToolTip="Paciente en espera" onclick="ibtn_pacienteespera_Click" />
        <asp:ImageButton ID="ibtn_nuevavacuna" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/nuevavacuna.png" ToolTip="Nueva vacuna" onclick="ibtn_nuevavacuna_Click" />
        <asp:ImageButton ID="ibtn_crearvacuna" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/crearvacuna.png" ToolTip="Crear nueva vacuna" onclick="ibtn_crearvacuna_Click" Visible="false" OnClientClick="if(!confirm('Esta seguro que desea crear la Vacuna?')){return false;};" />
        &nbsp;&nbsp;&nbsp;
        <asp:ImageButton ID="ibtn_actudatos" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/actulizardatos.png" ToolTip="Actualizar datos" onclick="ibtn_actudatos_Click"/>
       
            <asp:ImageButton ID="ibtn_monitorcomposicion" runat="server" Width="35px" 
            CssClass="ibuton" ImageUrl="~/images/monitor.png" 
            ToolTip="Visualizar composición vacuna en pestaña " onclick="ibtn_monitorcomposicion_Click" 
            
            />
        <asp:ImageButton ID="ibtn_imprime" runat="server" Width="35px" 
            CssClass="ibuton" ImageUrl="~/images/imprimirinfo.png" 
            ToolTip="Imprimir la información referente a la vacuna por preparar" onclick="ibtn_imprime_Click1" 
            OnClientClick="if(!confirm('Esta seguro de imprimir la vacuna seleccionada?')){return false;};" />

        <asp:ImageButton ID="ibtn_listapaciente" runat="server" Width="35px" 
            CssClass="ibuton" ImageUrl="~/images/listadodepaciente.png" 
            ToolTip="Listado de pacientes" onclick="ibtn_listapaciente_Click" />&nbsp;&nbsp;&nbsp;
      
        <asp:ImageButton ID="ibtn_salir" runat="server" Width="35px" CssClass="ibuton" ImageUrl="~/images/salir.png" ToolTip="Salir" onclick="lbtn_salir_Click"  OnClientClick="if(!confirm('Esta seguro que desea cerrar Sessión?')){return false;};"/>
        
    </div>
   
</asp:Content>