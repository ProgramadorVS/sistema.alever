<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicaexp.master" AutoEventWireup="true" CodeFile="diagnosticopricipal.aspx.cs" Inherits="diagnosticopricipal" EnableEventValidation="false" ValidateRequest="false" MaintainScrollPositionOnPostback="true"%> 
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <link rel="stylesheet" type="text/css" href="css/tab.css" />    
    <style type="text/css">
        .style1
        {
            width: 302px;
        }
        .style2
        {
            width: 283px;
        }
    </style>
    <script language="JavaScript" type="text/jscript">
        function ponermasalergia(valor) {
            //alert(document.getElementById('<%=((TextBox)Master.FindControl("txt_alegicoVisor")).ClientID %>').value);
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_alegicoVisor").ClientID %>');
            var texto2 = document.getElementById('<%= txt_Dalergia_a_alimentos1.ClientID %>');
            texto.value = valor + ' ' + texto2.value;
            //texto2.value = valor.toUpperCase();
        }
        function ponermasalergia2(valor) {
            //alert(document.getElementById('<%=((TextBox)Master.FindControl("txt_alegicoVisor")).ClientID %>').value);
            var texto = document.getElementById('<%= Page.Master.FindControl("txt_alegicoVisor").ClientID %>');
            var texto2 = document.getElementById('<%= txt_Dalergia_a_medicamentos1.ClientID %>');
            var texto3 = document.getElementById('<%= cb_Dasma_bronquial.ClientID %>');
            texto.value = texto2.value + ' ' + valor;
            //texto2.value = valor.toUpperCase();
        } 
    </script>
    <script type="text/javascript">
        function focused(cb) {
            //document.getElementById('feedback').innerText = 'I am focused';
            var ddl = document.getElementById('<%= ddl_Dnivel_de_urticaria.ClientID %>');
            if (cb.checked) {
                //ddl.click();
                ddl.disabled = false;
                ddl.size = ddl.options.length;
                ddl.focus();
                ddl.options[1].selected = true;                
            } else {                
                //ddl.click();
                ddl.size = 1;
                ddl.options[0].selected = true;
                ddl.disabled = true;
            }
            //document.getElementById('Button1').click();
        }
    </script>
    <script type="text/javascript">
        function focused2(cb) {
            
            var ddl = document.getElementById('<%= ddl_Dnivel_de_asma.ClientID %>');
            if (cb.checked) {
                //ddl.click();
                ddl.disabled = false;
                ddl.size = ddl.options.length;
                ddl.focus();
                ddl.options[1].selected = true;
            } else {                
                //ddl.click();
                ddl.size = 1;
                ddl.options[0].selected = true;
                ddl.disabled = true;
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">        
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div  id="tabcentro">
       
    <div><asp:Label ID="lb_error" runat="server" CssClass="labels" Font-Size="Small" ForeColor="#CC3300"></asp:Label></div>
    <cc1:tabcontainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
            CssClass="ajax__tab_yuitabview-theme" Height="500px" Width="1000px">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Diagnósticos mas comunes">
        <ContentTemplate>
            <div>
                <br />
                <br />
                <br />
                <table style="width: 100%;">
                    <tr>
                        <td class="style2">
                            <asp:CheckBox ID="cb_Drinitis_alergica" runat="server" Text="Rinitis alérgica" 
                                Width="200px" />
                            <br />
                            <asp:CheckBox ID="cb_Dmedicamentosa" runat="server" 
                                Text="Rinitis mixta medicamentosa" Width="250px" />
                            <br />
                            <asp:CheckBox ID="cb_Dinfecciosa" runat="server" 
                                Text="Rinitis mixta infecciosa" Width="200px" />
                            <br />
                            <asp:CheckBox ID="cb_Dhiperractividad_bronquial" runat="server" 
                                Text="Hiperreactividad Bronquial" Width="200px" />
                            <br />
                            <br />
                        </td>
                        <td>
                            <asp:CheckBox ID="cb_Dsinusitis" runat="server" 
                                Text="Sinucitis" CssClass="checkboxs" Width="100px" />
                            <br />
                            <asp:CheckBox ID="cb_Dangiodema" runat="server" Text="Angioedema" 
                                CssClass="checkboxs"/>
                            <br />
                            <asp:CheckBox ID="cb_Ddermatitis_atopica" runat="server" 
                                Text="Dermatitis atopica" CssClass="checkboxs"/>
                            <br />
                            <asp:CheckBox ID="cb_Dprurigo_por_insectos" runat="server" 
                                Text="Prurigo por insectos" CssClass="checkboxs"/>
                            <br />
                            <br />
                        </td>
                        <td>
                            <br />
                            <asp:CheckBox ID="cb_Durticaria" runat="server" Text="Urticaria" Width="150px" onclick="focused(this)"/>
                            <asp:DropDownList ID="ddl_Dnivel_de_urticaria" runat="server" CssClass="textos" 
                                Width="200px" >
                                <asp:ListItem Value="1">NO</asp:ListItem>
                                <asp:ListItem Value="2">Aguda</asp:ListItem>
                                <asp:ListItem Value="3">Crónica</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <br />
                            <asp:CheckBox ID="cb_Dasma_bronquial" runat="server" Text="Asma bronquial" Width="150px" onclick="focused2(this)"/>
                            <asp:DropDownList ID="ddl_Dnivel_de_asma" runat="server" CssClass="textos" 
                                Width="200px" >
                                <asp:ListItem Value="1">NO</asp:ListItem>
                                <asp:ListItem Value="2">Intermitente</asp:ListItem>
                                <asp:ListItem Value="3">Suavemente Persistente</asp:ListItem>
                                <asp:ListItem Value="4">Moderadamente Persistente</asp:ListItem>
                                <asp:ListItem Value="5">Severamente Persistente</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <br />
                        </td>        
                    </tr>
                    <tr>
                        <td valign="top" class="style2">
                            <asp:CheckBox ID="cb_Dalergia_a_medicamentos" runat="server" 
                                Text="Alergia a medicamentos" AutoPostBack="True" Enabled="False" 
                                 />
                            <br />
                            <asp:TextBox ID="txt_Dalergia_a_medicamentos1"  runat="server" Width="300px" Height="150px" CssClass="textos" TextMode="MultiLine"></asp:TextBox>
                        </td>
                        <td valign="top">
            
                        </td>
                        <td valign="top">
                            <asp:CheckBox ID="cb_Dalergia_a_alimentos" runat="server" 
                                Text="Alergia a alimentos" AutoPostBack="True" 
                                oncheckedchanged="cb_Dalergia_a_alimentos_CheckedChanged" />
                            <br />
                            <asp:TextBox ID="txt_Dalergia_a_alimentos1" runat="server" Width="300px" onkeyup="ponermasalergia2(this.value);"
                                Height="150px" CssClass="textos" TextMode="MultiLine"></asp:TextBox>
                        </td>        
                    </tr>    
                </table>
            </div>
        </ContentTemplate>
        </cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Otro Diagnósticos">
        <ContentTemplate>
            <div >
                <div id="listadiagnosticos">
                    <asp:Label ID="Label1" runat="server" Text="Lista de diagnósticos"></asp:Label>
                    <asp:Panel ID="Panel1" runat="server" Height="250px" Width="600px" ScrollBars="Vertical">
                    <asp:GridView ID="grid_listadiagnosticos" runat="server" AutoGenerateColumns="False" 
                        CssClass="mGrid" ShowHeader="False" DataSourceID="data_Diagnosticos_Historia" 
                            onrowdatabound="grid_listadiagnosticos_RowDataBound" width="100%"
                            onselectedindexchanged="grid_listadiagnosticos_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField HeaderText="Diagnostico" SortExpression="Diagnostico" 
                                DataField="Diagnostico" >
                            <ItemStyle Width="500px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Clave" HeaderText="Clave" SortExpression="Clave" />                            
                        </Columns>
                    </asp:GridView>
                        <asp:SqlDataSource ID="data_Diagnosticos_Historia" runat="server" 
                            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                            SelectCommand="SELECT [Diagnostico], [Clave] FROM [Diagnosticos_Historia] order by Diagnostico">
                        </asp:SqlDataSource>
                    </asp:Panel>
                </div>
                <div id="botonlista">
                    <asp:Button ID="btninsertardiag" runat="server" Text="Insertar diagnósticos" Height="30px" Width="150px" CssClass="boton" onclick="btninsertardiag_Click" />
                </div>
                <div id="Div1">
                    <asp:Label ID="Label2" runat="server" Text="Diagnóstico del paciente"></asp:Label>
                    <asp:Panel ID="Panel2" runat="server" Height="150px" Width="600px" ScrollBars="Vertical">
                    <asp:GridView ID="grid_diagnosticospaciente" runat="server" width="100%"
                        CssClass="mGrid" ShowHeader="False" AutoGenerateColumns="False" 
                        onrowcommand="grid_diagnosticospaciente_RowCommand">
                        <Columns>
                            <asp:BoundField HeaderText="Nombre" SortExpression="Nombre" DataField="Nombre">                            
                            <ItemStyle Width="500px" />
                            </asp:BoundField>
                            <asp:BoundField DataField="Clave" HeaderText="Clave" SortExpression="Clave" />
                            <asp:TemplateField >
                            <ItemTemplate>
                                <asp:ImageButton ID="ibtneliminartemp" runat="server" ImageUrl="~/images/eliminarvacuna.png" CommandName="eliminar" ShowSelectButton="True" CommandArgument="<%# Container.DataItemIndex %>" />
                            </ItemTemplate>                        
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    </asp:Panel>
                </div>
                <br />
    
            </div>
        </ContentTemplate>
        </cc1:TabPanel>        
    </cc1:tabcontainer>
    
    </div>    
    <asp:SqlDataSource ID="data_diagnosticosec" runat="server" 
        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
        SelectCommand="SELECT [Clave], [Diagnostico] FROM [Diagnosticos secundarios]"></asp:SqlDataSource>


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" Runat="Server">   
    <asp:ImageButton ID="ImageButton1" runat="server" Width="40px" CssClass="ibuton" ImageUrl="~/images/guardar.png" ToolTip="Guardar" onclick="ibtn_guardar_Click" />
</asp:Content>


