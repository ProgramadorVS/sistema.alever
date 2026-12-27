<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="fichaingreso.aspx.cs" Inherits="fichaingresoO" %>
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
    <script language="JavaScript" type="text/jscript">
        function ponernombre(valor) {
//            var texto = document.getElementById('<%= Page.Master.FindControl("txt_alegicoVisor").ClientID %>');
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_nombreVisor").ClientID %>');
            var texto2 = document.getElementById('<%= txt_nombre.ClientID %>');
            texto.value = valor
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponersexo(valor) {
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_sexoVisor").ClientID %>');            
            texto.value = valor
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponerpadre(valor) {
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_padreVisor").ClientID %>');
            texto.value = valor
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponermadre(valor) {
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_madreVisor").ClientID %>');
            texto.value = valor
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function calcular_edad(fecha) {            
            //Edad en el textbox del Visor            
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_edadVisor").ClientID %>');
            //Fecha en la textbox del formulario
            var txtedad = document.getElementById('<%= txt_fnacimiento.ClientID %>'); 
            //Fecha de actual
            var hoy = new Date();
            anoactual = hoy.getFullYear();
            mesactual = hoy.getMonth() + 1;
            diaactual = hoy.getDate();
            //Dia y Mese del año
            var dia = 31;
            var mes = 12;
            //calculo la fecha que recibo                        
            if (validarfecha(fecha)) {                
                // Año, mes y dia de la fecha nacimiento
                var array_fecha = fecha.split("/");
                var anonaci = array_fecha[2];
                var mesnaci = array_fecha[1];
                var dianaci = array_fecha[0];
                dia = optenerdias(mesnaci);
                //alert('hi' + fecha + ' ' + anonaci + ' ' + mesnaci + ' ' + dianaci);
                // Años mes y dia de la edad exacta
                var anoedad = 0;
                var mesedad = 0;
                var diaedad = 0;
                //Calcular edad exacta
                if (anoactual >= anonaci) {                    
                    // Año actuaal mayor, calcular año trascurridos
                    anoedad = anoactual - anonaci;
                    if (mesactual > mesnaci) {					
                        // Mes actual mayor, calcular mes trascurridos
                        // Obtener los meses de mes actual menos mes de fecha nacimientos                        
                        mesedad = mesactual - mesnaci;
                        //Calcular dias
                        if (diaactual >= dianaci) {
                            // Dia actual mayor, calcular dias trascurridos                         
                            // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento
                            diaedad = diaactual - dianaci;
                        }
                        else {
                            // Restar un mes
                            mesedad = mesedad - 1;
                            // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                            // Sumar los dias que falta de "dia fecha nacimiento" para 30
                            diaedad = diaactual + (dia - dianaci);                            
                        }
                    }
                    else {
                                             
                        // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                        // Sumar los meses que faltan para 12                        
                        mesedad = mesactual + (mes - mesnaci);
                        anoedad = anoedad - 1;
                        //Calcular dias                        
                        if (diaactual >= dianaci) {
                            // El mes es 0 por ser el mismo mes
                            diaedad = diaactual - dianaci;
                            if (mesedad == 12) {
                                anoedad = anoedad + 1;
                                mesedad = 0;
                            }
                        }
                        else {
                            mesedad = mesedad - 1;
                            // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                            // Sumar los dias que falta de "dia fecha nacimiento" para 30
                            diaedad = diaactual + (dia - dianaci);
                        }
                    }
                    texto.value = anoedad + 'a ' + mesedad + 'm ' + diaedad + 'd';
                }
                else {
                    alert('Fecha incorrecta');
                    txtedad.value = '';
                    texto.value = '';
                }
            }
            else {
                alert('Fecha incorrecta');
                txtedad.value = '';
                texto.value = '';
            }
        }
        function validarfecha(fecha) {
            //La descompongo en un array
            var regresar=true;
            var array_fecha = fecha.split("/")
            //si el array no tiene tres partes, la fecha es incorrecta
            if (array_fecha.length != 3) {
                //alert('Fecha incorrecta');
                regresar = false;
            }
            else {
                //compruebo que los año, mes, dia son correctos
                var ano
                ano = parseInt(array_fecha[2]);
                if (isNaN(ano)) {
                    regresar = false;
                }
                var mes
                mes = parseInt(array_fecha[1]);
                if (isNaN(mes)) {
                    regresar = false;
                }
                var dia
                dia = parseInt(array_fecha[0]);
                if (isNaN(dia)) {
                    regresar = false;
                }
            }
            return regresar;
        }
        function optenerdias(mesactual) {
            var regresar=31
            switch(mesactual)
            {
            case 2:
              regresar = 28;
              break;
            case 4:
              regresar = 30;
              break;
            case 6:
              regresar = 30;
              break;
            case 9:
              regresar = 30;
              break;
            case 11:
              regresar = 30;
              break;
            default:
                regresar = 31
            }
            return regresar
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        
        function Operacion() {
            var texton = document.getElementById('<%= txt_nombre.ClientID %>').value;
            if (texton != '') {
                document.getElementById('<%= Page.Master.FindControl("txt_nombreVisor").ClientID %>').value = texton;
            }
        }
        function OperacionP() {
            var texton = document.getElementById('<%= txt_padre.ClientID %>').value;
            if (texton != '') {
                document.getElementById('<%= Page.Master.FindControl("txt_padreVisor").ClientID %>').value = texton;
            }
        }
        function OperacionM() {
            var texton = document.getElementById('<%= txt_madre.ClientID %>').value;
            if (texton != '') {
                document.getElementById('<%= Page.Master.FindControl("txt_madreVisor").ClientID %>').value = texton;
            }
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function GetRadioButtonListSelectedValue(radioButtonList) {
            var i = 0;
            var txt_sexo = document.getElementById('<%= Page.Master.FindControl("txt_sexoVisor").ClientID %>');
            if (radioButtonList.rows[i].cells[0].firstChild.checked) {
                //alert(radioButtonList.rows[i].cells[0].firstChild.value);
                txt_sexo.value = radioButtonList.rows[i].cells[0].firstChild.value;
            }
            else {
                //alert(radioButtonList.rows[i].cells[1].firstChild.value);
                txt_sexo.value = radioButtonList.rows[i].cells[1].firstChild.value;
            }             
         }
    </script>

    <script language="JavaScript" type="text/jscript">
        function SetCursorToTextEnd(textControlID) {
            var text = document.getElementById('<%= txt_fnacimiento.ClientID %>');
            if (text != null && text.value.length > 0) {
                if (text.createTextRange) {
                    var FieldRange = text.createTextRange();
                    FieldRange.moveStart('character', text.value.length);
                    FieldRange.collapse();
                    FieldRange.select();
                }
            }
        }
        function ValidNum(e) {
            var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
            return ((tecla > 47 && tecla < 58) || tecla == 08 || tecla == 46 || tecla == 009 tecla == 9);
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">   

<style>

.lowercase {
   
    border: 1.5px solid #42403d;	
	background-color:#ffffff;	
	border-radius: 4px 4px 4px 4px;	
	color:Black;		
	margin:0.5px;		
	text-transform:lowercase;
	font-size:15px;
	font-family: verdana,sans-serif;
}

</style>

    <%--Webform para ingreso de pacientes--%>    
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>            
    <div id="fichaingreso">    
    <asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label>
    <table style="width: 100%;">
        <tr>
            <td class="style1">
                Nombre:</td>
            <td class="style2">
                <asp:TextBox ID="txt_nombre" name="foco" runat="server" Width="300px" MaxLength="500" 
                    CssClass="textos" onblur="ponernombre(this.value)" onkeyup="Operacion();" TabIndex="1"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="datosgral" runat="server" ControlToValidate="txt_nombre" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>                                
                Sexo:
                </td>
            <td class="style3" >                                
                <asp:RadioButtonList ID="rbl_sexo" runat="server" onblur="ponersexo(this.value)" 
                    RepeatDirection="Horizontal" Width="100px" CssClass="textos" TabIndex="2"
                    onclick="GetRadioButtonListSelectedValue(this);">
                    <asp:ListItem Value="FEMENINO">F</asp:ListItem>
                    <asp:ListItem Value="MASCULINO">M</asp:ListItem>
                </asp:RadioButtonList>                                                
            </td>            
            <td>
                Fecha de nacimiento:
                <asp:TextBox ID="txt_fnacimiento" runat="server" Width="100px" CssClass="textos" TabIndex="3" MaxLength="10" onfocus="SetCursorToTextEnd(this.id);" onblur="calcular_edad(this.value)" ></asp:TextBox>
                <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                        Mask="99/99/9999" MaskType="Date" TargetControlID="txt_fnacimiento" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True"></cc1:MaskedEditExtender> 
                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ValidationGroup="datosgral" runat="server" ControlToValidate="txt_fnacimiento" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>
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
                    ValidationExpression="\d{5,6}" ValidationGroup="datosgral"></asp:RegularExpressionValidator>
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
                Teléfono1:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_telefono" runat="server" onkeypress="javascript:return ValidNum(event);" Width="110px" CssClass="textos" TabIndex="10" MaxLength="20"></asp:TextBox>
               
                         <asp:RegularExpressionValidator 
                            ID="RegularExpressionValidator2" 
                            ForeColor="#CC3300" runat="server" 
                            ErrorMessage="* 10 Caracteres" 
                            ControlToValidate="txt_telefono" 
                            ValidationExpression="^(\d{10})?$" 
                          >
                        </asp:RegularExpressionValidator>


                Teléfono2:&nbsp
                <asp:TextBox ID="txt_loc" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100"></asp:TextBox>
                        <asp:RegularExpressionValidator 
                            ID="RegularExpressionValidator4" 
                            ForeColor="#CC3300" runat="server" 
                            ErrorMessage="* 10 Caracteres" 
                            ControlToValidate="txt_loc" 
                            ValidationExpression="^(\d{10})?$" 
                           >
                        </asp:RegularExpressionValidator>
    
            </td>
            </tr>
            
            <tr class="style1">
                <td >
              WhatsApp</td>
                <td colspan="3"> 
                          <asp:TextBox ID="txt_whatsapp" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100"></asp:TextBox>
                        <asp:RegularExpressionValidator 
                            ID="RegularExpressionValidator5" 
                            ForeColor="#CC3300" runat="server" 
                            ErrorMessage="* 10 Caracteres" 
                            ControlToValidate="txt_whatsapp" 
                            ValidationExpression="^(\d{10})?$" 
                          >
                        </asp:RegularExpressionValidator>
                         
                         
                          &nbsp E-mail: &nbsp
                         <asp:TextBox ID="txt_email" runat="server" Width="320px"  class="lowercase"  TabIndex="12" MaxLength="200"></asp:TextBox>
                
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" 
                            ForeColor="#CC3300" runat="server" 
                            ErrorMessage="* Correo mal Escrito" ControlToValidate="txt_email" 
                            ValidationExpression="^[a-zA-Z0-9ñÑ._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" ValidationGroup="datosgral"></asp:RegularExpressionValidator>
                   
                
                 </td>
                </tr>
            
        
        <tr>
            <td class="style1">
                Padre:</td>
            <td colspan="3" style="margin-left: 80px">
                <asp:TextBox ID="txt_padre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="14" onblur="ponerpadre(this.value)" onkeyup="OperacionP();"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionp" runat="server" Width="150px" CssClass="textos" MaxLength="200" TabIndex="15"></asp:TextBox>
                  
                               Paciente:&nbsp;
                            <asp:DropDownList ID="ddl_tipo" runat="server" Width="150px" CssClass="textos" TabIndex="13"
                                DataSourceID="data_tipo" DataTextField="Empresa" DataValueField="Clave">
                            </asp:DropDownList>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Madre:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_madre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="16" onblur="ponermadre(this.value)" onkeyup="OperacionM();"></asp:TextBox>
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
                <asp:TextBox ID="txtResponsable" runat="server" Width="300px" CssClass="textos" 
                    MaxLength="200" TabIndex="20"></asp:TextBox>
                    &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
       
        <tr>
            <td class="style1">
                Recomienda:</td>
            <td colspan="3" style="margin-left: 80px">
                <asp:TextBox ID="txt_recomienda" runat="server" Width="300px" CssClass="textos" 
                    TabIndex="21" MaxLength="50"></asp:TextBox>
                    &nbsp; Domicilio:<asp:TextBox ID="txt_domicilior" runat="server" 
                    Width="250px" CssClass="textos" TabIndex="22" MaxLength="200"></asp:TextBox>
                    &nbsp; Teléfono:<asp:TextBox ID="txt_telefonor" runat="server" onkeypress="javascript:return ValidNum(event);" Width="100px" CssClass="textos" TabIndex="22" MaxLength="200"></asp:TextBox>
               
                    </td>
            <td>
                &nbsp;</td>
        </tr>
       
        <tr>
        <td colspan="5">
        <div id="fiantecedentes"> 
    <asp:Panel ID="pnl_antecentesmedicos" runat="server" Width="90%">        
        <div align="center"><h5>Antecentes medicos</h5></div>
        <table style="width: 100%;">
        <tr>
            <td class="style4" colspan="3">
                Médico:&nbsp;
                <asp:TextBox ID="txt_medico" runat="server" CssClass="textos" MaxLength="200" TabIndex="23" Width="300px"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidationGroup="antemed" runat="server" ControlToValidate="txt_medico" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>
                Fecha:&nbsp;
                <asp:TextBox ID="txt_fecha" runat="server" Width="90px" CssClass="textos" TabIndex="24" MaxLength="10"></asp:TextBox>
                <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" 
                        Mask="99/99/9999" MaskType="Date" TargetControlID="txt_fecha" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True"></cc1:MaskedEditExtender>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ValidationGroup="antemed" runat="server" ControlToValidate="txt_fecha" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>
            </td>            
        </tr>    
        <tr>            
            <td class="style8">
                Tratamientos medicos y/o quirurgicos anteriores:&nbsp;
                <asp:TextBox ID="txt_tratamiento" runat="server" CssClass="textos" Width="300px" TabIndex="25"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ValidationGroup="antemed" runat="server" ControlToValidate="txt_tratamiento" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>
                <asp:Button ID="btn_agreantecedente" runat="server" ValidationGroup="antemed" Text="Agregar antecedente" Height="30px" Width="170px" TabIndex="26" CssClass="boton" onclick="lbtn_agregarantecedentes_Click"/>
            </td>            
        </tr>    
        </table>                
    </asp:Panel>
    
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Vertical" Width="90%" Height="160px" BorderStyle="Inset" BorderWidth="1.5px">
        <asp:GridView ID="grid_antecedentes" runat="server" 
        AutoGenerateColumns="False" DataKeyNames="expediente" CssClass="mGrid"
        DataSourceID="data_antecedentes" Height="129px">
            <Columns>                
                <asp:BoundField DataField="medico" HeaderText="Medico" SortExpression="medico" />
                <asp:BoundField DataField="fecha" HeaderText="Fecha" SortExpression="fecha" />
                <asp:BoundField DataField="trataexam" HeaderText="Tratamientos médicos y/o quirúrgicos anteriores" SortExpression="trataexam" />
                <asp:CommandField ButtonType="Image" DeleteImageUrl="~/images/eliminar.png" ShowDeleteButton="True" DeleteText="Click para eliminar registro">
                <ControlStyle Height="20px" Width="20px" />                        
                </asp:CommandField>                        
            </Columns>
        </asp:GridView>
    </asp:Panel>
    
    </div>
        </td>
        </tr>
    </table>
   
    </div>
    

    <div>
    <asp:SqlDataSource ID="data_expediente" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        DeleteCommand="DELETE FROM [Datos_generales] WHERE [Expediente] = @Expediente" 
        InsertCommand="INSERT INTO [Datos_generales] ([Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais]
                            , [Ocupacion], [Telefono], [telefono2], [whatsapp],[Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado]
                            , [pendienteconsulta], [pendiente], [nuevoing]) VALUES 
                        (@Nombre, @Sexo, getDate(), getDate(), @Direccion, @Ciudad, @cp, @Estado, @Pais, @Ocupacion, @Telefono,@telefono2, @whatsapp,@Bip, @email
                        , @TipoPaciente, @Edad0, @Edad1, @nFing, @nFnac, 'False', @pendienteconsulta, @pendiente, 'True')" 
        SelectCommand="SELECT [Expediente], [Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [telefono2],[whatsapp], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing] FROM [Datos_generales] WHERE ([Expediente] = @Expediente)"         
        UpdateCommand="UPDATE [Datos_generales] SET [Nombre] = @Nombre, [Sexo] = @Sexo, [tFnac] = @tFnac, [Direccion] = @Direccion, [Ciudad] = @Ciudad, [cp] = @cp, [Estado] = @Estado, [Pais] = @Pais, [Ocupacion] = @Ocupacion, [Telefono] = @Telefono, [telefono2] = @telefono2,[whatsapp] = @whatsapp,[Bip] = @Bip, [email] = @email, [TipoPaciente] = @TipoPaciente, [Edad0] = @Edad0, [Edad1] = @Edad1, [nFnac] = @nFnac, [Borrado] = @Borrado, [pendienteconsulta] = @pendienteconsulta, [pendiente] = @pendiente, [nuevoing] = @nuevoing WHERE [Expediente] = @Expediente">
        <DeleteParameters>
            <asp:Parameter Name="Expediente" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="Nombre" Type="String" />
            <asp:Parameter Name="Sexo" Type="Boolean" />                        
            <asp:Parameter Name="tFnac" DbType="DateTime" />
            <asp:Parameter Name="Direccion" Type="String" />
            <asp:Parameter Name="Ciudad" Type="String" />
            <asp:Parameter Name="cp" Type="String" />
            <asp:Parameter Name="Estado" Type="String" />
            <asp:Parameter Name="Pais" Type="String" />
            <asp:Parameter Name="Ocupacion" Type="String" />
            <asp:Parameter Name="Telefono" Type="String" />
            <asp:Parameter Name="telefono2" Type="String" />
            <asp:Parameter Name="whatsapp" Type="String" />
            <asp:Parameter Name="Bip" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="TipoPaciente" Type="Byte" />
            <asp:Parameter Name="Edad0" Type="String" />
            <asp:Parameter Name="Edad1" Type="String" />
            <asp:Parameter Name="nFing" Type="Int32" />
            <asp:Parameter Name="nFnac" Type="Int32" />
            <asp:Parameter Name="Borrado" Type="Boolean" />
            <asp:Parameter Name="pendienteconsulta" Type="String" />
            <asp:Parameter Name="pendiente" Type="Boolean" />
            <asp:Parameter Name="nuevoing" Type="Boolean" />
        </InsertParameters>
        <SelectParameters>
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="Nombre" Type="String" />
            <asp:Parameter Name="Sexo" Type="Boolean" />           
            <asp:Parameter Name="tFnac" DbType="Date" />             
            <asp:Parameter Name="Direccion" Type="String" />
            <asp:Parameter Name="Ciudad" Type="String" />
            <asp:Parameter Name="cp" Type="String" />
            <asp:Parameter Name="Estado" Type="String" />
            <asp:Parameter Name="Pais" Type="String" />
            <asp:Parameter Name="Ocupacion" Type="String" />
            <asp:Parameter Name="Telefono" Type="String" />
            <asp:Parameter Name="telefono2" Type="String" />
            <asp:Parameter Name="whatsapp" Type="String" />
            <asp:Parameter Name="Bip" Type="String" />
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="TipoPaciente" Type="Byte" />
            <asp:Parameter Name="Edad0" Type="String" />
            <asp:Parameter Name="Edad1" Type="String" />            
            <asp:Parameter Name="nFnac" Type="Int32" />
            <asp:Parameter Name="Borrado" Type="Boolean" />
            <asp:Parameter Name="pendienteconsulta" Type="String" />
            <asp:Parameter Name="pendiente" Type="Boolean" />
            <asp:Parameter Name="nuevoing" Type="Boolean" />
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="data_referenciales" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        DeleteCommand="DELETE FROM [Datos_referenciales] WHERE [Expediente] = @Expediente" 
        InsertCommand="INSERT INTO [Datos_referenciales] ([Expediente], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono],Responsable) VALUES 
                            (@Expediente, UPPER(@Padre), UPPER(@OcupacionPadre), UPPER(@Madre), UPPER(@OcupacionMadre), UPPER(@Conyuge), UPPER(@OcupacionConyuge), UPPER(@Recomienda), UPPER(@Domicilio), @Telefono, UPPER(@Responsable))" 
        SelectCommand="SELECT [Expediente], [Padre], [OcupacionPadre], [Madre], [OcupacionMadre], [Conyuge], [OcupacionConyuge], [Recomienda], [Domicilio], [Telefono],Responsable FROM [Datos_referenciales] WHERE ([Expediente] = @Expediente)"         
        UpdateCommand="UPDATE [Datos_referenciales] SET [Padre] = UPPER(@Padre), [OcupacionPadre] = UPPER(@OcupacionPadre), [Madre] = UPPER(@Madre), [OcupacionMadre] = UPPER(@OcupacionMadre)
                              ,[Conyuge] = UPPER(@Conyuge), [OcupacionConyuge] = UPPER(@OcupacionConyuge), [Recomienda] = UPPER(@Recomienda), [Domicilio] = UPPER(@Domicilio), [Telefono] = @Telefono ,
Responsable= UPPER(@Responsable)
WHERE [Expediente] = @Expediente">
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
            <asp:Parameter Name="Responsable" />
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
            <asp:Parameter Name="Responsable" />
            <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>
    
    <asp:SqlDataSource ID="data_antecedentes" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        DeleteCommand="DELETE FROM [antecentes] WHERE [expediente] = @expediente" 
        InsertCommand="INSERT INTO [antecentes] ([expediente], [descripcion], [problema], [tipo], [medico], fecha, [trataexam]) VALUES 
                        (UPPER(@expediente), UPPER(@descripcion), UPPER(@problema), @tipo, UPPER(@medico), @fecha, UPPER(@trataexam))" 
        SelectCommand="SELECT [expediente], [descripcion], [problema], [tipo], [medico], CONVERT(VARCHAR(10), fecha, 103) as fecha, [trataexam] FROM [antecentes] WHERE ([expediente] = @expediente)"
        
            UpdateCommand="UPDATE [antecentes] SET [descripcion] = @descripcion, [problema] = @problema, [tipo] = @tipo, [medico] = @medico, [fecha] = @fecha, [trataexam] = @trataexam WHERE [expediente] = @expediente">
        <DeleteParameters>
            <asp:Parameter Name="expediente" Type="Int32" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="expediente" Type="Int32" />
            <asp:Parameter Name="descripcion" Type="String" />
            <asp:Parameter Name="problema" Type="String" />
            <asp:Parameter Name="tipo" Type="String" />
            <asp:Parameter Name="medico" Type="String" />
            <asp:Parameter Name="fecha" Type="DateTime" />
            <asp:Parameter Name="trataexam" Type="String" />
        </InsertParameters>        
        <SelectParameters>
            <asp:QueryStringParameter Name="expediente" QueryStringField="exp" 
                Type="Int32" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="descripcion" Type="String" />
            <asp:Parameter Name="problema" Type="String" />
            <asp:Parameter Name="tipo" Type="String" />
            <asp:Parameter Name="medico" Type="String" />
            <asp:Parameter Name="fecha" Type="DateTime" />
            <asp:Parameter Name="trataexam" Type="String" />
            <asp:Parameter Name="expediente" Type="Int32" />
        </UpdateParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="data_tipo" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"         
        SelectCommand="SELECT Clave,Empresa FROM Tipo_Paciente"> 
    </asp:SqlDataSource>

    </div>    


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ValidationGroup="datosgral" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>