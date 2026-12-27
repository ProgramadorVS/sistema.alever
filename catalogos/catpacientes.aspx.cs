using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class catpacientes : System.Web.UI.Page
{


    protected void gvpacientes_RowDeleted(object sender, GridViewDeletedEventArgs e)
    {
        // Display whether the delete operation succeeded.
        if (e.Exception == null)
        {
            this.lb_error.Visible = false;
        }
        else
        {
            this.lb_error.Visible = true;
            this.lb_error.Text = "****No se puede borrar el paciente porque ya fue usado";
            e.ExceptionHandled = true;
        }

    }
}