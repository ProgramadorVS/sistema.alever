using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
public partial class catVacunas : System.Web.UI.Page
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
        dato_Vacunas.DataBind();
        gvVacunas.DataBind();
    }



   

  
}