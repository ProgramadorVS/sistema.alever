<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="archivomuertomasivo.aspx.cs" Inherits="archivomuertomasivo" EnableEventValidation="false"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="DevExpress.Web.v18.2, Version=18.2.18.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web" TagPrefix="dx" %>







<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    

     <div id="archivomuerto">
         <h1>Archivo Muerto Masivo</h1>
        
        <table width="100%">
            <tr align="left">
                <td valign="top">
              
                   <table>
               <tr>
                    <td colspan="3">
                    <asp:Label ID="lb_error" runat="server" Text="" ForeColor="Red"></asp:Label></td>
                  
                </tr>
                   
                <tr>
                    <td>
                         <asp:Label ID="lblFecha" runat="server" Text="Fecha Última Visita:" ></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtexpeactivo" runat="server" Width="100px" Text="01/01/2008" 
                            Height="30px" CssClass="textos" AutoPostBack="True" 
                            ontextchanged="txtexpeactivo_TextChanged"></asp:TextBox>
            <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" 
                Mask="99/99/9999" MaskType="Date" TargetControlID="txtexpeactivo" 
                CultureAMPMPlaceholder="" CultureCurrencySymbolPlaceholder="" 
                CultureDateFormat="" CultureDatePlaceholder="" CultureDecimalPlaceholder="" 
                CultureThousandsPlaceholder="" CultureTimePlaceholder="" Enabled="True">
            </cc1:MaskedEditExtender>  
                    </td>
                    <td>
                       
            <asp:ImageButton ID="ibtnbuscaractivo" runat="server" ImageUrl="~/images/search.png" Width="30px" onclick="ibtnbuscaractivo_Click" />
                    </td>
                </tr>
                <tr>
                <td  colspan="3"> 
                    <asp:Label ID="Label1" runat="server" Text="*Se filtrarán los pacientes que no hayan venido apartir de la fecha dada."></asp:Label>
                    <asp:SqlDataSource ID="DSPacientes" runat="server" 
                        ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                        
                        SelectCommand="SELECT Expediente, Nombre, FechaIngreso,FechaUltimaConsulta, FechaUltimavacuna FROM TEMP_ArchivoMuerto AS T WHERE (FechaUltimaConsulta &lt;= @FechaUltimaConsulta) AND (FechaUltimavacuna &lt;= @FechaUltimavacuna) OR (FechaUltimaConsulta &lt;= @FechaUltimaConsulta) AND (FechaUltimavacuna IS NULL) OR (FechaUltimaConsulta IS NULL) AND (FechaUltimavacuna &lt;= @FechaUltimavacuna)">
                        <SelectParameters>
                            <asp:ControlParameter ControlID="txtexpeactivo" Name="FechaUltimaConsulta" 
                                PropertyName="Text" />
                            <asp:ControlParameter ControlID="txtexpeactivo" Name="FechaUltimavacuna" 
                                PropertyName="Text"   />
                        </SelectParameters>
                    </asp:SqlDataSource>
                    <br />
                   
                   
    
                   </td></tr>
            </table>
                </td>
                
                <td valign="top">
                    Pacientes Activos Filtrados:  <asp:Label ID="lblTotales" runat="server" Text="Label" 
                        Font-Size="Large"></asp:Label>

                    
                    <table>
            <tr>
                <td>
                    <table>
            <tr>
                <td>
                    <dx:ASPxButton ID="btnxls" runat="server" onclick="btnxls_Click" 
                        Text="Exportar XLS" ForeColor="#009933">
                    </dx:ASPxButton>
                </td>
                <td>
                    <dx:ASPxButton ID="btnXLSX" runat="server" onclick="btnXLSX_Click" 
                        Text="Exportar XLSX" ForeColor="#009933">
                    </dx:ASPxButton>
                </td>
                 <dx:ASPxGridViewExporter ID="gridExport" runat="server" 
                    FileName="ArchivoMuerto" GridViewID="GV_ArchivoMuerto">
                </dx:ASPxGridViewExporter>
            </tr>
           
        </table></td>
            </tr>
            <tr>
                <td>
                    
        
         
          
                    
        
                </td> 
              
            </tr>
        </table>
                    
                    
                    
                    <asp:Panel ID="Panel1" runat="server" Height="400px" ScrollBars="Vertical" Width="750px" 
            BorderStyle="Groove" BorderColor="#838376" BorderWidth="2px" 
                style="margin-left: 0px">
                
                        <dx:ASPxGridView ID="GV_ArchivoMuerto" runat="server" 
                            DataSourceID="DSPacientes">
                            <SettingsPager PageSize="50">
                            </SettingsPager>
                        </dx:ASPxGridView>
                        <br />
                
            </asp:Panel>
                </td>
            </tr>
    <tr align="left">
    <td colspan="2">
       <div align="center" >
           
            <asp:Button ID="btnactulizar" runat="server" Text="Enviar a archivo muerto" CssClass="boton" 
                onclick="btnactulizar_Click" Width="200px" />
                <cc1:ConfirmButtonExtender  runat="server" ConfirmText="Seguro que desea mandar al archivo muerto a los pacientes que cumplan el filtro?" TargetControlID="btnactulizar" ID="ValidaEnvia"></cc1:ConfirmButtonExtender>
            <asp:Button ID="btnregresar" runat="server" Text="Regresar" CssClass="boton" onclick="btnregresar_Click" Width="150px" />
        </div>

    </td></tr>
        </table>

   
      
     
     
    </div>        
 
 
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
                    <asp:UpdateProgress ID="UpdateProgress1" runat="server">
                    <ProgressTemplate>
                        <img src="../images/loading.gif" /> Cargando...
                    </ProgressTemplate>
                    </asp:UpdateProgress>
      </ContentTemplate>
    </asp:UpdatePanel>




</asp:Content>


