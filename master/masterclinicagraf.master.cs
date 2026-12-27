using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Globalization;

public partial class masterclinicagraf : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
 
        verificarCookies();
        cargarsession();
        cargarSession();
        cargarlinks();
        fechaactual.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
    }

    #region Eventos de Menu (LinkButton)

    protected void lbtn_graficapeso_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=p");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_graficatalla_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=t");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_graficata_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=ta");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_generarreporte_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                string xpage = "";
                switch (t)
                {
                    case "t":
                       xpage = "imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=t";
                       
                        
                       // Response.Redirect("imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=t", false);
                        break;
                    case "ta":
                        xpage = "imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=ta";   
                    // Response.Redirect("imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=ta", false);
                        break;
                    default:
                        xpage = "imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=p";
                    //Response.Redirect("imprime.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=p", false);
                        break;
                }
                xpage = xpage + "','_blank','width=900,height=600";
               // Response.Write("<script>");
                //Response.Write("window.open('" + xpage + "')");
                //Response.Write("</script>");
              
                Page.RegisterStartupScript("script", "<script>window.open('" + xpage +"')</script>");
            
            
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }


   
    protected void lbtn_regresarvisor_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_zoom1_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=1");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_zoom2_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=2");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_zoom3_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=3");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void lbtn_completa_Click(object sender, EventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=4");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    
    #endregion

    #region Eventos de imgboton

    protected void ibtn_peso_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=p");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_talla_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=t");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_ta_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=ta");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_zoom1_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=1");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_zoom2_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=2");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_zoom3_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=3");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_zoom4_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                string t = "p";
                if (Request.QueryString["t"] != null) { t = Request.QueryString["t"].ToString(); }
                Response.Redirect("~/graficador/graficador.aspx?exp=" + Request.QueryString["exp"].ToString() + "&t=" + t + "&z=4");
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }
    protected void ibtn_visor_Click(object sender, ImageClickEventArgs e)
    {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
                Response.Redirect("~/expediente.aspx?exp=" + Request.QueryString["exp"].ToString());
            }
            else
            {
                Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
            }
        }
        else
        {
            Response.Write(@"<script language='javascript'>alert('Falta seleccionar Expediente!')</script>");
        }
    }

    #endregion

    public void cargarSession()
    {
        if (Request.QueryString["exp"] != null)
        {
            Session.Add("exp", Request.QueryString["exp"].ToString());
        }
        if (Request.QueryString["con"] != null)
        {
            Session.Add("con", Request.QueryString["con"].ToString());
        }
    }

    public void cargarlinks()
    {
       
        //hlconsultaseleccionada.NavigateUrl = "~/repconsulta.aspx?exp=" + exp;
        
    }

    public Boolean verificarCookies()
    {
        Boolean validar = false;
        HttpCookie myCookie = new HttpCookie("clinica");
        myCookie = Request.Cookies["clinica"];
        if (myCookie != null)
        {
            Session.Add("Registro", myCookie.Values["0"].ToString());
            Session.Add("Cuenta", myCookie.Values["1"].ToString());
            Session.Add("Password", myCookie.Values["2"].ToString());
            Session.Add("idTipoUsuario", myCookie.Values["3"].ToString());
            Session.Add("TipoUsuario", myCookie.Values["4"].ToString());
            Session.Add("Recepcion", myCookie.Values["5"].ToString());
            
            validar = true;
        }
        return validar;
    }

    public void cargarsession()
    {
        if (Session["Cuenta"] != null)
        {
            if (Session["Cuenta"].ToString() == "Sergio Carvajal")
            {
                lbbienvanido.Text = "Bienvenido:";
                lbsecion.Text = " Dr. " + Session["Cuenta"].ToString();
            }
            else
            {
                lbsecion.Text = Session["Cuenta"].ToString();
            }
        }
    }

    protected void lbtncerrasecion_Click(object sender, EventArgs e)
    {
        if (Request.Cookies["clinica"] != null)
        {
            HttpCookie myCookie = new HttpCookie("clinica");
            myCookie.Expires = DateTime.Now.AddDays(-1d);
            Response.Cookies.Add(myCookie);
        }
        Response.Redirect("~/default.aspx", false);
    }
 
}
