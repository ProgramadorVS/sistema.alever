<%@ Page Title="" Language="C#" MasterPageFile="~/master/masterclinica.master" AutoEventWireup="true" CodeFile="catexamenes.aspx.cs" Inherits="catexamenes" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script type="text/javascript" language="javascript">
        function saveScrollPos(object) {
            document.getElementById('scrollPos').value = object.scrollTop;
        }

        function setScrollPos(elementId) {
            document.getElementById(elementId).scrollTop = document.getElementById('scrollPos').value;
        } 
    </script>
    <script language="JavaScript" type="text/jscript">
        function show() {
            document.write("<head runat='server'></head>");
        }        
    </script>
    <link href="../css/tab.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    
    <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
    <br />
    <br />
    <br />
    <div>
    <div><asp:Label ID="lb_error" runat="server" Text="" /></div>
    <cc1:TabContainer ID="TabContainer1" runat="server" ActiveTabIndex="0" 
            CssClass="ajax__tab_yuitabview-theme" Height="500px" Width="90%">
        <cc1:TabPanel ID="TabPanel1" runat="server" HeaderText="Examenes Gabinetes">
        <ContentTemplate>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>      
<div id="exagabinetes"><h3>Examenes Gabinetes</h3>
    
&nbsp;&nbsp;&nbsp;
    <asp:FormView ID="FormView1" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource1" 
            GridLines="Both" Width="500px">
        <EditItemTemplate>
            
Clave: <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
            <br />
            Examen: 
            
 
            <asp:TextBox ID="ExamenTextBox" runat="server" 
                    Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
            <br />
            

            <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                    CommandName="Update" Text="Actualizar" name="scrollPos" />&#160;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" name="scrollPos"/>
            
</EditItemTemplate>

        

<EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
        
<EmptyDataTemplate>
    
<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" name="scrollPos"/>
    
</EmptyDataTemplate>

        

<FooterStyle BackColor="White" ForeColor="#000066" />

        

<HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
        
<InsertItemTemplate>
    
Examen: <asp:TextBox ID="ExamenTextBox" runat="server" 
                    Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
    <br />
    
&nbsp;&nbsp;&nbsp;
    <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" 
                    CommandName="Insert" Text="Insertar" name="scrollPos"/>&#160;<asp:LinkButton ID="InsertCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" name="scrollPos"/>
    
</InsertItemTemplate>
        
<ItemTemplate>
    
Clave: <asp:Label ID="ClaveLabel" runat="server" Text='<%# Eval("Clave") %>' />
    <br />
    Examen: 
    
&nbsp;&nbsp;&nbsp; 
    <asp:Label ID="ExamenLabel" runat="server" 
                    Text='<%# Bind("Examen") %>' />
    
&nbsp;&nbsp;&nbsp;
    <br />
    <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                    CommandName="Edit" Text="Editar" name="scrollPos"/>&#160;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                    CommandName="Delete" Text="Eliminar" name="scrollPos"/>&nbsp;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" name="scrollPos"/>
    
</ItemTemplate>

        

<PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />

        

<RowStyle ForeColor="#000066" />
        
</asp:FormView>

    


<asp:Panel ID="Panel1" runat="server" Height="350px" ScrollBars="Vertical">
    
&nbsp;&nbsp;&nbsp;
    <asp:GridView ID="gvgabs" runat="server" CssClass="mGrid" 
                AutoGenerateColumns="False" DataKeyNames="Clave" DataSourceID="dato_gabs" 
                Width="500px"><Columns>
            
<asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" />
            
<asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                        ReadOnly="True" SortExpression="Clave" />
            
<asp:BoundField DataField="Examen" HeaderText="Examen" 
                        SortExpression="Examen" />
            
</Columns>
        
</asp:GridView>

    


<asp:SqlDataSource ID="dato_gabs" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Examenes_Gabinete] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Examenes_Gabinete] ([Examen]) VALUES (@Examen)" 
                SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Gabinete] ORDER BY [Clave]" 
                
        UpdateCommand="UPDATE [Examenes_Gabinete] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
        ondeleted="dato_gabs_Deleted">
    <DeleteParameters>
        
