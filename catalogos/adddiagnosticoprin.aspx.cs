using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class adddiagnosticoprin : System.Web.UI.Page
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
                Response.Redirect("diagnosticopricipal.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        } 
    }
    protected void btn_guardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtdiagnostico.Text != "")
            {
                datos d = new datos();
                d.obtenerdt("insert into Diagnosticos_secundarios (Diagnostico) values (UPPER('" + txtdiagnostico.Text + "'))");
            }
            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["con"] != null || Session["con"] != null)
                {
                    Response.Redirect("diagnosticopricipal.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
}