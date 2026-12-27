<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="resultadoexamenes.aspx.cs" Inherits="resultadoexamenes" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <script language="JavaScript" type="text/jscript">
    // hemogoblina de 10 a 13.4: NORMAL
        function ponervalor(valor) {
           
            var texto = document.getElementById('<%= txthemoglobina2.ClientID %>');
           
            if (valor < 10) {
                texto.value = "BAJOS"
            }
            if (valor >= 10 && valor <= 13.4) {
                texto.value = "NORMALES"
            }
            if (valor > 13.4) {
                texto.value = "ALTOS"
            }
            if (valor == "" || valor == null || valor == NaN) {
                texto.value = ""
            }

        }

        function ponervalorvitaminad(valor) {

            var texto = document.getElementById('<%= txtVitaminaD2.ClientID %>');

            if (valor < 29) {
                texto.value = "BAJOS"
            }
            if (valor >= 30 && valor <= 100) {
                texto.value = "NORMALES"
            }
            if (valor > 100) {
                texto.value = "ALTOS"
            }
            if (valor == "" || valor == null || valor == NaN) {
                texto.value = ""
            }

        }
    </script>
    <script language="JavaScript" type="text/jscript">
    // leucocitos de 5000 a 10000: NORMALES
        function ponervalor2(valor) {
            var texto = document.getElementById('<%= txtleocusitos2.ClientID %>');
            if (valor < 5000) {
                texto.value = "BAJOS"
            }
            if (valor >= 5000 && valor <= 10000) {
                texto.value = "NORMALES"
            }
            if (valor > 10000) {
                texto.value = "ALTOS"
            }
            if (valor == "" || valor == null || valor == NaN) {
                texto.value = ""
            }

        } 
    </script>
    <script language="JavaScript" type="text/jscript">
    // Eoscinoilos de 0 a 200: NORMAL
        function ponervalor3(valor) {
            var texto = document.getElementById('<%= txtEoscinofilos2.ClientID %>');
            if (valor <= 200) {
                texto.value = "NORMALES"
            }
         
            if (valor > 200) {
                texto.value = "ALTOS"
            }
            if (valor == "" || valor == null || valor == NaN) {
                texto.value = ""
            }

        } 
    </script>
    <script language="JavaScript" type="text/jscript">
    // Neuros: de 2000 a 4000:NORMALES
        function ponervalor4(valor) {
            var texto = document.getElementById('<%= txtNeuros2.ClientID %>');
            if (valor < 2000) {
                texto.value = "BAJOS"
            }
            if (valor >= 2000 && valor <= 4000) {
                texto.value = "NORMALES"
            }
            if (valor > 4000) {
                texto.value = "ALTOS"
            }
            if (valor == "" || valor == null || valor == NaN) {
                texto.value = ""
            }

        } 
    </script>


    <script language="JavaScript" type="text/jscript">
        function calcularIGE(valor) {
            var edadcompleta = document.getElementById('<%= txtEdadCaptura.ClientID %>');
            var sexo = document.getElementById('txt_sexoVisor');
            var texto = document.getElementById('<%= txtIGEserica2.ClientID %>');

            //alert(edadcompleta.value);
            var edad = edadcompleta.value.split(" ");
            var a = 0;
            var m = 0;
            var d = 0;

            //Edad mas grande 
            //if (edad[0] != "0a") {

            if (edad[0].length == 2) {
                a = edad[0].substr(0, 1);
            }
            if (edad[0].length == 3) {
                a = edad[0].substr(0, 2);
            }
            if (edad[1].length == 2) {
                m = edad[1].substr(0, 1);
            }
            if (edad[1].length == 3) {
                m = edad[1].substr(0, 2);
            }
            if (edad[2].length == 2) {
                d = edad[2].substr(0, 1);
            }
            if (edad[2].length == 3) {
                d = edad[2].substr(0, 1);
            }

                if (a == 0 && m >= 0) {
                    if (m >= 0) {//0 -  1 año

                        if (valor < 1) {
                            texto.value = "BAJOS";
                        }
                        if (valor >= 1 && valor <= 10) {
                            texto.value = "NORMAL";
                        }
                        if (valor > 10) {
                            texto.value = "ALTOS";
                        }


                    } // if del (a == 0 && m > 0)
                } // FIN if a == 0 && m > 0)

                // edad de 1 a 6 años
                if (a >= 1 && a <= 5) {

                    if (valor < 10) {
                        texto.value = "BAJOS";
                    }
                    if (valor >= 10 && valor <= 28) {
                        texto.value = "NORMAL";
                    }
                    if (valor > 28) {
                        texto.value = "ALTOS";
                    }


                }  //FIN  



                //Edad de 6 a 10 años
                if (a <= 9 && a >= 6) {

                    if (valor < 28) {
                        texto.value = "BAJOS";
                    }
                    if (valor >= 28 && valor <= 58) {
                        texto.value = "NORMAL";
                    }
                    if (valor > 58) {
                        texto.value = "ALTOS";
                    }


                } // FIn 

                //Edad de 10 o mas
                //*****
                if (a >= 10) {

                    if (valor < 58) {
                        texto.value = "BAJOS";
                    }
                    if (valor >= 58 && valor <= 97) {
                        texto.value = "NORMAL";
                    }
                    if (valor > 97) {
                        texto.value = "ALTOS";
                    }


                } //FIN
              
        }        
    </script>
    <script language="JavaScript" type="text/jscript">
        function calcularIGA(valor) {

            var edadcompleta = document.getElementById('<%= txtEdadCaptura.ClientID %>');
            var sexo = document.getElementById('txt_sexoVisor');
            var texto = document.getElementById('<%= txtIGA1.ClientID %>');
           
            //alert(edadcompleta.value);
            var edad = edadcompleta.value.split(" ");
            var a = 0;
            var m = 0;
            var d = 0;
           
            //Edad mas grande 
            //if (edad[0] != "0a") {
           
                if (edad[0].length == 2) {
                    a = edad[0].substr(0, 1);
                }
                if (edad[0].length == 3) {
                    a = edad[0].substr(0, 2);
                }
                if (edad[1].length == 2) {
                    m = edad[1].substr(0, 1);
                }
                if (edad[1].length == 3) {
                    m = edad[1].substr(0, 2);
                }
                if (edad[2].length == 2) {
                    d = edad[2].substr(0, 1);
                }
                if (edad[2].length == 3) {
                    d = edad[2].substr(0, 1);
                }
                //alert(a + "- "  + m + "- " +  d );
                // de 1 -30 dias
                if (a == 0 && m == 0 && d >= 1 && d <= 30) {
                  
                        if (sexo == "MASCULINO") {
                            if (valor < 0.11) {
                                texto.value = 'BAJOS';
                            }
                            if (valor == 0.11) {
                                texto.value = 'NORMAL';
                            }
                            if (valor > 0.11) {
                                texto.value = 'ALTOS';
                            }
                        } else {
                            if (valor < 0.10) {
                                texto.value = 'BAJOS';
                            }
                            if (valor == 0.10) {
                                texto.value = 'NORMAL';
                            }
                            if (valor > 0.10) {
                                texto.value = 'ALTOS';
                            }
                        }
                   
                }

                // fin de 1 - 30 dias

                // de 31 - 182

                if (a == 0 && m >= 1 && m <= 6) {

                    if (sexo == "MASCULINO") {
                        if (valor < 0) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 0 && valor <= 40) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 40) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 0) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 1 && valor <= 42) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 42) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin de 31-182

                // de 183-365 dias


                if (a==0 && m >= 6 && m <= 11) {
                  
                    if (sexo == "MASCULINO") {
                        if (valor < 1) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 1 && valor <= 82) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 82) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 6) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 6 && valor <= 68) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 68) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin 183 - 365 dias


                // de 1-3 años
                if (a <= 3 && a >= 1) {
                    if (sexo == "MASCULINO") {
                        if (valor < 9) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 9 && valor <= 137) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 137) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 15) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 15 && valor <= 111) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 111) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
