using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class pruebascutaneas : System.Web.UI.Page
{
    string expe;
    protected void Page_Load(object sender, EventArgs e)
    {
        //ibtn_visor.PostBackUrl = "~/expediente.aspx";
        if (Request.QueryString["exp"] != null)
        {
            expe = Request.QueryString["exp"].ToString();
        }        
        //TxtReaccion.Attributes.Add("onkeypress", "return validarNumero(event,'" + btnNumerica.ClientID + "')"
    }
    protected void btnagregarantigeno_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            string exp = Request.QueryString["exp"].ToString();
            if (Session["con"] != null)
            {
                string con = Session["con"].ToString();
                Response.Redirect("~/catalogos/catpruebascutaneas.aspx?exp=" + exp + "&con=" + con);
                //Response.Redirect("~/catalogos/addantigeno.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
        
    }
    protected void gvpruebascutaenas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvpruebascutaenas, "Select$" + e.Row.RowIndex);
        }
    }
    protected void gvpruebascutaenas_SelectedIndexChanged(object sender, EventArgs e)
    {
        insertarantigeno_temp(HttpUtility.HtmlDecode(gvpruebascutaenas.SelectedRow.Cells[1].Text));
        data_pruebasrealizadas_temp.DataBind();
        gvantigeno.DataBind();
    }
    protected void gvantigenos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
            e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvantigeno, "Select$" + e.Row.RowIndex);
        }
    }
    protected void gvantigeno_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }
    protected void gvpruebasrealizadas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
        //    e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
        //    //e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gvpruebasrealizadas, "Select$" + e.Row.RowIndex);
        //}
    }
    protected void gvpruebasrealizadas_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (txt_diagnostico.Text == "")
        //{
        //    txt_diagnostico.Text = HttpUtility.HtmlDecode(gvdiagnosticosec.SelectedRow.Cells[0].Text);
        //}
        //else
        //{
        //    txt_diagnostico.Text = HttpUtility.HtmlDecode(txt_diagnostico.Text) + "\r\n" + HttpUtility.HtmlDecode(gvdiagnosticosec.SelectedRow.Cells[0].Text);
        //}
    }
    // Insertar antigeno en -> Registro_Pruebas_Cutaneas
    public void insertarantigeno_temp(string clave)
    {
        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        double numerof = DateTime.Now.ToOADate();
        string expe = Request.QueryString["exp"].ToString();
   
        //if (Session["con"] != null) { con = Session["con"].ToString(); }
        if (expe != "")
        {
            string query = "INSERT INTO [Ordenes_Pruebas_Cutaneas] " +
               "(Expediente,NFecha,Prueba,TFecha) VALUES (" +
               expe +
               "," + numerof + " " +
               ",'" + clave + "' " +               
               ",Convert(date,'" + fecha + "',103))";
            datos d = new datos();
            DataTable dt = d.obtenerdt(query);
        }
        else
        {
            //Response.Write(@"<script language='javascript'>alert('Falta crear nueva consulta!')</script>");
        }
    }
    public void insertarantigeno(string clave)
    {
        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        double numerof = DateTime.Now.ToOADate();
        string expe = Request.QueryString["exp"].ToString();
   
        //if (Session["con"] != null) { con = Session["con"].ToString(); }
        if (expe != "")
        {
            string query = "INSERT INTO Registro_Pruebas_Cutaneas " +
                "(Expediente,NFecha,Prueba,Reacción,TFecha) VALUES (" +
                expe +
                "," + numerof + " " +
                ",'" + clave + "' " +
                ",'' " +
                ",Convert(date,'" + fecha + "',103))";
            datos d = new datos();
            DataTable dt = d.obtenerdt(query);
        }
    }
    //Actulizar Reaccion --> (+)
    protected void gvpruebasrealizadas_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int posicion =-1;
        
        //posicion = gvpruebasrealizadas.SelectedIndex;
        posicion = e.RowIndex;
        string prueba = gvpruebasrealizadas.Rows[posicion].Cells[1].Text;
        string Reaccion = "";
        if (gvpruebasrealizadas.Rows[posicion].Cells[3].Text != "")
        {
            Reaccion = gvpruebasrealizadas.Rows[posicion].Cells[3].Text;
        }
        guardarReaccion(prueba, Reaccion, Request.QueryString["exp"].ToString());        

    }
    public void guardarReaccion(string prueba,string reaccion,string exp)
    {        
        string query = "UPDATE Registro_Pruebas_Cutaneas SET Reacción = '" + reaccion + "' WHERE Expediente='" + exp + "' and Prueba='" + prueba + "'";
        datos d = new datos();
        DataTable dt = d.obtenerdt(query);
        //data_pruebasrealizadas.UpdateParameters["Reaccion"].DefaultValue = Reaccion;
        //data_pruebasrealizadas.UpdateParameters["Prueba"].DefaultValue = prueba;
        //data_pruebasrealizadas.Update();
    }
    //Ejecutar Guardado

    public void guardarCeldas() 
    {
        string prueba = "";
        string reaccion = "";
        for (int i = 0; i < gvpruebasrealizadas.Rows.Count; i++)
        {
            prueba = gvpruebasrealizadas.Rows[i].Cells[1].Text;
            TextBox txtreaccion = new TextBox();
            txtreaccion = (TextBox)gvpruebasrealizadas.Rows[i].Cells[3].FindControl("TxtReaccion");
            reaccion = txtreaccion.Text;
            guardarReaccion(prueba, reaccion, expe);
        }
    }

    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {
        guardarCeldas();
    }
    protected void gvantigeno_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int index = Convert.ToInt32(e.CommandArgument);
        if (e.CommandName == "eliminar")
        {            
            string prueba = gvantigeno.Rows[index].Cells[1].Text;            
            string query = "";
            string exp = "";
            if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
            query = "DELETE FROM Ordenes_Pruebas_Cutaneas WHERE Expediente = " + exp + " and Prueba=" + prueba + "";
            datos d = new datos();
            d.obtenerdt(query);
            data_pruebasrealizadas_temp.DataBind();
            gvantigeno.DataBind();
        }
        if (e.CommandName == "agregar")
        {
            gvantigeno.SelectedIndex = index;
            insertarantigeno(HttpUtility.HtmlDecode(gvantigeno.SelectedRow.Cells[1].Text));
            data_pruebasrealizadas.DataBind();
            gvpruebasrealizadas.DataBind();
        }
    }
    protected void gvpruebasrealizadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string prueba = gvpruebasrealizadas.Rows[index].Cells[1].Text;
            string query = "";
            string exp = "";
            if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
            query = "DELETE FROM Registro_Pruebas_Cutaneas WHERE Expediente = " + exp + " and Prueba=" + prueba + "";
            datos d = new datos();
            d.obtenerdt(query);
            data_pruebasrealizadas.DataBind();
            gvpruebasrealizadas.DataBind();
        }
        if (e.CommandName == "guardar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            string prueba = gvpruebasrealizadas.Rows[index].Cells[1].Text;
            string reaccion ="";
            TextBox txtreaccion = new TextBox();
            txtreaccion = (TextBox) gvpruebasrealizadas.Rows[index].Cells[3].FindControl("TxtReaccion");
            //if (txtreaccion != null) { reaccion = txtreaccion.Text; }
            reaccion = txtreaccion.Text;
            string query = "";
            string exp = "";
            if (Request.QueryString["exp"] != null) { exp = Request.QueryString["exp"].ToString(); }
            query = "Update Registro_Pruebas_Cutaneas set Reacción ='" + reaccion + "' WHERE Expediente = " + exp + " and Prueba=" + prueba + "";
            datos d = new datos();
            d.obtenerdt(query);
            data_pruebasrealizadas.DataBind();
            gvpruebasrealizadas.DataBind();
        }
    }
    //protected override void OnUnload(EventArgs e)
    //{
    //    if (Page.IsPostBack == true)
    //    {
    //        guardarCerrar();
    //    }
    //}
    protected void btnpruebanormales_Click(object sender, EventArgs e)
    {
        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        double numerof = DateTime.Now.ToOADate();
        string expe = Request.QueryString["exp"].ToString();
        string con = "";
        if (Session["con"] != null) { con = Session["con"].ToString(); }
        if (expe != "")
        {
            string query = "INSERT INTO Ordenes_Pruebas_Cutaneas " +
                      " (Expediente,NFecha,Prueba,TFecha) " +
                      " SELECT '" + expe + "'," + numerof + ",Clave,Convert(date,'" + fecha + "',103) FROM Pruebas_Cutaneas Where Normal=1 ";
            datos d = new datos();
            DataTable dt = d.obtenerdt(query);
        }
        data_pruebasrealizadas_temp.DataBind();
        gvantigeno.DataBind();
    }
    protected void btnpruebaadicionales_Click(object sender, EventArgs e)
    {
        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        double numerof = DateTime.Now.ToOADate();
        string expe = Request.QueryString["exp"].ToString();
        string con = "";
        if (Session["con"] != null) { con = Session["con"].ToString(); }
        if (expe != "")
        {
            string query = "INSERT INTO Ordenes_Pruebas_Cutaneas " +
                       " (Expediente,NFecha,Prueba,TFecha) " +
                       " SELECT '" + expe + "'," + numerof + ",Clave,Convert(date,'" + fecha + "',103) FROM Pruebas_Cutaneas Where Adicional=1 ";
        
            datos d = new datos();
            DataTable dt = d.obtenerdt(query);
        }
        data_pruebasrealizadas_temp.DataBind();
        gvantigeno.DataBind();
    }
    protected void btnpruebasalimentos_Click(object sender, EventArgs e)
    {
        string fecha = (DateTime.Now.ToString("dd/MM/yyyy"));
        double numerof = DateTime.Now.ToOADate();
        string expe = Request.QueryString["exp"].ToString();
        string con = "";
        if (Session["con"] != null) { con = Session["con"].ToString(); }
        if (expe != "")
        {
            string query = "INSERT INTO Ordenes_Pruebas_Cutaneas " +
                      " (Expediente,NFecha,Prueba,TFecha) " +
                      " SELECT '" + expe + "'," + numerof + ",Clave,Convert(date,'" + fecha + "',103) FROM Pruebas_Cutaneas Where Alimentos=1 ";
            datos d = new datos();
            DataTable dt = d.obtenerdt(query);
        }
        data_pruebasrealizadas_temp.DataBind();
        gvantigeno.DataBind();
    }

    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
           guardarCeldas();
          


         
        }
    }

}