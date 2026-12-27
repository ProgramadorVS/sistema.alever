using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Data.SqlClient;
using System.Data;

public partial class archivomuertomasivo : System.Web.UI.Page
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
            string query = "";
            DateTime fecha;
            int x = 0;
            fecha =DateTime.ParseExact(txtexpeactivo.Text,"dd/MM/yyyy",null);

            query = "DELETE FROM TEMP_ArchivoMuerto";

            x = d.EjecutaComando(query);

            // pongo los pacientes activos con su fecha de ingreso en la tabla temporal
            query = "INSERT INTO TEMP_ArchivoMuerto (Expediente,Nombre,FechaIngreso)" +
                  " SELECT E.Expediente,E.Nombre,Cast(E.tFing as date) Fecha from Datos_generales E " +
                     "WHERE E.Borrado=0";

            x = d.EjecutaComando(query);


            // ahora actualizo esos pacientes con la fecha de la ultima consulta


            query = "UPDATE  TEMP_ArchivoMuerto SET FechaUltimaConsulta = cast(V.Consulta as date) " ;
            query+= " FROM  TEMP_ArchivoMuerto INNER JOIN " ;
            query+= "   V_UltimaConsulta AS V ON TEMP_ArchivoMuerto.Expediente = V.Expediente " ;
            x = d.EjecutaComando(query);
           

            // ahora le pongo la ultima vacuna

            query = "UPDATE       TEMP_ArchivoMuerto";
            query+= " SET                FechaUltimavacuna = cast(V.Vacuna as date)";
            query+= " FROM            TEMP_ArchivoMuerto INNER JOIN";
            query+= "  V_UltimaVacuna AS V ON TEMP_ArchivoMuerto.Expediente = V.Expediente";
            x = d.EjecutaComando(query);


      
           query = "SELECT count(*) FROM TEMP_ArchivoMuerto ";
           query += " WHERE ((FechaUltimaConsulta <= '" + fecha.ToString("dd/MM/yyyy") + "') AND (FechaUltimavacuna <= '" + fecha.ToString("dd/MM/yyyy") + "'))";
           query += " OR ((FechaUltimaConsulta <= '" + fecha.ToString("dd/MM/yyyy") + "') AND (FechaUltimavacuna IS NULL) )";
           query += " OR ((FechaUltimaConsulta IS NULL) AND (FechaUltimavacuna =  '" + fecha.ToString("dd/MM/yyyy") + "'))";
            this.lblTotales.Text = d.ObtenerInteger(query).ToString();
           //gvpacienteinactivo.DataBind();
           this.GV_ArchivoMuerto.DataBind();
            lb_error.Text = "";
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
    
        string xsql = "UPDATE       DG";
            xsql += " SET      Borrado = 1";
            xsql += " FROM            Datos_generales AS DG INNER JOIN";
            xsql += " TEMP_ArchivoMuerto AS AM ON DG.Expediente = AM.Expediente";
            xsql += " WHERE ((AM.FechaUltimaConsulta <= '" + this.txtexpeactivo.Text + "') AND (AM.FechaUltimavacuna <= '" + this.txtexpeactivo.Text + "'))";
            xsql += " OR ((AM.FechaUltimaConsulta <= '" + this.txtexpeactivo.Text + "') AND (AM.FechaUltimavacuna IS NULL) )";
            xsql += " OR ((AM.FechaUltimaConsulta IS NULL) AND (AM.FechaUltimavacuna =  '" + this.txtexpeactivo.Text + "'))";
            try
            {
                int x = d.EjecutaComando(xsql);
                cargarPacientes();
            }
            catch (Exception erro)
            {

                this.lb_error.Text = erro.Message.ToString();
            }
          

       
    }

    protected void txtexpeactivo_TextChanged(object sender, EventArgs e)
    {
        cargarPacientes();
    }
    protected void btnxls_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsToResponse();
    }
    protected void btnXLSX_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsxToResponse();
    }
}