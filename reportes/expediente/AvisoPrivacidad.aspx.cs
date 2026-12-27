using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using Microsoft.Reporting.WebForms;

public partial class AvisoPrivacidad : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {


        if (!IsPostBack)
        {

            // Obtiene el valor del parámetro
            string xExpediente = Request.QueryString["Expediente"];

            string xNombre = Request.QueryString["Nombre"];

            this.lblPaciente.Text = "Paciente: " + xNombre;
            // ReportViewer1.LocalReport.EnableExternalImages = true;
            string xTipo = Request.QueryString["tipo"];

            if (xTipo == "avi")
            {
                ReportViewer1.LocalReport.ReportPath = @"informes\expediente\AvisoPrivacidad2.rdlc";
                this.ReportViewer1.Height = 800;
            }
            else
            {
                ReportViewer1.LocalReport.ReportPath = @"informes\expediente\Consentimiento.rdlc";
                this.ReportViewer1.Height = 1930;
            }
            
             // inicio se requiere obtener la ruta donde estan las imagenes


            datos c = new datos();

            string xsql = "SELECT RutaFirmaServer FROM Tbl__Parametros WHERE idParametro=1";
            string xRutaFirmaServer = c.ObtenerString(xsql);


            string RutaImagen = xRutaFirmaServer + xExpediente + ".png";


             ReportParameter parameter = new ReportParameter("RutaImagen", RutaImagen,true);
             ReportViewer1.LocalReport.SetParameters(parameter);
             ReportViewer1.LocalReport.Refresh();

           
        }
        
       
    }

    
    protected void BtnAviso_Click(object sender, EventArgs e)
    {
       
            ReportViewer1.LocalReport.ReportPath = @"informes\expediente\AvisoPrivacidad2.rdlc";
       



        // Obtiene el valor del parámetro
        string RutaImagen = Request.QueryString["Expediente"];


        RutaImagen = @"file:D:\Dropbox\Firmas\" + RutaImagen + ".png";

        this.ReportViewer1.Height = 800;
        ReportParameter parameter = new ReportParameter("RutaImagen", RutaImagen, true);
        ReportViewer1.LocalReport.SetParameters(parameter);
        ReportViewer1.LocalReport.Refresh();
    }


    protected void BtnConsenti_Click(object sender, EventArgs e)
    {
        // ReportViewer1.LocalReport.EnableExternalImages = true;


        this.ReportViewer1.Height = 1930;
            ReportViewer1.LocalReport.ReportPath = @"informes\expediente\Consentimiento.rdlc";
        



        // Obtiene el valor del parámetro
        string RutaImagen = Request.QueryString["Expediente"];


        RutaImagen = @"file:D:\Dropbox\Firmas\" + RutaImagen + ".png";


        ReportParameter parameter = new ReportParameter("RutaImagen", RutaImagen, true);
        ReportViewer1.LocalReport.SetParameters(parameter);
        ReportViewer1.LocalReport.Refresh();
    }

    

}
