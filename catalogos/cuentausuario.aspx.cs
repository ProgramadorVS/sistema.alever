using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class cuentausuario : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void btn_guardar_Click(object sender, EventArgs e)
    {
        guardarUsuario();
    }
    protected void btn_regresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/expediente.aspx");
    }
    public void guardarUsuario()
    {
        datos d = new datos();
        string Cuenta = "";
        string Password="";
        if (Session["Cuenta"]!=null)
        {
            Cuenta = Session["Cuenta"].ToString();
        }
        Password = txtpass.Text;
        if (Cuenta != "")
        {
            string query = "UPDATE [Usuarios] SET Password = '" + Password + "' WHERE Cuenta='" + Cuenta + "' ";
            d.obtenerdt(query);
            lb_error.Text = "Se a cambiado la contraseña exitosamente";
        }
    }
}