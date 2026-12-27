using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Data.SqlClient;
using System.Data;

public partial class replistapacientes : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {
       // datos dati = new datos();
       // xultimaBoton = dati.ObtenerInteger("SELECT MAX(Vacuna) FROM Frascos_Vacunas");
       
      
        cantidad();
    }

    public void cantidad()
    {
        datos d = new datos();
        string query = "SELECT count(*) FROM [Vista_Pacienes] WHERE estatus LIKE '" + this.ddlstatus.SelectedValue + "'";
            ;
        DataTable dt;
        dt = d.obtenerdt(query);
        if (dt.Rows.Count > 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }

    }


    protected void GV_Vacunas_Load(object sender, EventArgs e)
    {
      
    }

    
    protected void btnxls_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsToResponse();
    }
    protected void btnXLSX_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsxToResponse();
    }
   


  
    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        cantidad();

    }
}