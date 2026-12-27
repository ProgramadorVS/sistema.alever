using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class reparchivomuertoing : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
               txtffinal.Text = DateTime.Now.ToString("dd/MM/yyyy");
               txtfinicio.Text = DateTime.Now.AddMonths(1).ToString("dd/MM/yyyy");
                cantidad();
            }
            
            
        }
        catch (Exception ex)
        {
            //lb_error.Text = ex.Message;
        }
    }

    protected void btnregresar_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null)
            {
                Response.Redirect("expediente.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
            Response.Redirect("expediente.aspx?exp=" + Request.QueryString["exp"]);
        }
        else
        {
            Response.Redirect("expediente.aspx?exp=" + Request.QueryString["exp"]);
        }
    }
    protected void btngenerar_Click(object sender, EventArgs e)
    {
        SqlDataSource1.DataBind();
        ReportViewer1.DataBind();
        ReportViewer1.LocalReport.Refresh();
        cantidad();
    }
    public void cantidad()
    {
        datos d = new datos();
        string query = "SELECT count(*) FROM [Vista_Archivo_Muerto]";
        DataTable dt;
        dt=d.obtenerdt(query);
        lbcount.Text = "0";
        if (dt.Rows.Count > 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }
        
    }   

    protected void lbtn_reparchivomuerto_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/reportes/reportes/reparchivomuertoing.aspx");
    }
}