<asp:Parameter Name="Clave" Type="Int32" />
        
</DeleteParameters>
    
<InsertParameters>
    
<asp:Parameter Name="Examen" Type="String" />
    
</InsertParameters>
    
<UpdateParameters>
    
<asp:Parameter Name="Examen" Type="String" />
    
<asp:Parameter Name="Clave" Type="Int32" />
    
</UpdateParameters>
    
</asp:SqlDataSource>

    


</asp:Panel>

    


<asp:SqlDataSource ID="SqlDataSource1" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Examenes_Gabinete] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Examenes_Gabinete] ([Examen]) VALUES (@Examen)" 
            SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Gabinete] WHERE ([Clave] = @Clave) ORDER BY [Clave]" 
            
            
                
                UpdateCommand="UPDATE [Examenes_Gabinete] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
                ondeleted="SqlDataSource1_Deleted" 
        oninserted="SqlDataSource1_Inserted" onupdated="SqlDataSource1_Updated"><DeleteParameters>
        
<asp:Parameter Name="Clave" Type="Int32" />
        
</DeleteParameters>
    
<InsertParameters>
    
<asp:Parameter Name="Examen" Type="String" />
    
</InsertParameters>
    
<SelectParameters>
    
<asp:ControlParameter ControlID="gvgabs" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" />
    
</SelectParameters>
    
<UpdateParameters>
    
<asp:Parameter Name="Examen" Type="String" />
    
<asp:Parameter Name="Clave" Type="Int32" />
    
</UpdateParameters>
    
</asp:SqlDataSource>

    


</div>
            </ContentTemplate>
            </asp:UpdatePanel>
</ContentTemplate>
        

            
</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel2" runat="server" HeaderText="Examenes Laboratorio">
        <ContentTemplate>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>   
<div id="exalabos"><h3>Examenes Laboratorio</h3>
&nbsp;&nbsp;&nbsp; <asp:FormView ID="FormView2" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource2" 
            GridLines="Both" Width="650px" Height="71px">
<EditItemTemplate>Clave: <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
            

            <br />
            Examen: <asp:TextBox ID="ExamenTextBox" runat="server" Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
            <br />
            
 <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                        CommandName="Update" Text="Actualizar" />&#160;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                        CausesValidation="False" CommandName="Cancel" Text="Cancelar" /></EditItemTemplate>
        
 <EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" /><EmptyDataTemplate>
            
 <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                        CommandName="New" Text="Nuevo" /></EmptyDataTemplate>
 <FooterStyle BackColor="White" ForeColor="#000066" />
        
 <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" /><InsertItemTemplate>Examen: 
            
 <asp:TextBox ID="ExamenTextBox" runat="server" Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
            

            <br />
            
 <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" 
                        CommandName="Insert" Text="Insertar" />&#160;<asp:LinkButton ID="InsertCancelButton" runat="server" 
                        CausesValidation="False" CommandName="Cancel" Text="Cancelar" /></InsertItemTemplate>
        
 <ItemTemplate>Clave: <asp:Label ID="ClaveLabel" runat="server" Text='<%# Eval("Clave") %>' />
            

            <br />
            Examen: <asp:Label ID="ExamenLabel" runat="server" Text='<%# Bind("Examen") %>' />
            

            <br />
            
 <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                        CommandName="Edit" Text="Editar" />&#160;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                        CommandName="Delete" Text="Eliminar" />&#160;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                        CommandName="New" Text="Nuevo" /></ItemTemplate>
 <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" /><RowStyle ForeColor="#000066" /></asp:FormView>
                        
&nbsp;&nbsp;
                        <asp:Panel ID="Panel2" runat="server" ScrollBars="Vertical">
                            

        <asp:GridView ID="gvlabs" runat="server" CssClass="mGrid" 
                AutoGenerateColumns="False" DataKeyNames="Clave" DataSourceID="dato_labs" 
                Width="650px"><Columns>
<asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" /><asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                        ReadOnly="True" SortExpression="Clave" />
 <asp:BoundField DataField="Examen" HeaderText="Examen" 
                        SortExpression="Examen" /></Columns></asp:GridView>
                            

        <asp:SqlDataSource ID="dato_labs" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Examenes_Laboratorio] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Examenes_Laboratorio] ([Clave], [Examen]) VALUES (@Clave, @Examen)" 
                SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Laboratorio] ORDER BY [Clave]" 
                
            UpdateCommand="UPDATE [Examenes_Laboratorio] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
            OnDeleted="dato_labs_Deleted">
 <DeleteParameters><asp:Parameter Name="Clave" Type="Int32" /></DeleteParameters>
            
 <InsertParameters><asp:Parameter Name="Clave" Type="Int32" /><asp:Parameter Name="Examen" Type="String" /></InsertParameters>
            
 <UpdateParameters><asp:Parameter Name="Examen" Type="String" /><asp:Parameter Name="Clave" Type="Int32" /></UpdateParameters></asp:SqlDataSource></asp:Panel>
    
&nbsp;&nbsp;&nbsp; <asp:SqlDataSource ID="SqlDataSource2" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Examenes_Laboratorio] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Examenes_Laboratorio] ([Examen]) VALUES (@Examen)" 
            SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Laboratorio] WHERE ([Clave] = @Clave) ORDER BY [Clave]" 
            
            
            
                
                UpdateCommand="UPDATE [Examenes_Laboratorio] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
                ondeleted="SqlDataSource2_Deleted" oninserted="SqlDataSource2_Inserted" 
                ><DeleteParameters><asp:Parameter Name="Clave" Type="Int32" /></DeleteParameters>
        
 <InsertParameters><asp:Parameter Name="Examen" Type="String" /></InsertParameters>
        
 <SelectParameters>
 <asp:ControlParameter ControlID="gvlabs" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" /></SelectParameters>
 <UpdateParameters><asp:Parameter Name="Examen" Type="String" /><asp:Parameter Name="Clave" Type="Int32" /></UpdateParameters></asp:SqlDataSource></div>        
        
 </ContentTemplate>
            </asp:UpdatePanel>  
 
        
</ContentTemplate>
        

            
</cc1:TabPanel>
        <cc1:TabPanel ID="TabPanel3" runat="server" HeaderText="Examenes Otros">
        <ContentTemplate>
            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>       
<div id="exasotros"><h3>Examenes Otros</h3>
&nbsp;&nbsp;&nbsp; <asp:FormView ID="FormView3" runat="server" AllowPaging="True" 
            BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px" 
            CellPadding="3" DataKeyNames="Clave" DataSourceID="SqlDataSource3" 
            GridLines="Both" Width="650px">
 <EditItemTemplate>Clave: <asp:Label ID="ClaveLabel1" runat="server" Text='<%# Eval("Clave") %>' />
            

            <br />
            Examen: <asp:TextBox ID="ExamenTextBox" runat="server" 
                    Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
            <br />
            
 <asp:LinkButton ID="UpdateButton" runat="server" CausesValidation="True" 
                    CommandName="Update" Text="Actualizar" name="scrollPos"/>&#160;<asp:LinkButton ID="UpdateCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" name="scrollPos"/></EditItemTemplate>
        
 <EditRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" /><EmptyDataTemplate>
            
 <asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                     CommandName="New" Text="Nuevo" name="scrollPos"/></EmptyDataTemplate>
        
 <FooterStyle BackColor="White" ForeColor="#000066" />
        
 <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" /><InsertItemTemplate>Examen: 
            
 <asp:TextBox ID="ExamenTextBox" runat="server" 
                    Text='<%# Bind("Examen") %>' CssClass="textos" Width="500px"/>
            <br />
            
 <asp:LinkButton ID="InsertButton" runat="server" CausesValidation="True" 
                    CommandName="Insert" Text="Insertar" name="scrollPos"/>&#160;<asp:LinkButton ID="InsertCancelButton" runat="server" 
                    CausesValidation="False" CommandName="Cancel" Text="Cancelar" name="scrollPos"/></InsertItemTemplate>
        
 <ItemTemplate>Clave: <asp:Label ID="ClaveLabel" runat="server" Text='<%# Eval("Clave") %>' />
            

            <br />
            Examen: 
 <asp:Label ID="ExamenLabel" runat="server" 
                    Text='<%# Bind("Examen") %>' />

            <br />
            <asp:LinkButton ID="EditButton" runat="server" CausesValidation="False" 
                    CommandName="Edit" Text="Editar" name="scrollPos"/>&#160;<asp:LinkButton ID="DeleteButton" runat="server" CausesValidation="False" 
                    CommandName="Delete" Text="Eliminar" name="scrollPos"/>&#160;<asp:LinkButton ID="NewButton" runat="server" CausesValidation="False" 
                    CommandName="New" Text="Nuevo" name="scrollPos"/></ItemTemplate><PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
        
 <RowStyle ForeColor="#000066" /></asp:FormView>
                    
