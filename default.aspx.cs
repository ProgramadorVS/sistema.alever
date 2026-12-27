using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

public partial class _default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
        {
           
            tbClave.TextMode = TextBoxMode.Password;
           
        }
        if (validausuario())
        {
            if (Session["Recepcion"].ToString() == "True")
            {
                Response.Redirect("~/ingresodepaciente.aspx", false);
            }
            else
            {
                Response.Redirect("~/expediente.aspx", false);
            }
        }
    }
    protected void btn_ingresar_Click(object sender, EventArgs e)
    {
        if (new clinica().val(tbClave.Text))
        {
            if (validausuario())
            {
               if (Session["Recepcion"].ToString() == "False")
               {
                 // es cualquier usuario menos recepcion
                   Response.Redirect("~/expediente.aspx", false);
               }
             else
              {
                   // es recepcion
                    Response.Redirect("~/ingresodepaciente.aspx");
               }
            }
            else
            {
                lb_error.Text = "El Usuario o Contraseña es incorrecto";
            }
        }
    }

    public Boolean validausuario()
    {
        Boolean usuario = false;
        //Seleccionar ultima insercion
        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {
            string unombre = tbUsuario.Text.Replace("'", "");
            string clave = tbClave.Text.Replace("'", "");
            string StrComando = " SELECT  U.Registro, U.Cuenta, U.Password, TU.idTipoUsuario, TU.TipoUsuario, TU.esRecepcion";
            StrComando +=" FROM  Usuarios AS U INNER JOIN";
            StrComando +="  Tbl__TiposUsuarios AS TU ON U.idTipoUsuario = TU.idTipoUsuario";
            StrComando+=" WHERE U.Cuenta='" + unombre + "' AND U.Password='" + clave + "'";
            
            SqlDataAdapter adapter = new SqlDataAdapter(StrComando,conexion);            
            DataSet datos = new DataSet();
            adapter.Fill(datos);
            if (datos.Tables[0].Rows.Count>0)
            {
                //Guardar Cookies
                if (cbox_recordardatos.Checked)
                {
                    HttpCookie agregarCookie = new HttpCookie("clinica", DateTime.Now.ToString());
                    agregarCookie.Values.Add("0", datos.Tables[0].Rows[0][0].ToString());//registro
                    agregarCookie.Values.Add("1", datos.Tables[0].Rows[0][1].ToString());//Nombre cuenta
                    agregarCookie.Values.Add("2", datos.Tables[0].Rows[0][2].ToString());//password
                    agregarCookie.Values.Add("3", datos.Tables[0].Rows[0][3].ToString());//idTipoUsuario
                    agregarCookie.Values.Add("4", datos.Tables[0].Rows[0][4].ToString());// Tipo usuario
                    agregarCookie.Values.Add("5", datos.Tables[0].Rows[0][5].ToString()); // Es recepcion

                    Response.Cookies.Add(agregarCookie);
                }
                //Guardar Session
                Session.Add("Registro", datos.Tables[0].Rows[0][0].ToString());
                Session.Add("Cuenta", datos.Tables[0].Rows[0][1].ToString());
                Session.Add("Password", datos.Tables[0].Rows[0][2].ToString());                
                Session.Add("idTipoUsuario", datos.Tables[0].Rows[0][3].ToString());
                Session.Add("TipoUsuario", datos.Tables[0].Rows[0][4].ToString());
                Session.Add("Recepcion", datos.Tables[0].Rows[0][5].ToString());
                usuario = true;
            }            
            //conexion.Close();
        }
        catch (Exception ex)
        {
            //conexion.Close();
            lb_error.Text = ex.Message;
        }
        return usuario;
    }
  
}