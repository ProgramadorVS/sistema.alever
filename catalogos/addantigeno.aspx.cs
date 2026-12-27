using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class addantigeno : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            cargarantigenos("");
        }
    }
    protected void btn_regresar_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["con"] != null || Session["con"] != null)
            {
                Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
            }
        }
    }
    protected void btn_guardar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtantigeno.Text != "")
            {
                datos d = new datos();
                string normal = regresaBit(cbNormales.Checked);
                string adicional = regresaBit(cbAdicionales.Checked);
                string alimentos = regresaBit(cbAlimentos.Checked);
                d.obtenerdt("insert into Pruebas_Cutaneas (Nombre,Normal,Adicional,Alimentos) values (UPPER('" + txtantigeno.Text + "')," + normal + "," + adicional + "," + alimentos + ")");
            }
            if (Request.QueryString["exp"] != null)
            {
                if (Request.QueryString["con"] != null || Session["con"] != null)
                {
                    Response.Redirect("consultas.aspx?exp=" + Request.QueryString["exp"] + "&con=" + Request.QueryString["con"]);
                }
            }
        }
         catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    protected void ibtnbuscar_Click(object sender, ImageClickEventArgs e)
    {
        cargarantigenos(txtnombreantigeno.Text);
    }
    public void cargarantigenos(string nombre)
    {
        try
        {
            string query = "SELECT Clave,Nombre,Normal,Adicional,Alimentos FROM Pruebas_Cutaneas where Nombre like '"+nombre+"%' ";
            datos d = new datos();
            gvantigenos.DataSource = d.obtenerdt(query);
            gvantigenos.DataBind();
            if (gvantigenos.Rows.Count > 0)
            limpiar();
            {
                //gvpacienteactivo.Rows[0].Width = 200;
                //gvpacienteactivo.Rows[1].Width = 200;
            }            
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public Boolean regresaBoolean(string valor)
    {
        Boolean regresar = false;
        if (valor == "1")
        {
            regresar = true;
        }
        else
        {
            regresar = false;
        }
        return regresar;
    }
    public string regresaBit(Boolean valor)
    {
        string regresar = "0";
        if (valor)
        {
            regresar = "1";
        }
        else
        {
            regresar = "0";
        }
        return regresar;
    }
   
    protected void gvantigenos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName=="eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument.ToString());
            string clave = gvantigenos.Rows[index].Cells[5].Text;
            try
            {
                string query = "delete from Pruebas_Cutaneas where Clave=" + clave;
                datos d = new datos();                
                d.obtenerdt(query);
                cargarantigenos("");
                limpiar();
            }
            catch (Exception ex)
            {
                lb_error.Text = ex.Message;
            }
        }
        //If e.CommandName = "descargarPdf" Then            '
        //    ' Se obtiene indice de la row seleccionada            '
        //    Dim index As Integer = Convert.ToInt32(e.CommandArgument)
        //    '' Obtengo el id de la entidad que se esta editando
        //    ' en este caso de la entidad Person
        //    '
        //    Dim referencia As String = Convert.ToString(gv_cgastos.DataKeys(index).Values(1))
        //    Dim cuenta As String = Convert.ToString(gv_cgastos.DataKeys(index).Values(0))

        //    Dim link As String = "http://rkzego.no-ip.org/track/pdf.aspx?ref=" & referencia & "&cg=" & cuenta & "&rep=O:\" & referencia & "&tipo=E&token=14215235frde56685532d4"
        //    Response.Redirect(link)
        //Else
        //    Dim index As Integer = Convert.ToInt32(e.CommandArgument)
        //    '' Obtengo el id de la entidad que se esta editando
        //    ' en este caso de la entidad Person
        //    '
        //    Dim referencia As String = Convert.ToString(gv_cgastos.DataKeys(index).Values(1))
        //    Dim cuenta As String = Convert.ToString(gv_cgastos.DataKeys(index).Values(0))

        //    Dim link As String = "http://rkzego.no-ip.org/track/pdf.aspx?ref=" & referencia & "&cg=" & cuenta & "&rep=O:\" & referencia & "&tipo=X&token=14215235frde56685532d4"
        //    Response.Redirect(link)
        //
    }
    public void limpiar()
    {
        lb_error.Text = "";
        cbNormales.Checked=false;
        cbAdicionales.Checked=false;
        cbAlimentos.Checked=false;
        txtnombreantigeno.Text = "";
        txtantigeno.Text = "";
    }
}