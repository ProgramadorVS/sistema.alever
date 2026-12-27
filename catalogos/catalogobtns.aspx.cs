using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class catalogobtns : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected int Cint(bool xval) {
        if (xval == true)
        {
            return 1;
        }
        else {
            return 0;
        }
        
    }
    protected void chkPermiso_CheckedChanged(object sender, EventArgs e)
    {
        try
        {


            this.lblerror.Text = "";

            // obtener el idmenu
            int idmenuusuario = 0;
            CheckBox bt = (CheckBox)sender;

            GridViewRow gr = (GridViewRow)bt.Parent.Parent;


            int currentrow = gr.RowIndex;
           // string xval = gr.Cells[1].Text;
            string xval = this.gvMenus.DataKeys[currentrow][0].ToString();
               
            if (String.IsNullOrEmpty(xval))
            {
                this.lblerror.Text = "Sin valor";
            }
            else
            {
                idmenuusuario = int.Parse(xval);

                int xpermiso = Cint(bt.Checked);

                //idmenuusuario=
                string xsql = "UPDATE Tbl_MenusTipoUsuarios SET permiso = " + xpermiso + " WHERE (idMenuUsuario = " + idmenuusuario + " )";
                datos dati = new datos();

                int x = dati.EjecutaComando(xsql);
            }
        }
        catch (Exception erri)
        {

            this.lblerror.Text = erri.Message.ToString();
        }
    }

    
}