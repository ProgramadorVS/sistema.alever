using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

public partial class masterclinicapri : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
    }
    //protected void lbtn_nuevoexp_Click(object sender, EventArgs e)
    //{
    //    principal.mdlPopup.Show();
    //}
    
    //protected void lbtn_pacienteespera_Click(object sender, EventArgs e)
    //{
    //    data_pacientes.DataBind();
    //    grid_pacientes.DataBind();
    //    this.mdlPopupPaciente.Show();
    //}
    //protected void grid_pacientes_RowDataBound(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType == DataControlRowType.DataRow)
    //    {
    //        //e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
            
    //        //e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
    //        //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(this.grid_pacientes1, "Select$" + e.Row.RowIndex);
            
    //        //data_pacientes1.UpdateParameters["clave"].DefaultValue = grid_pacientes1.SelectedIndex.ToString();
    //        //data_pacientes1.UpdateParameters["estatus"].DefaultValue ="1";
    //        //data_pacientes1.Update();
    //        //data_pacientes1.DataBind();
    //        //grid_pacientes1.DataBind();

    //        //lbtn_nuevoexp.OnClientClick = "";
    //    } 
    //}
    //protected void brnAceptarPaicent_Click(object sender, EventArgs e)
    //{
                        
    //}
    //public void actulziad()
    //{
    //    data_pacientes.UpdateParameters["clave"].DefaultValue = grid_pacientes.SelectedIndex.ToString();
    //    data_pacientes.UpdateParameters["estatus"].DefaultValue = "1";
    //    data_pacientes.Update();   
    //}

    //protected void grid_pacientes_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    data_pacientes.UpdateParameters["clave"].DefaultValue = grid_pacientes.SelectedDataKey.Value.ToString();
    //    String paciente = grid_pacientes.SelectedDataKey.Value.ToString();
    //    data_pacientes.Update();
    //    Response.Redirect("~/fichaingreso.aspx?paciente=" + paciente);
    //}
    protected void lbmodificarexp_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/fichaingreso.aspx?exp=" + Session["exp"].ToString());
    }
    protected void lbtn_nuevaconsulta_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/consulta.aspx?exp=" + Session["exp"].ToString());
    }
    protected void ibtn_nuevopaciente_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/fichaingreso.aspx");
    }
    protected void lbtn_nuevopaci_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/fichaingreso.aspx");
    }
    protected void ibtn_pacienteespera_Click(object sender, ImageClickEventArgs e)
    {
        //'data_pacientes.DataBind();
        //'grid_pacientes.DataBind();
        //this.mdlPopupPaciente.Show();
        //Response.Redirect("~/fichaingreso.aspx");
    }
    protected void lbimprimir_Click(object sender, EventArgs e)
    {

    }
    protected void lbsalir_Click(object sender, EventArgs e)
    {

    }
    protected void lbtn_ficheingreso_Click(object sender, EventArgs e)
    {
        if (Session["exp"].ToString() != null)
        {
            Response.Redirect("~/repfichaingreso.aspx?exp=" + Session["exp"].ToString());
        }
        else
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "test", "<script>alert('No se ha seleccionado un Expediente');</script>");
        }
    }
    protected void lbtn_sintomasprinciales_Click(object sender, EventArgs e)
    {
        if (Session["exp"].ToString() != null)
        {
            Response.Redirect("~/repsintomaspricipales.aspx?exp=" + Session["exp"].ToString());
        }
        else
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "test", "<script>alert('No se ha seleccionado un Expediente');</script>");
        }
    }
}
