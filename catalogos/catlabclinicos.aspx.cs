using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class catlabclinicos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void dato_laboratorios_Updated(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al Actualizar, Verificar relaciones " + e.Exception.Message;
        }
        dato_labs.DataBind();
        gvlaboratios.DataBind();
    }
    protected void dato_laboratorios_Inserted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al insertar, Verificar relaciones " + e.Exception.Message;
        }
        dato_labs.DataBind();
        gvlaboratios.DataBind();
    }
    protected void dato_laboratorios_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }
        
        dato_labs.DataBind();
        gvlaboratios.DataBind();
    }
    protected void dato_labs_Deleted(object sender, SqlDataSourceStatusEventArgs e)
    {
        if (e.Exception != null)
        {
            lb_error.Text = "Problemas al eliminar, Verificar relaciones " + e.Exception.Message;
        }
        
        dato_labs.DataBind();
        gvlaboratios.DataBind();
    }
}