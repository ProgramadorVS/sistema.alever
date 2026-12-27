
self.moveTo(0, 0)
self.resizeTo(screen.availWidth, screen.availHeight)

function tamanopred(img) {
    var wp = screen.width; // resolucion de pantalla
    var wo = document.getElementById(img).width; // ancho imagen
    var ho = document.getElementById(img).height; // alto imagen

    // cambia los tamanos
    var wres = wp * ho / wo;
    var hres = wp * ho / wo;

    // asigna tamano nuevo a la imagen
    document.getElementById(img).width = wp; // ancho
    document.getElementById(img).height = hres; // alto
}
function mainmenu() {
    $(" #nav ul ").css({ display: "none" });
    $(" #nav li").hover(function () {
        $(this).find('ul:first:hidden').css({ visibility: "visible", display: "none" }).slideDown(300);
    }, function () {
        $(this).find('ul:first').slideUp(600);
    });
}
$(document).ready(function () {
    mainmenu();
});    
function saveScrollPos(object) {
    document.getElementById('scrollPos').value = object.scrollTop;
}

function setScrollPos(elementId) {
    document.getElementById(elementId).scrollTop = document.getElementById('scrollPos').value;
}

//Funciones para calculo de edad exactas!!!!!!!
    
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
                case document.getElementById('<%= txtfechavpdt.ClientID %>'):
                    texto = document.getElementById('<%= txtedadvpdt.ClientID %>');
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
                                    
                            alert('actual:' + mesedad+' '+ mesactual+ ' '+mes);                                   
                                    
                            alert('edad: ' + diaedad + ' ' + mesedad + ' ' + anoedad);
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


function ValidNum(e) {
    //var tecla = document.all ? tecla = e.keyCode : tecla = e.which;
    //return ((tecla > 47 && tecla < 58) || tecla == 08 || tecla == 46 || tecla == 009 tecla == 9);
}