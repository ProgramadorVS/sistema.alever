using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addexamengab : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btn_regresar_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    protected void btn_guardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtantigeno.Text != "")
            {
                datos d = new datos();
                d.obtenerdt("insert into Pruebas_Cutaneas (Nombre) values (UPPER('" + txtantigeno.Text + "'))");
            }
            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["con"] != null || Session["con"] != null)
                {
                    Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
                }
            }
        }
         catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void cargarExaGabinete()
    {
        string query = "SELECT Clave,Examen FROM Examenes_Gabinete order by Examen";
        datos d = new datos();
        gvexamengab.DataSource=d.obtenerdt(query);
        gvexamengab.DataBind();
    }
    protected void gvexamengab_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
}