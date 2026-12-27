using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class reppordosis : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                txtffinal.Text = DateTime.Now.ToString("dd/MM/yyyy");
                txtfinicio.Text = DateTime.Now.AddMonths(1).ToString("dd/MM/yyyy");
                cantidad("");
                cargartipodosis();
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
        string allpyral = "";
        string alergoide = "";
        string tipo = "%";
        string query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) ";
        switch (ddldosis.SelectedValue)
        {
            case "Allpyral":
                allpyral = "1";
                query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                        " and Allpyral=1 ";
                break;
            case "Alergoide":
                alergoide = "1";
                query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                        " and Alergoide=1 ";
                break;
            //case "Acuosa":
            //    alergoide = "1";
            //    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>='" + txtfinicio.Text + "' and TFecha<='" + txtffinal.Text + "' " +
            //           " and Acuosa=1 ";
            //    break;
            //case "Oral":
            //    alergoide = "1";
            //    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>='" + txtfinicio.Text + "' and TFecha<='" + txtffinal.Text + "' " +
            //            " and Oral=1 ";
            //    break;
            //case "Nasal":
            //    alergoide = "1";
            //    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>='" + txtfinicio.Text + "' and TFecha<='" + txtffinal.Text + "' " +
            //            " and Nasal=1 ";
            //    break;
            default:
                tipo = ddldosis.SelectedValue;
                if (tipo.Trim() != "")
                {
                    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) " +
                            " and tipovacuna2 like '" + tipo + "%'  ";
                }
                if (tipo.Trim() == "Todas")
                {
                    query = "Select * FROM Vista_Por_Dosis_Vacuna Where TFecha>=convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103) ";
                }
                break;
        }
        SqlDataSource1.SelectCommand = query;
        SqlDataSource1.DataBind();
        ReportViewer1.LocalReport.Refresh();
        cantidad(query);
    }

    public void cargartipodosis()
    {
        DataTable dt = new DataTable();
        datos d = new datos();
        string query = "";
        query = "select distinct(fv.tipovacuna2) as tipo from Frascos_Vacunas fv group by fv.tipovacuna2 ";
               
        dt = d.obtenerdt(query);
        ddldosis.DataSource = dt;
        ddldosis.DataValueField = "tipo";
        ddldosis.DataTextField = "tipo";
        ddldosis.DataBind();

        //ddldosis.Items.Add(new ListItem("Alergoide", "Alergoide"));
        //ddldosis.Items.Add(new ListItem("Allpyral", "Allpyral"));
        ddldosis.Items.Add(new ListItem("Allpyral", "Allpyral"));
        ddldosis.Items.Add(new ListItem("Alergoide", "Alergoide"));
        ddldosis.Items.Add(new ListItem("Todas", "Todas"));

        ddldosis.SelectedValue = "Todas";

    }

    public void cantidad(string consulta)
    {
        datos d = new datos();
        string query = "Select count(*) FROM Vista_Por_Dosis_Vacuna Where TFecha>=Convert(date,'" + txtfinicio.Text + "',103) and TFecha<= Convert(date,'" + txtffinal.Text + "',103) ";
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