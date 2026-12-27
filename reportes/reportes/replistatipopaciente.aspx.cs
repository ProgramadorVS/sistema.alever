using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class replistatipopaciente : System.Web.UI.Page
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
                empresas();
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
        string empresa = "";
        if (ddltipopaciente.SelectedItem.Text!="Todos")
        {
            empresa = " and Empresa like '" + ddltipopaciente.SelectedItem.Text + "%' ";
        }
        string query = "SELECT * FROM [Vista_Pacienes] WHERE (([tFing] > Convert(date,'" + txtfinicio.Text + "',103)) AND ([tFing] < Convert(date,'" + txtffinal.Text + "',103))) "+ empresa;
        SqlDataSource1.SelectCommand = query;
        SqlDataSource1.DataBind();
        ReportViewer1.LocalReport.Refresh();
        cantidad(query);
    }
    public void cargarddltipo()
    {

    }
    public void cantidad(string consulta)
    {
        datos d = new datos();
        string query = "Select count(*) FROM Vista_Pacienes Where tFing>Convert(date,'" + txtfinicio.Text + "',103) and tFing<Convert(date,'" + txtffinal.Text + "',103) ";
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
    public void empresas()
    {
        DataTable dt = new DataTable();
        datos d = new datos();
        string query = "";
        query = "SELECT [Empresa] FROM [Tipo_paciente] group by Empresa ";
        dt = d.obtenerdt(query);
        ddltipopaciente.DataSource = dt;
        ddltipopaciente.DataValueField = "Empresa";
        ddltipopaciente.DataTextField = "Empresa";
        ddltipopaciente.DataBind();

        ddltipopaciente.Items.Add(new ListItem("Todos", "Todos"));
        ddltipopaciente.SelectedValue = "Todos";
    }
}