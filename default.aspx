<%@ Page Language="C#" AutoEventWireup="true" CodeFile="default.aspx.cs" Inherits="_default" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head>
<title>Bienvenido al Sistema Clinica de Alergia Web</title>
    <meta http-equiv="Content-Type" content="text/html; charset=windows-1252" />
    <link rel="stylesheet" type="text/css" href="css/style.css" />
    <script language="JavaScript" type="text/jscript">
        //self.moveTo(0, 0)
        //self.resizeTo(screen.availWidth, screen.availHeight)
    </script>
    <script type="text/javascript">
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
    </script>
    <script language="JavaScript" type="text/jscript">
        function limpiar_textbox(txt) {
            var valor=txt.value;
            if (valor == "Nombre de Usuario") {
                txt.value = "";
            }
            if (valor == "Contraseña") {
                txt.type = "password";
                txt.value = "";
            }
        }
        function rellenar_textbox(txt1) {
            var valor1=txt1.value;
            if (txt1.value == "") {
                txt1.value = "Nombre de Usuario";
            }
        }
        function rellenar_textboxpas(txt1) {
            var valor1 = txt1.value;
            if (txt1.value == "") {
                txt1.type = "";
                txt1.value = "Contraseña";
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="centrocontenedor">              
            <div id="imagen">
                <img alt="" src="images/logoclinica.png" style="height: 338px; width: 416px"/>
            </div>            
            <div id="datos">
                <h1>Dr. Sergio Carvajal Abdalá</h1>
             
            </div>
            <div id="login">                
                <asp:TextBox ID="tbUsuario" runat="server" Width="200px" CssClass="textos" placeholder="Nombre de Usuario" Text=""/>                                                
                <asp:TextBox ID="tbClave" runat="server" Width="150px" CssClass="textos" type="password" placeholder="Contraseña" Text="" />
                <asp:Button ID="btn_ingresar" runat="server" Text="Iniciar sesión" Height="30px" CssClass="boton" onclick="btn_ingresar_Click" />                
                <br />                                
                <asp:CheckBox ID="cbox_recordardatos" runat="server" Text="Recuerda mis datos" />
                                
            </div>
            <div align="center">
            <asp:Label ID="lb_error" runat="server" ForeColor="Red"></asp:Label>
            </div>             
            <div id="piepagina">
                <p>Derechos Reservados (c) 2027 Sistema Clinica 3  ALEVER.</p>
            </div>                
        </div>
    </form>
</body>
</html>
