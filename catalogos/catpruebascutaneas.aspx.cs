using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class catpruebascutaneas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void SqlDataSource1_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al Actualizar, Verificar relaciones "; // +e.Exception.Message;
        }
        else
        {
            dato_pruebascut.DataBind();
            gvpruebascut.DataBind();
        }
    }
    protected void SqlDataSource1_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al insertar, Verificar relaciones "; // +e.Exception.Message;
        }
        else
        {
            dato_pruebascut.DataBind();
            gvpruebascut.DataBind();
        }
    }
    protected void SqlDataSource1_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; //+ e.Exception.Message;
        }
        else
        {
            dato_pruebascut.DataBind();
            gvpruebascut.DataBind();
        }

    }
    protected void dato_pruebascut_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            e.ExceptionHandled = true;
            lb_error.Text = "Problemas al eliminar, Verificar relaciones "; // +e.Exception.Message;
        }        
        dato_pruebascut.DataBind();
        gvpruebascut.DataBind();
        
    }
}