using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class catgrupoexamenes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btnactulizar_Click(object sender, EventArgs e)
    {
        datos d = new datos();
        string Grupo = lbnogrupolab.Text;
        string Examen = ddlexamenlab.SelectedValue;
        string query = "insert into Examenes_Laboratorio_Grupo (Grupo,Examen) values ("+Grupo+","+Examen+") ";
        d.obtenerdt(query);
        dato_exanogruplabs.DataBind();
        ddlexamenlab.DataBind();
        SqlDataSource4.DataBind();
        GridView2.DataBind();
    }
    protected void gvgrupoexamenes_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ddlexamenes.SelectedValue = gvgrupoexamenes.SelectedDataKey.Value.ToString();
        lbgrupoexagab.Text = gvgrupoexamenes.SelectedRow.Cells[2].Text;
        lbnogrupoexagab.Text = gvgrupoexamenes.SelectedDataKey.Value.ToString();
    }
    protected void btnguardarexagab_Click(object sender, EventArgs e)
    {
        datos d = new datos();
        string Grupo = lbnogrupoexagab.Text;
        string Examen = ddlexamenes.SelectedValue;
        string query = "insert into Examenes_Gabinete_Grupo (Grupo,Examen) values (" + Grupo + "," + Examen + ") ";
        d.obtenerdt(query);
        datos_exagab.DataBind();
        ddlexamenes.DataBind();
        datos_exagrupoexagab.DataBind();
        gvexaengruposgab.DataBind();
    }

    protected void gvgruposexalabs_SelectedIndexChanged(object sender, EventArgs e)
    {
        //ddlexamenes.SelectedValue = gvgrupoexamenes.SelectedDataKey.Value.ToString();
        lbgrupolab.Text = gvgruposexalabs.SelectedRow.Cells[2].Text;
        lbnogrupolab.Text = gvgruposexalabs.SelectedDataKey.Value.ToString();
    }
    
    protected void datos_exagrupoexagab_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {        
        //dato_exanogruplabs.DataBind();
        //ddlexamenlab.DataBind();

        //SqlDataSource4.DataBind();
        //GridView2.DataBind();

        datos_exagrupoexagab.DataBind();
        gvexaengruposgab.DataBind();

        datos_exagab.DataBind();
        ddlexamenes.DataBind();

    }

    protected void SqlDataSource4_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        //dato_exanogruplabs.DataBind();
        //ddlexamenlab.DataBind();

        //SqlDataSource4.DataBind();
        //GridView2.DataBind();

        dato_exanogruplabs.DataBind();
        ddlexamenlab.DataBind();

        SqlDataSource4.DataBind();
        GridView2.DataBind();
    }
    protected void SqlDataSource1_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }
       
            dato_grupoexamenes.DataBind();
            gvgrupoexamenes.DataBind();
      
    }
    protected void SqlDataSource2_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }        
        SqlDataSource3.DataBind();
        gvgruposexalabs.DataBind();     
    }
    protected void SqlDataSource1_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }
        dato_grupoexamenes.DataBind();
        gvgrupoexamenes.DataBind();
    }
    protected void SqlDataSource2_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }
        SqlDataSource3.DataBind();
        gvgruposexalabs.DataBind();
    }
    protected void SqlDataSource1_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al insertar, Verificar ID" + e.Exception.Message;
        }
        else
        {
            dato_grupoexamenes.DataBind();
            gvgrupoexamenes.DataBind();
        }
    }
    protected void SqlDataSource2_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al insertar, Verificar ID" + e.Exception.Message;
        }
        else {
            gvgruposexalabs.DataBind();
            SqlDataSource3.DataBind();
        }
    }
}