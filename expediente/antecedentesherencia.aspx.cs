using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class antecedentesherencia : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       if (!Page.IsPostBack)
       {
        if (Request.QueryString["exp"] != null)
        {
            if (Request.QueryString["exp"].ToString() != "")
            {
             
                cargarAntecedentes_Heredo_Familiares(Request.QueryString["exp"].ToString());
                cargarAntecedentes_Perinatales(Request.QueryString["exp"].ToString());
            }
        }           
       }
    }    
    //Cargar Informacion
    public void cargarAntecedentes_Heredo_Familiares(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = " SELECT Expediente " + 
                                "       ,Pno_tiene " + 
                                "       ,Prinitis " + 
                                "       ,Purticaria " + 
                                "       ,Pasma " + 
                                "       ,Pangioedema " + 
                                "       ,Pmedicamentos " + 
                                "       ,Palimentos " + 
                                "       ,Potros " + 
                                "       ,Potros1 " + 
                                "       ,Mno_tiene " + 
                                "       ,Mrinitis " + 
                                "       ,Murticaria " + 
                                "       ,Masma " + 
                                "       ,Mangioedema " + 
                                "       ,Mmedicamentos " + 
                                "       ,Malimentos " + 
                                "       ,Motros " + 
                                "       ,Motros1 " + 
                                "       ,Ano_tiene " + 
                                "       ,Arinitis " + 
                                "       ,Aurticaria " + 
                                "       ,Aasma " + 
                                "       ,Aangioedema " + 
                                "       ,Amedicamentos " + 
                                "       ,Aalimentos " + 
                                "       ,Aotros " + 
                                "       ,Aotros1 " + 
                                "       ,Ffamiliar " + 
                                "       ,Fno_tiene " + 
                                "       ,Frinitis " + 
                                "       ,Furticaria " + 
                                "       ,Fasma " + 
                                "       ,Fangioedema " + 
                                "       ,Fmedicamentos " + 
                                "       ,Falimentos " + 
                                "       ,Fotros " + 
                                "       ,Fotros1 " + 
                                "       ,Ono_tiene " + 
                                "       ,Odiabeticos " + 
                                "       ,Ohipertensos " + 
                                "       ,Otuberculosis " + 
                                "       ,Ofibrosis_quistica " + 
                                "       ,Ootros_heredo_familiares " + 
                                "       ,Ootros_heredo_familiares1 " + 
                                "       ,Ocardiacos " + 
                                "       ,Orenales " + 
                                "       ,Ocongenitas " + 
                                "       ,Ocardiacos1 " + 
                                "       ,Orenales1 " + 
                                "       ,Ocongenitas1 " + 
                                "   FROM Antecedentes_Heredo_Familiares" +
                                "   WHERE Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count>0)
                    {
                        if (dt.Rows[0]["Pno_tiene"].ToString() == "1")
                        {
                            cbPrurito1.Items[0].Selected = true;                        
                        }
                        if (dt.Rows[0]["Prinitis"].ToString() == "1")
                        {
                            cbPrurito1.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Purticaria"].ToString() == "1")
                        {
                            cbPrurito1.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Pasma"].ToString() == "1")
                        {
                            cbPrurito1.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Pangioedema"].ToString() == "1")
                        {
                            cbPrurito1.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Pmedicamentos"].ToString() == "1")
                        {
                            cbPrurito1.Items[5].Selected = true;
                        }
                        if (dt.Rows[0]["Palimentos"].ToString() == "1")
                        {
                            cbPrurito1.Items[6].Selected = true;
                        }
                        if (dt.Rows[0]["Potros"].ToString() == "1")
                        {
                            cbPrurito1.Items[7].Selected = true;
                        }
                        OsecrecionTextBox.Text = dt.Rows[0]["Potros1"].ToString();

                        if (dt.Rows[0]["Mno_tiene"].ToString() == "1")
                        {
                            cbMadre.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Mrinitis"].ToString() == "1")
                        {
                            cbMadre.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Murticaria"].ToString() == "1")
                        {
                            cbMadre.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Masma"].ToString() == "1")
                        {
                            cbMadre.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Mangioedema"].ToString() == "1")
                        {
                            cbMadre.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Mmedicamentos"].ToString() == "1")
                        {
                            cbMadre.Items[5].Selected = true;
                        }
                        if (dt.Rows[0]["Malimentos"].ToString() == "1")
                        {
                            cbMadre.Items[6].Selected = true;
                        }
                        if (dt.Rows[0]["Motros"].ToString() == "1")
                        {
                            cbMadre.Items[7].Selected = true;                        
                        }
                        txtOtrosMadre.Text = dt.Rows[0]["Motros1"].ToString();

                        if (dt.Rows[0]["Ano_tiene"].ToString() == "1")
                        {
                            cbAmbos.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Arinitis"].ToString() == "1")
                        {
                            cbAmbos.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Aurticaria"].ToString() == "1")
                        {
                            cbAmbos.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Aasma"].ToString() == "1")
                        {
                            cbAmbos.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Aangioedema"].ToString() == "1")
                        {
                            cbAmbos.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Amedicamentos"].ToString() == "1")
                        {
                            cbAmbos.Items[5].Selected = true;
                        }
                        if (dt.Rows[0]["Aalimentos"].ToString() == "1")
                        {
                            cbAmbos.Items[6].Selected = true;
                        }
                        if (dt.Rows[0]["Aotros"].ToString() == "1")
                        {
                            cbAmbos.Items[7].Selected = true;
                        }
                        cbAmbos.Text = dt.Rows[0]["Aotros1"].ToString();

                        txtOtroFamiliar.Text = dt.Rows[0]["Ffamiliar"].ToString();
                        if (dt.Rows[0]["Fno_tiene"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Frinitis"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Furticaria"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Fasma"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Fangioedema"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Fmedicamentos"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[5].Selected = true;
                        }
                        if (dt.Rows[0]["Falimentos"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[6].Selected = true;
                        }
                        if (dt.Rows[0]["Fotros"].ToString() == "1")
                        {
                            cbOtroFamiliar.Items[7].Selected = true;
                        }
                        txtOtroFamiliarOtro.Text = dt.Rows[0]["Fotros1"].ToString();

                        if (dt.Rows[0]["Ono_tiene"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Odiabeticos"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Ohipertensos"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Otuberculosis"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Ofibrosis_quistica"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Ootros_heredo_familiares"].ToString() == "1")
                        {
                            cbOtrosantecendeshere.Items[3].Selected = true;
                        }
                        txtOotros_heredo_familiares1.Text = dt.Rows[0]["Ootros_heredo_familiares1"].ToString();
                    
                        if (dt.Rows[0]["Ocardiacos"].ToString() == "1")
                        {
                            cbOcardiacos.Checked = true;
                        }
                        if (dt.Rows[0]["Orenales"].ToString() == "1")
                        {
                            cbOrenales.Checked = true;
                        }
                        if (dt.Rows[0]["Ocongenitas"].ToString() == "1")
                        {
                            cbOcongenitas.Checked = true;
                        }
                        txtOcardiacos.Text = dt.Rows[0]["Ocardiacos1"].ToString();
                        txtOrenales.Text = dt.Rows[0]["Orenales1"].ToString();
                        txtOcongenitas.Text = dt.Rows[0]["Ocongenitas1"].ToString();
                    }
                    else
                    {
                        cbPrurito1.Items[0].Selected = true;
                        cbMadre.Items[0].Selected = true;
                        cbAmbos.Items[0].Selected = true;
                        cbOtroFamiliar.Items[0].Selected = true;
                        cbOtrosantecendeshere.Items[0].Selected = true;
                    }
                }                
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Cargar antecedentes perinatales
    public void cargarAntecedentes_Perinatales(string expediente)
    {
        try
        {
            DataTable dt = new DataTable();
            string query = " SELECT Expediente " +
                            "       ,Agesta " +
                            "       ,Aembarazo_normal " +
                            "       ,Aamenza_de_aborto " +
                            "       ,Aparto " +
                            "       ,Aforceps " +
                            "       ,Acesarea " +
                            "       ,Ahipoxia_neonatal " +
                            "       ,Aembarazogemelar " +
                            "       ,peso_al_nacimiento " +
                            "       ,peso_al_nacimiento1 " +
                            "       ,Dprematuro " +
                            "       ,Dmaduro " +
                            "       ,Dpostmaduro " +
                            "       ,Nnormal " +
                            "       ,Nictericia " +
                            "       ,Nfototerapia " +
                            "       ,Nexanguineo " +
                            "       ,Nincubadora " +
                            "       ,Ninfeccion " +
                            "       ,Ninsuficiencia_respiratoria " +
                            "       ,Notros " +
                            "       ,Notros1 " +
                            "       ,alimentacion_al_seno " +
                            "       ,inicios_de_ablactacion " +
                            "       ,erge " +
                            "       ,intolerancia " +
                            "       ,Dnormal " +
                            "       ,Danormal " +
                            "       ,Danormal_razon " +
                            "   FROM Antecedentes_Perinatales " + 
                            "   WHERE Expediente=" + expediente;
            datos d = new datos();
            dt = d.obtenerdt(query);                        

            if (dt.Rows.Count > 0)
            {
                txtagesta.Text = "";
                if (dt.Rows[0]["Agesta"].ToString() != "0" && dt.Rows[0]["Agesta"].ToString() != "")
                { txtagesta.Text = dt.Rows[0]["Agesta"].ToString(); }
                if (dt.Rows[0]["Aembarazo_normal"].ToString() == "True")
                {
                    //cbaembarzo.Items[0].Selected = true;
                    rblamenaza.Items[0].Selected = true;
                }
                if (dt.Rows[0]["Aamenza_de_aborto"].ToString() == "True")
                {
                    //cbaembarzo.Items[1].Selected = true;
                    rblamenaza.Items[1].Selected = true;
                }

                if (dt.Rows[0]["Aparto"].ToString() == "1")
                {
                    cbaembarzo.Items[0].Selected = true;
                }
                if (dt.Rows[0]["Aforceps"].ToString() == "1")
                {
                    cbaembarzo.Items[1].Selected = true;
                }
                if (dt.Rows[0]["Acesarea"].ToString() == "1")
                {
                    cbaembarzo.Items[2].Selected = true;
                }

                if (dt.Rows[0]["Ahipoxia_neonatal"].ToString() == "1")
                {
                    cbaembarzo1.Items[0].Selected = true;
                }
                if (dt.Rows[0]["Aembarazogemelar"].ToString() != "")
                {
                    cbaembarzo1.Items[1].Selected = true;
                }

                txtembarazogmelar.Text = dt.Rows[0]["Aembarazogemelar"].ToString();

                txtnacimientos.Text = "";
                if (dt.Rows[0]["peso_al_nacimiento"].ToString() != "" && dt.Rows[0]["peso_al_nacimiento"].ToString() != "0")
                { txtnacimientos.Text = dt.Rows[0]["peso_al_nacimiento"].ToString(); }
                ddlpesocaimientos.Text = dt.Rows[0]["peso_al_nacimiento1"].ToString();

                cbd.Items[0].Selected = regresaBool(dt.Rows[0]["Dprematuro"].ToString());
                cbd.Items[1].Selected = regresaBool(dt.Rows[0]["Dmaduro"].ToString());
                cbd.Items[2].Selected = regresaBool(dt.Rows[0]["Dpostmaduro"].ToString());

                cbn.Items[0].Selected = regresaBool(dt.Rows[0]["Nnormal"].ToString());
                cbn.Items[1].Selected = regresaBool(dt.Rows[0]["Nictericia"].ToString());
                cbn.Items[2].Selected = regresaBool(dt.Rows[0]["Nfototerapia"].ToString());
                cbn.Items[3].Selected = regresaBool(dt.Rows[0]["Nexanguineo"].ToString());
                cbn.Items[4].Selected = regresaBool(dt.Rows[0]["Nincubadora"].ToString());
                cbn.Items[5].Selected = regresaBool(dt.Rows[0]["Ninfeccion"].ToString());
                cbn.Items[6].Selected = regresaBool(dt.Rows[0]["Ninsuficiencia_respiratoria"].ToString());

                cbnotros.Checked = regresaBool(dt.Rows[0]["Notros"].ToString());

                txtnotros.Text = dt.Rows[0]["Notros1"].ToString();

                ddlalimentacion_al_seno.SelectedValue = dt.Rows[0]["alimentacion_al_seno"].ToString();
                ddlinicios_de_ablactacion.SelectedValue = dt.Rows[0]["inicios_de_ablactacion"].ToString();

                cberge.Checked = regresaBool(dt.Rows[0]["erge"].ToString());
                cbintolerancia.Checked = regresaBool(dt.Rows[0]["intolerancia"].ToString());

                cbDnorma.Checked = regresaBool(dt.Rows[0]["Dnormal"].ToString());
                cbDanormal.Checked = regresaBool(dt.Rows[0]["Danormal"].ToString());
                txtDanormal_razon.Text = dt.Rows[0]["Danormal_razon"].ToString();
            }
            else
            {
                txtagesta.Text = "";
                cbDnorma.Checked = true;
                rblamenaza.SelectedIndex = 0;
                cbn.Items[0].Selected = true;
                rblamenaza.Items[0].Selected = true;
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }        
    }
    //Gaurdar Informacion
    public void guardarAntecedentes_Heredo_Familiares(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Pno_tiene = regresabit(cbPrurito1.Items[0].Selected);
                string Prinitis = regresabit(cbPrurito1.Items[1].Selected);
                string Purticaria = regresabit(cbPrurito1.Items[2].Selected);
                string Pasma = regresabit(cbPrurito1.Items[3].Selected);
                string Pangioedema = regresabit(cbPrurito1.Items[4].Selected);
                string Pmedicamentos = regresabit(cbPrurito1.Items[5].Selected);
                string Palimentos = regresabit(cbPrurito1.Items[5].Selected);
                string Potros = regresabit(cbPrurito1.Items[6].Selected);
                string Potros1 = "";
               
                Potros1 = OsecrecionTextBox.Text;

                string Mno_tiene = regresabit(cbMadre.Items[0].Selected);
                string Mrinitis = regresabit(cbMadre.Items[1].Selected);
                string Murticaria = regresabit(cbMadre.Items[2].Selected);
                string Masma = regresabit(cbMadre.Items[3].Selected);
                string Mangioedema = regresabit(cbMadre.Items[4].Selected);
                string Mmedicamentos = regresabit(cbMadre.Items[5].Selected);
                string Malimentos = regresabit(cbMadre.Items[6].Selected);
                string Motros = regresabit(cbMadre.Items[7].Selected);
                string Motros1 = "";
                
                Motros1 = txtOtrosMadre.Text;

                string Ano_tiene = regresabit(cbAmbos.Items[0].Selected);
                string Arinitis = regresabit(cbAmbos.Items[1].Selected);
                string Aurticaria = regresabit(cbAmbos.Items[2].Selected);
                string Aasma = regresabit(cbAmbos.Items[3].Selected);
                string Aangioedema = regresabit(cbAmbos.Items[4].Selected);
                string Amedicamentos = regresabit(cbAmbos.Items[5].Selected);
                string Aalimentos = regresabit(cbAmbos.Items[6].Selected);
                string Aotros = regresabit(cbAmbos.Items[7].Selected);
                string Aotros1 = "";
                
                Aotros1 = txtAmbosOtros.Text;

                string Ffamiliar = "";
                string Fno_tiene = regresabit(cbOtroFamiliar.Items[0].Selected);
                string Frinitis = regresabit(cbOtroFamiliar.Items[1].Selected);
                string Furticaria = regresabit(cbOtroFamiliar.Items[2].Selected);
                string Fasma = regresabit(cbOtroFamiliar.Items[3].Selected);
                string Fangioedema = regresabit(cbOtroFamiliar.Items[4].Selected);
                string Fmedicamentos = regresabit(cbOtroFamiliar.Items[5].Selected);
                string Falimentos = regresabit(cbOtroFamiliar.Items[6].Selected);
                string Fotros = regresabit(cbOtroFamiliar.Items[7].Selected);
                string Fotros1 = "";
                Ffamiliar = txtOtroFamiliar.Text;
               
                Fotros1 = txtOtroFamiliarOtro.Text;

                string Ono_tiene = regresabit(cbOtrosantecendeshere.Items[0].Selected);
                string Odiabeticos = regresabit(cbOtrosantecendeshere.Items[1].Selected);
                string Ohipertensos = regresabit(cbOtrosantecendeshere.Items[2].Selected);
                string Otuberculosis = regresabit(cbOtrosantecendeshere.Items[3].Selected);
                string Ofibrosis_quistica = regresabit(cbOtrosantecendeshere.Items[4].Selected);
                string Ootros_heredo_familiares = regresabit(cbOtrosantecendeshere.Items[5].Selected);
                string Ootros_heredo_familiares1 = "";
                string Ocardiacos = regresabit(cbOcardiacos.Checked);
                string Orenales = regresabit(cbOrenales.Checked);
                string Ocongenitas = regresabit(cbOcongenitas.Checked);
                string Ocardiacos1 = "";
                string Orenales1 = "";
                string Ocongenitas1 = "";                
                Ffamiliar = txtOtroFamiliar.Text;
                
                Ootros_heredo_familiares1 = txtOotros_heredo_familiares1.Text;
                
                Ocardiacos1 = txtOcardiacos.Text;
                Orenales1 = txtOrenales.Text;
                Ocongenitas1 = txtOcongenitas.Text;
                consulta = "INSERT INTO Antecedentes_Heredo_Familiares " +
                            "(Expediente " +
                            ",Pno_tiene " +
                            ",Prinitis " +
                            ",Purticaria " +
                            ",Pasma " +
                            ",Pangioedema " +
                            ",Pmedicamentos " +
                            ",Palimentos " +
                            ",Potros " +
                            ",Potros1 " +
                            ",Mno_tiene " +
                            ",Mrinitis " +
                            ",Murticaria " +
                            ",Masma " +
                            ",Mangioedema " +
                            ",Mmedicamentos " +
                            ",Malimentos " +
                            ",Motros " +
                            ",Motros1 " +
                            ",Ano_tiene " +
                            ",Arinitis " +
                            ",Aurticaria " +
                            ",Aasma " +
                            ",Aangioedema " +
                            ",Amedicamentos " +
                            ",Aalimentos " +
                            ",Aotros " +
                            ",Aotros1 " +
                            ",Ffamiliar " +
                            ",Fno_tiene " +
                            ",Frinitis " +
                            ",Furticaria " +
                            ",Fasma " +
                            ",Fangioedema " +
                            ",Fmedicamentos " +
                            ",Falimentos " +
                            ",Fotros " +
                            ",Fotros1 " +
                            ",Ono_tiene " +
                            ",Odiabeticos " +
                            ",Ohipertensos " +
                            ",Otuberculosis " +
                            ",Ofibrosis_quistica " +
                            ",Ootros_heredo_familiares " +
                            ",Ootros_heredo_familiares1 " +
                            ",Ocardiacos " +
                            ",Orenales " +
                            ",Ocongenitas " +
                            ",Ocardiacos1 " +
                            ",Orenales1 " +
                            ",Ocongenitas1) " +
                            "VALUES " +
                            "("+ expediente +
                            "," + Pno_tiene +
                            "," + Prinitis +
                            "," + Purticaria +
                            "," + Pasma +
                            "," + Pangioedema +
                            "," + Pmedicamentos +
                            "," + Palimentos +
                            "," + Potros +
                            ",'" + Potros1 + "'" +
                            "," + Mno_tiene +
                            "," + Mrinitis +
                            "," + Murticaria +
                            "," + Masma +
                            "," + Mangioedema +
                            "," + Mmedicamentos +
                            "," + Malimentos +
                            "," + Motros +
                            ",'" + Motros1 + "'" +
                            "," + Ano_tiene +
                            "," + Arinitis +
                            "," + Aurticaria +
                            "," + Aasma +
                            "," + Aangioedema +
                            "," + Amedicamentos +
                            "," + Aalimentos +
                            "," + Aotros +
                            ",'" + Aotros1 + "'" +
                            ",'" + Ffamiliar + "'" +
                            "," + Fno_tiene +
                            "," + Frinitis +
                            "," + Furticaria +
                            "," + Fasma +
                            "," + Fangioedema +
                            "," + Fmedicamentos +
                            "," + Falimentos +
                            "," + Fotros +
                            ",'" + Fotros1 + "'" +
                            "," + Ono_tiene +
                            "," + Odiabeticos +
                            "," + Ohipertensos +
                            "," + Otuberculosis +
                            "," + Ofibrosis_quistica +
                            "," + Ootros_heredo_familiares +
                            ",'" + Ootros_heredo_familiares1 + "'" +
                            "," + Ocardiacos +
                            "," + Orenales +
                            "," + Ocongenitas +
                            ",'" + Ocardiacos1 + "'" +
                            ",'" + Orenales1 + "'" +
                            ",'" + Ocongenitas1 + "')";

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void guardarAntecedentes_Perinatales(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string Agesta = "0";
                if (txtagesta.Text != "") { Agesta = txtagesta.Text; }
                //string Aembarazo_normal = regresabit(cbaembarzo.Items[0].Selected);
                //string Aamenza_de_aborto = regresabit(cbaembarzo.Items[1].Selected);
                string Aembarazo_normal = "0";
                string Aamenza_de_aborto = "0";
                if (rblamenaza.SelectedIndex == 0)
                {
                    Aembarazo_normal = "1";
                }
                else { Aamenza_de_aborto = "1"; }
                string Aparto = regresabit(cbaembarzo.Items[0].Selected);
                string Aforceps = regresabit(cbaembarzo.Items[1].Selected);
                string Acesarea = regresabit(cbaembarzo.Items[2].Selected);
                string Ahipoxia_neonatal = regresabit(cbaembarzo1.Items[0].Selected);
                string Aembarazogemelar = txtembarazogmelar.Text;

                string peso_al_nacimiento = "0";
                if (txtnacimientos.Text != "")
                {
                    peso_al_nacimiento = txtnacimientos.Text;
                }
                string peso_al_nacimiento1 = ddlpesocaimientos.Text;

                string Dprematuro = regresabit(cbd.Items[0].Selected);
                string Dmaduro = regresabit(cbd.Items[1].Selected);
                string Dpostmaduro = regresabit(cbd.Items[2].Selected);

                string Nnormal = regresabit(cbn.Items[0].Selected);
                string Nictericia = regresabit(cbn.Items[1].Selected);
                string Nfototerapia = regresabit(cbn.Items[2].Selected);
                string Nexanguineo = regresabit(cbn.Items[3].Selected);
                string Nincubadora = regresabit(cbn.Items[4].Selected);
                string Ninfeccion = regresabit(cbn.Items[5].Selected);
                string Ninsuficiencia_respiratoria = regresabit(cbn.Items[6].Selected);
                string Notros = regresabit(cbnotros.Checked);
                string Notros1 = txtnotros.Text;

                string alimentacion_al_seno = ddlalimentacion_al_seno.SelectedValue;
                string inicios_de_ablactacion = ddlinicios_de_ablactacion.SelectedValue;

                string erge = regresabit(cberge.Checked);
                string intolerancia = regresabit(cbintolerancia.Checked);
                string Dnormal = regresabit(cbDnorma.Checked);
                string Danormal = regresabit(cbDanormal.Checked);
                string Danormal_razon = txtDanormal_razon.Text;

                consulta = " INSERT INTO Antecedentes_Perinatales " + 
                                    "(Expediente " + 
                                    ",Agesta " + 
                                    ",Aembarazo_normal " + 
                                    ",Aamenza_de_aborto " + 
                                    ",Aparto " + 
                                    ",Aforceps " + 
                                    ",Acesarea " + 
                                    ",Ahipoxia_neonatal " +
                                    ",Aembarazogemelar " + 
                                    ",peso_al_nacimiento " + 
                                    ",peso_al_nacimiento1 " + 
                                    ",Dprematuro " + 
                                    ",Dmaduro " + 
                                    ",Dpostmaduro " + 
                                    ",Nnormal " + 
                                    ",Nictericia " + 
                                    ",Nfototerapia " + 
                                    ",Nexanguineo " + 
                                    ",Nincubadora " + 
                                    ",Ninfeccion " + 
                                    ",Ninsuficiencia_respiratoria " + 
                                    ",Notros " + 
                                    ",Notros1 " + 
                                    ",alimentacion_al_seno " + 
                                    ",inicios_de_ablactacion " + 
                                    ",erge " + 
                                    ",intolerancia " + 
                                    ",Dnormal " + 
                                    ",Danormal " + 
                                    ",Danormal_razon) " + 
                                    " VALUES " + 
                                    "(" + Expediente +
                                    ",'" + Agesta + "'" +
                                    "," + Aembarazo_normal +
                                    "," + Aamenza_de_aborto +
                                    "," + Aparto +
                                    "," + Aforceps +
                                    "," + Acesarea +
                                    "," + Ahipoxia_neonatal +
                                    ",'" + Aembarazogemelar + "' " +
                                    "," + peso_al_nacimiento.Replace(",",".") + "" +
                                    ",'" + peso_al_nacimiento1 + "'" +
                                    "," + Dprematuro +
                                    "," + Dmaduro +
                                    "," + Dpostmaduro +
                                    "," + Nnormal +
                                    "," + Nictericia +
                                    "," + Nfototerapia +
                                    "," + Nexanguineo +
                                    "," + Nincubadora +
                                    "," + Ninfeccion +
                                    "," + Ninsuficiencia_respiratoria +
                                    "," + Notros +
                                    ",'" + Notros1 + "'" +
                                    "," + alimentacion_al_seno +
                                    "," + inicios_de_ablactacion +
                                    "," + erge +
                                    "," + intolerancia +
                                    "," + Dnormal +
                                    "," + Danormal +
                                    ",'" + Danormal_razon + "')";

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Actualizar Informacion
    public void actulizarAntecedentes_Heredo_Familiares(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Pno_tiene = regresabit(cbPrurito1.Items[0].Selected);
                string Prinitis = regresabit(cbPrurito1.Items[1].Selected);
                string Purticaria = regresabit(cbPrurito1.Items[2].Selected);
                string Pasma = regresabit(cbPrurito1.Items[3].Selected);
                string Pangioedema = regresabit(cbPrurito1.Items[4].Selected);
                string Pmedicamentos = regresabit(cbPrurito1.Items[5].Selected);
                string Palimentos = regresabit(cbPrurito1.Items[5].Selected);
                string Potros = regresabit(cbPrurito1.Items[6].Selected);
                string Potros1 = "";

                Potros1 = OsecrecionTextBox.Text;

                string Mno_tiene = regresabit(cbMadre.Items[0].Selected);
                string Mrinitis = regresabit(cbMadre.Items[1].Selected);
                string Murticaria = regresabit(cbMadre.Items[2].Selected);
                string Masma = regresabit(cbMadre.Items[3].Selected);
                string Mangioedema = regresabit(cbMadre.Items[4].Selected);
                string Mmedicamentos = regresabit(cbMadre.Items[5].Selected);
                string Malimentos = regresabit(cbMadre.Items[6].Selected);
                string Motros = regresabit(cbMadre.Items[7].Selected);
                string Motros1 = "";

                Motros1 = txtOtrosMadre.Text;

                string Ano_tiene = regresabit(cbAmbos.Items[0].Selected);
                string Arinitis = regresabit(cbAmbos.Items[1].Selected);
                string Aurticaria = regresabit(cbAmbos.Items[2].Selected);
                string Aasma = regresabit(cbAmbos.Items[3].Selected);
                string Aangioedema = regresabit(cbAmbos.Items[4].Selected);
                string Amedicamentos = regresabit(cbAmbos.Items[5].Selected);
                string Aalimentos = regresabit(cbAmbos.Items[6].Selected);
                string Aotros = regresabit(cbAmbos.Items[7].Selected);
                string Aotros1 = "";

                Aotros1 = txtAmbosOtros.Text;

                string Ffamiliar = "";
                string Fno_tiene = regresabit(cbOtroFamiliar.Items[0].Selected);
                string Frinitis = regresabit(cbOtroFamiliar.Items[1].Selected);
                string Furticaria = regresabit(cbOtroFamiliar.Items[2].Selected);
                string Fasma = regresabit(cbOtroFamiliar.Items[3].Selected);
                string Fangioedema = regresabit(cbOtroFamiliar.Items[4].Selected);
                string Fmedicamentos = regresabit(cbOtroFamiliar.Items[5].Selected);
                string Falimentos = regresabit(cbOtroFamiliar.Items[6].Selected);
                string Fotros = regresabit(cbOtroFamiliar.Items[7].Selected);
                string Fotros1 = "";
                Ffamiliar = txtOtroFamiliar.Text;

                Fotros1 = txtOtroFamiliarOtro.Text;

                string Ono_tiene = regresabit(cbOtrosantecendeshere.Items[0].Selected);
                string Odiabeticos = regresabit(cbOtrosantecendeshere.Items[1].Selected);
                string Ohipertensos = regresabit(cbOtrosantecendeshere.Items[2].Selected);
                string Otuberculosis = regresabit(cbOtrosantecendeshere.Items[3].Selected);
                string Ofibrosis_quistica = regresabit(cbOtrosantecendeshere.Items[4].Selected);
                string Ootros_heredo_familiares = regresabit(cbOtrosantecendeshere.Items[5].Selected);
                string Ootros_heredo_familiares1 = "";
                string Ocardiacos = regresabit(cbOcardiacos.Checked);
                string Orenales = regresabit(cbOrenales.Checked);
                string Ocongenitas = regresabit(cbOcongenitas.Checked);
                string Ocardiacos1 = "";
                string Orenales1 = "";
                string Ocongenitas1 = "";
                Ffamiliar = txtOtroFamiliar.Text;

                Ootros_heredo_familiares1 = txtOotros_heredo_familiares1.Text;

                Ocardiacos1 = txtOcardiacos.Text;
                Orenales1 = txtOrenales.Text;
                Ocongenitas1 = txtOcongenitas.Text;
                consulta = "UPDATE Antecedentes_Heredo_Familiares  set " +
                            "            Pno_tiene=" +Pno_tiene +
                            "           ,Prinitis=" +Prinitis +
                            "           ,Purticaria=" +Purticaria +
                            "           ,Pasma=" +Pasma +
                            "           ,Pangioedema=" +Pangioedema +
                            "           ,Pmedicamentos=" +Pmedicamentos +
                            "           ,Palimentos=" +Palimentos +
                            "           ,Potros=" +Potros +
                            "           ,Potros1='" +Potros1 + "'" +
                            "           ,Mno_tiene=" +Mno_tiene +
                            "           ,Mrinitis=" +Mrinitis +
                            "           ,Murticaria=" +Murticaria +
                            "           ,Masma=" +Masma +
                            "           ,Mangioedema=" +Mangioedema +
                            "           ,Mmedicamentos=" +Mmedicamentos +
                            "           ,Malimentos=" +Malimentos +
                            "           ,Motros=" +Motros +
                            "           ,Motros1='" +Motros1 + "'" +
                            "           ,Ano_tiene=" +Ano_tiene +
                            "           ,Arinitis=" +Arinitis +
                            "           ,Aurticaria=" +Aurticaria +
                            "           ,Aasma=" +Aasma +
                            "           ,Aangioedema=" +Aangioedema +
                            "           ,Amedicamentos=" +Amedicamentos +
                            "           ,Aalimentos=" +Aalimentos +
                            "           ,Aotros=" +Aotros +
                            "           ,Aotros1='" +Aotros1 + "'" +
                            "           ,Ffamiliar='" +Ffamiliar + "'" +
                            "           ,Fno_tiene=" +Fno_tiene +
                            "           ,Frinitis=" +Frinitis +
                            "           ,Furticaria=" +Furticaria +
                            "           ,Fasma=" +Fasma +
                            "           ,Fangioedema=" +Fangioedema +
                            "           ,Fmedicamentos=" +Fmedicamentos +
                            "           ,Falimentos=" +Falimentos +
                            "           ,Fotros=" +Fotros +
                            "           ,Fotros1='" +Fotros1 + "'" +
                            "           ,Ono_tiene=" +Ono_tiene +
                            "           ,Odiabeticos=" +Odiabeticos +
                            "           ,Ohipertensos=" +Ohipertensos +
                            "           ,Otuberculosis=" +Otuberculosis +
                            "           ,Ofibrosis_quistica=" +Ofibrosis_quistica +
                            "           ,Ootros_heredo_familiares=" +Ootros_heredo_familiares +
                            "           ,Ootros_heredo_familiares1='" +Ootros_heredo_familiares1 + "'" +
                            "           ,Ocardiacos=" +Ocardiacos +
                            "           ,Orenales=" +Orenales +
                            "           ,Ocongenitas=" +Ocongenitas +
                            "           ,Ocardiacos1='" +Ocardiacos1 + "'" +
                            "           ,Orenales1='" +Orenales1 + "'" +
                            "           ,Ocongenitas1='" +Ocongenitas1 + "'";

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void actulizaAntecedentes_Perinatales(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string Agesta = "0";
                if (txtagesta.Text != "") { Agesta = txtagesta.Text; }
                string Aembarazo_normal = "0";
                string Aamenza_de_aborto = "0";

                if (rblamenaza.SelectedIndex == 0)
                {
                    Aembarazo_normal = "1";
                }
                else { Aamenza_de_aborto = "1"; }

                string Aparto = regresabit(cbaembarzo.Items[0].Selected);
                string Aforceps = regresabit(cbaembarzo.Items[1].Selected);
                string Acesarea = regresabit(cbaembarzo.Items[2].Selected);

                string Ahipoxia_neonatal = regresabit(cbaembarzo1.Items[0].Selected);
                string Aembarazogemelar = txtembarazogmelar.Text;

                string peso_al_nacimiento = "0";
                if (txtnacimientos.Text != "") { peso_al_nacimiento = txtnacimientos.Text; }
                string peso_al_nacimiento1 = ddlpesocaimientos.Text;

                string Dprematuro = regresabit(cbd.Items[0].Selected);
                string Dmaduro = regresabit(cbd.Items[1].Selected);
                string Dpostmaduro = regresabit(cbd.Items[2].Selected);

                string Nnormal = regresabit(cbn.Items[0].Selected);
                string Nictericia = regresabit(cbn.Items[1].Selected);
                string Nfototerapia = regresabit(cbn.Items[2].Selected);
                string Nexanguineo = regresabit(cbn.Items[3].Selected);
                string Nincubadora = regresabit(cbn.Items[4].Selected);
                string Ninfeccion = regresabit(cbn.Items[5].Selected);
                string Ninsuficiencia_respiratoria = regresabit(cbn.Items[6].Selected);
                string Notros = regresabit(cbnotros.Checked);
                string Notros1 = txtnotros.Text;

                string alimentacion_al_seno = ddlalimentacion_al_seno.SelectedValue;
                string inicios_de_ablactacion = ddlinicios_de_ablactacion.SelectedValue;

                string erge = regresabit(cberge.Checked);
                string intolerancia = regresabit(cbintolerancia.Checked);
                string Dnormal = regresabit(cbDnorma.Checked);
                string Danormal = regresabit(cbDanormal.Checked);
                string Danormal_razon = txtDanormal_razon.Text;

                consulta="Update Antecedentes_Perinatales SET" +                            
                            " Agesta = '" + Agesta + "' " +
                            ",Aembarazo_normal = " + Aembarazo_normal +
                            ",Aamenza_de_aborto = " +  Aamenza_de_aborto +
                            ",Aparto = " + Aparto +
                            ",Aforceps = " + Aforceps +
                            ",Acesarea = " + Acesarea +
                            ",Ahipoxia_neonatal = " +Ahipoxia_neonatal +
                            ",Aembarazogemelar = '" + Aembarazogemelar + "' " +
                            ",peso_al_nacimiento = " + peso_al_nacimiento.Replace(",",".") +
                            ",peso_al_nacimiento1 = '" + peso_al_nacimiento1 + "' "+
                            ",Dprematuro = " + Dprematuro +
                            ",Dmaduro = " +Dmaduro +
                            ",Dpostmaduro = " +  Dpostmaduro +
                            ",Nnormal = " +   Nnormal +
                            ",Nictericia = " + Nictericia +
                            ",Nfototerapia = " +           Nfototerapia +
                            ",Nexanguineo = " +           Nexanguineo +
                            ",Nincubadora = " +           Nincubadora +
                            ",Ninfeccion = " +           Ninfeccion +
                            ",Ninsuficiencia_respiratoria = " +           Ninsuficiencia_respiratoria +
                            ",Notros = " +           Notros +
                            ",Notros1 = '" +           Notros1 + "' "+
                            ",alimentacion_al_seno = " +           alimentacion_al_seno +
                            ",inicios_de_ablactacion = " +           inicios_de_ablactacion +
                            ",erge = " +           erge +
                            ",intolerancia = " +           intolerancia +
                            ",Dnormal = " +           Dnormal +
                            ",Danormal = " +           Danormal +
                            ",Danormal_razon = '" +           Danormal_razon + "' Where Expediente = " + Expediente;

                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    command.ExecuteReader();
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Ejecutar Guardado
    protected void ibtn_guardar_Click(object sender, ImageClickEventArgs e)
    {
        guardar();
    }
    //Guardar
    public void guardar()
    {
        if (Request.QueryString["exp"] != null)
        {
            string exp = Request.QueryString["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarAntecedentes_Heredo_Familiares(exp))
            {
                //llamar Actualizar 
                actulizarAntecedentes_Heredo_Familiares(exp);
            }
            else
            {
                //llamar insertar 
                guardarAntecedentes_Heredo_Familiares(exp);
            }
            if (verificarAntecedentes_Perinatales(exp))
            {
                //llamar Actualizar 
                actulizaAntecedentes_Perinatales(exp);
            }
            else
            {
                //llamar insertar
                guardarAntecedentes_Perinatales(exp);
            }
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarAntecedentes_Heredo_Familiares(exp))
            {
                //llamar Actualizar 
                actulizarAntecedentes_Heredo_Familiares(exp);
            }
            else
            {
                //llamar insertar 
                guardarAntecedentes_Heredo_Familiares(exp);
            }
            if (verificarAntecedentes_Perinatales(exp))
            {
                //llamar Actualizar 
                actulizaAntecedentes_Perinatales(exp);
            }
            else
            {
                //llamar insertar
                guardarAntecedentes_Perinatales(exp);
            }
        }
    }
    //  
    public Boolean verificarAntecedentes_Heredo_Familiares(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select Expediente from Antecedentes_Heredo_Familiares where Expediente=" + exp;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (command.ExecuteScalar() != null)
                    {
                        if (command.ExecuteScalar().ToString() == exp)
                        {
                            expGuardado = true;
                        }
                    }
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expGuardado;
    }

    public Boolean verificarAntecedentes_Perinatales(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Evolucion
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select Expediente from Antecedentes_Perinatales where Expediente=" + exp;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (command.ExecuteScalar() != null)
                    {
                        if (command.ExecuteScalar().ToString() == exp)
                        {
                            expGuardado = true;
                        }
                    }
                    con.Close();
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expGuardado;
    }

    public string regresabit(Boolean cboxtrue)
    {
        string regresa = "0";
        if (cboxtrue) { regresa = "1"; }
        return regresa;
    }
    public Boolean regresaBool(string dtbool)
    {
        Boolean regresa = false;
        if (dtbool=="1") { regresa = true; }
        if (dtbool == "True") { regresa = true; }
        return regresa;
    }
    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
            guardarCerrar();
        }
    }
    //Validar CheckBoxList
    protected void cbPrurito1_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbPrurito1, result);
        //Items[0].Selected
        if (cbPrurito1.Items[0].Selected == true && cbMadre.Items[0].Selected == true) { cbAmbos.Items[0].Selected = true; enfalse(); }
        if (cbPrurito1.Items[1].Selected == true && cbMadre.Items[1].Selected == true) { cbAmbos.Items[1].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[1].Selected = false; }
        if (cbPrurito1.Items[2].Selected == true && cbMadre.Items[2].Selected == true) { cbAmbos.Items[2].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[2].Selected = false; }
        if (cbPrurito1.Items[3].Selected == true && cbMadre.Items[3].Selected == true) { cbAmbos.Items[3].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[3].Selected = false; }
        if (cbPrurito1.Items[4].Selected == true && cbMadre.Items[4].Selected == true) { cbAmbos.Items[4].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[4].Selected = false; }
        if (cbPrurito1.Items[5].Selected == true && cbMadre.Items[5].Selected == true) { cbAmbos.Items[5].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[5].Selected = false; }
        if (cbPrurito1.Items[6].Selected == true && cbMadre.Items[6].Selected == true) { cbAmbos.Items[6].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[6].Selected = false; }
        if (cbPrurito1.Items[7].Selected == true && cbMadre.Items[7].Selected == true) { cbAmbos.Items[7].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[7].Selected = false; }
        if (cbPrurito1.Items[7].Selected) { OsecrecionTextBox.Focus(); OsecrecionTextBox.ReadOnly = false; } else { OsecrecionTextBox.Text = ""; OsecrecionTextBox.ReadOnly = true; }
    }                                                                                                                                                                                
    protected void cbMadre_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbMadre, result);

        if (cbPrurito1.Items[0].Selected == true && cbMadre.Items[0].Selected == true) { cbAmbos.Items[0].Selected = true; enfalse(); }
        if (cbPrurito1.Items[1].Selected == true && cbMadre.Items[1].Selected == true) { cbAmbos.Items[1].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[1].Selected = false; }
        if (cbPrurito1.Items[2].Selected == true && cbMadre.Items[2].Selected == true) { cbAmbos.Items[2].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[2].Selected = false; }
        if (cbPrurito1.Items[3].Selected == true && cbMadre.Items[3].Selected == true) { cbAmbos.Items[3].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[3].Selected = false; }
        if (cbPrurito1.Items[4].Selected == true && cbMadre.Items[4].Selected == true) { cbAmbos.Items[4].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[4].Selected = false; }
        if (cbPrurito1.Items[5].Selected == true && cbMadre.Items[5].Selected == true) { cbAmbos.Items[5].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[5].Selected = false; }
        if (cbPrurito1.Items[6].Selected == true && cbMadre.Items[6].Selected == true) { cbAmbos.Items[6].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[6].Selected = false; }
        if (cbPrurito1.Items[7].Selected == true && cbMadre.Items[7].Selected == true) { cbAmbos.Items[7].Selected = true; cbAmbos.Items[0].Selected = false; } else { cbAmbos.Items[7].Selected = false; }
        if (cbMadre.Items[7].Selected == true) { txtOtrosMadre.Focus(); txtOtrosMadre.ReadOnly = false; } else { txtOtrosMadre.Text = ""; txtOtrosMadre.ReadOnly = true; }
    }
    protected void cbAmbos_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbAmbos, result);
        if (cbAmbos.Items[7].Selected == true) { txtAmbosOtros.Focus(); txtAmbosOtros.ReadOnly = false; } else { txtAmbosOtros.Text = ""; txtAmbosOtros.ReadOnly = true; }
    }
    protected void cbOtroFamiliar_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbOtroFamiliar, result);    
        //c.verificarcb(cbotros, txtosecrecion);
        if (cbOtroFamiliar.Items[0].Selected == false) { txtOtroFamiliar.ReadOnly = false; txtOtroFamiliar.Focus(); } else { txtOtroFamiliar.Text = ""; txtOtroFamiliar.ReadOnly = true; }
        if (cbOtroFamiliar.Items[7].Selected == true) { txtOtroFamiliarOtro.ReadOnly = false; txtOtroFamiliarOtro.Focus(); } else { txtOtroFamiliarOtro.Text = ""; txtOtroFamiliarOtro.ReadOnly = true; }
    }
    protected void cbOtrosantecendeshere_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbOtrosantecendeshere, result);
        if (cbOtrosantecendeshere.Items[0].Selected)
        {
            cbOcardiacos.Checked = false;
            txtOcardiacos.Text = "";
            txtOcardiacos.ReadOnly = true;
            cbOrenales.Checked = false;
            txtOrenales.Text = "";
            txtOrenales.ReadOnly = true;
            cbOcongenitas.Checked = false;
            txtOcongenitas.Text = "";
            txtOcongenitas.ReadOnly = true;
        }       
        if (cbOtrosantecendeshere.Items[5].Selected)
        {
            txtOotros_heredo_familiares1.ReadOnly = false;
            txtOotros_heredo_familiares1.Focus();
        }
        else
        {
            txtOotros_heredo_familiares1.ReadOnly = true;
            txtOotros_heredo_familiares1.Text = "";
        }
    }

    public void enfalse()
    {
        cbAmbos.Items[1].Selected = false;
        cbAmbos.Items[2].Selected = false;
        cbAmbos.Items[3].Selected = false;
        cbAmbos.Items[4].Selected = false;
        cbAmbos.Items[5].Selected = false;
        cbAmbos.Items[6].Selected = false;
        cbAmbos.Items[7].Selected = false;
    }
    protected void cbOcardiacos_CheckedChanged(object sender, EventArgs e)
    {
        if (cbOcardiacos.Checked)
        {
            txtOcardiacos.ReadOnly = false;
            txtOcardiacos.Focus();
            cbOtrosantecendeshere.Items[0].Selected = false;
        }
        else
        {
            txtOcardiacos.Text = "";
            txtOcardiacos.ReadOnly = true;
        }
    }
    protected void cbOrenales_CheckedChanged(object sender, EventArgs e)
    {
        if (cbOrenales.Checked)
        {
            txtOrenales.ReadOnly = false;
            txtOrenales.Focus();
            cbOtrosantecendeshere.Items[0].Selected = false;
        }
        else
        {
            txtOrenales.Text = "";
            txtOrenales.ReadOnly = true;
        }
    }
    protected void cbOcongenitas_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbOcongenitas, txtOcongenitas);
        if (cbOcongenitas.Checked)
        {
            //txtOcongenitas.ReadOnly = false;
            //txtOcongenitas.Focus();
            cbOtrosantecendeshere.Items[0].Selected = false;
        }
        //else
        //{
        //    txtOcongenitas.Text = "";
        //    txtOcongenitas.ReadOnly = true;
        //}
    }

    protected void cbaembarzo_SelectedIndexChanged(object sender, EventArgs e)
    {
        //clinica c = new clinica();
        //string result = Request.Form["__EVENTTARGET"];
        //c.controlcbl(cbOtroFamiliar, result);
        //c.verificarcb(cbotros, txtosecrecion);
        //if (cbOtroFamiliar.Items[0].Selected == false) { txtOtroFamiliar.ReadOnly = false; txtOtroFamiliar.Focus(); } else { txtOtroFamiliar.Text = ""; txtOtroFamiliar.ReadOnly = true; }
        if (cbaembarzo1.Items[1].Selected == true)
        { txtembarazogmelar.ReadOnly = false; txtembarazogmelar.Focus(); } 
        else { txtembarazogmelar.Text = ""; txtembarazogmelar.ReadOnly = true; }
    }
    protected void cbn_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbn, result);
        //c.verificarcb(cbotros, txtosecrecion);
        //if (cbOtroFamiliar.Items[0].Selected == false) { txtOtroFamiliar.ReadOnly = false; txtOtroFamiliar.Focus(); } else { txtOtroFamiliar.Text = ""; txtOtroFamiliar.ReadOnly = true; }
        if (cbn.Items[0].Selected) { cbnotros.Checked = false; txtembarazogmelar.Text = ""; txtembarazogmelar.ReadOnly = true; }
    }
    protected void cbnotros_CheckedChanged(object sender, EventArgs e)
    {
        //clinica c = new clinica();
        //string result = Request.Form["__EVENTTARGET"];
        //c.controlcbl(cbOtroFamiliar, result);
        //c.verificarcb(cbotros, txtosecrecion);
        //if (cbOtroFamiliar.Items[0].Selected == false) { txtOtroFamiliar.ReadOnly = false; txtOtroFamiliar.Focus(); } else { txtOtroFamiliar.Text = ""; txtOtroFamiliar.ReadOnly = true; }
        if (cbnotros.Checked)
        { cbn.Items[0].Selected = false; txtnotros.ReadOnly = false; txtnotros.Focus(); }
        else { txtnotros.Text = ""; txtnotros.ReadOnly = true; }
    }
    protected void cbDnorma_CheckedChanged(object sender, EventArgs e)
    {
        //clinica c = new clinica();
        //string result = Request.Form["__EVENTTARGET"];
        //c.controlcbl(cbOtroFamiliar, result);
        //c.verificarcb(cbotros, txtosecrecion);
        //if (cbOtroFamiliar.Items[0].Selected == false) { txtOtroFamiliar.ReadOnly = false; txtOtroFamiliar.Focus(); } else { txtOtroFamiliar.Text = ""; txtOtroFamiliar.ReadOnly = true; }
        if (cbDnorma.Checked)
        {
            cbDanormal.Checked = false;
            txtDanormal_razon.Text = "";
        }
    }
    protected void cbDanormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cbDanormal.Checked)
        {
            cbDnorma.Checked = false;
            txtDanormal_razon.ReadOnly = false;
            txtDanormal_razon.Focus();
        } 
    }
}