&nbsp;
                    <asp:Panel ID="Panel3" runat="server" Height="350px" 
        ScrollBars="Vertical">
                        

        <asp:GridView ID="gvotros" runat="server" CssClass="mGrid" 
                AutoGenerateColumns="False" DataKeyNames="Clave" DataSourceID="dato_otros" 
                Width="650px"><Columns>
<asp:CommandField ShowDeleteButton="True" ShowSelectButton="True" /><asp:BoundField DataField="Clave" HeaderText="Clave" InsertVisible="False" 
                        ReadOnly="True" SortExpression="Clave" />
<asp:BoundField DataField="Examen" HeaderText="Examen" 
                        SortExpression="Examen" /></Columns></asp:GridView>
                        

        <asp:SqlDataSource ID="dato_otros" runat="server" 
                ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
                DeleteCommand="DELETE FROM [Examenes_Otros] WHERE [Clave] = @Clave" 
                InsertCommand="INSERT INTO [Examenes_Otros] ([Examen]) VALUES (@Examen)" 
                SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Otros] ORDER BY [Clave]" 
                
            UpdateCommand="UPDATE [Examenes_Otros] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
            OnDeleted="dato_otros_Deleted">
 <DeleteParameters><asp:Parameter Name="Clave" Type="Int32" /></DeleteParameters>
            
 <InsertParameters><asp:Parameter Name="Examen" Type="String" /></InsertParameters>
            
 <UpdateParameters><asp:Parameter Name="Examen" Type="String" /><asp:Parameter Name="Clave" Type="Int32" /></UpdateParameters></asp:SqlDataSource></asp:Panel>
    
&nbsp;&nbsp;&nbsp;
    <asp:SqlDataSource ID="SqlDataSource3" runat="server" 
            ConnectionString="<%$ ConnectionStrings:conexion_clinica %>" 
            DeleteCommand="DELETE FROM [Examenes_Otros] WHERE [Clave] = @Clave" 
            InsertCommand="INSERT INTO [Examenes_Otros] ([Examen]) VALUES (@Examen)" 
            SelectCommand="SELECT [Clave], [Examen] FROM [Examenes_Otros] WHERE ([Clave] = @Clave) ORDER BY [Clave]" 
            
            
            
                
                UpdateCommand="UPDATE [Examenes_Otros] SET [Examen] = @Examen WHERE [Clave] = @Clave" 
                ondeleted="SqlDataSource3_Deleted" 
        oninserted="SqlDataSource3_Inserted" onupdated="SqlDataSource3_Updated"><DeleteParameters>
            
 <asp:Parameter Name="Clave" Type="Int32" /></DeleteParameters>
        
 <InsertParameters><asp:Parameter Name="Examen" Type="String" /></InsertParameters>
        
 
<SelectParameters>
<asp:ControlParameter ControlID="gvotros" Name="Clave" 
                    PropertyName="SelectedValue" Type="Int32" /></SelectParameters>
 <UpdateParameters><asp:Parameter Name="Examen" Type="String" /><asp:Parameter Name="Clave" Type="Int32" /></UpdateParameters></asp:SqlDataSource></div>
            </ContentTemplate>
            </asp:UpdatePanel>
</ContentTemplate>        
        

            
</cc1:TabPanel>        
    </cc1:TabContainer>
    </div>
</asp:Content>

