using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class archivomuerto : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!this.Page.IsPostBack)
        {
            cargarPacientes();
        }
    }
    public void cargarPacientes()
    {
        try
        {   
         
            datos d = new datos();

            bltotalpacientesinactivos.Text="Total de Inactivos: "+d.obtenerdt("SELECT count(Expediente) FROM Datos_generales where Borrado=1").Rows[0][0].ToString();
            bltotalpacientesactivos.Text = "Total de Activos: " + d.obtenerdt("SELECT count(Expediente) FROM Datos_generales where Borrado=0").Rows[0][0].ToString();
            bltotal.Text = "Total: " + d.obtenerdt("SELECT count(Expediente) FROM Datos_generales").Rows[0][0].ToString();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    
    protected void ibtnbuscaractivo_Click(object sender, ImageClickEventArgs e)
    {
        cargarPacientes();
    }
    protected void ibtnbuscarinactivo_Click(object sender, ImageClickEventArgs e)   
    {
        cargarPacientes();
    }
    protected void btnregresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/expediente.aspx");
    }
   

    protected void btnactulizar_Click(object sender, EventArgs e)
    {
        datos d = new datos();
        string exp = "";
        foreach (GridViewRow row in gvpacienteinactivo.Rows)
        {
            CheckBox check = row.FindControl("chkSelectioninactivo") as CheckBox;
            if (!check.Checked)
            {
                //Ex.:
                //variable= Convert.ToInt(row.Cells[1].Text);                
              //  exp = gvpacienteinactivo.Rows[row.RowIndex].Cells[0].Text;
                exp = gvpacienteinactivo.DataKeys[row.RowIndex][0].ToString();
                DataTable dt = new DataTable();
                dt = d.obtenerdt("Update Datos_generales set Borrado=0 where Expediente=" + exp);
            }
        }
        foreach (GridViewRow row in gvpacienteactivo.Rows)
        {
            CheckBox check = row.FindControl("chkSelectionactivo") as CheckBox;
            if (check.Checked)
            {
                //Ex.:
                //variable= Convert.ToInt(row.Cells[1].Text);
              //  exp = gvpacienteactivo.Rows[row.RowIndex].Cells[0].Text;
             
                //
               
                // string xval = gr.Cells[1].Text;
                exp = gvpacienteactivo.DataKeys[row.RowIndex][0].ToString();

                //
                
                
                DataTable dt = new DataTable();
                dt = d.obtenerdt("Update Datos_generales set Borrado=1 where Expediente=" + exp);
            }
        }
        gvpacienteinactivo.DataBind();
        gvpacienteactivo.DataBind();
        cargarPacientes();
    }
    protected void txtnombreinactivo_TextChanged(object sender, EventArgs e)
    {
        cargarPacientes();
    }
    protected void txtnombreactivo_TextChanged(object sender, EventArgs e)
    {
        cargarPacientes();
    }
}