using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class catusuarios : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void guardarUsuario()
    {
        datos d = new datos();
        string Cuenta, Password;
        Cuenta = txtcuenta.Text;
        Password = txtpass.Text;
       
        string query = "INSERT INTO [Usuarios] ([Cuenta], [Password], idTipoUsuario,NombreUsuario) " +
                        " VALUES ('"+Cuenta+"', '"+Password+"'," + this.lstTipousuario.SelectedValue + ",'" + this.txtNombreUsuario.Text + "') ";        
        d.obtenerdt(query);
      
        limpar();
    }

    protected void btn_guardar_Click(object sender, EventArgs e)
    {
        guardarUsuario();
        this.gvListadoUsuarios.DataBind();
    }
    protected void btn_regresar_Click(object sender, EventArgs e)
    {
        limpar();
    }
    public void limpar()
    {
        txtcuenta.Text = "";
        txtpass.Text = "";
        txtpass2.Text = "";
        this.lstTipousuario.SelectedIndex = -1;
    }
 
}