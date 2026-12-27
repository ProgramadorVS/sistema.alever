using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class repasistenteporvacuna : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                txtffinal.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtfinicio.Text = DateTime.Now.AddMonths(1).ToString("dd/MM/yyyy");
                //cantidad("");
                cargartipofrasco();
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
       
        string tipo = "%";
        string query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) ";
        switch (ddldosis.SelectedValue)
        {
            //case "Allpyral":
            //    allpyral = "1";
            //    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>='" + txtfinicio.Text + "' and TFecha<='" + txtffinal.Text + "' " +
            //            " and Allpyral=1 ";
            //    break;
            //case "Alergoide":
            //    alergoide = "1";
            //    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>='" + txtfinicio.Text + "' and TFecha<='" + txtffinal.Text + "' " +
            //            " and Alergoide=1 ";
            //    break;
            case "Acuosa":

                query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                       " and Acuosa=1 ";
                break;
            case "Oral":

                query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                        " and Oral=1 ";
                break;
            case "Nasal":

                query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                        " and Nasal=1 ";
                break;
            default:
                tipo = ddldosis.SelectedValue;
                if (tipo.Trim() != "")
                {
                    query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                            " and tipovacuna1 like '" + tipo + "%' ";
                }
                if (tipo.Trim() == "Todos")
                {
                    query = "Select * FROM Vista_Por_Frasco_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) ";
                }
                break;
        }
        SqlDataSource1.SelectCommand = query;
        SqlDataSource1.DataBind();
        ReportViewer1.DataBind();
        ReportViewer1.LocalReport.Refresh();
        cantidad(query);
    }
    public void cargartipofrasco()
    {
        DataTable dt = new DataTable();
        datos d = new datos();
        string query = "";
        query = "select distinct(fv.tipovacuna1) as tipo from Frascos_Vacunas fv group by fv.tipovacuna1 ";
        dt = d.obtenerdt(query);
        ddldosis.DataSource = dt;
        ddldosis.DataValueField = "tipo";
        ddldosis.DataTextField = "tipo";
        ddldosis.DataBind();

        //ddldosis.Items.Add(new ListItem("Alergoide", "Alergoide"));
        //ddldosis.Items.Add(new ListItem("Allpyral", "Allpyral"));
        ddldosis.Items.Add(new ListItem("Acuosa", "Acuosa"));
        ddldosis.Items.Add(new ListItem("Oral", "Oral"));
        ddldosis.Items.Add(new ListItem("Nasal", "Nasal"));
        ddldosis.Items.Add(new ListItem("Todos", "Todos"));

        ddldosis.SelectedValue = "Todos";

    }
    public void cantidad(string consulta)
    {
        datos d = new datos();
        string query = "Select count(*) FROM Vista_Por_Frasco_Vacuna Where TFecha>=Convert(date,'" + txtfinicio.Text + "',103) and TFecha<= Convert(date,'" + txtffinal.Text + "',103) ";
        //"SELECT count(*) FROM [Vista_Por_Dosis_Vacuna] WHERE TFecha>=Convert(varchar,'" + txtfinicio.Text + "',103) and TFecha<=Convert(varchar,'" + txtfinicio.Text + "',103) ";
        if (consulta != "")
        {
            query = consulta.Replace("*", "count(*)");
        }
        DataTable dt;
        dt = d.obtenerdt(query);
        if (dt.Rows.Count >= 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }

    }
}