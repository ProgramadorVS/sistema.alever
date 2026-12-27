using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class catexamenes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }    
    protected void SqlDataSource1_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }  
        dato_gabs.DataBind();
        gvgabs.DataBind();
    }
    protected void SqlDataSource1_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }        
        dato_gabs.DataBind();
        gvgabs.DataBind();
    }
    
    protected void SqlDataSource2_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_labs.DataBind();
        gvlabs.DataBind();
    }
    protected void SqlDataSource2_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }        
        dato_labs.DataBind();
        gvlabs.DataBind();
    }
    
    protected void SqlDataSource3_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_otros.DataBind();
        gvotros.DataBind();
    }
    protected void SqlDataSource3_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_otros.DataBind();
        gvotros.DataBind();
    }
    protected void dato_gabs_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_gabs.DataBind();
        gvgabs.DataBind();
 
    }
    protected void SqlDataSource1_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al Actualizar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_gabs.DataBind();
        gvgabs.DataBind();
    }
    protected void dato_labs_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_labs.DataBind();
        gvlabs.DataBind();
    }
    protected void dato_otros_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_otros.DataBind();
        gvotros.DataBind();
    }
    protected void SqlDataSource3_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }
        dato_otros.DataBind();
        gvotros.DataBind();
    }
}