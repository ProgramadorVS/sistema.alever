<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaingreso1.master" AutoEventWireup="true" CodeFile="fichaingresoMostrador.aspx.cs" Inherits="fichaingresoO" %>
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
 
        
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponersexo(valor) {
         
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponerpadre(valor) {
          
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function ponermadre(valor) {
           
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function calcular_edad(fecha) {            
          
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
            
            }
        }
        function OperacionP() {
            var texton = document.getElementById('<%= txt_padre.ClientID %>').value;
            if (texton != '') {
              
            }
        }
        function OperacionM() {
            var texton = document.getElementById('<%= txt_madre.ClientID %>').value;
            if (texton != '') {
             
            }
        }
    </script>
    <script language="JavaScript" type="text/jscript">
        function GetRadioButtonListSelectedValue(radioButtonList) {
               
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

        .centrado {
            font-weight: bold;
            font-size: 15px;
           
        }
</style>
</asp:Content>
 
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">   
   
  
 
    <%--Webform para ingreso de pacientes--%>    
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>  
        
    <div id="fichaingresoMostrador"> 
    <p class="centrado">MODIFICACIÓN DE EXPEDIENTE</p>
    <asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label>
    <table style="width: 100%;">
        <tr>
            <td class="style1">
                Nombre:</td>
            <td class="style2">
                <asp:TextBox ID="txt_nombre" name="foco" runat="server" Width="300px" MaxLength="500" 
                    CssClass="textos" onblur="ponernombre(this.value)" onkeyup="Operacion();" TabIndex="1" ReadOnly="True"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ValidationGroup="datosgral" runat="server" ControlToValidate="txt_nombre" ErrorMessage="" ForeColor="#CC3300">*</asp:RequiredFieldValidator>                                
                Sexo:
                </td>
            <td class="style3" >                                
                <asp:RadioButtonList ID="rbl_sexo" runat="server" onblur="ponersexo(this.value)" 
                    RepeatDirection="Horizontal" Width="100px" CssClass="textos" TabIndex="2"
                    onclick="GetRadioButtonListSelectedValue(this);" Enabled="False">
                    <asp:ListItem Value="FEMENINO">F</asp:ListItem>
                    <asp:ListItem Value="MASCULINO">M</asp:ListItem>
                </asp:RadioButtonList>                                                
            </td>            
            <td>
                Fecha de nacimiento:
                <asp:TextBox ID="txt_fnacimiento" runat="server" Width="100px" CssClass="textos" TabIndex="3" MaxLength="10" onfocus="SetCursorToTextEnd(this.id);" onblur="calcular_edad(this.value)" ReadOnly="True" ></asp:TextBox>
                <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                        Mask="99/99/9999" MaskType="Date" TargetControlID="txt_fnacimiento" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True"></cc1:MaskedEditExtender> 
                <br />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Direccion:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_direecion" runat="server" Width="350px" CssClass="textos" TabIndex="4" MaxLength="100" ReadOnly="True"></asp:TextBox>
                 Ciudad:
                <asp:TextBox ID="txt_ciudad" runat="server" Width="150px" CssClass="textos" TabIndex="5" MaxLength="100" ReadOnly="True"></asp:TextBox>
                 C.P.:
                <asp:TextBox ID="txt_cp" runat="server" Width="70px"  onkeypress="javascript:return ValidNum(event);" CssClass="textos" TabIndex="6" MaxLength="6" ReadOnly="True"></asp:TextBox>
                
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Estado:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_estado" runat="server" Width="150px" CssClass="textos" TabIndex="7" MaxLength="100" ReadOnly="True"></asp:TextBox>
                &nbsp; Pais:
                <asp:TextBox ID="txt_pais" runat="server" Width="150px" CssClass="textos" TabIndex="8" MaxLength="100" ReadOnly="True"></asp:TextBox>
                &nbsp;&nbsp;&nbsp; Ocupación:
                <asp:TextBox ID="txt_ocupacion" runat="server" Width="200px" CssClass="textos" TabIndex="9" MaxLength="100" ReadOnly="True"></asp:TextBox>
            </td>
            <td>                
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Teléfono 1:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_telefono" runat="server" onkeypress="javascript:return ValidNum(event);" Width="110px" CssClass="textos" TabIndex="10" MaxLength="20" BorderColor="#33CC33"></asp:TextBox>
             
                        <asp:RegularExpressionValidator 
                            ID="RegularExpressionValidator2" 
                            ForeColor="#CC3300" runat="server" 
                            ErrorMessage="Debe tener exactamente 10 dígitos" 
                            ControlToValidate="txt_telefono" 
                            ValidationExpression="^(\d{10})?$" 
                            ValidationGroup="datosgral">
                        </asp:RegularExpressionValidator>


                </td>
          </tr>

                 <tr class="style1">
                 <td>
                Teléfono 2:&nbsp</td>
               <td> <asp:TextBox ID="txt_loc" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100" BorderColor="#00CC00"></asp:TextBox>

                    <asp:RegularExpressionValidator 
                        ID="RegularExpressionValidator1" 
                        ForeColor="#CC3300" runat="server" 
                        ErrorMessage="Debe tener exactamente 10 dígitos" 
                        ControlToValidate="txt_loc" 
                        ValidationExpression="^(\d{10})?$" 
                        ValidationGroup="datosgral">
                    </asp:RegularExpressionValidator>

                </td>
                </tr>

                 <tr class="style1">
                 <td>
                          WhatsApp:&nbsp</td>
               <td> <asp:TextBox ID="txt_whatsapp" runat="server" Width="110px" CssClass="textos" TabIndex="11" MaxLength="100" BorderColor="#00CC00"></asp:TextBox>

                    <asp:RegularExpressionValidator 
                        ID="RegularExpressionValidator4" 
                        ForeColor="#CC3300" runat="server" 
                        ErrorMessage="Debe tener exactamente 10 dígitos" 
                        ControlToValidate="txt_whatsapp" 
                        ValidationExpression="^(\d{10})?$" 
                        ValidationGroup="datosgral">
                    </asp:RegularExpressionValidator>


                   </td>

                   </tr>
                  <tr>
                     <td class="style1">
               E-mail:</td> 
                     <td colspan="3">
                <asp:TextBox ID="txt_email" runat="server" Width="420px"  class="lowercase"  TabIndex="12" MaxLength="200" BorderColor="#00CC00"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" 
                    ForeColor="#CC3300" runat="server" 
                    ErrorMessage="El correo no esta escrito bien" ControlToValidate="txt_email" 
                    ValidationExpression="^[a-zA-Z0-9ñÑ._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$" ValidationGroup="datosgral"></asp:RegularExpressionValidator>
                  </td>
            </tr>
            
        </tr>
        <tr>
            <td class="style1">

                Padre:</td>
            <td colspan="3" style="margin-left: 80px">
                <asp:TextBox ID="txt_padre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="14" onblur="ponerpadre(this.value)" onkeyup="OperacionP();" ReadOnly="True"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionp" runat="server" Width="150px" CssClass="textos" MaxLength="200" TabIndex="15" ReadOnly="True"></asp:TextBox>
                    Paciente:&nbsp;
                <asp:DropDownList ID="ddl_tipo" runat="server" Width="130px" CssClass="textos" TabIndex="13"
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
                <asp:TextBox ID="txt_madre" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="16" onblur="ponermadre(this.value)" onkeyup="OperacionM();" ReadOnly="True"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionm" runat="server" Width="250px" CssClass="textos" MaxLength="200" TabIndex="17" ReadOnly="True"></asp:TextBox>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Cónyuge:</td>
            <td colspan="3">
                <asp:TextBox ID="txt_conyuge" runat="server" Width="300px" CssClass="textos" MaxLength="200" TabIndex="18" ReadOnly="True"></asp:TextBox>
                    &nbsp;&nbsp;
                Ocupación:
                <asp:TextBox ID="txt_ocupacionc" runat="server" Width="250px" CssClass="textos" MaxLength="200" TabIndex="19" ReadOnly="True"></asp:TextBox>
                    </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style1">
                Firma Docs:</td>
            <td colspan="3">
                <asp:TextBox ID="txtResponsable" runat="server" Width="300px" CssClass="textos" 
                    MaxLength="200" TabIndex="20" ReadOnly="True"></asp:TextBox>
                    &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
       
        <tr>
            <td class="style1">
                Recomienda:</td>
            <td colspan="3" style="margin-left: 80px">
                <asp:TextBox ID="txt_recomienda" runat="server" Width="300px" CssClass="textos" 
                    TabIndex="21" MaxLength="50" ReadOnly="True"></asp:TextBox>
                    &nbsp;
              Teléfono:<asp:TextBox ID="txt_telefonor" runat="server" onkeypress="javascript:return ValidNum(event);" Width="110px" CssClass="textos" TabIndex="22" MaxLength="200" ReadOnly="True"></asp:TextBox>
               
                    </td>
           
        </tr>
       
       <tr>
            <td class="style1">
                 Domicilio:</td>
            <td colspan="3" style="margin-left: 80px">
                <asp:TextBox ID="txt_domicilior" runat="server" 
                    Width="498px" CssClass="textos" TabIndex="22" MaxLength="200" ReadOnly="True"></asp:TextBox>
                    &nbsp; 
               
                    </td>
            <td>
                <asp:ImageButton ID="ImageButton2" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ValidationGroup="datosgral" ToolTip="Guardar" onclick="ibtn_guardar_Click" /></td>
        </tr>


        <tr>
            <td class="style1">
               </td>
            <td colspan="3" style="margin-left: 80px">
                
               
                    </td>
            <td>
                <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/salir.png"   ToolTip="Regresar" onclick="ibtn_Salir_Click" /></td>
        </tr>
    </table>
  
    </div>
    

    <div>
    <asp:SqlDataSource ID="data_expediente" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT [Expediente], [Nombre], [Sexo], [tFing], [tFnac], [Direccion], [Ciudad], [cp], [Estado], [Pais], [Ocupacion], [Telefono], [telefono2],[whatsapp], [Bip], [email], [TipoPaciente], [Edad0], [Edad1], [nFing], [nFnac], [Borrado], [pendienteconsulta], [pendiente], [nuevoing] FROM [Datos_generales] WHERE ([Expediente] = @Expediente)"         
        UpdateCommand="UPDATE [Datos_generales] SET [Nombre] = @Nombre, [Sexo] = @Sexo, [tFnac] = @tFnac, [Direccion] = @Direccion, [Ciudad] = @Ciudad, [cp] = @cp, [Estado] = @Estado, [Pais] = @Pais, [Ocupacion] = @Ocupacion, [Telefono] = @Telefono, [telefono2] = @telefono2, [whatsapp]=@whatsapp, [email] = @email, [TipoPaciente] = @TipoPaciente, [nFnac] = @nFnac  WHERE [Expediente] = @Expediente">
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
            <asp:Parameter Name="email" Type="String" />
            <asp:Parameter Name="TipoPaciente" Type="Byte" />
            <asp:Parameter Name="nFnac" Type="Int32" />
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
    
    <asp:SqlDataSource ID="data_tipo" runat="server" ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"         
        SelectCommand="SELECT Clave,Empresa FROM Tipo_Paciente"> 
    </asp:SqlDataSource>

    </div>    


</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    
</asp:Content>