// fin de 1-3 años

                // de 4-6 años

                //Edad de 4-6 años
                if (a <= 6 && a >= 4) {
                    if (sexo == "MASCULINO") {
                        if (valor < 44) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 44 && valor <= 187) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 187) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 33) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 33 && valor <= 166) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 166) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin de 4-6 años

                // de 7 - 9 años

                if (a <= 9 && a >= 7) {
                    if (sexo == "MASCULINO") {
                        if (valor < 58) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 58 && valor <= 204) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 204) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 28) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 28 && valor <= 180) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 180) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin de 7 - 9 

                // de 10 - 12 

                if (a >= 10 && a <= 12) {
                    if (sexo == "MASCULINO") {
                        if (valor < 46) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 46 && valor <= 218) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 218) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 55) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 55 && valor <= 193) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 193) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin de 10-12

                // de 13 - 15 años
                //Edad de 13-15 años
                if (a >= 13 && a <= 15) {
                    if (sexo == "MASCULINO") {
                        if (valor < 29) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 29 && valor <= 251) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 251) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 62) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 62 && valor <= 241) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 241) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
                // fin de 13-15 años 

                //Edad de 16-18 años
                if (a >= 16 && a<=100) {
                    if (sexo == "MASCULINO") {
                        if (valor < 68) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 68 && valor <= 259) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 259) {
                            texto.value = 'ALTOS';
                        }
                    } else {
                        if (valor < 69) {
                            texto.value = 'BAJOS';
                        }
                        if (valor >= 69 && valor <= 262) {
                            texto.value = 'NORMAL';
                        }
                        if (valor > 262) {
                            texto.value = 'ALTOS';
                        }
                    }
                }
        }        
    </script>

     <script language="JavaScript" type="text/jscript">
         function calcularIGG(valor) {

             var edadcompleta = document.getElementById('<%= txtEdadCaptura.ClientID %>');
             var sexo = document.getElementById('txt_sexoVisor');
             var texto = document.getElementById('<%= txtIGG2.ClientID %>');

             //alert(edadcompleta.value);
             var edad = edadcompleta.value.split(" ");
             var a = 0;
             var m = 0;
             var d = 0;

             //Edad mas grande 
             //if (edad[0] != "0a") {

             if (edad[0].length == 2) {
                 a = edad[0].substr(0, 1);
             }
             if (edad[0].length == 3) {
                 a = edad[0].substr(0, 2);
             }
             if (edad[1].length == 2) {
                 m = edad[1].substr(0, 1);
             }
             if (edad[1].length == 3) {
                 m = edad[1].substr(0, 2);
             }
             if (edad[2].length == 2) {
                 d = edad[2].substr(0, 1);
             }
             if (edad[2].length == 3) {
                 d = edad[2].substr(0, 1);
             }
             //alert(a + "- "  + m + "- " +  d );
             // de 1 -30 dias
             if (a == 0 && m == 0 && d >= 1 && d <= 30) {

                 if (sexo == "MASCULINO") {
                     if (valor <197) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 197 && valor <=833) {
                         texto.value = 'NORMAL';
                     }
                     if (valor >833) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 162) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 162 && valor <= 872) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 872) {
                         texto.value = 'ALTOS';
                     }
                 }

             }

             // fin de 1 - 30 dias

             // de 31 - 182

             if (a == 0 && m >= 1 && m <= 6) {

                 if (sexo == "MASCULINO") {
                     if (valor < 140) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 140 && valor <= 533) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 533) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 311) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 311 && valor <= 664) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 664) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 31-182

             // de 183-365 dias


             if (a == 0 && m >= 6 && m <= 11) {

                 if (sexo == "MASCULINO") {
                     if (valor < 130) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 130 && valor <= 823) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 823) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 325) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 325 && valor <= 647) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 647) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin 183 - 365 dias


             // de 1-3 años
             if (a <= 3 && a >= 1) {
                 if (sexo == "MASCULINO") {
                     if (valor < 413) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 413 && valor <= 1112) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1112) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 451) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 451 && valor <= 1202) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1202) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 1-3 años

             // de 4-6 años

             //Edad de 4-6 años
             if (a <= 6 && a >= 4) {
                 if (sexo == "MASCULINO") {
                     if (valor < 468) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 468 && valor <= 1328) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1328) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 560) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 560 && valor <= 1319) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1319) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 4-6 años

             // de 7 - 9 años

             if (a <= 9 && a >= 7) {
                 if (sexo == "MASCULINO") {
                     if (valor <582) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 582 && valor <= 1441) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1441) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 485) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 485 && valor <= 1473) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1473) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 7 - 9 

             // de 10 - 12 

             if (a >= 10 && a <= 12) {
                 if (sexo == "MASCULINO") {
                     if (valor < 685) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 685 && valor <= 1620) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1620) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 586) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 586 && valor <= 1609) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1609) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 10-12

             // de 13 - 15 años
             //Edad de 13-15 años
             if (a >= 13 && a <= 15) {
                 if (sexo == "MASCULINO") {
                     if (valor < 590) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 590 && valor <= 1600) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1600) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 749) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 749 && valor <= 1640) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1640) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 13-15 años 

             //Edad de 16-18 años
             if (a >= 16 && a <=100) {
                 if (sexo == "MASCULINO") {
                     if (valor < 522) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 522 && valor <= 1703) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1703) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 804) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 804 && valor <= 1817) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 1817) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
         }        
    </script>

  
     <script language="JavaScript" type="text/jscript">
         function calcularIGM(valor) {

             var edadcompleta = document.getElementById('<%= txtEdadCaptura.ClientID %>');
             var sexo = document.getElementById('txt_sexoVisor');
             var texto = document.getElementById('<%= txtIGM2.ClientID %>');

             //alert(edadcompleta.value);
             var edad = edadcompleta.value.split(" ");
             var a = 0;
             var m = 0;
             var d = 0;

             //Edad mas grande 
             //if (edad[0] != "0a") {

             if (edad[0].length == 2) {
                 a = edad[0].substr(0, 1);
             }
             if (edad[0].length == 3) {
                 a = edad[0].substr(0, 2);
             }
             if (edad[1].length == 2) {
                 m = edad[1].substr(0, 1);
             }
             if (edad[1].length == 3) {
                 m = edad[1].substr(0, 2);
             }
             if (edad[2].length == 2) {
                 d = edad[2].substr(0, 1);
             }
             if (edad[2].length == 3) {
                 d = edad[2].substr(0, 1);
             }
             //alert(a + "- "  + m + "- " +  d );
             // de 1 -30 dias
             if (a == 0 && m == 0 && d >= 1 && d <= 30) {

                 if (sexo == "MASCULINO") {
                     if (valor < 0) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 0 && valor <=65) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 65) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 1) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 1 && valor <= 57) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 57) {
                         texto.value = 'ALTOS';
                     }
                 }

             }

             // fin de 1 - 30 dias

             // de 31 - 182

             if (a == 0 && m >= 1 && m <= 6) {

                 if (sexo == "MASCULINO") {
                     if (valor < 31) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 31 && valor <=182) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 182) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 0) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 0 && valor <= 127) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 127) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 31-182

             // de 183-365 dias


             if (a == 0 && m >= 6 && m <= 11) {

                 if (sexo == "MASCULINO") {
                     if (valor < 15) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 15 && valor <= 117) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 117) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 0) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 0 && valor <= 130) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 130) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin 183 - 365 dias


             // de 1-3 años
             if (a <= 3 && a >= 1) {
                 if (sexo == "MASCULINO") {
                     if (valor < 30) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 30 && valor <= 146) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 146) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 35) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 35 && valor <= 184) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 184) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 1-3 años

             // de 4-6 años

             //Edad de 4-6 años
             if (a <= 6 && a >= 4) {
                 if (sexo == "MASCULINO") {
                     if (valor < 31) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 31 && valor <= 151) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 151) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 42) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 42 && valor <= 184) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 184) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 4-6 años

             // de 7 - 9 años

             if (a <= 9 && a >= 7) {
                 if (sexo == "MASCULINO") {
                     if (valor < 21) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 21 && valor <= 140) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 140) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 30) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 30 && valor <= 165) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 165) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 7 - 9 

             // de 10 - 12 

             if (a >= 10 && a <= 12) {
                 if (sexo == "MASCULINO") {
                     if (valor < 27) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 27 && valor <= 151) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 151) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 42) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 42 && valor <= 211) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 211) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 10-12

             // de 13 - 15 años
             //Edad de 13-15 años
             if (a >= 13 && a <= 15) {
                 if (sexo == "MASCULINO") {
                     if (valor < 26) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 26 && valor <= 184) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 184) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 34) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 34 && valor <= 225) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 225) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
             // fin de 13-15 años 

             //Edad de 16-18 años
             if (a >= 16 && a <= 100) {
                 if (sexo == "MASCULINO") {
                     if (valor < 28) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 28 && valor <= 179) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 179) {
                         texto.value = 'ALTOS';
                     }
                 } else {
                     if (valor < 45) {
                         texto.value = 'BAJOS';
                     }
                     if (valor >= 45 && valor <= 224) {
                         texto.value = 'NORMAL';
                     }
                     if (valor > 224) {
                         texto.value = 'ALTOS';
                     }
                 }
             }
         }        
    </script>

    <link rel="stylesheet" type="text/css" href="css/tab.css" />    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">            
        <br />
        &nbsp;<asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>    
    <div  id="tabcentro">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">   
   
    <ContentTemplate>    
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <cc1:tabcontainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
            CssClass="ajax__tab_yuitabview-theme" Height="540px" Width="1000px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Laboratorios" >
         <ContentTemplate>
            <div>

            <div id="FuncionLaboratorios">
             <asp:Label ID="Label60" runat="server" Text="Listado Fechas" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
                <asp:ListBox ID="lstFechasLaboratorio" runat="server" AutoPostBack="True" 
                    DataSourceID="DSLaboratorios" DataTextField="FechaCaptura" CssClass="mGrid"
                    DataValueField="idLaboratorio" 
                    onselectedindexchanged="lstFechasLaboratorio_SelectedIndexChanged" Height="300px"></asp:ListBox>
                <asp:SqlDataSource ID="DSLaboratorios" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    
                    
                    SelectCommand="SELECT idLaboratorio, CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura, Expediente FROM Resultados_ExamenesLaboratorios WHERE (Expediente = @exp) ORDER BY idLaboratorio DESC">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="exp" QueryStringField="exp" />
                    </SelectParameters>
                </asp:SqlDataSource>
                    <br />
                    <asp:ImageButton ID="ImageButton21" runat="server" ImageUrl="~/images/nuevo.gif" 
                    ToolTip="Agregar nuevo registro de Laboratorio" 
                    OnClientClick="if(!confirm('Esta seguro que desea agregar un registro de laboratorios?')){return false;};" 
                    onclick="btnAltaLaboratorio_Click" />
                &nbsp;&nbsp;&nbsp;
                    
                   
                &nbsp;&nbsp;&nbsp;
                <asp:ImageButton ID="ImageButton3" runat="server" 
                    ImageUrl="~/images/eliminarvacuna.png" ToolTip="Eliminar Laboratorio" 
                    OnClientClick="if(!confirm('Esta seguro que desea eliminar el registro de laboratorios de la fecha seleccionada?')){return false;};" 
                    onclick="btnBorrarLaboratorio_Click"/>
                    <br />
            </div>
             <div id="laboratoriofechacaptura" style="border: 1px solid #000000">
               <asp:Label ID="Label36" runat="server" Text="Fecha Captura" CssClass="labels" 
                        Width="130px"></asp:Label>
                   
                         
                         <br />

                 
              <asp:TextBox ID="txtFechaCaptura" runat="server" Width="110px"  AutoPostBack="True"
                         CssClass="textos" ontextchanged="txtFechaCaptura_TextChanged" 
                     Enabled="False" ></asp:TextBox>
                          <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaCaptura" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
            </cc1:MaskedEditExtender>  
            <br />
             <asp:Label ID="Label38" runat="server" Text="Edad Captura" CssClass="labels" 
                        Width="130px"></asp:Label>
                        <br />
              <asp:TextBox ID="txtEdadCaptura" runat="server" Width="110px" 
                        CssClass="textoslower" Enabled="False"  ></asp:TextBox>
             </div>

                <div id="biometriahematica">        
                    &nbsp;&nbsp;<asp:Label ID="Label20" runat="server" Text="Biometría Hematíca" CssClass="labels"></asp:Label>
                    <br /><br />
                    <div>
                        <asp:Label ID="Label21" runat="server" Text="Hemoglobina" CssClass="labels" 
                            Width="100px"></asp:Label>
                        <asp:TextBox ID="txthemoglobina1" runat="server" Width="50px" 
                            onkeyup="ponervalor(this.value)"  CssClass="textos"></asp:TextBox>
                        <asp:TextBox ID="txthemoglobina2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                        <br />
                        <asp:Label ID="Label28" runat="server" Text="Leucocitos" CssClass="labels" 
                            Width="100px"></asp:Label>
                        <asp:TextBox ID="txtleocusitos1" runat="server" Width="50px" 
                            onkeyup="ponervalor2(this.value)" CssClass="textos"></asp:TextBox>
                        <asp:TextBox ID="txtleocusitos2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                        <br />
                        <asp:Label ID="Label29" runat="server" Text="Eoscinofilos" CssClass="labels" 
                            Width="100px"></asp:Label>
                        <asp:TextBox ID="txtEoscinofilos1" runat="server" Width="50px" 
                            onkeyup="ponervalor3(this.value)" CssClass="textos" 
                            ></asp:TextBox>
                        <asp:TextBox ID="txtEoscinofilos2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                        <br />
                        <asp:Label ID="Label30" runat="server" Text="Neutros" CssClass="labels" 
                            Width="100px"></asp:Label>
                        <asp:TextBox ID="txtNeuros1" runat="server" Width="50px" 
                            onkeyup="ponervalor4(this.value)" CssClass="textos"></asp:TextBox>
                        <asp:TextBox ID="txtNeuros2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                    </div>
                    <div>
                        <asp:CheckBox ID="cbOtrasalteraciones" runat="server" Text="Otras alteraciones" 
                            AutoPostBack="True" oncheckedchanged="cbOtrasalteraciones_CheckedChanged" /><br />
                        <asp:TextBox ID="txtOtrasalteraciones" runat="server" TextMode="MultiLine" 
                            Height="70px" Width="240px" CssClass="textos"></asp:TextBox>
                    </div>
                </div>
                <div id="copros">
                    <asp:Label ID="Label22" runat="server" Text="Copros" CssClass="labels"></asp:Label>
                    <div>   
                        <asp:CheckBoxList ID="cblCopros" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="cblCopros_SelectedIndexChanged">
                            <asp:ListItem>No tiene</asp:ListItem>
                            <asp:ListItem>Ascaris</asp:ListItem>
                            <asp:ListItem>Tricocéfalos</asp:ListItem>
                            <asp:ListItem>Amibas </asp:ListItem>
                            <asp:ListItem>Guiardia</asp:ListItem>
                            <asp:ListItem>Uncinaria</asp:ListItem>
                            <asp:ListItem>Otro</asp:ListItem>                        
                        </asp:CheckBoxList>
                        <asp:TextBox ID="txtcomprootro" runat="server" TextMode="MultiLine" 
                            Height="60px" Width="120px" CssClass="textos"></asp:TextBox>
                    </div>            
                </div>
                <div id="ego">
                    <b><asp:Label ID="Label23" runat="server" Text="EGO"></asp:Label></b>
                    <div>   
                        <asp:CheckBoxList ID="cblEGO" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="cblEGO_SelectedIndexChanged">
                            <asp:ListItem>Normal</asp:ListItem>
                            <asp:ListItem>Infeccion</asp:ListItem>
                            <asp:ListItem>Eritrocituria</asp:ListItem>
                            <asp:ListItem>Albuminuria</asp:ListItem>
                            <asp:ListItem>Otro</asp:ListItem>                                            
                        </asp:CheckBoxList>
                        <asp:TextBox  ID="cbegotro" runat="server" TextMode="MultiLine" Height="70px" 
                            Width="120px" CssClass="textos"></asp:TextBox>
                    </div>
                </div>
                 <asp:UpdatePanel ID="UpdatePanel2" runat="server" >
                    <ContentTemplate>   </ContentTemplate></asp:UpdatePanel>
                <div id="citologia">
                    <asp:Label ID="Label24" runat="server" Text="Citología nasal" CssClass="labels" Width="130px"></asp:Label>
                    <asp:DropDownList ID="ddlCitologianasal" runat="server" Width="130px" CssClass="textos">
                        <asp:ListItem Value="1">De 0 a 20%</asp:ListItem>
                        <asp:ListItem Value="2">Más de 20%</asp:ListItem>
                    </asp:DropDownList>
                    <br />
                    
                
                     <asp:Label ID="Label25" runat="server" Text="IGE Sérica" CssClass="labels" 
                        Width="130px"></asp:Label>
                    <asp:TextBox ID="txtIGEserica1" runat="server" Width="50px" 
                        onkeyup="calcularIGE(this.value)" CssClass="textos"></asp:TextBox>
                    <asp:TextBox ID="txtIGEserica2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label26" runat="server" Text="IGA" CssClass="labels" 
                        Width="130px"></asp:Label>
                    <asp:TextBox ID="txtIGA" runat="server" Width="50px" 
                        onkeyup="calcularIGA(this.value)" CssClass="textos"></asp:TextBox>
                    <asp:TextBox ID="txtIGA1" runat="server" Width="100px" CssClass="textos" ></asp:TextBox>
                    <br />
                    <asp:Label ID="Label31" runat="server" Text="IGM" CssClass="labels" 
                        Width="130px"></asp:Label>
                    <asp:TextBox ID="txtIGM1" runat="server" Width="50px" 
                        onkeyup="calcularIGM(this.value)" CssClass="textos"></asp:TextBox>
                    <asp:TextBox ID="txtIGM2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label32" runat="server" Text="IGG" CssClass="labels" 
                        Width="130px"></asp:Label>
                    <asp:TextBox ID="txtIGG1" runat="server" Width="50px" 
                        onkeyup="calcularIGG(this.value)" CssClass="textos"></asp:TextBox>
                    <asp:TextBox ID="txtIGG2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                    <br />
                    <asp:Label ID="Label33" runat="server" Text="Subtipos" CssClass="labels" 
                        Width="130px"></asp:Label>
                    <asp:TextBox ID="txtSubtipos" runat="server" Width="50px" CssClass="textos"></asp:TextBox>
                     <br />
                    <asp:Label ID="Label34" runat="server" Text="Notas IGG" CssClass="labels" 
                        Width="130px"></asp:Label>
                       
                    <asp:TextBox ID="txtNotasIGG" runat="server" TextMode="MultiLine" Height="40px" Width="120px" CssClass="textos"></asp:TextBox>
                
                </div>
                
             
                <div id="reaacionesfebriles">
                    &nbsp;&nbsp;<asp:Label ID="Label27" runat="server" Text="Reacciones febriles" CssClass="labels"></asp:Label>
                    <asp:RadioButtonList ID="rblreaccionfebriles" runat="server" 
                        AutoPostBack="True" 
                        onselectedindexchanged="rblreaccionfebriles_SelectedIndexChanged">
                        <asp:ListItem Value="1">Negativa</asp:ListItem>
                        <asp:ListItem Value="2">Positiva</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:TextBox ID="txt_sintomas" runat="server" TextMode="MultiLine" 
                        Height="70px" Width="200px" CssClass="textos"></asp:TextBox>
                    <br />
                    <br />            
                </div>
                 <div id="vitaminad">
                      <asp:Label ID="lblvitaminad" runat="server" Text="Vitamina D" CssClass="labels" 
                            Width="100px"></asp:Label>
                        <asp:TextBox ID="txtVitaminaD" runat="server" Width="50px" 
                            onkeyup="ponervalorvitaminad(this.value)"  CssClass="textos"></asp:TextBox>
                        <asp:TextBox ID="txtVitaminaD2" runat="server" Width="100px" CssClass="textos"></asp:TextBox>
                        <br />
                     </div>
                <div id="otrosestudios1">
                    <asp:Label ID="Label64" runat="server" Text="Inmunocap" Font-Bold="True"></asp:Label>
                    <br />
                     <asp:CheckBox ID="cbphadiatop" runat="server" Text="PHADIATOP" /><br />
                     <asp:CheckBox ID="cbfx5" runat="server" Text="FX5" /><br />
                   
                    
                      <asp:TextBox ID="inmunotext" runat="server" TextMode="MultiLine" 
                        Height="32px" Width="320px" CssClass="textos"></asp:TextBox>
                        <br />
                      <br />
                    <asp:CheckBox ID="cbotrosstudiosexa" runat="server" Text="Otros Estudios" 
                        AutoPostBack="True" oncheckedchanged="cbotrosstudiosexa_CheckedChanged" /><br />
     

                    <asp:TextBox ID="txtotrosresultadosexa" runat="server" TextMode="MultiLine" 
                        Height="32px" Width="320px" CssClass="textos"></asp:TextBox>
                </div>
            </div>
            
     </ContentTemplate>
         
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Gabinete">
        <ContentTemplate>


        <div id="ResultadosLaboratorioListado">
             <asp:Label ID="Label63" runat="server" Text="Listado Fechas" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
                <asp:ListBox ID="lstFechasGabinete" runat="server" AutoPostBack="True" 
                    DataSourceID="DSGabinete" DataTextField="FechaCaptura" CssClass="mGrid"
                    DataValueField="idGabinete" 
                    onselectedindexchanged="lstFechasGabinete_SelectedIndexChanged" Height="300px"></asp:ListBox>
                <asp:SqlDataSource ID="DSGabinete" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    
                    
                    SelectCommand="SELECT idGabinete, CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura, Expediente FROM Resultados_Examenes WHERE (Expediente = @exp) ORDER BY idGabinete DESC">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="exp" QueryStringField="exp" />
                    </SelectParameters>
                </asp:SqlDataSource>
                    <br />
                    <asp:ImageButton ID="ImageButton4" runat="server" ImageUrl="~/images/nuevo.gif" 
                    ToolTip="Agregar nuevo registro de Gabinete" 
                    OnClientClick="if(!confirm('Esta seguro que desea agregar un registro de gabinete?')){return false;};" 
                    onclick="btnAltaGabinete_Click" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:ImageButton ID="ImageButton5" runat="server" 
                    ImageUrl="~/images/eliminarvacuna.png" ToolTip="Eliminar Gabinete" 
                    OnClientClick="if(!confirm('Esta seguro que desea eliminar el registro de Gabinete de la fecha seleccionada?')){return false;};" 
                    onclick="btnBorrarGabinete_Click"/>
                    <br />
            </div>


          <div id="examengabineteFechas" style="border: 1px solid #000000">
               <asp:Label ID="Label61" runat="server" Text="Fecha Captura" CssClass="labels" 
                        Width="130px"></asp:Label>
                   
                         
                         <br />

                 
              <asp:TextBox ID="txtFechaCapturaGabinete" runat="server" Width="110px"  AutoPostBack="True"
                         CssClass="textos"  
                     Enabled="False" ></asp:TextBox>
                          <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaCapturaGabinete" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
            </cc1:MaskedEditExtender>  
            <br />
             <asp:Label ID="Label62" runat="server" Text="Edad Captura" CssClass="labels" 
                        Width="130px"></asp:Label>
                        <br />
              <asp:TextBox ID="txtEdadCapturaGabinete" runat="server" Width="110px" 
                        CssClass="textoslower" Enabled="False"  ></asp:TextBox>
             </div>


            <div>
                <div id="lateralcuello">            
                    <asp:Label ID="Label1" runat="server" Text="Lateral de cuello"></asp:Label><br />
                    <asp:RadioButtonList ID="rbllateralcuello" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rbllateralcuello_IndexChanged">
                        <asp:ListItem Value="1">Normal</asp:ListItem>
                        <asp:ListItem Value="2">Adenoiditi</asp:ListItem>
                    </asp:RadioButtonList>
                    <asp:CheckBox ID="cbobstructiva" runat="server" Text="Obstructiva" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbnoobstructiva" runat="server" Text="No obstructiva" TextAlign="Right"/><br />
                </div>
                <div id="senosparanasales">            
                    <asp:Label ID="Label2" runat="server" Text="TAC-Senos paranasales"></asp:Label><br />
                    <asp:CheckBoxList ID="cbl_senosparan" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbl_senosparan_SelectedIndexChanged">
                        <asp:ListItem>No tiene</asp:ListItem>
                        <asp:ListItem>Cmto. de cornetes</asp:ListItem>
                        <asp:ListItem>Senos velados</asp:ListItem>
                        <asp:ListItem>Quiste</asp:ListItem>
                        <asp:ListItem>Pólipos</asp:ListItem>
                        <asp:ListItem>Desviasion septal</asp:ListItem>
                        <asp:ListItem>Otros</asp:ListItem>
                    </asp:CheckBoxList>        
                    <%--<asp:CheckBox ID="cbsenosnotiene" runat="server" Text="No tiene" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenoscmto" runat="server" Text="Cmto. de cornetes" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenosvelados" runat="server" Text="Senos velados" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenosquistes" runat="server" Text="Quiste" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenospolpos" runat="server" Text="Pólipos" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenosdesvisionseptal" runat="server" Text="Desviasion septal" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbsenosotros" runat="server" Text="Otros" TextAlign="Right"/><br />--%>
                    <asp:TextBox ID="txt_otrossenospara" runat="server" TextMode="MultiLine" Height="50px" Width="120px" CssClass="textos"></asp:TextBox>
                </div>
                <div id="toraxresult">            
                    <asp:Label ID="Label3" runat="server" Text="Torax"></asp:Label><br />
                    <asp:CheckBoxList ID="cbl_torax" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="cbl_torax_SelectedIndexChanged">
                        <asp:ListItem>Normal</asp:ListItem>
                        <asp:ListItem>Sobredistencion</asp:ListItem>
                        <asp:ListItem>Bronquitis</asp:ListItem>
                        <asp:ListItem>Neumonía</asp:ListItem>
                        <asp:ListItem>Cuerpo extraño</asp:ListItem>
                        <asp:ListItem>Derrame</asp:ListItem>
                        <asp:ListItem>Atelectasia</asp:ListItem>
                        <asp:ListItem>Cardiomegalia</asp:ListItem>
                        <asp:ListItem>Abm. art. pulmonar</asp:ListItem>
                    </asp:CheckBoxList>
                    <%--<asp:CheckBox ID="cbtoraxnoral" runat="server" Text="Normal" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxsobre" runat="server" Text="Sobredistencion" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxbron" runat="server" Text="Bronquites" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxneumonia" runat="server" Text="Neumonía" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxcuerpo" runat="server" Text="Cuerpo extraño" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxderrame" runat="server" Text="Derrame" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxacte" runat="server" Text="Atelectasia" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxcardio" runat="server" Text="Cardiomegalia" TextAlign="Right"/><br />
                    <asp:CheckBox ID="cbtoraxabm" runat="server" Text="Abm. art. pulmonar" TextAlign="Right"/><br />--%>
                </div>
                <div id="otrosestudios">
                    <asp:CheckBox ID="cbgabineteotros" runat="server" Text="Otros estudios" TextAlign="Right"  AutoPostBack="True" oncheckedchanged="cbgabineteotros_CheckedChanged"/><br />
                    <asp:TextBox ID="txtgabineteotros" runat="server" TextMode="MultiLine" Height="100px" Width="400px" CssClass="textos"></asp:TextBox>
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="Pruebas de funcionamiento pulmonar">
        <ContentTemplate>
            <div>
            <div id="FuncionLaboratoriosPulmonar">
             <asp:Label ID="Label48" runat="server" Text="Listado Fechas" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
                <asp:ListBox ID="lstFechas" runat="server" AutoPostBack="True" 
                    DataSourceID="DSFuncionPulmonarFechas" DataTextField="FechaCaptura" CssClass="mGrid"
                    DataValueField="idFuncionPulmonar" 
                    onselectedindexchanged="lstFechas_SelectedIndexChanged" Height="300px"></asp:ListBox>
                <asp:SqlDataSource ID="DSFuncionPulmonarFechas" runat="server" 
                    ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                    
                    
                    SelectCommand="SELECT idFuncionPulmonar, CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura, Expediente FROM ResultadosPruebasFuncionPulmonar WHERE (Expediente = @exp) ORDER BY idFuncionPulmonar DESC">
                    <SelectParameters>
                        <asp:QueryStringParameter Name="exp" QueryStringField="exp" />
                    </SelectParameters>
                </asp:SqlDataSource>
                    <br />
                    <asp:ImageButton ID="btnAlta" runat="server" ImageUrl="~/images/nuevo.gif" 
                    ToolTip="Agregar nuevo registro de Función Pulmonar" 
                    OnClientClick="if(!confirm('Esta seguro que desea agregar un registro en función pulmonar?')){return false;};" 
                    onclick="btnAlta_Click" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:ImageButton ID="btnBorrar" runat="server" 
                    ImageUrl="~/images/eliminarvacuna.png" ToolTip="Eliminar función pulmonar" 
                    OnClientClick="if(!confirm('Esta seguro que desea eliminar el registro de función pulmonar de la fecha seleccionada?')){return false;};" 
                    onclick="btnBorrar_Click"/>
                    <br />
            </div>

            <div id="examengabineteFechas" style="border: 1px solid #000000">
             <asp:Label ID="Label53" runat="server" Text="Fecha Captura" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
             <asp:TextBox ID="txtfecha" runat="server" CssClass="textosvisor" Width="120px" 
                    Enabled="False"></asp:TextBox>
                    <br />
                     <asp:Label ID="Label59" runat="server" Text="Edad en Captura" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
                    <asp:TextBox ID="txtEdadCapturaFuncion" runat="server" 
                    CssClass="textosvisor" Width="120px" 
                    Enabled="False"></asp:TextBox>
                    <br />
            </div>

                <div id="oximetria">
                    <asp:Label ID="Label4" runat="server" Text="Oximetría" Font-Bold="True" Font-Strikeout="False"  Font-Underline="True"></asp:Label><br />
                    <br />
                    <asp:Label ID="Label6" runat="server" Text="Saturación O2" Width="120px"></asp:Label>
                    <asp:TextBox ID="txt_saturaciono2" runat="server" CssClass="textosvisor" Width="120px"></asp:TextBox><br />
                    <asp:Label ID="Label8" runat="server" Text="Saturación Co" Width="120px"></asp:Label>
                    <asp:TextBox ID="txt_saturacionoCo" runat="server" CssClass="textosvisor" Width="120px"></asp:TextBox>            
                    <br />
                    <asp:Label ID="Label35" runat="server" Text="FENO" Width="120px"></asp:Label>
                    <asp:TextBox ID="txtfeno" runat="server" CssClass="textosvisor" Width="120px"></asp:TextBox>     
                      <br />
                        <br />
                          <br />
                        <asp:Label ID="Label58" runat="server" Text="Resultados" Font-Strikeout="False" Font-Bold="True" Font-Underline="True"></asp:Label><br />  
                        <br /> 
                    <asp:RadioButtonList ID="RBResultado" runat="server" AutoPostBack="True" 
                        onselectedindexchanged="RBResultado_SelectedIndexChanged">
                        <asp:ListItem Selected="True" Value="1">Normal</asp:ListItem>
                        <asp:ListItem Value="2">Anormal</asp:ListItem>
                    </asp:RadioButtonList><br />
                    <asp:CheckBox ID="chkobstruccion" runat="server" Text="Obstrucción" 
                        Enabled="False" />  <br />
                    <asp:CheckBox ID="chkRestriccion" runat="server" Text="Restricción" 
                        Enabled="False" />      
                </div>
                <div id="espirometria">
                    <asp:Label ID="Label5" runat="server" Text="Espirometría" Font-Strikeout="False" Font-Underline="True" Font-Bold="True"></asp:Label><br /><br />
                    <div id="pre">
                      <asp:Label ID="Label7" runat="server" Text="Pre" Font-Bold="True" ></asp:Label><br />
                    <table>
                    <tr>
                    <td>  <asp:Label ID="Label10" runat="server" Text="FVC" Width="50px"></asp:Label></td>
                    <td>  <asp:TextBox ID="txtFVC" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label37" runat="server" Text="lts." Width="50px"></asp:Label></td>
                      <td>  <asp:TextBox ID="txtFVCp" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label43" runat="server" Text="%" Width="50px"></asp:Label></td>
                    </tr>
                      <tr>
                    <td>  <asp:Label ID="Label11" runat="server" Text="FVE1" Width="50px"></asp:Label></td>
                    <td>  <asp:TextBox ID="txtFVE1" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label39" runat="server" Text="lts." Width="50px"></asp:Label></td>
                    <td>  <asp:TextBox ID="txtFVE1p" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label44" runat="server" Text="%" Width="50px"></asp:Label></td>
                    </tr>
                      <tr>
                    <td> <asp:Label ID="Label14" runat="server" Text="FV3" Width="50px"></asp:Label></td>
                    <td> <asp:TextBox ID="txtFV3" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td><asp:Label ID="Label40" runat="server" Text="lts." Width="50px"></asp:Label></td>
                    <td> <asp:TextBox ID="txtFV3p" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td><asp:Label ID="Label45" runat="server" Text="%" Width="50px"></asp:Label></td>
                    </tr>
                      <tr>
                    <td>  <asp:Label ID="Label15" runat="server" Text="FEF 50%" Width="70px"></asp:Label></td>
                    <td> <asp:TextBox ID="txtFEF" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label41" runat="server" Text="lts." Width="50px"></asp:Label></td>
                     <td> <asp:TextBox ID="txtFEFp" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label46" runat="server" Text="%" Width="50px"></asp:Label></td>
                    </tr>
                      <tr>
                    <td>  <asp:Label ID="Label16" runat="server" Text="FV1/FVC" Width="70px"></asp:Label></td>
                    <td>     <asp:TextBox ID="txtpreFV1FVC" runat="server" CssClass="textosvisor" 
                            Width="50px"></asp:TextBox></td>
                    <td> <asp:Label ID="Label42" runat="server" Text="%" Width="50px"></asp:Label></td>
                    <td>    &nbsp;</td>
                    <td> &nbsp;</td>
                    </tr>
                    </table>

                      
                      
                    </div>
                    <div id="post">
                    <br />
                        <asp:Label ID="Label9" runat="server" Text="Post" Font-Bold="True"></asp:Label><br />


                        <table>
                        <tr>
                        <td>  <asp:Label ID="Label17" runat="server" Text="FVC" Width="70px"></asp:Label></td>
                         <td> <asp:TextBox ID="txtposFVC" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                       
                         <td> <asp:Label ID="Label47" runat="server" Text="lts." Width="50px"></asp:Label></td>
                        <td><asp:TextBox ID="txtposFVCp" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                        <td> <asp:Label ID="Label57" runat="server" Text="%" Width="50px"></asp:Label></td>
                        </tr>

                          <tr>
                      
                         <td><asp:Label ID="Label13" runat="server" Text="FVE1" Width="70px"></asp:Label></td>
                         <td>  <asp:TextBox ID="txtposFVE1" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                       
                        <td> <asp:Label ID="Label49" runat="server" Text="lts." Width="50px"></asp:Label></td>
                        <td><asp:TextBox ID="txtposFVE1p" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                        <td> <asp:Label ID="Label56" runat="server" Text="%" Width="50px"></asp:Label></td>
                        </tr>


                          <tr>
                        <td><asp:Label ID="Label12" runat="server" Text="FVE3" Width="70px"></asp:Label></td>
                        <td>    <asp:TextBox ID="txtposFV3" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                         <td> <asp:Label ID="Label50" runat="server" Text="lts." Width="50px"></asp:Label></td>
                        <td><asp:TextBox ID="txtposFV3p" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                        <td> <asp:Label ID="Label55" runat="server" Text="%" Width="50px"></asp:Label></td>
                        </tr>


                          <tr>
                        <td> <asp:Label ID="Label18" runat="server" Text="FEF 50%" Width="70px"></asp:Label></td>
                        <td>  <asp:TextBox ID="txtposFEF" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                        <td> <asp:Label ID="Label51" runat="server" Text="lts." Width="50px"></asp:Label></td>
                        <td><asp:TextBox ID="txtposFEFp" runat="server" CssClass="textosvisor" Width="50px"></asp:TextBox></td>
                        <td> <asp:Label ID="Label54" runat="server" Text="%" Width="50px"></asp:Label></td>
                        </tr>


                          <tr>
                        <td>  <asp:Label ID="Label19" runat="server" Text="FV1/FVC" Width="70px"></asp:Label></td>
                        <td> <asp:TextBox ID="txtposFV1FVC" runat="server" CssClass="textosvisor" 
                            Width="50px"></asp:TextBox></td>
                         <td> <asp:Label ID="Label52" runat="server" Text="%" Width="50px"></asp:Label></td>
                        <td>&nbsp;</td>
                        <td> &nbsp;</td>
                        </tr>
                        </table>

                    
                       
                    </div>
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
    </cc1:tabcontainer>
   

 
    </ContentTemplate>
    </asp:UpdatePanel>
    </div>    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>

