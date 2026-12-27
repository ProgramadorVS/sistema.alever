using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class reppacientesxfecha : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                txtffinal.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtfinicio.Text = DateTime.Now.ToString("dd/MM/yyyy");
                cantidad("");
                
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
        ReportViewer1.LocalReport.Refresh();
        cantidad("");
    }

    public void cantidad(string consulta)
    {
        datos d = new datos();
        string query = "Select count(*) FROM Vista_Pacienes Where (tFing>=Convert(date,'" + txtfinicio.Text + "',103) and tFing<=Convert(date,'" + txtffinal.Text + "',103))  ";
        //"SELECT count(*) FROM [Vista_Por_Dosis_Vacuna] WHERE TFecha>Convert(varchar,'" + txtfinicio.Text + "',103) and TFecha<Convert(varchar,'" + txtfinicio.Text + "',103) ";
        if (consulta != "")
        {
            query = consulta.Replace("*", "count(*)");
        }
        DataTable dt;
        dt = d.obtenerdt(query);
        if (dt.Rows.Count > 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }

    }
}