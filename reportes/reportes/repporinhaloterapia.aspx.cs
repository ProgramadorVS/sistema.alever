using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Data.SqlClient;
using System.Data;

public partial class repporinhaloterapia : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            this.txtfinicio.Text = DateTime.Now.ToShortDateString();
            this.txtffinal.Text = DateTime.Now.ToShortDateString();
        }
      
        cantidad();
    }

    public void cantidad()
    {
        datos d = new datos();
        string query = "Select count(*) FROM Notas_Evolucion Where TFecha>=Convert(date,'" + txtfinicio.Text + "',103) and TFecha<=Convert(date,'" + txtffinal.Text + "',103)  AND inhaloterapia=1";
        //"SELECT count(*) FROM [Vista_Por_Dosis_Vacuna] WHERE TFecha>Convert(varchar,'" + txtfinicio.Text + "',103) and TFecha<Convert(varchar,'" + txtfinicio.Text + "',103) ";
      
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