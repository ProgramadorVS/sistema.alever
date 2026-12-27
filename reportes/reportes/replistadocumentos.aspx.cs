using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Data.SqlClient;
using System.Data;
using Microsoft.Reporting.WebForms;

public partial class replistadocumentos : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {

      

        cantidad();
    }

    public void cantidad()
    {
        datos d = new datos();
        string query = " SELECT     count(*)";
        query += " FROM         V_DocumentosFirmados";
        query +=" WHERE     (firmado LIKE '" + this.ddlstatus.SelectedValue + "')";

        DataTable dt;
        dt = d.obtenerdt(query);
        if (dt.Rows.Count > 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }

    }


   protected string GetUrlAviso(string clave, string nombre)
   {
    // Construir la URL de la página con el parámetro de la clave
       return "../expediente/AvisoPrivacidad.aspx?tipo=avi&Nombre=" + nombre + "&Expediente=" + clave;
   }


   protected string GetUrlConsentimiento(string clave, string nombre)
   {
       // Construir la URL de la página con el parámetro de la clave
       return "../expediente/AvisoPrivacidad.aspx?tipo=con&Nombre=" + nombre + "&Expediente=" + clave;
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