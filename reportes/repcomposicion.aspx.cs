using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Threading;

public partial class repcomposicion : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            actualizarVariable();
            Timer1.Enabled = true;
        }
    }
    protected void timer_Ticked(object sender, EventArgs e)
    {
        //lblActualizar.Text = "Actualizamos " + VariableAuxiliar;
        //updProgreso.Update();
        if (actualizarVariable())
        {
            datos_compo.DataBind();
            ReportViewer1.DataBind();
            ReportViewer1.LocalReport.Refresh();
            updActulizar.Update();
        }
    }


    public bool actualizarVariable()
    {
        bool regresar = false;
        datos d = new datos();
        DataTable dt = new DataTable();
        dt = d.obtenerdt(" select top 1 Vacuna, NFechaPreparado from Frascos_vacunas Where Recepcion=0 " + 
                            " Group By Vacuna,NFechaPreparado,Hora order by NFechaPreparado desc  ,vacuna desc");
        if (dt.Rows.Count > 0)
        {
            Session["vac_composicion"] = dt.Rows[0][0].ToString();
            regresar = true;
        }
        return regresar;
    }
}