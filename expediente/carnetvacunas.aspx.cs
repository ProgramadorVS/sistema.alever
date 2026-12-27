using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class carnetvacunas : System.Web.UI.Page
{
    protected void ActualizaVacunas(int xTipo, int xExpediente) {

        string xsql = "SELECT DISTINCT VT.Expediente, VT.Tipo, VT.Total AS Tiene, VTipo.TotalVacuna AS Total,VT.Completo";
        xsql += " FROM Tbl_VacunasTotales AS VT INNER JOIN";
        xsql += " VacunaTipo AS VTipo ON VT.Tipo = VTipo.IdTipoVacuna";
        xsql += " WHERE  (VT.Tipo = " + xTipo + ") AND (VT.Expediente =" + xExpediente + ")";
        xsql += " ORDER BY VT.Expediente, VT.Tipo";
        datos d = new datos();
        DataTable dt = new DataTable();
        dt = d.obtenerdt(xsql);
        clinica c = new clinica();
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            foreach (Control ctrl in this.TabContainer1.Controls)
            {

                Panel xPanel = (Panel)ctrl.FindControl("Panel" + xTipo);
                if (xPanel != null)
                {
                    Label lblNecesario = (Label)xPanel.FindControl("lblNecesario" + xTipo);
                    Label lblActual = (Label)xPanel.FindControl("lblActual" + xTipo);
                    CheckBox chkCompleto = (CheckBox)xPanel.FindControl("chkCompleto" + xTipo);
                    lblNecesario.Text = dt.Rows[i]["Total"].ToString();
                    lblActual.Text = dt.Rows[i]["Tiene"].ToString();
                    chkCompleto.Checked = c.regresaBoolean(dt.Rows[i]["Completo"].ToString());
                }

            }
        }

    
    }


    protected void Page_Load(object sender, EventArgs e)    
    {
        
        
        // poner lo necesario de cada vacuna
        string xsql = " SELECT IdTipoVacuna,TotalVacuna FROM VacunaTipo";
        datos d1 = new datos();
        DataTable dt1 = new DataTable();
        dt1 = d1.obtenerdt(xsql);
        int xTipo = 0;
        int xNecesario = 0;
        for (int i = 0; i < dt1.Rows.Count; i++)
        {
            xTipo = (int)dt1.Rows[i]["IdTipoVacuna"];
            foreach (Control ctrl in this.TabContainer1.Controls)
            {
                Panel xPanel = (Panel)ctrl.FindControl("Panel" + xTipo);
                if (xPanel != null)
                {
                    Label lblNecesario = (Label)xPanel.FindControl("lblNecesario" + xTipo);

                    if (lblNecesario != null)
                    {
                        xNecesario = (int)dt1.Rows[i]["TotalVacuna"];
                        lblNecesario.Text = xNecesario.ToString();
                    }
                }
            }
        }

        // fin de poner lo necesario de cada vacuna

        // procedimiento para poner los totales de cada vacuna
               
        if (Request.QueryString["exp"] != null)
        {

            xsql = "SELECT DISTINCT Expediente, Tipo, Total AS Tiene,Completo";
            xsql += " FROM Tbl_VacunasTotales ";
            xsql += " WHERE  (Expediente =" + Request.QueryString["exp"].ToString() + ")";
            xsql += " ORDER BY Expediente, Tipo";
            datos d = new datos();
            DataTable dt = new DataTable();
            dt = d.obtenerdt(xsql);
            clinica c = new clinica();
           
          
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                xTipo = (int)dt.Rows[i]["Tipo"]; 
                foreach (Control ctrl in this.TabContainer1.Controls)
                {
                    Panel xPanel = (Panel)ctrl.FindControl("Panel" + xTipo);
                    if (xPanel != null) {    
                        Label lblActual = (Label)xPanel.FindControl("lblActual" + xTipo);
                        CheckBox chkCompleto = (CheckBox)xPanel.FindControl("chkCompleto" + xTipo);
                        lblActual.Text = dt.Rows[i]["Tiene"].ToString();
                        chkCompleto.Checked = c.regresaBoolean(dt.Rows[i]["Completo"].ToString());
                    }       
                }
            }
        }

        // fin de procedimiento para poner los totales de cada vacuna
        
        
        if (!Page.IsPostBack)
        {
            //hp_link5.Attributes.Add("onClick", "return expandcontent('sc5', this)");
            //ibtn_visor.PostBackUrl = "~/expediente.aspx";
            if (Request.QueryString["exp"] != null)
            {
                tbhfecha.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{ if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { document.getElementById('<%= btnagregarh.ClientID %>').click();}" +
                    "}; ");
                //document.getElementById('\"+txtedadhepatitis.UniqueID\"').focus; " +
                txtfechavhtb.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { __doPostBack('document.getElementById('<%= btnagregarhtb.ClientID %>')',''); document.getElementById('<%= btnagregarhtb.ClientID %>').click();}" +
                    "}; ");

                txtfechadtox.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                     "   { document.getElementById('<%= btnagregartox.ClientID %>').click();}" +                    
                    "}; ");

                txtfechavaricela.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                tbfechapolio.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; document.getElementById('<%= btnagregar.ClientID %>').click(); }" +
                    "}; ");

                txtfechadpt.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechaHexa.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                   "{if ((event.which == 13) || (event.keyCode == 13)) " +
                   "   { window.event.keyCode = 9; }" +
                   "}; ");

                txtfechabcg.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");


                tbfechaCOVID19.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechaZOSTER.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");



                txtfechaVPH.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechavpdt.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechatipob.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                tbfechameni.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechapapiloma.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechabcg3.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                tbfechameni.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechaneumo.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechainflu.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtfechaotro.Attributes.Add("onkeydown", "if(event.which || event.keyCode) " +
                    "{if ((event.which == 13) || (event.keyCode == 13)) " +
                    "   { window.event.keyCode = 9; }" +
                    "}; ");

                txtedadhepatitis.MaxLength = 11;
                txtedadtox.MaxLength = 11;
                txtedadvaricela.MaxLength = 11;
                tbedadpolio.MaxLength = 11;
                txtedaddpt.MaxLength = 11;
                txtedadbcg.MaxLength = 11;

                tbedadCOVID19.MaxLength = 11;
                txtedadZOSTER.MaxLength = 11;
                txtedadVPH.MaxLength = 11;

                txtedadvpdt.MaxLength = 11;
                txtedadHexa.MaxLength = 11;
                txtedadtipob.MaxLength = 11;
                tbedadmenijitis.MaxLength = 11;
                txtedadpapiloma.MaxLength = 11;
                txtedadrotavirus.MaxLength = 11;
                txtedadneumo.MaxLength = 11;
                txtedadinflu.MaxLength = 11;
                txtedadotros.MaxLength = 11;
                llenarSession(Request.QueryString["exp"].ToString());
            }
        }
        lb_error.Text = "";
    }

    public void llenarSession(string expediente)
    {
        string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        //
        // In a using statement, acquire the SqlConnection as a resource.
        //
        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //string expediente = Request.QueryString["expediente"].ToString();
                string consulta = "select Convert(nvarchar,tFnac,103) as tFnac from Datos_generales where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    //text_expediente.Text = tds.Tables[0].Rows[0]["clave"].ToString();
                    txt_fechanacimiento.Text = dt.Rows[0]["tFnac"].ToString();
                    
                }
            }
        }
        catch (Exception ex)
        {
            //lb_error.Text = ex.Message;
        }
    }
    //Ejecutar Guardado
    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {

    }

    //Metodos Inserción y Borrado de vacunas
    #region Metodos Vacunas
    //Hepatitis A
    protected void btnagregarh_Click(object sender, EventArgs e)
    
    {
        if (tbhfecha.Text != "")
        {
            txtedadhepatitis.Text=calcularEdad(tbhfecha.Text);
        }
        if (txtedadhepatitis.Text != "")
        {
           
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "1", getStringBit(cbVacunasAlever.Checked), tbhfecha.Text, txtedadhepatitis.Text,"");
                
                datavacunasha.DataBind();
                gvvacunash.DataBind();

                tbhfecha.Text = "";
                txtedadhepatitis.Text = "";
                 ActualizaVacunas(1, Convert.ToInt32(exp));
            }
        }
        if (txtfechavhtb.Text != "") { btnagregarhtb_Click(sender, e); }
        if (txtfechadtox.Text != "") { btnagregartox_Click(sender, e); }
        if (txtfechavaricela.Text != "") { btnagregarvaricela_Click(sender, e); }
        if (tbfechapolio.Text != "") { btnagregar_Click(sender, e); }
        if (txtfechadpt.Text != "") { btnagregarpdt_Click(sender, e); }
        if (txtfechabcg.Text != "") { btnagregarbcg_Click(sender, e); }
        if (txtfechavpdt.Text != "") { btnagregarvpdt_Click(sender, e); }
        if (txtfechaHexa.Text != "") { btnagregarvHexa_Click(sender, e); }
        if (txtfechatipob.Text != "") { btnagregartipob_Click(sender, e); }
        if (tbfechameni.Text != "") { btnagregarmenijitis_Click(sender, e); }
        if (txtfechapapiloma.Text != "") { btnagregarpapiloma_Click(sender, e); }
        if (txtfechabcg3.Text != "") { btnagregarrotavirus_Click(sender, e); }
        if (txtfechaneumo.Text != "") { btnagregarneumo_Click(sender, e); }
        if (txtfechainflu.Text != "") { btnagregarinflu_Click(sender, e); }
        if (txtfechaotro.Text != "") { btnagregarotros_Click(sender, e); }        
        if (txtfechadenge.Text != "") { btnguardardenge_Click(sender, e); }
        if (tbsarupafecha.Text != "") { btnsarupaguardar_Click(sender, e); }

        if (tbfechaCOVID19.Text != "") { btnagregarCOVID19_Click(sender, e); }
        if (txtfechaZOSTER.Text != "") { btnagregarZOSTER_Click(sender, e); }
        if (txtfechaVPH.Text != "") { btnagregarVPH_Click(sender, e); }


        }
    protected void gvvacunash_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunash.SelectRow(index);
            string idvacuna = gvvacunash.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            datavacunasha.DataBind();
            gvvacunash.DataBind();
            ActualizaVacunas(1, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }    
    //Hepatitis B
    protected void btnagregarhtb_Click(object sender, EventArgs e)
    {
        if (txtfechavhtb.Text != "")
        {
            txtedadvhtb.Text = calcularEdad(txtfechavhtb.Text);
        }
        if (txtfechavhtb.Text != "" && txtedadvhtb.Text != "")
        {
            //datavacunashb.InsertParameters["HTB10"].DefaultValue = txtfechavhtb.Text;
            //txtedadvhtb.ReadOnly = false;
            //datavacunashb.InsertParameters["Edad1"].DefaultValue = txtedadvhtb.Text;
            //datavacunashb.Insert();
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {                
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "2", getStringBit(cbVacunasAlever.Checked), txtfechavhtb.Text, txtedadvhtb.Text, "");
                txtedadvhtb.ReadOnly = true;

          
                datavacunasha.DataBind();
                gvvacunashb.DataBind();
                txtfechavhtb.Text = "";
                txtedadvhtb.Text = "";
                ActualizaVacunas(2, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunashb_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunashb.SelectRow(index);
            string idvacuna = gvvacunashb.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            datavacunashb.DataBind();
            gvvacunashb.DataBind();
            ActualizaVacunas(2, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Toxoide 
    protected void btnagregartox_Click(object sender, EventArgs e)
    {
        if (txtfechadtox.Text != "")
        {
            txtedadtox.Text = calcularEdad(txtfechadtox.Text);
        }
        if (txtfechadtox.Text != "" && txtedadtox.Text != "")
        {
            
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "3", getStringBit(cbVacunasAlever.Checked), txtfechadtox.Text, txtedadtox.Text, "");
                txtedadvhtb.ReadOnly = true;
                txtedadtox.ReadOnly = true;
                
                data_toxite.DataBind();
                gvvacunatox.DataBind();
                txtfechadtox.Text = "";
                txtedadtox.Text = "";
                ActualizaVacunas(3, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunatox_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunatox.SelectRow(index);
            string idvacuna = gvvacunatox.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_toxite.DataBind();
            gvvacunatox.DataBind();
            ActualizaVacunas(3, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Varicela
    protected void btnagregarvaricela_Click(object sender, EventArgs e)
    {
        if (txtfechavaricela.Text != "")
        {
            txtedadvaricela.Text = calcularEdad(txtfechavaricela.Text);
        }
        if (txtfechavaricela.Text != "" && txtedadvaricela.Text != "")
        {
          
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "4", getStringBit(cbVacunasAlever.Checked), txtfechavaricela.Text, txtedadvaricela.Text, "");

                data_varicela.DataBind();
                gvvacunasvaricela.DataBind();
                txtfechavaricela.Text = "";
                txtedadvaricela.Text = "";
                ActualizaVacunas(4, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunasvaricela_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunasvaricela.SelectRow(index);
            string idvacuna = gvvacunasvaricela.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_varicela.DataBind();
            gvvacunasvaricela.DataBind();
            ActualizaVacunas(4, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Polio
    protected void btnagregar_Click(object sender, EventArgs e)
    {
        if (tbfechapolio.Text != "")
        {
            tbedadpolio.Text = calcularEdad(tbfechapolio.Text);
        }
        if (tbfechapolio.Text != "" && tbedadpolio.Text != "")
        {
           
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "5", getStringBit(cbVacunasAlever.Checked), tbfechapolio.Text, tbedadpolio.Text, "");

                datos_vacunaspolio.DataBind();
                gvPolio.DataBind();
                tbfechapolio.Text = "";
                tbedadpolio.Text = "";
                ActualizaVacunas(5, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvPolio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvPolio.SelectRow(index);
            string idvacuna = gvPolio.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            datos_vacunaspolio.DataBind();
            gvPolio.DataBind();
            ActualizaVacunas(5, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }    
    //PDT
    protected void btnagregarpdt_Click(object sender, EventArgs e)
    {
        if (txtfechadpt.Text != "")
        {
            txtedaddpt.Text = calcularEdad(txtfechadpt.Text);
        }
        if (txtfechadpt.Text != "" && txtedaddpt.Text != "")
        {
          
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "6", getStringBit(cbVacunasAlever.Checked), txtfechadpt.Text, txtedaddpt.Text, "");
                txtedaddpt.ReadOnly = true;
                txtfechadpt.Text = "";
                txtedaddpt.Text = "";
                data_dpt.DataBind();
                gvpdt.DataBind();
                ActualizaVacunas(6, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvpdt_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvpdt.SelectRow(index);
            string idvacuna = gvpdt.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_dpt.DataBind();
            gvpdt.DataBind();
            ActualizaVacunas(6, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }    
    //BCG
    protected void btnagregarbcg_Click(object sender, EventArgs e)
    {
        if (txtfechabcg.Text != "")
        {
            txtedadbcg.Text = calcularEdad(txtfechabcg.Text);
        }
        if (txtfechabcg.Text != "" && txtedadbcg.Text != "")
        {
           
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "7", getStringBit(cbVacunasAlever.Checked), txtfechabcg.Text, txtedadbcg.Text, "");
                txtedadbcg.ReadOnly = true;
                txtfechabcg.Text = "";
                txtedadbcg.Text = "";
                data_bcg.DataBind();
                gv_bcg.DataBind();
                ActualizaVacunas(7, Convert.ToInt32(exp));
            }
        }
    }
    protected void gv_bcg_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gv_bcg.SelectRow(index);
            string idvacuna = gv_bcg.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_bcg.DataBind();
            gv_bcg.DataBind();
            ActualizaVacunas(7, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }


    protected void btnagregarCOVID19_Click(object sender, EventArgs e)
        {
        if (tbfechaCOVID19.Text != "")
            {
            tbedadCOVID19.Text = calcularEdad(tbfechaCOVID19.Text);
            }
        if (tbfechaCOVID19.Text != "" && tbedadCOVID19.Text != "")
            {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
                {
                exp = Request.QueryString["exp"].ToString();
         
                guardarVacunaGral(exp, "19", getStringBit(cbVacunasAlever.Checked), tbfechaCOVID19.Text, tbedadCOVID19.Text, txttipoCOVID19.Text);
                datos_vacunasCOVID19.DataBind();
                gvCOVID19.DataBind();
                tbfechaCOVID19.Text = "";
                txttipoCOVID19.Text = "";
                tbedadCOVID19.Text = "";
                ActualizaVacunas(19, Convert.ToInt32(exp));
                }
            }
        }
    protected void gvCOVID19_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        if (e.CommandName == "eliminar")
            {
            int index = Convert.ToInt32(e.CommandArgument);
            gvCOVID19.SelectRow(index);
            string idvacuna = gvCOVID19.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            datos_vacunasCOVID19.DataBind();
            gvCOVID19.DataBind();
            ActualizaVacunas(19, Convert.ToInt32(Request.QueryString["exp"]));
            }
        }






    protected void btnagregarZOSTER_Click(object sender, EventArgs e)
        {
        if (txtfechaZOSTER.Text != "")
            {
            txtedadZOSTER.Text = calcularEdad(txtfechaZOSTER.Text);
            }
        if (txtfechaZOSTER.Text != "" && txtedadZOSTER.Text != "")
            {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
                {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "20", getStringBit(cbVacunasAlever.Checked), txtfechaZOSTER.Text, txtedadZOSTER.Text, txttipoZOSTER.Text);
                txtedaddpt.ReadOnly = true;
                txtfechaZOSTER.Text = "";
                txtedadZOSTER.Text = "";
                txttipoZOSTER.Text = "";
                data_ZOSTER.DataBind();
                gvZOSTER.DataBind();
                ActualizaVacunas(20, Convert.ToInt32(exp));
                }
            }
        }


    protected void gvZOSTER_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        if (e.CommandName == "eliminar")
            {
            int index = Convert.ToInt32(e.CommandArgument);
            gvZOSTER.SelectRow(index);
            string idvacuna = gvZOSTER.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_ZOSTER.DataBind();
            gvZOSTER.DataBind();
            ActualizaVacunas(21, Convert.ToInt32(Request.QueryString["exp"]));
            }
        }

    protected void btnagregarVPH_Click(object sender, EventArgs e)
        {
        if (txtfechaVPH.Text != "")
            {
            txtedadVPH.Text = calcularEdad(txtfechaVPH.Text);
            }
        if (txtfechaVPH.Text != "" && txtedadVPH.Text != "")
            {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
                {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "21", getStringBit(cbVacunasAlever.Checked), txtfechaVPH.Text, txtedadVPH.Text, txttipoVPH.Text);
                txtedadVPH.ReadOnly = true;
                txtfechaVPH.Text = "";
                txtedadVPH.Text = "";
                data_VPH.DataBind();
                txttipoVPH.Text = "";
                gv_VPH.DataBind();
                ActualizaVacunas(21, Convert.ToInt32(exp));
                }
            }
        }
    protected void gv_VPH_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        if (e.CommandName == "eliminar")
            {
            int index = Convert.ToInt32(e.CommandArgument);
            gv_VPH.SelectRow(index);
            string idvacuna = gv_VPH.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_VPH.DataBind();
            gv_VPH.DataBind();
            ActualizaVacunas(21, Convert.ToInt32(Request.QueryString["exp"]));
            }
        }


    protected void btnagregarvpdt_Click(object sender, EventArgs e)
    {
        if (txtfechavpdt.Text != "")
        {
            txtedadvpdt.Text = calcularEdad(txtfechavpdt.Text);
        }
        if (txtfechavpdt.Text != "" && txtedadvpdt.Text != "")
        {
           
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "8", getStringBit(cbVacunasAlever.Checked), txtfechavpdt.Text, txtedadvpdt.Text, txttipovpdt.Text);
                txtedadvpdt.ReadOnly = true;

                txtfechavpdt.Text = "";
                txttipovpdt.Text = "";
                txtedadvpdt.Text = "";
                data_dptvacunas.DataBind();
                gvvacunaspdt.DataBind();
                ActualizaVacunas(8, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunaspdt_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunaspdt.SelectRow(index);
            string idvacuna = gvvacunaspdt.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_dptvacunas.DataBind();
            gvvacunaspdt.DataBind();
            ActualizaVacunas(8, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }




    protected void btnagregarvHexa_Click(object sender, EventArgs e)
        {
        if (txtfechadpt.Text != "")
            {
            txtedadHexa.Text = calcularEdad(txtfechaHexa.Text);
            }
        if (txtfechaHexa.Text != "" && txtedadHexa.Text != "")
            {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
                {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "18", getStringBit(cbVacunasAlever.Checked), txtfechaHexa.Text, txtedadHexa.Text, "");
                txtedadHexa.ReadOnly = true;
                txtfechaHexa.Text = "";
                txtedadHexa.Text = "";
                data_Hexavacunas.DataBind();
                GVHexa.DataBind();
                ActualizaVacunas(18, Convert.ToInt32(exp));
                }
            }
        }
    protected void gvvacunasHexa_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        if (e.CommandName == "eliminar")
            {
            int index = Convert.ToInt32(e.CommandArgument);
            GVHexa.SelectRow(index);
            string idvacuna = GVHexa.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_Hexavacunas.DataBind();
            GVHexa.DataBind();
            ActualizaVacunas(18, Convert.ToInt32(Request.QueryString["exp"]));
            }
        }








    //Hemophilus - Influenza - Tipo B 
    protected void btnagregartipob_Click(object sender, EventArgs e)
    {
        if (txtfechatipob.Text != "")
        {
            txtedadtipob.Text = calcularEdad(txtfechatipob.Text);
        }
        if (txtfechatipob.Text != "" && txtedadtipob.Text != "")
        {
           
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "9", getStringBit(cbVacunasAlever.Checked), txtfechatipob.Text, txtedadtipob.Text, txttipotipob.Text);
                txtedadvpdt.ReadOnly = true;
                data_tipobvacunas.DataBind();
                gvvacunastipob.DataBind();
                txtfechatipob.Text = "";
                txtedadtipob.Text = "";
                txttipotipob.Text = "";
                ActualizaVacunas(9, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunastipob_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunastipob.SelectRow(index);
            string idvacuna = gvvacunastipob.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_tipobvacunas.DataBind();
            gvvacunastipob.DataBind();
            ActualizaVacunas(9, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }    
    //Meninjitis
    protected void btnagregarmenijitis_Click(object sender, EventArgs e)
    {
        if (tbfechameni.Text != "")
        {
            tbedadmenijitis.Text = calcularEdad(tbfechameni.Text);
        }
        if (tbfechameni.Text != "" && tbedadmenijitis.Text != "")
        {
          
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "10", getStringBit(cbVacunasAlever.Checked), tbfechameni.Text, tbedadmenijitis.Text, "");

                data_menijitis.DataBind();
                gvvacunasminijitis.DataBind();
                tbfechameni.Text = "";
                tbedadmenijitis.Text = "";
                ActualizaVacunas(10, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunasminijitis_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunasminijitis.SelectRow(index);
            string idvacuna = gvvacunasminijitis.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            
            data_menijitis.DataBind();
            gvvacunasminijitis.DataBind();
            ActualizaVacunas(10, Convert.ToInt32(Request.QueryString["exp"]));
           
        }
    }
    //Papiloma
    protected void btnagregarpapiloma_Click(object sender, EventArgs e)
    {
        if (txtfechapapiloma.Text != "")
        {
            txtedadpapiloma.Text = calcularEdad(txtfechapapiloma.Text);
        }
        if (txtfechapapiloma.Text != "" && txtedadpapiloma.Text != "")
        {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "11", getStringBit(cbVacunasAlever.Checked), txtfechapapiloma.Text, txtedadpapiloma.Text, "");

                data_papiloma.DataBind();
                gvvacunapapiloma.DataBind();
                txtfechapapiloma.Text = "";
                txtedadpapiloma.Text = "";
                ActualizaVacunas(11, Convert.ToInt32(exp));
            }
        }

    }
    protected void gvvacunapapiloma_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunapapiloma.SelectRow(index);
            string idvacuna = gvvacunapapiloma.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_papiloma.DataBind();
            gvvacunapapiloma.DataBind();
            ActualizaVacunas(11, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Roativirus
    protected void btnagregarrotavirus_Click(object sender, EventArgs e)
    {
        if (txtfechabcg3.Text != "")
        {
            txtedadrotavirus.Text = calcularEdad(txtfechabcg3.Text);
        }
        if (txtfechabcg3.Text != "" && txtedadrotavirus.Text != "")
        {
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "12", getStringBit(cbVacunasAlever.Checked), txtfechabcg3.Text, txtedadrotavirus.Text, "");

                data_rotavitus.DataBind();
                gvvacunarotavirus.DataBind();
                txtfechabcg3.Text = "";
                txtedadrotavirus.Text = "";
                ActualizaVacunas(12, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunarotavirus_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunarotavirus.SelectRow(index);
            string idvacuna = gvvacunarotavirus.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_rotavitus.DataBind();
            gvvacunarotavirus.DataBind();
            ActualizaVacunas(12, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Neumococo
    protected void btnagregarneumo_Click(object sender, EventArgs e)
    {
        if (txtfechaneumo.Text != "")
        {
            txtedadneumo.Text = calcularEdad(txtfechaneumo.Text);
        }
        if (txtfechaneumo.Text != "" && txtedadneumo.Text != "")
        {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "13", getStringBit(cbVacunasAlever.Checked), txtfechaneumo.Text, txtedadneumo.Text, "");

                data_neumococo.DataBind();
                gvvacunaneumo.DataBind();
                txtfechaneumo.Text = "";
                txtedadneumo.Text = "";
                ActualizaVacunas(13, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunaneumo_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunaneumo.SelectRow(index);
            string idvacuna = gvvacunaneumo.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_neumococo.DataBind();
            gvvacunaneumo.DataBind();
            ActualizaVacunas(13, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Influenza
    protected void btnagregarinflu_Click(object sender, EventArgs e)
    {
        if (txtfechainflu.Text != "")
        {
            txtedadinflu.Text = calcularEdad(txtfechainflu.Text);
        }
        if (txtfechainflu.Text != "" && txtedadinflu.Text != "")
        {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "14", getStringBit(cbVacunasAlever.Checked), txtfechainflu.Text, txtedadinflu.Text, "");

                data_influenza.DataBind();
                gvvacunainflu.DataBind();
                txtfechainflu.Text = "";
                txtedadinflu.Text = "";
                ActualizaVacunas(14, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunainflu_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunainflu.SelectRow(index);
            string idvacuna = gvvacunainflu.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);

            data_influenza.DataBind();
            gvvacunainflu.DataBind();
            ActualizaVacunas(14, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Denge
    protected void btnguardardenge_Click(object sender, EventArgs e)
    {
        if (txtfechadenge.Text != "")
        {
            txtedaddenge.Text = calcularEdad(txtfechadenge.Text);
        }
        if (txtfechadenge.Text != "" && txtedaddenge.Text != "")
        {

            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "15", getStringBit(cbVacunasAlever.Checked), txtfechadenge.Text, txtedaddenge.Text, "");

                data_denge.DataBind();
                gvdenge.DataBind();
                txtfechadenge.Text = "";
                txtedaddenge.Text = "";
                ActualizaVacunas(15, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvdenge_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvdenge.SelectRow(index);
            string idvacuna = gvdenge.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_denge.DataBind();
            gvdenge.DataBind();
            ActualizaVacunas(15, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Otros
    protected void btnagregarotros_Click(object sender, EventArgs e)
    {
        if (txtfechaotro.Text != "")
        {
            txtedadotros.Text = calcularEdad(txtfechaotro.Text);
        }
        if (txtfechaotro.Text != "" && txtedadotros.Text != "" && txttipootros.Text != "")
        {
  
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "16", getStringBit(cbVacunasAlever.Checked), txtfechaotro.Text, txtedadotros.Text, txttipootros.Text);

                data_vacotros.DataBind();
                gvvacunasotros.DataBind();
                txtfechaotro.Text = "";
                txtedadotros.Text = "";
                txttipootros.Text = "";
                ActualizaVacunas(16, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvvacunasotros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvvacunasotros.SelectRow(index);
            string idvacuna = gvvacunasotros.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_vacotros.DataBind();
            gvvacunasotros.DataBind();
            ActualizaVacunas(16, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }
    //Sarapu
    protected void btnsarupaguardar_Click(object sender, EventArgs e)
    {
        if (tbsarupafecha.Text != "")
        {
            tbsarupaedad.Text = calcularEdad(tbsarupafecha.Text);
        }
        if (tbsarupafecha.Text != "" && tbsarupaedad.Text != "")
        {            
            string exp = "0";
            if (Request.QueryString["exp"] != null)
            {
                exp = Request.QueryString["exp"].ToString();
                guardarVacunaGral(exp, "17", getStringBit(cbVacunasAlever.Checked), tbsarupafecha.Text, tbsarupaedad.Text, "");
                data_sarapu.DataBind();
                gvsarapu.DataBind();
                tbsarupafecha.Text = "";
                tbsarupaedad.Text = "";
                ActualizaVacunas(17, Convert.ToInt32(exp));
            }
        }
    }
    protected void gvsarapu_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            gvsarapu.SelectRow(index);
            string idvacuna = gvsarapu.SelectedDataKey.Value.ToString();
            borrarVacunaGral(idvacuna);
            data_sarapu.DataBind();
            gvsarapu.DataBind();
            ActualizaVacunas(17, Convert.ToInt32(Request.QueryString["exp"]));
        }
    }

    #endregion    
   
    //Limpiar textbox completos
    public void limpiartxt()
    {
        tbhfecha.Text = "";          
        txtfechadtox.Text = "";
        txtfechavaricela.Text="";
        tbfechapolio.Text = "";
        txtfechadpt.Text = "";
        txtfechabcg.Text = "";
        txtfechavpdt.Text = "";
        txtfechaHexa.Text = "";
        txtfechatipob.Text ="";
        tbfechameni.Text = "";
        txtfechapapiloma.Text="";
        txtfechabcg3.Text = "";
        txtfechaneumo.Text = "";        
        txtfechainflu.Text = "";
        txtfechaotro.Text = "";
        txtfechavhtb.Text = "";
        txtfechadenge.Text = "";
    }
    //Calcular Edad Exacta!
    public string calcularEdad(string fecha)
    {
        string regresafecha = "";
        try
        {
            if (fecha.Length == 10 && fecha != "__/__/____")
            {
                string fechanaci = txt_fechanacimiento.Text;
               
                DateTime fechan = DateTime.ParseExact(fechanaci, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
               
                DateTime fechac = DateTime.ParseExact(fecha, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
 
                if (fechan <= fechac)
                {
                    // Años mes y dia de la edad exacta
                    int anoedad = 0;
                    int mesedad = 0;
                    int diaedad = 0;
                    int dia = 31;
                    int mes = 12;

                    int anonaci = fechan.Year;
                    int mesnaci = fechan.Month;
                    int dianaci = fechan.Day;
                    dia = optenerdias(mesnaci);

                    int anoactual = fechac.Year;
                    int mesactual = fechac.Month;
                    int diaactual = fechac.Day;

                    //Calcular edad exacta                        
                    if (anoactual >= anonaci)
                    {
                        // Año actuaal mayor, calcular año trascurridos
                        anoedad = anoactual - anonaci;
                        if (mesactual >= mesnaci)
                        {
                            // Mes actual mayor, calcular mes trascurridos
                            // Obtener los meses de mes actual menos mes de fecha nacimientos                        
                            mesedad = mesactual - mesnaci;
                            //Calcular dias
                            if (diaactual >= dianaci)
                            {
                                // Dia actual mayor, calcular dias trascurridos                         
                                // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento
                                diaedad = diaactual - dianaci;
                            }
                            else
                            {
                                // Restar un mes
                                mesedad = mesedad - 1;
                                // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                                // Sumar los dias que falta de "dia fecha nacimiento" para 30
                                diaedad = diaactual + (dia - dianaci);
                            }
                        }
                        else
                        {
                            // Restar un año
                            anoedad = anoedad - 1;
                            // Obtener los meses que falta de mes fecha nacimiento para el mes actual                        
                            // Sumar los meses que faltan para 12                        
                            mesedad = mesactual + (mes - mesnaci);
                            //Calcular dias                        
                            if (diaactual >= dianaci)
                            {
                                // Dia actual mayor, calcular dias trascurridos                         
                                // Ontener los dias de dia fecha acrtual menos dia fecha nacimiento                            
                                diaedad = diaactual - dianaci;
                            }
                            else
                            {
                                // Restar un mes
                                mesedad = mesedad - 1;
                                // Obtener los dias de "dia fecha nacimientos" menos dia fecha actual                                                        
                                // Sumar los dias que falta de "dia fecha nacimiento" para 30
                                diaedad = diaactual + (dia - dianaci);
                            }
                        }
                        regresafecha = anoedad + "a " + mesedad + "m " + diaedad + "d";
                        lb_error.Text = "";
                    }
                    else
                    {
                        //alert('Fecha incorrecta');
                        lb_error.Text = "Fecha incorrecta";
                        //txtedad.value = '';
                        //texto.value = '';
                        regresafecha = "";

                    }
                    //}                    
                }
                else { lb_error.Text = "La fecha de vacuna es menor a la fecha de nacimiento "; limpiartxt(); }
            }
        }
        catch (Exception ex)
        {
            regresafecha = "";
            lb_error.Text = "Error " + ex.Message + " " + DateTime.Now;
            limpiartxt();
        }
        return regresafecha;
    }
    public int optenerdias(int mesactual)
    {
        var regresar = 31;
        switch (mesactual)
        {
            case 2:
                regresar = 28;
                break;
            case 4:
                regresar = 30;
                break;
            case 6:
                regresar = 30;
                break;
            case 9:
                regresar = 30;
                break;
            case 11:
                regresar = 30;
                break;
        }
        return regresar;
    }
    //Gaurdado de vacuna general
    public void guardarVacunaGral(string exp, string vacuna, string alever, string fecha, string edad, string descripcion)
    {
        datos d = new datos();
        DataTable dt = new DataTable();        
        string query = "insert into Vacunas (Expediente,Tipo,Estatus,Alever,Fecha,Edad,Descripcion) " +
                       " values (" + exp + "," + vacuna + ",1," + alever + ",Convert(date,'" + fecha + "',103),'" + edad + "','" + descripcion + "') ";        
        dt=d.obtenerdt(query);
        //if (dt.Rows.Count > 0) { idvacuna = dt.Rows[0][0].ToString(); }
        //if (cbVacunasAlever.Checked) { guardarVacunasalever(exp, vacuna, idvacuna, fecha); }        
    }
    //Guardar vacuna vinculo de vacuna especifica como vacuna de alever
    public void guardarVacunasalever(string exp,string tipo,string idtipo,string fecha)
    {
        datos d = new datos();        
        string query = "insert into vacunas (expediente,tipo,idtipo,fecha) values (" + exp + ",'" + tipo + "'," + idtipo + ",Convert(date,'" + fecha + "',103))";
        d.obtenerdt(query);        
    }
    public string getStringBit(bool cb)
    {
        string regresa = "0";
        if (cb) { regresa = "1"; }
        return regresa;
    }
    //Borrar vacuna general
    public void borrarVacunaGral(string idvacuna)
    {
        datos d = new datos();
        DataTable dt = new DataTable();        
        string query = "DELETE FROM Vacunas Where IdVacuna="+idvacuna+" ";
        dt = d.obtenerdt(query);
        //if (dt.Rows.Count > 0) { idvacuna = dt.Rows[0][0].ToString(); }
        //if (cbVacunasAlever.Checked) { guardarVacunasalever(exp, vacuna, idvacuna, fecha); }        
    }
 
    
}