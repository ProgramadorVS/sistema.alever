using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using System.Data.SqlClient;
using System.Data;
public partial class ListaVacunas : System.Web.UI.Page
{

    int xultimaBoton = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            this.txtDel.Text = DateTime.Now.ToShortDateString();
            this.txtAl.Text = DateTime.Now.ToShortDateString();
           
        }
        cantidad();
        datos dati = new datos();
        xultimaBoton = dati.ObtenerInteger("SELECT MAX(Vacuna) FROM Frascos_Vacunas");
       // this.lbcount.Text = this.GV_Vacunas.VisibleRowCount.ToString();
    }

    protected bool EsUltimo(int xVacuna) 
    {
        return false;
    }

    protected void GV_Vacunas_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
    {
       // Session["Vacuna"] = e.VisibleIndex;
    }
    protected void GVDetalleVacuna_BeforePerformDataSelect(object sender, EventArgs e)
    {
        int xVacuna = Convert.ToInt32(((ASPxGridView)sender).GetMasterRowKeyValue());
        Session["Vacuna"] = xVacuna;
    }
    protected void btnxls_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsToResponse();
    }
    protected void btnXLSX_Click(object sender, EventArgs e)
    {
        gridExport.WriteXlsxToResponse();
    }
   


  


  
    protected void GV_Vacunas_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
    {
         int x  = Convert.ToInt32(e.KeyValue);
         Session["xVacuna"] = x;



    }
    protected void GV_Vacunas_RowDeleted(object sender, DevExpress.Web.Data.ASPxDataDeletedEventArgs e)
    {
        datos dati = new datos();
        xultimaBoton = dati.ObtenerInteger("SELECT MAX(Vacuna) FROM Frascos_Vacunas");
    }
    protected void btnActualizar_Click(object sender, EventArgs e)
    {
       cantidad();
    }

    public void cantidad()
    {
        datos d = new datos();
        string query = "SELECT count(*) FROM Frascos_Vacunas INNER JOIN Datos_generales ON Frascos_Vacunas.Expediente = Datos_generales.Expediente INNER JOIN Usuarios ON Frascos_Vacunas.Usuario = Usuarios.Registro ";

        query += " WHERE Frascos_Vacunas.TFecha >= Convert(date,'" + txtDel.Text + "',103) AND Frascos_Vacunas.TFecha <= Convert(date,'" + txtAl.Text + "',103) ";
        DataTable dt;
        dt = d.obtenerdt(query);
        if (dt.Rows.Count > 0)
        {
            //lbcantidad.Text = lbcantidad.Text;
            lbcount.Text = dt.Rows[0][0].ToString();
        }

    }



    protected void GV_Vacunas_CustomButtonCallback(object sender, ASPxGridViewCustomButtonCallbackEventArgs e)
    {
        int rowIndex = e.VisibleIndex;
        object dataKey = GV_Vacunas.GetRowValues(rowIndex, "Vacuna"); // Reemplaza "ID" con el nombre de la columna que contiene el identificador único

        if (e.ButtonID == "CustomEdit")
        {
            // Inicia el modo de edición para la fila específica
          // GV_Vacunas.StartEditRow(rowIndex);
            GV_Vacunas.StartEdit(rowIndex);
        }
  
    }



    protected void GV_Vacunas_HtmlDataCellPrepared(object sender, ASPxGridViewTableDataCellEventArgs e)
    {


        
            if (e.DataColumn.Caption == "Borrar")
            {

                if (Convert.ToInt32(Session["xVacuna"]) == xultimaBoton)
                {
                    e.Cell.Controls[0].Visible = true;

                }
                 else
                {
                    e.Cell.Controls[0].Visible = false;
                }
             }
       


    }
}