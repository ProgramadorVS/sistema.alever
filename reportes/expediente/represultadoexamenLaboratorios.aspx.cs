using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class represultadoexamenLaboratorios : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string xfecha = DateTime.Now.ToString("dd/MM/yyyy");
        try
        {
          
            string xsql = "";
            xsql = "SELECT CONVERT (varchar, FechaCaptura, 103) AS FechaCaptura FROM Vista_Resultados_ExamenesLaboratorios AS V WHERE (Expediente = " + Request.QueryString["exp"].ToString() + ") ORDER BY  FechaCaptura DESC";
            DataTable dt = new DataTable();
            dt = new datos().obtenerdt(xsql);
                    if (dt.Rows.Count>0){ xfecha =dt.Rows[0][0].ToString();}
                   
       
        if (Request.QueryString["FechaCaptura"].ToString() != null || Request.QueryString["FechaCaptura"].ToString().Length != 0)
        {
            this.lblFecha.Text = "Fecha de Examen de Laboratorio: " + Request.QueryString["FechaCaptura"].ToString();
        }
        else
        {

            Response.Redirect("represultadoexamenLaboratorio.aspx?exp=" + Request.QueryString["exp"].ToString() + "&FechaCaptura=" + xfecha, false);
            this.lblFecha.Text = "Fecha de Examen de Laboratorio: " + Request.QueryString["FechaCaptura"].ToString();
       
        }
        }
        catch (Exception)
        {

            Response.Redirect("represultadoexamenLaboratorio.aspx?exp=" + Request.QueryString["exp"].ToString() + "&FechaCaptura=" + xfecha , false);
        }
    }
 
    protected void DDFecha_SelectedIndexChanged1(object sender, EventArgs e)
    {
     
    }
    protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
         Response.Redirect("represultadoexamenLaboratorio.aspx?exp=" + Request.QueryString["exp"].ToString() + "&FechaCaptura=" + this.ListBox1.SelectedValue, false);
    }

   
}