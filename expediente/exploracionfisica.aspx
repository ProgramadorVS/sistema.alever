<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="exploracionfisica.aspx.cs" Inherits="exploracionfisica" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>          
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager> 
    <div  id="tabcentro">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>    
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <div>
        <div id="explo">
            Exploración física
            <div>
                Peso&nbsp;&nbsp;
                Talla&nbsp;
                T.arterial&nbsp;
                Temp.
            </div>
            <div>
                <asp:TextBox ID="txt_peso" runat="server" Width="40px" CssClass="textos"></asp:TextBox>
                <asp:TextBox ID="txt_talla" runat="server" Width="40px" CssClass="textos"></asp:TextBox>
                <asp:TextBox ID="txt_tarterial" runat="server" Width="35px" CssClass="textos"></asp:TextBox>/
                <asp:TextBox ID="txt_tarterial2" runat="server" Width="35px" CssClass="textos"></asp:TextBox>
                <asp:TextBox ID="txt_temp" runat="server" Width="30px" CssClass="textos"></asp:TextBox>
            </div>
        </div>
        <div id="estigmas">
            Estimas alérgicos
            <br />
            <asp:CheckBox ID="cb_ninguno" runat="server" Text="Ninguno" AutoPostBack="True" oncheckedchanged="cb_ninguno_CheckedChanged" />    
            <br />
            <asp:CheckBox ID="cb_ojeras" runat="server" Text="Ojeras" Width="160px" AutoPostBack="True" oncheckedchanged="cb_ojeras_CheckedChanged" />    
            <asp:CheckBox ID="cb_ldenimorgan" runat="server" Text="L. Deni Morgan" AutoPostBack="True" oncheckedchanged="cb_ldenimorgan_CheckedChanged" />    
            <br />
            <asp:CheckBox ID="cb_lengeogarfica" runat="server" Text="Len. geográfica"  Width="160px" AutoPostBack="True" oncheckedchanged="cb_lengeogarfica_CheckedChanged" />    
            <asp:CheckBox ID="cb_fasiaadenoidea" runat="server" Text="Fasia Adenoidea" AutoPostBack="True" oncheckedchanged="cb_fasiaadenoidea_CheckedChanged" />    
            <br />
        </div>
    </div>
    <br />
    <br />
    <br />
    <br />
    <br />
      
    <div>
    <cc1:tabcontainer ID="TabContainer1" runat="server" ActiveTabIndex="0" CssClass="ajax__tab_yuitabview-theme" Height="370px" Width="1000px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Nariz / Boca / Oídos / Ojos">
        <ContentTemplate>
            <div>
                <table style="width: 100%;">    
                    <tr>
                        <td>            
                            Mucosa
                            <br />
                            <asp:CheckBox ID="cb_Mnormal" runat="server" Text="Normal" AutoPostBack="True" 
                                oncheckedchanged="cb_Mnormal_CheckedChanged" />
                            <br />
                            <asp:CheckBox ID="cb_Mpalida" runat="server" Text="Palida" AutoPostBack="True" 
                                oncheckedchanged="cb_Mpalida_CheckedChanged" />    
                            <br />
                            <asp:CheckBox ID="cb_Mhiperemica" runat="server" Text="Hiperemica" 
                                AutoPostBack="True" oncheckedchanged="cb_Mhiperemica_CheckedChanged" />    
                            <br />
                        </td>
                        <td>
                            Secreción
                            <br />
                            <asp:CheckBox ID="cb_Sno_tiene" runat="server" Text="No tiene" 
                                AutoPostBack="True" oncheckedchanged="cb_Sno_tiene_CheckedChanged" />
                            <br />
                            <asp:CheckBox ID="cb_Spurulenta" runat="server" Text="Perulenta" 
                                AutoPostBack="True" oncheckedchanged="cb_Spurulenta_CheckedChanged" />    
                            <br />
                            <asp:CheckBox ID="cb_Smucosa" runat="server" Text="Mucosa" AutoPostBack="True" 
                                oncheckedchanged="cb_Smucosa_CheckedChanged" />    
                            <br />
                            <asp:CheckBox ID="cb_Shialina" runat="server" Text="Hailina" 
                                AutoPostBack="True" oncheckedchanged="cb_Shialina_CheckedChanged" />    
                            <br />
                        </td>
                        <td>
                            Cornetes
                            <br />
                            <asp:CheckBox ID="cb_Cnormales" runat="server" Text="Normales" 
                                AutoPostBack="True" oncheckedchanged="cb_Cnormales_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Cobstructivos" runat="server" Text="Obstructivos" 
                                AutoPostBack="True" oncheckedchanged="cb_Cobstructivos_CheckedChanged"/>    
                            <br />
                            <asp:CheckBox ID="cb_Chipertroficos" runat="server" Text="Hipertroficos" 
                                AutoPostBack="True" oncheckedchanged="cb_Chipertroficos_CheckedChanged"/>    
                            <br />  
                        </td>
                        <td>
                            Boca
                            <br />
                            <asp:CheckBox ID="cb_Bnormal" runat="server" Text="Normal" AutoPostBack="True" oncheckedchanged="cb_Bnormal_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Bcaries_dentales" runat="server" Text="Caries dentales" AutoPostBack="True" oncheckedchanged="cb_Bcaries_dentales_CheckedChanged"/>    
                            <br />
                            <asp:CheckBox ID="cb_Bdescarga_retronasal" runat="server" Text="Descarga retronasal" AutoPostBack="True" oncheckedchanged="cb_Bdescarga_retronasal_CheckedChanged"/>    
                            <br />
                        </td>
                        <td>
                            Amigdalas<br />
                            <asp:RadioButtonList ID="rbl_amigadalas" runat="server" AutoPostBack="True" 
                                onselectedindexchanged="rbl_amigadalas_SelectedIndexChanged">
                                <asp:ListItem>Normales</asp:ListItem>
                                <asp:ListItem>No tiene</asp:ListItem>
                                <asp:ListItem>Hipertróficas</asp:ListItem>
                            </asp:RadioButtonList>
                            <br />
                            <asp:DropDownList ID="ddl_Agrado_de_hipertrofia" runat="server" CssClass="textos">
                                <asp:ListItem Value="1">NO</asp:ListItem>
                                <asp:ListItem Value="2">Grado 1</asp:ListItem>
                                <asp:ListItem Value="3">Grado 2</asp:ListItem>
                                <asp:ListItem Value="4">Grado 3</asp:ListItem>
                            </asp:DropDownList>
                            <br />

                        </td>
                    </tr>
                    <tr>
                        <td>            
                            Oido Derecho
                            <br />
                            <asp:CheckBox ID="cb_Dnormal" runat="server" Text="Normal" 
                            AutoPostBack="True" oncheckedchanged="cb_Dnormal_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Dotitis_serosa" runat="server" Text="Otitis Serosa" 
                            AutoPostBack="True" oncheckedchanged="cb_Dotitis_serosa_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Dpurulenta" runat="server" Text="Purulenta" 
                            AutoPostBack="True" oncheckedchanged="cb_Dpurulenta_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Dexterna" runat="server" Text="Externa" 
                            AutoPostBack="True" oncheckedchanged="cb_Dexterna_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Dperforacion" runat="server" Text="Perforaciones" 
                            AutoPostBack="True" oncheckedchanged="cb_Dperforacion_CheckedChanged"/>
                            <br />            
                        </td>
                        <td>
                            Oido Izquierdo
                            <br />
                            <asp:CheckBox ID="cb_Inormal" runat="server" Text="Normal" AutoPostBack="True" oncheckedchanged="cb_Inormal_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Iotitis_serosa" runat="server" Text="Otitis Serosa" AutoPostBack="True" oncheckedchanged="cb_Iotitis_serosa_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Ipurulenta" runat="server" Text="Purulenta" AutoPostBack="True" oncheckedchanged="cb_Ipurulenta_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Iexterna" runat="server" Text="Externa" AutoPostBack="True" oncheckedchanged="cb_Iexterna_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Iperforacion" runat="server" Text="Perforaciones" AutoPostBack="True" oncheckedchanged="cb_Iperforacion_CheckedChanged"/>
                            <br />
                        </td>
                        <td>
                            Ambos
                            <br />
                            <asp:CheckBox ID="cb_Anormal" runat="server" Text="Normal" AutoPostBack="True" oncheckedchanged="cb_Anormal_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Aotitis_serosa" runat="server" Text="Otitis Serosa" AutoPostBack="True" oncheckedchanged="cb_Aotitis_serosa_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Apurulenta" runat="server" Text="Purulenta" AutoPostBack="True" oncheckedchanged="cb_Apurulenta_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Aexterna" runat="server" Text="Externa" AutoPostBack="True" oncheckedchanged="cb_Aexterna_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Aperforacion" runat="server" Text="Perforaciones" AutoPostBack="True" oncheckedchanged="cb_Aperforacion_CheckedChanged"/>
                            <br />
                        </td>
                        <td>
                            Ojos Conjuntivitis
                            <br />
                            <asp:CheckBox ID="cb_Cnormal" runat="server" Text="Normal" AutoPostBack="True" oncheckedchanged="cb_Cnormal_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Cgranulosas" runat="server" Text="Granulosas" AutoPostBack="True" oncheckedchanged="cb_Cgranulosas_CheckedChanged"/>
                            <br />
                            <asp:CheckBox ID="cb_Cotros" runat="server" Text="Otras" AutoPostBack="True" oncheckedchanged="cb_Cotros_CheckedChanged"/>
                            <br />
                            <asp:TextBox ID="txt_Cotros1" runat="server" CssClass="textos"></asp:TextBox>
                            <br />
                        </td>
                        <td>
                            Otros<br />
                            <asp:CheckBox ID="cb_Eotros" runat="server" Text="Otras" AutoPostBack="True" oncheckedchanged="cb_Eotros_CheckedChanged"/>
                            <br />
                            <asp:TextBox ID="txt_Eotros1" runat="server" TextMode="MultiLine" Height="50px" CssClass="textos"></asp:TextBox>
                            <br />

                        </td>
                    </tr>

                    </table>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Cuello / Torax / Abdómen / Genitales / Extremidades">
        <ContentTemplate>
            <div ><!--Incicia GENERALES-->
                <div id="cuello">
                    <asp:Label ID="Label1" runat="server" Text="Cuello"></asp:Label><br/>
                    <asp:CheckBox ID="cb_Cunormal" Text="Normal" runat="server"  AutoPostBack="True" oncheckedchanged="cb_Cunormal_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Cuadenopatias" Text="Adenomegalias" runat="server" AutoPostBack="True" oncheckedchanged="cb_Cuadenopatias_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Cuotros" Text="Otros" runat="server" AutoPostBack="True" oncheckedchanged="cb_Cuotros_CheckedChanged"/><br/>
                    <asp:TextBox ID="txt_Cuotros1" runat="server" Height="50px" TextMode="MultiLine" Width="150px" CssClass="textos" ></asp:TextBox>         
                </div>
                <div id="torax">
                    <asp:Label ID="Label2" runat="server" Text="Torax" ></asp:Label>
                    <div id="forma">
                        <asp:Label ID="Label3" runat="server" Text="Forma"></asp:Label>
                        <asp:RadioButtonList ID="rbl_forma" runat="server" >
                            <asp:ListItem>Normal</asp:ListItem>
                            <asp:ListItem>Quilla</asp:ListItem>
                            <asp:ListItem>Escabado</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>                   
                    <div id="auscultacion">
                        <asp:Label ID="Label4" runat="server" Text="Auscultacion"></asp:Label><br/>
                        <asp:CheckBox ID="cb_Asibilancias" Text="Sibilancias" runat="server" /><br/>
                        <asp:CheckBox ID="cb_Arudeza" Text="Rudeza" runat="server" /><br/><br/>
                        <asp:Label ID="Label5" runat="server" Text="Estertores"></asp:Label><br/>
                        <asp:CheckBox ID="cb_Abroncoarbeolarios" Text="Broncoalveolares" Width="250px" runat="server" /><br/>
                        <asp:CheckBox ID="cb_Agruesos" Text="Gruesos" runat="server" /><br/>
                    </div>
                    <div id="percusion">
                        <asp:Label ID="Label6" runat="server" Text="Percusión"></asp:Label><br/>
                        <asp:RadioButtonList ID="rbl_percusion" runat="server" Width="250px">
                            <asp:ListItem>Normales</asp:ListItem>
                            <asp:ListItem>Matidez</asp:ListItem>
                            <asp:ListItem>Timpanisimo</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div id="areacardiaca">
                        <asp:Label ID="Label7" runat="server" Text="Area Cardiaca"></asp:Label><br/>
                        <asp:RadioButtonList ID="rbl_area_cardiaca" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rbl_area_cardiaca_SelectedIndexChanged" >
                            <asp:ListItem>Normal</asp:ListItem>
                            <asp:ListItem>Anormal</asp:ListItem>                    
                        </asp:RadioButtonList>
                        <asp:TextBox ID="txt_Arrazon_anormal" CssClass="textos" runat="server" Height="50px" TextMode="MultiLine" Width="150px"></asp:TextBox>
                    </div>
                        
                </div>
                <div id="silverman">
                        <asp:Label ID="lbsilverman" runat="server" Text="Silverman"></asp:Label>
                        <div>
                            <asp:DropDownList ID="ddlsilverman" runat="server" Width="100px" CssClass="textos">
                                <asp:ListItem Value="1">CERO (0)</asp:ListItem>
                                <asp:ListItem Value="2">De 1 a 2</asp:ListItem>
                                <asp:ListItem Value="3">De 2 a 3</asp:ListItem>
                                <asp:ListItem Value="4">De 4 a 5</asp:ListItem>
                                <asp:ListItem Value="5">De 5 a 6</asp:ListItem>
                                <asp:ListItem Value="6">Más de 6</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div> 
                <div id="abdomenexplo">
                    <asp:Label ID="Label8" runat="server" Text="Abdómen"></asp:Label><br/>
                    <asp:RadioButtonList ID="rblabdmen" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblabdmen_SelectedIndexChanged" >
                        <asp:ListItem>Normales</asp:ListItem>
                        <asp:ListItem>Anormal</asp:ListItem>                    
                    </asp:RadioButtonList>
                    <asp:CheckBox ID="cb_Abmegalias" runat="server" Text="Megalias" Width="100px" AutoPostBack="True" oncheckedchanged="cb_Abmegalias_CheckedChanged"/>
                    <asp:TextBox ID="txt_Abmegalias1" runat="server" CssClass="textos" Width="150px"></asp:TextBox><br/>
                    <asp:CheckBox ID="cb_Abdolor" runat="server" Text="Dolor" Width="100px" AutoPostBack="True" oncheckedchanged="cb_Abdolor_CheckedChanged"/>
                    <asp:TextBox ID="txt_Abdolor1" runat="server" CssClass="textos" Width="150px"></asp:TextBox><br/>
                    <asp:CheckBox ID="cb_Abperistalsis" runat="server" Text="Peristalsis" Width="100px" AutoPostBack="True" oncheckedchanged="cb_Abperistalsis_CheckedChanged"/>
                    <asp:TextBox ID="txt_Abperistalsis1" runat="server" CssClass="textos" Width="150px"></asp:TextBox><br/>
                </div>
                <div id="genitales">
                    <asp:Label ID="Label9" runat="server" Text="Genitales"></asp:Label><br/>
                    <asp:RadioButtonList ID="rblgenitales" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblgenitales_SelectedIndexChanged" >
                        <asp:ListItem>Normales</asp:ListItem>
                        <asp:ListItem>Anormal</asp:ListItem>                    
                    </asp:RadioButtonList>            
                    <asp:TextBox ID="txt_Ganormales1" CssClass="textos" runat="server" Width="150px" TextMode="MultiLine" Height="50px"></asp:TextBox><br/>
                </div>
                <div id="extremidades">
                    <asp:Label ID="Label10" runat="server" Text="Extremidades"></asp:Label><br/>
                    <asp:RadioButtonList ID="rblextremidades" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblextremidades_SelectedIndexChanged" >
                        <asp:ListItem>Normales</asp:ListItem>
                        <asp:ListItem>Anormal</asp:ListItem>                    
                    </asp:RadioButtonList>            
                    <asp:TextBox ID="txt_Eanormales1" CssClass="textos" runat="server" Width="150px" Height="50px" TextMode="MultiLine"></asp:TextBox><br/>
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="Piel">
        <ContentTemplate>
            <div ><!--Incicia GENERALES-->
                <div id="pielexplo">
                    <asp:Label ID="Label11" runat="server" Text="Piel"></asp:Label><br/>
                    <asp:CheckBox ID="cb_Pinormal" runat="server" Text="Normal" AutoPostBack="True" oncheckedchanged="cb_Pinormal_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Pieczema" runat="server" Text="Eczema" AutoPostBack="True" oncheckedchanged="cb_Pieczema_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Piurticaria" runat="server" Text="Urticaria" AutoPostBack="True" oncheckedchanged="cb_Piurticaria_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Piangioedema" runat="server" Text="Angioedema" AutoPostBack="True" oncheckedchanged="cb_Piangioedema_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Piprurigo" runat="server" Text="Prurigo" AutoPostBack="True" oncheckedchanged="cb_Piprurigo_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Pieritema_fijo" runat="server" Text="Eritema fijo" AutoPostBack="True" oncheckedchanged="cb_Pieritema_fijo_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Pieritema_figurado" runat="server" Text="Eritema figurado" AutoPostBack="True" oncheckedchanged="cb_Pieritema_figurado_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Piexantema_simple" runat="server" Text="Exantema simple" AutoPostBack="True" oncheckedchanged="cb_Piexantema_simple_CheckedChanged" /><br/>
                    <asp:CheckBox ID="cb_Piotras" runat="server" Text="Otras" AutoPostBack="True" oncheckedchanged="cb_Piotras_CheckedChanged" /><br/>
                    <asp:TextBox ID="txt_Piotras1" runat="server" Width="150px" CssClass="textos" Height="50px" TextMode="MultiLine" ></asp:TextBox><br/>
                </div>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
    </cc1:tabcontainer>
    </div>    
    </ContentTemplate>
    </asp:UpdatePanel>
    </div>    
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>

