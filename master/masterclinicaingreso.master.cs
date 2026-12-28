using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;

public partial class masterclinicaingreso : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");

        if (!IsPostBack)
        {
            if (lbsecion_rec != null && Session["Cuenta"] != null)
            {
                lbsecion_rec.Text = Session["Cuenta"].ToString();
            }
        }
    }

    protected void lbtn_rec_salir_Click(object sender, EventArgs e)
    {
        Session["exp"] = null;
        Session["expMostrador"] = null;
        Session["con"] = null;
        Session["busca"] = null;
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }
}