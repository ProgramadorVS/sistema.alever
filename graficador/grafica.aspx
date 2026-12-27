<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinicagraf.master" AutoEventWireup="true" CodeFile="grafica.aspx.cs" Inherits="grafica" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" src="../js/jscharts.js"></script>
    <script language="JavaScript" type="text/jscript">
        function CallPrint(strid) {            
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
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Button ID="Button1" runat="server" Text="Button"  />
    <asp:Panel ID="pnl" runat="server" style="margin-top:80px;">    
    <div id="imprime">
    <div align="center" runat="server">
        <asp:Literal ID="Literal2" runat="server" ></asp:Literal>
        <div id='graph' align='center' style="height:50%; width:60%">Loading graph...</div>        
    </div>    
    <div align="center" style="margin-top:370px;" runat="server">        
        <asp:GridView ID="gvembarquesconfirmados" runat="server"
            GridLines="None"
            AllowPaging="True"
            CssClass="mGrid"
            PagerStyle-CssClass="pgr"
            AlternatingRowStyle-CssClass="alt" PageSize="1000" 
            DataSourceID="datos_grafica" AutoGenerateColumns="False"
            Width="252px">
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                <Columns>                        
                    <asp:BoundField DataField="edadactual" HeaderText="Edad" SortExpression="edadactual" />
                    <asp:BoundField DataField="peso" HeaderText="Peso" SortExpression="peso" />                    
                </Columns>
            <PagerStyle CssClass="pgr"></PagerStyle>
        </asp:GridView>
        <asp:SqlDataSource ID="datos_grafica" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            SelectCommand="SELECT [Expediente], [peso], [edadactual] FROM [Notas_Evolucion] WHERE ([Expediente] = @Expediente) order by NFecha">
            <SelectParameters>
                <asp:QueryStringParameter Name="Expediente" QueryStringField="exp" 
                    Type="Int32" />
            </SelectParameters>
        </asp:SqlDataSource>        
    </div>
    <asp:Literal ID="Literal1" runat="server"></asp:Literal>  
    </div>
    </asp:Panel>
</asp:Content>

