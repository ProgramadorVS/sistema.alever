<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="carnetvacunas.aspx.cs" Inherits="carnetvacunas" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">    
    <link rel="stylesheet" type="text/css" href="css/tab.css" />
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>    
   
    <script language="JavaScript" type="text/jscript">
        function calcular_edad(fecha) {            
            if (isNaN(fecha)) {                
                if (fecha.value.length = 10 && fecha.value != '__/__/____') {                    
                    var texto = null;
                    //Verificar ClientID Edad                                 
                    switch (fecha) {
                        case document.getElementById('<%= tbhfecha.ClientID %>'):
                            texto = document.getElementById('<%= txtedadhepatitis.ClientID %>');
                            //alert('Fecha incorrecta entro por que detecto tbhfecha' + fecha.value);
                            break;
                        case document.getElementById('<%= txtfechavhtb.ClientID %>'):
                            texto = document.getElementById('<%= txtedadvhtb.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechadtox.ClientID %>'):
                            texto = document.getElementById('<%= txtedadtox.ClientID %>');
                            //alert('Fecha incorrecta entro por que detecto txtfechadtox' + fecha.value);
                            break;
                        case document.getElementById('<%= txtfechavaricela.ClientID %>'):
                            texto = document.getElementById('<%= txtedadvaricela.ClientID %>');                            
                            break;
                        case document.getElementById('<%= tbfechapolio.ClientID %>'):
                            texto = document.getElementById('<%= tbedadpolio.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechadpt.ClientID %>'):
                            texto = document.getElementById('<%= txtedaddpt.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechabcg.ClientID %>'):
                            texto = document.getElementById('<%= txtedadbcg.ClientID %>');
                            break;

                        case document.getElementById('<%= tbfechaCOVID19.ClientID %>'):
                            texto = document.getElementById('<%= tbedadCOVID19.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechaZOSTER.ClientID %>'):
                            texto = document.getElementById('<%= txtedadZOSTER.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechaVPH.ClientID %>'):
                            texto = document.getElementById('<%= txtedadVPH.ClientID %>');
                            break;


                        case document.getElementById('<%= txtfechavpdt.ClientID %>'):
                            texto = document.getElementById('<%= txtedadvpdt.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechaHexa.ClientID %>'):
                            texto = document.getElementById('<%= txtedadHexa.ClientID %>');
                            break;
                        case document.getElementById('<%= txttipotipob.ClientID %>'):
                            texto = document.getElementById('<%= txtedadtipob.ClientID %>');
                            break;
                        case document.getElementById('<%= tbfechameni.ClientID %>'):
                            texto = document.getElementById('<%= tbedadmenijitis.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechapapiloma.ClientID %>'):
                            texto = document.getElementById('<%= txtedadpapiloma.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechabcg3.ClientID %>'):
                            texto = document.getElementById('<%= txtedadrotavirus.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechaneumo.ClientID %>'):
                            texto = document.getElementById('<%= txtedadneumo.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechainflu.ClientID %>'):
                            texto = document.getElementById('<%= txtedadinflu.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechaotro.ClientID %>'):
                            texto = document.getElementById('<%= txtedadotros.ClientID %>');
                            break;
                        case document.getElementById('<%= txtfechadenge.ClientID %>'):
                            texto = document.getElementById('<%= txtedaddenge.ClientID %>');
                            break;
                        case document.getElementById('<%= tbsarupafecha.ClientID %>'):
                            texto = document.getElementById('<%= tbsarupaedad.ClientID %>');
                            break;
                    }                    
                    //calcular ala fecha de nacimiento
                    var fnacimiento = document.getElementById('<%= txt_fechanacimiento.ClientID %>');
                    
                    var arrey_fnacimiento = fnacimiento.value.split("/");
                                  
                    var anofn = parseInt(arrey_fnacimiento[2]);
                    var mesfn = parseInt(arrey_fnacimiento[1]);
                    var diafn = parseInt(arrey_fnacimiento[0]);
                    
                    //calculo la fecha que recibo
                    //La descompongo en un array
                    var array_fecha = fecha.value.split("/")
                    //var hoy = new Date();
                    var anoactual = parseInt(array_fecha[2]);
                    var mesactual = parseInt(array_fecha[1]);
                    var diaactual = parseInt(array_fecha[0]);
                    //Dia y Mese del año
                    var dia = 31;
                    var mes = 12;
                    //calculo la fecha que recibo                    
                    if (validarfecha(fecha.value)) {                        
                        // Año, mes y dia de la fecha nacimiento
                        //var array_fecha = fecha.split("/");
                        var anonaci = anofn;
                        var mesnaci = mesfn;
                        var dianaci = diafn;
                        dia = optenerdias(mesnaci);
                        //alert('hi' + fecha + ' ' + anonaci + ' ' + mesnaci + ' ' + dianaci);
                        // Años mes y dia de la edad exacta
                        var anoedad;
                        var mesedad;
                        var diaedad;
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
                                // Restar un año
                                mesedad = mesactual + (mes - mesnaci);
                                anoedad = anoedad - 1;
                                //Calcular dias                        
                                if (diaactual >= dianaci) {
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
                }                
            }
        }
        function validarfecha(fecha) {
            //La descompongo en un array
            var regresar = true;
            var array_fecha = fecha.split("/");           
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
            var regresar = 31;
            switch (mesactual) {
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
                    regresar = 31;
            }
            return regresar
        }

        function PonerHexa() {

            return "HEXAVALENTE";
        } 

    </script>
    <script language="JavaScript" type="text/jscript">
        function calcular_edad2(fecha) {
            if (isNaN(fecha)) {
                if (fecha.value.length = 10 && fecha.value != '__/__/____') {                    
                    var texto = null;
                    texto = document.getElementById('<%= txtedadvaricela.ClientID %>');
                    //calcular ala fecha de nacimiento
                    var fnacimiento = document.getElementById('<%= txt_fechanacimiento.ClientID %>');
                    var arrey_fnacimiento = fnacimiento.value.split("/");

                    anofn = parseInt(arrey_fnacimiento[2]);
                    mesfn = parseInt(arrey_fnacimiento[1]);
                    diafn = parseInt(arrey_fnacimiento[0]);

                    //calculo la fecha que recibo
                    //La descompongo en un array
                    var array_fecha = fecha.value.split("/")
                    //var hoy = new Date();
                    var anoactual = parseInt(array_fecha[2]);
                    var mesactual = parseInt(array_fecha[1]);
                    var diaactual = parseInt(array_fecha[0]);
                    //Dia y Mese del año
                    var dia = 31;
                    var mes = 12;
                    //calculo la fecha que recibo                    
                    if (validarfecha(fecha.value)) {
                        // Año, mes y dia de la fecha nacimiento
                        //var array_fecha = fecha.split("/");
                        var anonaci = anofn;
                        var mesnaci = mesfn;
                        var dianaci = diafn;
                        dia = optenerdias(mesnaci);
                        //alert('hi' + fecha + ' ' + anonaci + ' ' + mesnaci + ' ' + dianaci);
                        // Años mes y dia de la edad exacta
                        var anoedad;
                        var mesedad;
                        var diaedad;
                        //Calcular edad exacta                        
                        if (anoactual >= anonaci) {
                            // Año actuaal mayor, calcular año trascurridos
                            anoedad = anoactual - anonaci;
                            if (mesactual >= mesnaci) {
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
                                // Restar un año
                                anoedad = anoedad - 1;
                                // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                                // Sumar los meses que faltan para 12                        
                                mesedad = mesactual + (mes - mesnaci);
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
                            texto.value = anoedad + 'a ' + mesedad + 'm ' + diaedad + 'd';
                        }
                        else {
                            alert('Fecha incorrecta');
                            txtedad.value = '';
                            texto.value = '';
                        }
                    }
                }
            }
        }
        function validarfecha(fecha) {
            //La descompongo en un array
            var regresar = true;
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
            var regresar = 31
            switch (mesactual) {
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
        function calcular_edad3(fecha) {
            if (isNaN(fecha)) {
                if (fecha.value.length = 10 && fecha.value != '__/__/____') {
                    var texto = null;
                    texto = document.getElementById('<%= txtedadtipob.ClientID %>');
                    //calcular ala fecha de nacimiento
                    var fnacimiento = document.getElementById('<%= txt_fechanacimiento.ClientID %>');
                    var arrey_fnacimiento = fnacimiento.value.split("/");

                    anofn = parseInt(arrey_fnacimiento[2]);
                    mesfn = parseInt(arrey_fnacimiento[1]);
                    diafn = parseInt(arrey_fnacimiento[0]);

                    //calculo la fecha que recibo
                    //La descompongo en un array
                    var array_fecha = fecha.value.split("/")
                    //var hoy = new Date();
                    var anoactual = parseInt(array_fecha[2]);
                    var mesactual = parseInt(array_fecha[1]);
                    var diaactual = parseInt(array_fecha[0]);
                    //Dia y Mese del año
                    var dia = 31;
                    var mes = 12;
                    //calculo la fecha que recibo                    
                    if (validarfecha(fecha.value)) {
                        // Año, mes y dia de la fecha nacimiento
                        //var array_fecha = fecha.split("/");
                        var anonaci = anofn;
                        var mesnaci = mesfn;
                        var dianaci = diafn;
                        dia = optenerdias(mesnaci);
                        //alert('hi' + fecha + ' ' + anonaci + ' ' + mesnaci + ' ' + dianaci);
                        // Años mes y dia de la edad exacta
                        var anoedad;
                        var mesedad;
                        var diaedad;
                        //Calcular edad exacta                        
                        if (anoactual >= anonaci) {
                            // Año actuaal mayor, calcular año trascurridos
                            anoedad = anoactual - anonaci;
                            if (mesactual >= mesnaci) {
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
                                // Restar un año
                                anoedad = anoedad - 1;
                                // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                                // Sumar los meses que faltan para 12                        
                                mesedad = mesactual + (mes - mesnaci);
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
                            texto.value = anoedad + 'a ' + mesedad + 'm ' + diaedad + 'd';
                        }
                        else {
                            alert('Fecha incorrecta');
                            txtedad.value = '';
                            texto.value = '';
                        }
                    }
                }
            }
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function calcular_edad4(fecha) {
            if (isNaN(fecha)) {
                if (fecha.value.length = 10 && fecha.value != '__/__/____') {
                    var texto = null;
                    texto = document.getElementById('<%= tbedadmenijitis.ClientID %>');
                    //calcular ala fecha de nacimiento
                    var fnacimiento = document.getElementById('<%= txt_fechanacimiento.ClientID %>');
                    var arrey_fnacimiento = fnacimiento.value.split("/");

                    anofn = parseInt(arrey_fnacimiento[2]);
                    mesfn = parseInt(arrey_fnacimiento[1]);
                    diafn = parseInt(arrey_fnacimiento[0]);

                    //calculo la fecha que recibo
                    //La descompongo en un array
                    var array_fecha = fecha.value.split("/")
                    //var hoy = new Date();
                    var anoactual = parseInt(array_fecha[2]);
                    var mesactual = parseInt(array_fecha[1]);
                    var diaactual = parseInt(array_fecha[0]);
                    //Dia y Mese del año
                    var dia = 31;
                    var mes = 12;
                    //calculo la fecha que recibo                    
                    if (validarfecha(fecha.value)) {
                        // Año, mes y dia de la fecha nacimiento
                        //var array_fecha = fecha.split("/");
                        var anonaci = anofn;
                        var mesnaci = mesfn;
                        var dianaci = diafn;
                        dia = optenerdias(mesnaci);
                        //alert('hi' + fecha + ' ' + anonaci + ' ' + mesnaci + ' ' + dianaci);
                        // Años mes y dia de la edad exacta
                        var anoedad;
                        var mesedad;
                        var diaedad;
                        //Calcular edad exacta                        
                        if (anoactual >= anonaci) {
                            // Año actuaal mayor, calcular año trascurridos
                            anoedad = anoactual - anonaci;
                            if (mesactual >= mesnaci) {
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
                                // Restar un año
                                anoedad = anoedad - 1;
                                // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                                // Sumar los meses que faltan para 12                        
                                mesedad = mesactual + (mes - mesnaci);
                                //Calcular dias                        
                                if (diaactual >= dianaci) {
                                    // Dia actual mayor, calcular dias trascurridos                         
                                    // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento                            
                                    diaedad = diaactual - dianaci;

                                    //alert('actual:' + mesedad + ' ' + mesactual + ' ' + mes);

                                    //alert('edad: ' + diaedad + ' ' + mesedad + ' ' + anoedad);
                                }
                                else {
                                    // Restar un mes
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
                }
            }
        } 
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>  
    <div  id="tabcentro">    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <div style="display:none;"><%-- --%>
        <asp:TextBox ID="txt_fechanacimiento" runat="server" Width="75px" CssClass="textosvisor"></asp:TextBox>        
    </div>
    <div>
        <asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="12px" ForeColor="#CC3300"></asp:Label>
    </div>
    <cc1:tabcontainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
            CssClass="ajax__tab_yuitabview-theme" Height="520px" Width="1020px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="--- Hepatitis A/B- Toxoide Tetanico PPD-Varicela - SA-RU-PA ---">
        <ContentTemplate>
            <div ><!--Inicia GENERALES-->
            <div id="hepatitisa">
                <asp:Label ID="Label2" runat="server" Text="Hepatitis A" CssClass="labels"></asp:Label>
                <asp:Panel ID="Panel1" runat="server" Height="200px" ScrollBars="Vertical" Width="480px">                
                    <table>
                        <tr>
                            <td align="right">
                               <asp:Label ID="lbfecha" runat="server" Text="Fecha:" CssClass="labels"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="tbhfecha" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />
                    <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                        targetcontrolid="tbhfecha" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender1" Century="2000"></cc1:MaskedEditExtender>                     
                            </td>
                            <td>
                              
                            </td>
                            <td rowspan="2">
                                    <table style="border: 1px solid #000000">
                        <tr>
                          <td align="center">
                            <b> Necesario</b>
                          <td align="center">
                         
                              <b> Actual</b>
                            </td>
                           <td align="center">
                               <b>Completo</b>
                            </td>
                        </tr>
                          <tr>
                            <td align="center">
                            <asp:Label ID="lblNecesario1" runat="server" Text="0" style="text-align:center" ></asp:Label>
                            </td>
                            <td align="center">
                               <asp:Label ID="lblActual1" runat="server" Text="0" style="text-align:center" ></asp:Label>
                            </td>
                            <td align="center">
                             
                                <asp:CheckBox ID="chkCompleto1" runat="server" Enabled="False" /></td>
                        </tr>
                        </table>
                               
                               </td>
                        </tr>
                        <tr>
                            <td align="right">
                               <asp:Label ID="lbedad" runat="server" Text="Edad:" CssClass="labels"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtedadhepatitis" runat="server" CssClass="textosv" Width="100px"/>
                            </td>
                            <td>
                               <asp:Button ID="btnagregarh" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarh_Click"/>
                            </td>
                        </tr>
                                              
                    </table>
                  
                   
                    <asp:GridView ID="gvvacunash" runat="server" AutoGenerateColumns="False" Width="100%"
                        CssClass="mGrid" DataSourceID="datavacunasha" DataKeyNames="IdVacuna"                        
                        onrowcommand="gvvacunash_RowCommand"><Columns>
                        <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
						<asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
						<asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
						<asp:TemplateField >
                        <ItemTemplate>
						    <asp:ImageButton ID="ibtnelivach" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />
						</ItemTemplate>
						</asp:TemplateField>
						</Columns>
					</asp:GridView>
                </asp:Panel>
            </div>
            <div id="hepatitisb">
                <asp:Label ID="Label1" runat="server" Text="Hepatitis B" CssClass="labels"></asp:Label>
                <asp:Panel ID="Panel2" runat="server" Height="200px" ScrollBars="Vertical" Width="450px">                
                   
                   
                   
                    <table style="width: 100%;">
                        <tr>
                            <td>
                               <asp:Label ID="Label6" runat="server" Text="Fecha:" CssClass="labels"></asp:Label>
                            </td>
                            <td>
                               <asp:TextBox ID="txtfechavhtb" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />
                              <cc1:MaskedEditExtender ID="MaskedEditExtender15" runat="server" 
                        targetcontrolid="txtfechavhtb" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender15" Century="2000"></cc1:MaskedEditExtender>
                            </td>
                            <td rowspan="4" valign="top"  >
                              <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario2" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual2" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto2" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="Label7" runat="server" Text="Edad:" CssClass="labels"></asp:Label>
                            </td>
                            <td>
                               <asp:TextBox ID="txtedadvhtb" runat="server" CssClass="textosv" Width="100px"/>
                            </td>
                        </tr>
                        <tr>
                            <td>
                               <asp:Button ID="btnagregarhtb" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarhtb_Click" />
                            </td>
                            <td>
                                &nbsp;
                            </td>
                            
                                  
                               
                               </td>
                        </tr>
                      
                        
                    </table>
                   
                                               
                    <asp:GridView ID="gvvacunashb" runat="server" AutoGenerateColumns="False" Width="100%" 
                        CssClass="mGrid" DataSourceID="datavacunashb" DataKeyNames="IdVacuna"                        
                        onrowcommand="gvvacunashb_RowCommand"><Columns>
                    <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
					<asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					<asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
					<asp:TemplateField >
                    <ItemTemplate>
					    <asp:ImageButton ID="ibtnelivach" runat="server" ImageUrl="~/images/eliminarvacuna.png" 
                            CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      													
					</ItemTemplate>
					</asp:TemplateField>
					</Columns>
					</asp:GridView>
                </asp:Panel>
            </div>
            <div id="ToxoidetetanicoPPD">
                <asp:Label ID="Label3" runat="server" Text="Toxoide tetanico PPD" CssClass="labels"></asp:Label>
                <asp:Panel ID="Panel3" runat="server" Height="200px" ScrollBars="Vertical" Width="320px">                
                    <asp:Label ID="Label4" runat="server" Text="Fecha:" ></asp:Label>
                    <asp:TextBox ID="txtfechadtox" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" 
                        targetcontrolid="txtfechadtox" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender2" Century="2000"></cc1:MaskedEditExtender>
                    <asp:Label ID="Label5" runat="server" Text="Edad:" ></asp:Label>
                    <asp:TextBox ID="txtedadtox" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table>
                    <tr>
                    <td>  <asp:Button ID="btnagregartox" runat="server" Text="Agregar" CssClass="boton" 
                        onclick="btnagregartox_Click"/></td>
                    <td>
                     <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario3" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual3" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto3" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table></td>
                    </tr>
                    </table>
                  
                    <asp:GridView ID="gvvacunatox" runat="server" AutoGenerateColumns="False" Width="100%"
                        CssClass="mGrid" DataSourceID="data_toxite" DataKeyNames="IdVacuna" onrowcommand="gvvacunatox_RowCommand" ><Columns>
                    <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
					<asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					<asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
					<asp:TemplateField >
                    <ItemTemplate>
					    <asp:ImageButton ID="ibtnelivatox" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />												
					</ItemTemplate>
					</asp:TemplateField>
					</Columns>
					</asp:GridView>
                </asp:Panel>
            </div>
            <div id="varicela">
                <b>Varicela</b>
                <asp:Panel ID="Panel4" runat="server" Height="200px" ScrollBars="Vertical" Width="320px">                
                    Fecha:<asp:Label ID="lbfechva" runat="server" CssClass="labels"></asp:Label>
                    <asp:TextBox ID="txtfechavaricela" runat="server" onblur="calcular_edad2(this)" CssClass="textos" Width="100px" />
                    <cc1:MaskedEditExtender ID="MaskedEditExtender3" runat="server" 
                        targetcontrolid="txtfechavaricela" Mask="99/99/9999" 
                        clearmaskonlostfocus="False" CultureAMPMPlaceholder="" 
                        CultureCurrencySymbolPlaceholder="" CultureDateFormat="" 
                        CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender3" Century="2000"></cc1:MaskedEditExtender>
                                    
                    Edad:
                    <asp:TextBox ID="txtedadvaricela" runat="server" CssClass="textosv" Width="90px" />
                   
                   <table>
                   <tr>
                        <td> <asp:Button ID="btnagregarvaricela" runat="server" Text="Agregar" 
                        CssClass="boton" onclick="btnagregarvaricela_Click"/></td>
                        <td>  
                         <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario4" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual4" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto4" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table></td>
                   </tr>
                   </table>
                   
                    <asp:GridView ID="gvvacunasvaricela" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_varicela" DataKeyNames="IdVacuna" Width="100%" 
                        onrowcommand="gvvacunasvaricela_RowCommand"><Columns>
                        <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
						<asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
				        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
						<asp:TemplateField >
                        <ItemTemplate>
						    <asp:ImageButton ID="ibtnelivatox" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                                                      											
						</ItemTemplate>
						</asp:TemplateField>
						</Columns>
					</asp:GridView>
                </asp:Panel>
            </div>
            <div id="sarupa">
                <b>SA-RU-PA</b>
                <asp:Panel ID="Panel17" runat="server" Height="220px" ScrollBars="Vertical" Width="340px">                
                    Fecha:
                    <asp:TextBox ID="tbsarupafecha" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender14" runat="server" 
                        targetcontrolid="tbsarupafecha" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender14" Century="2000"></cc1:MaskedEditExtender>                    
                    Edad:
                    <asp:TextBox ID="tbsarupaedad" runat="server" CssClass="textosv" Width="90px" />                    
                    <br />
                    
                    <table>
                    <tr>
                    <td> <asp:Button ID="btnsarupaguardar" runat="server" Text="Agregar" CssClass="boton" onclick="btnsarupaguardar_Click"/></td>
                    <td>     <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario17" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual17" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto17" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table></td>
                    </tr></table>
                   
                    <asp:GridView ID="gvsarapu" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_sarapu" DataKeyNames="IdVacuna" 
                        onrowcommand="gvsarapu_RowCommand">
                        <Columns>    
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                        
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />                            
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnotros" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            </div>
		</ContentTemplate>
        </cc1:TabPanel>        
        <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="--- Polio-DPT-BCG-Hemophilus ---" >
        <ContentTemplate>
            <div >
            <div id="vacunaspolio">            
               <b> Polio</b>
                <asp:Panel ID="Panel5" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="tbfechapolio" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" 
                        targetcontrolid="tbfechapolio" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender4" Century="2000"></cc1:MaskedEditExtender>
                   
                   
                    Edad:
                    <asp:TextBox ID="tbedadpolio" runat="server" CssClass="textosv" Width="90px"/>
                    <br />
                    <table>
                    <tr><td> <asp:Button ID="btnagregar" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregar_Click" /></td><td>   <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario5" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual5" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto5" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table></td></tr></table>
                   

                   
                    <asp:GridView ID="gvPolio" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="datos_vacunaspolio" DataKeyNames="IdVacuna" 
                        onrowcommand="gvPolio_RowCommand" >
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtelipolio" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="vacunaspdt">
                <b>DPT</b>
                <asp:Panel ID="Panel6" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechadpt" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender5" runat="server" 
                        targetcontrolid="txtfechadpt" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender5" Century="2000"></cc1:MaskedEditExtender>
                   
                    
                    Edad:
                    <asp:TextBox ID="txtedaddpt" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table>


</tr>
                        <tr>
                            <td>
                                <asp:Button ID="btnagregardpt" runat="server" CssClass="boton" 
                                    OnClick="btnagregarpdt_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario6" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual6" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto6" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                   
                    <asp:GridView ID="gvpdt" runat="server" AutoGenerateColumns="False" 
                        onrowcommand="gvpdt_RowCommand" CssClass="mGrid" DataSourceID="data_dpt" DataKeyNames="IdVacuna">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnelipdt" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="vacunasbcg">
                <b>BCG</b>
                <asp:Panel ID="Panel7" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechabcg" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender9" runat="server" 
                        targetcontrolid="txtfechabcg" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender9" Century="2000"></cc1:MaskedEditExtender>
                   
                   
                    Edad:
                    <asp:TextBox ID="txtedadbcg" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

                        <tr>
                            <td>
                                <asp:Button ID="btnagregarbcg" runat="server" CssClass="boton" 
                                    OnClick="btnagregarbcg_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario7" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual7" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto7" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                    
                    <asp:GridView ID="gv_bcg" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_bcg" DataKeyNames="IdVacuna" onrowcommand="gv_bcg_RowCommand">
                        <Columns>        
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                    
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnelibcg" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>     
                

            <div id="vacunasheminfpdt">
               <b> Hemophilus - Influenza - DPT</b>
                <asp:Panel ID="Panel8" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechavpdt" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender6" runat="server" 
                        targetcontrolid="txtfechavpdt" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender6" Century="2000"></cc1:MaskedEditExtender>
                
                    Edad:
                    <asp:TextBox ID="txtedadvpdt" runat="server" CssClass="textosv" Width="90px" />
                    <br />Tipo:
                    <asp:TextBox ID="txttipovpdt" runat="server" CssClass="textos" Width="190px" />
                    <label>

  
                  
                    <br />
                        
                        <table>
                        <tr>
                            <td>
                                <asp:Button ID="btnagregarvpdt" runat="server" CssClass="boton" 
                                    OnClick="btnagregarvpdt_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario8" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual8" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto8" runat="server" Enabled="False" 
                                                />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                  
                    <asp:GridView ID="gvvacunaspdt" runat="server" AutoGenerateColumns="False" 
                        onrowcommand="gvvacunaspdt_RowCommand" CssClass="mGrid" DataSourceID="data_dptvacunas" DataKeyNames="IdVacuna" Font-Size="Small">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Al" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />                            
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnelihidpt" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            
               
               <div id="vacunashexa">
               <b> Hemophilus - Influenza - HEXAVALENTE</b>
                <asp:Panel ID="Panel18" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechaHexa" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender18" runat="server" 
                        targetcontrolid="txtfechaHexa" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender18" Century="2000"></cc1:MaskedEditExtender>
                
                    Edad:
                    <asp:TextBox ID="txtedadHexa" runat="server" CssClass="textosv" Width="90px" />
                   
                    <label>

                   
                     
                    <br />
                        
                        <table>
                        <tr>
                            <td>
                                <asp:Button ID="btnHexa" runat="server" CssClass="boton" 
                                    OnClick="btnagregarvHexa_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario18" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual18" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto18" runat="server" Enabled="False" 
                                                />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                  
                    <asp:GridView ID="GVHexa" runat="server" AutoGenerateColumns="False" 
                        onrowcommand="gvvacunasHexa_RowCommand" CssClass="mGrid" DataSourceID="data_Hexavacunas" DataKeyNames="IdVacuna">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                                                    
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnelihiHexa" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>   

                
                
                
                
                <div id="vacunasheminfb">
                <b>Hemophilus - Influenza - Tipo B</b>
                <asp:Panel ID="Panel9" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechatipob" runat="server" onblur="calcular_edad3(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender7" runat="server" 
                        targetcontrolid="txtfechatipob" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender7" Century="2000"></cc1:MaskedEditExtender>
                  
                    Edad:
                    <asp:TextBox ID="txtedadtipob" runat="server" CssClass="textosv" Width="90px" />                    
                    <br />Tipo:
                    <asp:TextBox ID="txttipotipob" runat="server" CssClass="textos" Width="190px" />
                    <br />
                    <table> 

                        <tr>
                            <td>
                                <asp:Button ID="Button3" runat="server" CssClass="boton" 
                                    OnClick="btnagregartipob_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario9" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual9" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto9" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                  
                    <asp:GridView ID="gvvacunastipob" runat="server" AutoGenerateColumns="False" 
                        onrowcommand="gvvacunastipob_RowCommand" CssClass="mGrid" DataSourceID="data_tipobvacunas" DataKeyNames="IdVacuna" Font-Size="Small">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Ale" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />                             
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnelihitb" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>


            </div>
	    </ContentTemplate>
	    </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel4" runat="server" HeaderText="--- Meningitis-Papiloma-Rotavitus-Neumococo-Influenza ---">
        <ContentTemplate>
            <div ><!--Inicia GENERALES-->
            <div id="meninjitis">            
               <b> Meningitis</b>
                <asp:Panel ID="Panel10" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="tbfechameni" runat="server" onblur="calcular_edad4(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender8" runat="server" targetcontrolid="tbfechameni" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>
                  
                   Edad:
                    <asp:TextBox ID="tbedadmenijitis" runat="server" CssClass="textosv" Width="90px"/>
                    <br />
                    <table> 

<td>  <asp:Button ID="btnagregarmenijitis" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarmenijitis_Click" /></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario10" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual10" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto10" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                  
                    <asp:GridView ID="gvvacunasminijitis" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_menijitis" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunasminijitis_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnmenijitis" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="papiloma">
                <b>Papiloma</b>
                <asp:Panel ID="Panel11" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechapapiloma" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender17" runat="server" targetcontrolid="txtfechapapiloma" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                   
                   Edad:
                    <asp:TextBox ID="txtedadpapiloma" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

<td>  <asp:Button ID="btnagregarpapiloma" runat="server" Text="Agregar" 
                        CssClass="boton" onclick="btnagregarpapiloma_Click" /></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario11" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual11" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto11" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                  
                    <asp:GridView ID="gvvacunapapiloma" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_papiloma" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunapapiloma_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnpapiloma" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>                     
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="rotavirus">
               <b> Rotavirus</b>
                <asp:Panel ID="Panel12" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechabcg3" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender10" runat="server" targetcontrolid="txtfechabcg3" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                   
                   Edad:
                    <asp:TextBox ID="txtedadrotavirus" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

<td>  <asp:Button ID="btnagregarrotavirus" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarrotavirus_Click"/></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario12" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual12" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto12" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                  
                    <asp:GridView ID="gvvacunarotavirus" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_rotavitus" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunarotavirus_RowCommand">
                        <Columns>     
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                       
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnrotavirus" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>        
            <div id="neumococo">
                <b>Neumococo</b>
                <asp:Panel ID="Panel13" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechaneumo" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender11" runat="server" targetcontrolid="txtfechaneumo" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                   
                    Edad:
                    <asp:TextBox ID="txtedadneumo" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

<td><asp:Button ID="btnagregarneumo" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarneumo_Click"/></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario13" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual13" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto13" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                    
                    <asp:GridView ID="gvvacunaneumo" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_neumococo" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunaneumo_RowCommand">
                        <Columns>    
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                        
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnneumococo" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="influenza">
                <b>Influenza</b>
                <asp:Panel ID="Panel14" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechainflu" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender12" runat="server" targetcontrolid="txtfechainflu" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                  
                   Edad:
                    <asp:TextBox ID="txtedadinflu" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

<td>      <asp:Button ID="btnagregarinflu" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarinflu_Click"/></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario14" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual14" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto14" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
              
                    <asp:GridView ID="gvvacunainflu" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_influenza" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunainflu_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                            
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtninfluenza" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="denge">
                <b>Dengue</b>
                <asp:Panel ID="Panel15" runat="server" Height="220px" ScrollBars="Vertical" Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechadenge" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender13" runat="server" targetcontrolid="txtfechadenge" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                   
                   Edad:
                    <asp:TextBox ID="txtedaddenge" runat="server" CssClass="textosv" Width="90px" />
                    <br />
                    <table> 

<td> <asp:Button ID="btnguardardenge" runat="server" Text="Agregar" CssClass="boton" onclick="btnguardardenge_Click"/></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario15" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual15" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto15" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                   
                    <asp:GridView ID="gvdenge" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_denge" DataKeyNames="IdVacuna" 
                        onrowcommand="gvdenge_RowCommand">
                        <Columns>   
                            <asp:BoundField DataField="Alever" HeaderText="Alever" SortExpression="Alever" />                         
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtdenge" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            </div>        
        </ContentTemplate>
        </cc1:TabPanel>


       <cc1:TabPanel ID="TabPanel5" runat="server" HeaderText="---- COVID19 / HERPES ZOSTER / VPH ----" >
        <ContentTemplate>
           <div>
            <div id="vacunascovid19">            
                <b>COVID19</b>
                <asp:Panel ID="Panel19" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="tbfechaCOVID19" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender19" runat="server" 
                        targetcontrolid="tbfechaCOVID19" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender19" Century="2000"></cc1:MaskedEditExtender>
                   
                   
                    Edad:
                    <asp:TextBox ID="tbedadCOVID19" runat="server" CssClass="textosv" Width="90px"/>
                    
                      <br />Tipo:
                    <asp:TextBox ID="txttipoCOVID19" runat="server" CssClass="textos" Width="200px" />
                    <br />
                    <table>
                    <tr><td> <asp:Button ID="btnagregarCOVID19" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarCOVID19_Click" /></td><td>   <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario19" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual19" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto19" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table></td></tr></table>
                   

                   
                    <asp:GridView ID="gvCOVID19" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="datos_vacunasCOVID19" DataKeyNames="IdVacuna" 
                        onrowcommand="gvCOVID19_RowCommand" Font-Size="Small">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Al" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                              <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibteliCOVID19" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
            <div id="vacunaszoster">
                <b>HERPES ZOSTER</b>
                <asp:Panel ID="Panel20" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechaZOSTER" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender20" runat="server" 
                        targetcontrolid="txtfechaZOSTER" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender20" Century="2000"></cc1:MaskedEditExtender>
                   
                    
                    Edad:
                    <asp:TextBox ID="txtedadZOSTER" runat="server" CssClass="textosv" Width="90px" />
                     <br />Tipo:
                    <asp:TextBox ID="txttipoZOSTER" runat="server" CssClass="textos" Width="200px" />
                    <br />
                    <table>

                        <tr>
                            <td>
                                <asp:Button ID="btnagregarZOSTER" runat="server" CssClass="boton" 
                                    OnClick="btnagregarZOSTER_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario20" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual20" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto20" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                   
                    <asp:GridView ID="gvZOSTER" runat="server" AutoGenerateColumns="False" 
                        onrowcommand="gvZOSTER_RowCommand" CssClass="mGrid" DataSourceID="data_ZOSTER" DataKeyNames="IdVacuna" Font-Size="Small">
                        <Columns>
                            <asp:BoundField DataField="Alever" HeaderText="Al" SortExpression="Alever" />
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                              <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtneliZOSTER" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>
			
            <div id="vacunasvph">
               <b> VPH</b>
                <asp:Panel ID="Panel21" runat="server" Height="220px" ScrollBars="Vertical" 
                    Width="320px">                
                    Fecha:
                    <asp:TextBox ID="txtfechaVPH" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender21" runat="server" 
                        targetcontrolid="txtfechaVPH" Mask="99/99/9999" clearmaskonlostfocus="False" 
                        CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                        CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                        CultureThousandsPlaceholder="" CultureTimePlaceholder="" BehaviorID="_content_MaskedEditExtender21" Century="2000"></cc1:MaskedEditExtender>
                   
                   
                    Edad:
                    <asp:TextBox ID="txtedadVPH" runat="server" CssClass="textosv" Width="90px" />
                     <br />Tipo:
                    <asp:TextBox ID="txttipoVPH" runat="server" CssClass="textos" Width="200px" />
                    <br />
                    <table> 

                        <tr>
                            <td>
                                <asp:Button ID="btnagregarVPH" runat="server" CssClass="boton" 
                                    OnClick="btnagregarVPH_Click" Text="Agregar" />
                            </td>
                            <td>
                                <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario21" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual21" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto21" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
</table>
                    
                    <asp:GridView ID="gv_VPH" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_VPH" DataKeyNames="IdVacuna" onrowcommand="gv_VPH_RowCommand" Font-Size="Small">
                        <Columns>        
                            <asp:BoundField DataField="Alever" HeaderText="Al" SortExpression="Alever" />                    
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                             <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtneliVPH" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
             </div>     
               </div> 

	    </ContentTemplate>
	    </cc1:TabPanel>



        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText=" --------- Otras --------- ">
        <ContentTemplate>            
            <div id="otros">
                Otros</b>
                <asp:Panel ID="Panel16" runat="server" Height="220px" ScrollBars="Vertical" Width="450px">                
                    Fecha:
                    <asp:TextBox ID="txtfechaotro" runat="server" onblur="calcular_edad(this)" CssClass="textos" Width="100px" />                
                    <cc1:MaskedEditExtender ID="MaskedEditExtender16" runat="server" targetcontrolid="txtfechaotro" Mask="99/99/9999" clearmaskonlostfocus="false" MaskType="None"></cc1:MaskedEditExtender>                    
                  
                    Edad:
                    <asp:TextBox ID="txtedadotros" runat="server" CssClass="textosv" Width="100px" />
                    <br />Tipo:
                    <asp:TextBox ID="txttipootros" runat="server" CssClass="textos" Width="200px" />
                    <br />
                    <table> 

<td> <asp:Button ID="btnagregarotros" runat="server" Text="Agregar" CssClass="boton" onclick="btnagregarotros_Click"/></td>

<td> 
 <table style="border: 1px solid #000000">
                                    <tr>
                                        <td align="center">
                                            <b>Necesario</b>
                                            <td align="center">
                                                <b>Actual</b>
                                            </td>
                                            <td align="center">
                                                <b>Completo</b>
                                            </td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Label ID="lblNecesario16" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:Label ID="lblActual16" runat="server" style="text-align:center" Text="0"></asp:Label>
                                        </td>
                                        <td align="center">
                                            <asp:CheckBox ID="chkCompleto16" runat="server" Enabled="False" />
                                        </td>
                                    </tr>
                                </table>
</td>

</tr>
</table>
                   
                    <asp:GridView ID="gvvacunasotros" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" DataSourceID="data_vacotros" DataKeyNames="IdVacuna" 
                        onrowcommand="gvvacunasotros_RowCommand">
                        <Columns>    
                            <asp:BoundField DataField="Alever" HeaderText="Al" SortExpression="Alever" />                        
                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" SortExpression="Fecha" />
					        <asp:BoundField DataField="Edad" HeaderText="Edad" SortExpression="Edad" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Tipo" SortExpression="Descripcion" />     
                            <asp:TemplateField >
                                <ItemTemplate>
                                    <asp:ImageButton ID="ibtnotros" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>"  />                      
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </asp:Panel>
            </div>        
        </ContentTemplate>
        </cc1:TabPanel>

    </cc1:tabcontainer>


    <div id="vacunaalever">
        <asp:CheckBox ID="cbVacunasAlever" runat="server" Text="Vacunas por ALEVER" />        
    </div>
    </ContentTemplate>    
    </asp:UpdatePanel>
    </div>  
    <div>
        <asp:Label ID="lberror" runat="server" Text=""></asp:Label>
    </div>
    <div id="datos">
        <asp:SqlDataSource ID="datavacunasha" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=1
                          Order by v.[Fecha] desc">            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>                    
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="datavacunashb" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                        
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=2
                          Order by v.[Fecha] desc">                        
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_toxite" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=3
                          Order by v.[Fecha] desc" >            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_varicela" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=4
                          Order by v.[Fecha] desc">            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        
        <asp:SqlDataSource ID="datos_vacunaspolio" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=5
                          Order by v.[Fecha] desc" >            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_dpt" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=6
                          Order by v.[Fecha] desc">            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>

      

        <asp:SqlDataSource ID="data_bcg" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=7
                          Order by v.[Fecha] desc" >
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_dptvacunas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=8
                          Order by v.[Fecha] desc" >            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>


         <asp:SqlDataSource ID="data_Hexavacunas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=18
                          Order by v.[Fecha] desc" >            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>


        <asp:SqlDataSource ID="data_tipobvacunas" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=9
                          Order by v.[Fecha] desc" >
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        
        <asp:SqlDataSource ID="data_menijitis" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=10
                          Order by v.[Fecha] desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_papiloma" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=11
                          Order by v.[Fecha] desc">            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_rotavitus" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=12
                          Order by v.[Fecha] desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_neumococo" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"             
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=13
                          Order by v.[Fecha] desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_influenza" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=14
                          Order by v.[Fecha] desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_denge" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"                         
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=15
                          Order by v.[Fecha] desc">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>

        <asp:SqlDataSource ID="data_sarapu" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"            
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=17
                          Order by v.[Fecha] desc">           
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
        <asp:SqlDataSource ID="data_vacotros" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>"            
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=16
                          Order by v.[Fecha] desc">           
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>


        <asp:SqlDataSource ID="datos_vacunasCOVID19" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=19
                          Order by v.[Fecha] desc" >            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>
       
        <asp:SqlDataSource ID="data_ZOSTER" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=20
                          Order by v.[Fecha] desc">            
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>

      

        <asp:SqlDataSource ID="data_VPH" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT v.[IdVacuna]
                              ,v.[Expediente]
                              ,vt.Nombre      
                              ,v.[Estatus]
                              ,(Case v.[Alever] When 0 then 'No' Else 'Si' End) Alever
                              ,Convert(varchar,v.[Fecha],103) as Fecha
                              ,v.[Edad]
                              ,v.[Descripcion]
                          FROM Vacunas v
                          INNER JOIN VacunaTipo vt on v.Tipo=vt.IdTipoVacuna
                          Where Expediente = @Expediente and V.Tipo=21
                          Order by v.[Fecha] desc" >
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" Type="Int32" />
            </SelectParameters>            
        </asp:SqlDataSource>



    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>


