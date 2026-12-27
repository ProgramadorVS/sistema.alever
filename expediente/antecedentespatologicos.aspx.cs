using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class antecedentespatologicos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {        
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["exp"] != null)
            {            
                cargarAntecedentes_Patologicos(Request.QueryString["exp"].ToString());
                cargarMedio_Ambiente(Request.QueryString["exp"].ToString());     
                cargaralergicoa(Request.QueryString["exp"].ToString());     
            }
        }
        //guardar();
    }

    protected void Page_Unload(object sender, EventArgs e)
    {        
        guardar();
    }

    

    public void cargarAntecedentes_Patologicos(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "SELECT Expediente " +
                                "      ,Eninguna " +
                                "      ,Evaricela " +
                                "      ,Esarampión " +
                                "      ,Erubeola " +
                                "      ,Eparodititis " +
                                "      ,Ehepatitis_A " +
                                "      ,Ehepatitis_B " +
                                "      ,EDengue " +
                                "      ,ECOVID " +
                                "      ,EInfluenza " +
                                "      ,Efiebre_tifoidea " +
                                "      ,Eotras_enfermedades " +
                                "      ,Eotras_enfermedades1 " +
                                "      ,Cninguna " +
                                "      ,Cadenoides " +
                                "      ,Camigdalas " +
                                "      ,Ccornetes " +
                                "      ,Crinoplastia " +
                                "      ,Capendice " +
                                "      ,Cotras " +
                                "      ,Cotras1 " +
                                "  FROM Antecedentes_Patologicos " +
                                " where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        cblPrurito1.Items[0].Selected = regresaBool(dt.Rows[0]["Eninguna"].ToString());
                        cblPrurito1.Items[1].Selected = regresaBool(dt.Rows[0]["Evaricela"].ToString());
                        cblPrurito1.Items[2].Selected = regresaBool(dt.Rows[0]["Esarampión"].ToString());
                        cblPrurito1.Items[3].Selected = regresaBool(dt.Rows[0]["Erubeola"].ToString());
                        cblPrurito1.Items[4].Selected = regresaBool(dt.Rows[0]["Eparodititis"].ToString());
                        cblPrurito1.Items[5].Selected = regresaBool(dt.Rows[0]["Ehepatitis_A"].ToString());
                        cblPrurito1.Items[6].Selected = regresaBool(dt.Rows[0]["Ehepatitis_B"].ToString());
                        cblPrurito1.Items[7].Selected = regresaBool(dt.Rows[0]["EDengue"].ToString());
                        cblPrurito1.Items[8].Selected = regresaBool(dt.Rows[0]["ECOVID"].ToString());
                        cblPrurito1.Items[9].Selected = regresaBool(dt.Rows[0]["EInfluenza"].ToString());

                        // textotrotipohep.Text = dt.Rows[0]["Eotra_hepatitis1"].ToString();

                        cbliebreotras.Items[0].Selected = regresaBool(dt.Rows[0]["Efiebre_tifoidea"].ToString());
                        cbliebreotras.Items[1].Selected = regresaBool(dt.Rows[0]["Eotras_enfermedades"].ToString());

                        txtotrasenfer.Text = dt.Rows[0]["Eotras_enfermedades1"].ToString();

                        cblcirugias.Items[0].Selected = regresaBool(dt.Rows[0]["Cninguna"].ToString());
                        cblcirugias.Items[1].Selected = regresaBool(dt.Rows[0]["Cadenoides"].ToString());
                        cblcirugias.Items[2].Selected = regresaBool(dt.Rows[0]["Camigdalas"].ToString());
                        cblcirugias.Items[3].Selected = regresaBool(dt.Rows[0]["Ccornetes"].ToString());
                        cblcirugias.Items[4].Selected = regresaBool(dt.Rows[0]["Crinoplastia"].ToString());
                        cblcirugias.Items[5].Selected = regresaBool(dt.Rows[0]["Capendice"].ToString());
                        cblcirugias.Items[6].Selected = regresaBool(dt.Rows[0]["Cotras"].ToString());

                        txtotrscirugias.Text = dt.Rows[0]["Cotras1"].ToString();

                    }
                    
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void cargarMedio_Ambiente(string expediente)
    {
        try
        {            
            string consulta = "select * from Medio_Ambiente where Expediente=" + expediente;
            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt(consulta);
            if (dt.Rows.Count > 0)
            {
                cbguarderia.Checked = regresaBool(dt.Rows[0]["Guarderia"].ToString());

                if (regresaBool(dt.Rows[0]["FpacienteNO"].ToString()) == true)
                {
                    this.rblfomador.SelectedIndex = 0;
                }
                else 
                {
                    this.rblfomador.SelectedIndex = 1;
                }
 

                this.txtcantidad.Text=dt.Rows[0]["FpacienteCantidad"].ToString();
                this.txtdescripcion.Text = dt.Rows[0]["FpacienteDescripcion"].ToString();




                if (regresaBool(dt.Rows[0]["Fninguno"].ToString()) == true)
                {
                    rbltipoevo.SelectedIndex = 0;
                }
                if (regresaBool(dt.Rows[0]["Fpadre"].ToString()) == true)
                {
                    rbltipoevo.SelectedIndex = 1;
                }
                if (regresaBool(dt.Rows[0]["Fmadre"].ToString()) == true)
                {
                    rbltipoevo.SelectedIndex = 2;
                }
                if (regresaBool(dt.Rows[0]["Fambos"].ToString()) == true)
                {
                    rbltipoevo.SelectedIndex = 3;
                }
                cbnotiene.Checked = regresaBool(dt.Rows[0]["Pno_tiene"].ToString());
                cbhojas.Checked = regresaBool(dt.Rows[0]["Phojas"].ToString());
                cbflores.Checked = regresaBool(dt.Rows[0]["Pflores"].ToString());
                txtplantas.Text = dt.Rows[0]["Pplanta"].ToString();


                if (regresaBool(dt.Rows[0]["Ano_tiene"].ToString()) == true)
                {
                    rblanimales.SelectedIndex = 0;
                }
                if (regresaBool(dt.Rows[0]["Apelo"].ToString()) == true)
                {
                    rblanimales.SelectedIndex = 1;
                }
                if (regresaBool(dt.Rows[0]["Aplumas"].ToString()) == true)
                {
                    rblanimales.SelectedIndex = 2;
                }
                if (regresaBool(dt.Rows[0]["Aambos"].ToString()) == true)
                {
                    rblanimales.SelectedIndex = 3;
                }
                cbperro.Checked = regresaBool(dt.Rows[0]["Aperro"].ToString());
                cbgato.Checked = regresaBool(dt.Rows[0]["Agato"].ToString());
                cbpelootro.Checked = regresaBool(dt.Rows[0]["Aotro"].ToString());
                txtpelootro.Text = dt.Rows[0]["Aotro1"].ToString();
                cbinfecciones.Checked = regresaBool(dt.Rows[0]["Infecciones"].ToString());
                txtinfecciones.Text = dt.Rows[0]["Infecciones1"].ToString();
                if (regresaBool(dt.Rows[0]["Alno_tiene"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 0;
                }
                if (regresaBool(dt.Rows[0]["Aldelcron"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 1;
                }
                if (regresaBool(dt.Rows[0]["Alplumas"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 2;
                }
                if (regresaBool(dt.Rows[0]["Alpochota"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 3;
                }
                if (regresaBool(dt.Rows[0]["Alhule"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 4;
                }
                if (regresaBool(dt.Rows[0]["Alotros"].ToString()) == true)
                {
                    rbalmohada.SelectedIndex = 5;
                }
                txtalmohadaotro.Text = dt.Rows[0]["Alotros1"].ToString();
                cblventilzacion.Items[0].Selected = regresaBool(dt.Rows[0]["Vnormal"].ToString());
                cblventilzacion.Items[1].Selected = regresaBool(dt.Rows[0]["Vventiladores"].ToString());
                cblventilzacion.Items[2].Selected = regresaBool(dt.Rows[0]["Vaire_acondicionado"].ToString());

                cblcondiexternas.Items[0].Selected = regresaBool(dt.Rows[0]["Cnormal"].ToString());
                cblcondiexternas.Items[1].Selected = regresaBool(dt.Rows[0]["Chumedad"].ToString());
                cblcondiexternas.Items[2].Selected = regresaBool(dt.Rows[0]["Cpolvo_en_casa"].ToString());

                cblreccionacon.Items[0].Selected = regresaBool(dt.Rows[0]["Rsin_reaccion"].ToString());
                cblreccionacon.Items[1].Selected = regresaBool(dt.Rows[0]["Rejercicio"].ToString());
                cblreccionacon.Items[2].Selected = regresaBool(dt.Rows[0]["Remociones"].ToString());
                cblreccionacon.Items[3].Selected = regresaBool(dt.Rows[0]["RcambiosTemp"].ToString());
                cblreccionacon.Items[4].Selected = regresaBool(dt.Rows[0]["Rinfecciones1"].ToString());
                cblreccionacon.Items[5].Selected = regresaBool(dt.Rows[0]["Rotros"].ToString());
                txtrecconotros.Text = dt.Rows[0]["Rotros1"].ToString();

                cblalergicoamedic.Items[0].Selected = regresaBool(dt.Rows[0]["Amno"].ToString());
                cblalergicoamedic.Items[1].Selected = regresaBool(dt.Rows[0]["Ampenicilina"].ToString());
                cblalergicoamedic.Items[2].Selected = regresaBool(dt.Rows[0]["Amsulfas"].ToString());
                cblalergicoamedic.Items[3].Selected = regresaBool(dt.Rows[0]["Ammacrolidos"].ToString());
                cblalergicoamedic.Items[4].Selected = regresaBool(dt.Rows[0]["Amasa"].ToString());
                cblalergicoamedic.Items[5].Selected = regresaBool(dt.Rows[0]["Amdipirona"].ToString());
                cblalergicoamedic.Items[6].Selected = regresaBool(dt.Rows[0]["Amaminoglocucido"].ToString());
                cblalergicoamedic.Items[7].Selected = regresaBool(dt.Rows[0]["Ammedios_de_contraste"].ToString());
                cblalergicoamedic.Items[8].Selected = regresaBool(dt.Rows[0]["Amanestesicos"].ToString());
                cblalergicoamedic.Items[9].Selected = regresaBool(dt.Rows[0]["Amaines"].ToString());
                cblalergicoamedic.Items[10].Selected = regresaBool(dt.Rows[0]["Amquinolonas"].ToString());
                cblalergicoamedic.Items[11].Selected = regresaBool(dt.Rows[0]["Amotros"].ToString());
                //txtotrosmedicamentosmas.Text = dt.Rows[0]["Amotros1"].ToString();
                txtalergicomedicotros.Text = dt.Rows[0]["Amotros1"].ToString();

                cbtipotecho.Items[0].Selected = regresaBool(dt.Rows[0]["Claminazing"].ToString());
                cbtipotecho.Items[1].Selected = regresaBool(dt.Rows[0]["Claminasbesto"].ToString());
                cbtipotecho.Items[2].Selected = regresaBool(dt.Rows[0]["Cconcreto"].ToString());
                txttipotecho.Text = dt.Rows[0]["Ctipotecho"].ToString();
            }
            else
            {
                // no hay datos de la consulta
                rblfomador.SelectedIndex = 0;
                rbalmohada.SelectedIndex = 0;
                rblanimales.SelectedIndex=0;
                cbnotiene.Checked = true;
                rbltipoevo.SelectedIndex = 0;
              
            }
        }        
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Guardar Informacion
    public void guardarAntecedentes_Patologicos(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Eninguna = regresabit(cblPrurito1.Items[0].Selected);
                string Evaricela = regresabit(cblPrurito1.Items[1].Selected);
                string Esarampión = regresabit(cblPrurito1.Items[2].Selected);
                string Erubeola = regresabit(cblPrurito1.Items[3].Selected);
                string Eparodititis = regresabit(cblPrurito1.Items[4].Selected);
                string Ehepatitis_A = regresabit(cblPrurito1.Items[5].Selected);
                string Ehepatitis_B = regresabit(cblPrurito1.Items[6].Selected);
                string EDengue = regresabit(cblPrurito1.Items[7].Selected);
                string ECOVID = regresabit(cblPrurito1.Items[8].Selected);
                string EInfluenza = regresabit(cblPrurito1.Items[9].Selected);



                string Efiebre_tifoidea = regresabit(cbliebreotras.Items[0].Selected);
                string Eotras_enfermedades = regresabit(cbliebreotras.Items[1].Selected);
                string Eotras_enfermedades1 = txtotrasenfer.Text;

                string Cninguna = regresabit(cblcirugias.Items[0].Selected);
                string Cadenoides = regresabit(cblcirugias.Items[1].Selected);
                string Camigdalas = regresabit(cblcirugias.Items[2].Selected);
                string Ccornetes = regresabit(cblcirugias.Items[3].Selected);
                string Crinoplastia = regresabit(cblcirugias.Items[4].Selected);
                string Capendice = regresabit(cblcirugias.Items[5].Selected);
                string Cotras = regresabit(cblcirugias.Items[6].Selected);
                string Cotras1 = txtotrscirugias.Text;

                consulta = " INSERT INTO Antecedentes_Patologicos " +
                            "(Expediente" +
                            ",Eninguna " +
                            ",Evaricela " +
                            ",Esarampión " +
                            ",Erubeola " +
                            ",Eparodititis " +
                            ",Ehepatitis_A " +
                            ",Ehepatitis_B " +
                            ",EDengue " +
                             ",ECOVID " +
                             ",EInfluenza " +
                            ",Efiebre_tifoidea " +
                            ",Eotras_enfermedades " +
                            ",Eotras_enfermedades1 " +
                            ",Cninguna " +
                            ",Cadenoides " +
                            ",Camigdalas " +
                            ",Ccornetes " +
                            ",Crinoplastia " +
                            ",Capendice " +
                            ",Cotras " +
                            ",Cotras1) " +
                            " VALUES " +
                            "(" +expediente +
                            "," +Eninguna +
                            "," +Evaricela +
                            "," +Esarampión +
                            "," +Erubeola +
                            "," +Eparodititis +
                            "," +Ehepatitis_A +
                            "," +Ehepatitis_B +
                            "," +EDengue +
                             "," + ECOVID +
                             "," + EInfluenza +
                            "," +Efiebre_tifoidea +
                            "," +Eotras_enfermedades +
                            ",'" +Eotras_enfermedades1 + "'" +
                            "," +Cninguna +
                            "," +Cadenoides +
                            "," +Camigdalas +
                            "," +Ccornetes +
                            "," +Crinoplastia +
                            "," +Capendice +
                            "," +Cotras +
                            ",'" +Cotras1 + "')";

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
    public void guardarMedio_Ambiente(string expediente)
    {
        try
        {
            string Expediente =expediente ;
            string Guarderia = regresabit(cbguarderia.Checked);
            string Fninguno ="0";
            string Fpadre ="0";
            string Fmadre ="0";
            string Fambos ="0";



            string FpacienteSI="0";
            string FpacienteNO="0";
            string FpacienteDescripcion = "";
            string FpacienteCantidad = "";

            switch (rblfomador.SelectedIndex)
            {
                case 0:
                    FpacienteNO = "1";
                    break;
                case 1:
                    FpacienteSI = "1";
                    break;
            }

            FpacienteCantidad = this.txtcantidad.Text;
            FpacienteDescripcion = this.txtdescripcion.Text;
            if (string.IsNullOrEmpty(FpacienteCantidad)) { FpacienteCantidad = "0"; }
            switch (rbltipoevo.SelectedIndex)
            {
                case 0:
                    Fninguno = "1";
                    break;
                case 1:
                    Fpadre = "1";
                    break;
                case 2:
                    Fmadre = "1";
                    break;
                case 3:
                    Fambos = "1";
                    break;
            }

            string Pno_tiene = regresabit(cbnotiene.Checked);
            string Phojas = regresabit(cbhojas.Checked);
            string Pflores = regresabit(cbflores.Checked);
            string Pplanta = txtplantas.Text;
            
           

             string Ano_tiene = "0";
            string Apelo = "0";
            string Aperro = "0";
            string Agato = "0";
            string Aotro = "0";
            string Aotro1 = "";
            string Aplumas = "0";
            string Aambos = "0";

            switch (this.rblanimales.SelectedIndex)
            {
                case 0: // no tiene
                    Ano_tiene = "1";
                    break;
                case 1: // pelo
                    Apelo = "1";
                   
                    break;
                case 2: // plumna
                    Aplumas = "1";
                    break;
                case 3: // ambos
                    Aambos = "1";
                    break;
            }

            Aperro = regresabit(this.cbperro.Checked);
            Agato = regresabit(this.cbgato.Checked);
            Aotro = regresabit(this.cbpelootro.Checked);
            Aotro1 = txtpelootro.Text;

          
            string Infecciones = regresabit(cbinfecciones.Checked);
            string Infecciones1 = txtinfecciones.Text;

            string Alno_tiene ="0";
            string Aldelcron ="0";
            string Alplumas ="0";
            string Alpochota ="0";
            string Alhule ="0";
            string Alotros ="0";
            string Alotros1 ="";

            switch (rbalmohada.SelectedIndex)
            {
                case 0:
                    Alno_tiene = "1";
                    break;
                case 1:
                    Aldelcron = "1";
                    break;
                case 2:
                    Alplumas = "1";
                    break;
                case 3:
                    Alpochota = "1";
                    break;
                case 4:
                    Alhule = "1";
                    break;
                case 5:
                    Alotros = "1";
                    Alotros1 = txtalmohadaotro.Text;
                    break;
            }

            string Vnormal = regresabit(cblventilzacion.Items[0].Selected);
            string Vventiladores = regresabit(cblventilzacion.Items[1].Selected);
            string Vaire_acondicionado = regresabit(cblventilzacion.Items[2].Selected);

            string Cnormal = regresabit(cblcondiexternas.Items[0].Selected);
            string Chumedad = regresabit(cblcondiexternas.Items[1].Selected);
            string Cpolvo_en_casa = regresabit(cblcondiexternas.Items[2].Selected);

            string Rsin_reaccion = regresabit(cblreccionacon.Items[0].Selected);
            string Rejercicio = regresabit(cblreccionacon.Items[1].Selected);
            string Remociones = regresabit(cblreccionacon.Items[2].Selected);
            string RcambiosTemp = regresabit(cblreccionacon.Items[3].Selected);
            string Rinfecciones1 = regresabit(cblreccionacon.Items[4].Selected);
            string Rotros = regresabit(cblreccionacon.Items[5].Selected);
            string Rotros1 = txtrecconotros.Text;

            string Amno =regresabit(cblalergicoamedic.Items[0].Selected);
            string Ampenicilina =regresabit(cblalergicoamedic.Items[1].Selected);
            string Amsulfas =regresabit(cblalergicoamedic.Items[2].Selected);
            string Ammacrolidos =regresabit(cblalergicoamedic.Items[3].Selected);
            string Amasa =regresabit(cblalergicoamedic.Items[4].Selected);
            string Amdipirona =regresabit(cblalergicoamedic.Items[5].Selected);
            string Amaminoglocucido =regresabit(cblalergicoamedic.Items[6].Selected);
            string Ammedios_de_contraste =regresabit(cblalergicoamedic.Items[7].Selected);
            string Amanestesicos =regresabit(cblalergicoamedic.Items[8].Selected);
            string Amaines =regresabit(cblalergicoamedic.Items[9].Selected);
            string Amquinolonas = regresabit(cblalergicoamedic.Items[10].Selected);            
            string Amotros =regresabit(cblalergicoamedic.Items[11].Selected);
            string Amotros1 = txtalergicomedicotros.Text;

            string Claminazing = regresabit(cbtipotecho.Items[0].Selected);
            string Claminasbesto = regresabit(cbtipotecho.Items[1].Selected);
            string Cconcreto = regresabit(cbtipotecho.Items[2].Selected);
            string Ctipotecho = txttipotecho.Text;

            string consulta = " INSERT INTO Medio_Ambiente " +
                            " (Expediente " +
                            " ,Guarderia " +
                            " ,Fninguno " +
                            " ,Fpadre " +
                            " ,Fmadre " +
                            " ,Fambos " +
                            " ,Pno_tiene " +
                            " ,Phojas " +
                            " ,Pflores " +
                            " ,Pplanta " +
                            " ,Ano_tiene " +
                            " ,Apelo " +
                            " ,Aperro " +
                            " ,Agato " +
                            " ,Aotro " +
                            " ,Aotro1 " +
                            " ,Aplumas " +
                            " ,Aambos " +
                            " ,Infecciones " +
                            " ,Infecciones1 " +
                            " ,Alno_tiene " +
                            " ,Aldelcron " +
                            " ,Alplumas " +
                            " ,Alpochota " +
                            " ,Alhule " +
                            " ,Alotros " +
                            " ,Alotros1 " +
                            " ,Vnormal " +
                            " ,Vventiladores " +
                            " ,Vaire_acondicionado " +
                            " ,Cnormal " +
                            " ,Chumedad " +
                            " ,Cpolvo_en_casa " +
                            " ,Rsin_reaccion " +
                            " ,Rejercicio " +
                            " ,Remociones " +
                            " ,RcambiosTemp " +
                            " ,Rinfecciones1 " +
                            " ,Rotros " +
                            " ,Rotros1 " +
                            " ,Amno " +
                            " ,Ampenicilina " +
                            " ,Amsulfas " +
                            " ,Ammacrolidos " +
                            " ,Amasa " +
                            " ,Amdipirona " +
                            " ,Amaminoglocucido " +
                            " ,Ammedios_de_contraste " +
                            " ,Amanestesicos " +                            
                            " ,Amaines " +
                            " ,Amquinolonas" +
                            " ,Amotros " +
                            " ,Amotros1 " +
                            " ,Claminazing " +
                            " ,Claminasbesto " +
                            " ,Cconcreto " +
                            " ,Ctipotecho,FpacienteSI,FpacienteNO,FpacienteCantidad,FpacienteDescripcion) " +
                            " VALUES " +
                            "( " + Expediente + " " +
                            ", " + Guarderia + " " +
                            ", " + Fninguno + " " +
                            ", " + Fpadre + " " +
                            ", " + Fmadre + " " +
                            ", " + Fambos + " " +
                            ", " + Pno_tiene + " " +
                            ", " + Phojas + " " +
                            ", " + Pflores + " " +
                            ", '" + Pplanta + "' " +
                            ", " + Ano_tiene + " " +
                            ", " + Apelo + " " +
                            ", " + Aperro + " " +
                            ", " + Agato + " " +
                            ", " + Aotro + " " +
                            ", '" + Aotro1 + "' " +
                            ", " + Aplumas + " " +
                            ", " + Aambos + " " +
                            ", " + Infecciones + " " +
                            ", '" + Infecciones1 + "' " +
                            ", " + Alno_tiene + " " +
                            ", " + Aldelcron + " " +
                            ", " + Alplumas + " " +
                            ", " + Alpochota + " " +
                            ", " + Alhule + " " +
                            ", " + Alotros + " " +
                            ", '" + Alotros1 + "' " +
                            ", " + Vnormal + " " +
                            ", " + Vventiladores + " " +
                            ", " + Vaire_acondicionado + " " +
                            ", " + Cnormal + " " +
                            ", " + Chumedad + " " +
                            ", " + Cpolvo_en_casa + " " +
                            ", " + Rsin_reaccion + " " +
                            ", " + Rejercicio + " " +
                            ", " + Remociones + " " +
                            ", " + RcambiosTemp + " " +
                            ", " + Rinfecciones1 + " " +
                            ", " + Rotros + " " +
                            ", '" + Rotros1 + "' " +
                            ", " + Amno + " " +
                            ", " + Ampenicilina + " " +
                            ", " + Amsulfas + " " +
                            ", " + Ammacrolidos + " " +
                            ", " + Amasa + " " +
                            ", " + Amdipirona + " " +
                            ", " + Amaminoglocucido + " " +
                            ", " + Ammedios_de_contraste + " " +
                            ", " + Amanestesicos + " " +                            
                            ", " + Amaines + " " +
                            ", " + Amquinolonas + " " +
                            ", " + Amotros + " " +
                            ", '" + Amotros1 + "' " +
                            " ,"+ Claminazing +"" +
                            " ,"+ Claminasbesto +"" +
                            " ,"+ Cconcreto +"" +
                            " ,'" + Ctipotecho + "'" +
                            " ," + FpacienteSI + "" +
                            " ," + FpacienteNO + "" +
                            " ," + FpacienteCantidad + "" +
                            " ,'" + FpacienteDescripcion + "'" + 
                            ")";

            datos d = new datos();
            d.obtenerdt(consulta); 
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Actualizar Informacion
    public void actulizarAntecedentes_Patologicos(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                
                string Eninguna = regresabit(cblPrurito1.Items[0].Selected);
                string Evaricela = regresabit(cblPrurito1.Items[1].Selected);
                string Esarampión = regresabit(cblPrurito1.Items[2].Selected);
                string Erubeola = regresabit(cblPrurito1.Items[3].Selected);
                string Eparodititis = regresabit(cblPrurito1.Items[4].Selected);
                string Ehepatitis_A = regresabit(cblPrurito1.Items[5].Selected);
                string Ehepatitis_B = regresabit(cblPrurito1.Items[6].Selected);
                string EDengue = regresabit(cblPrurito1.Items[7].Selected);
                string ECOVID = regresabit(cblPrurito1.Items[8].Selected);
                string EInfluenza = regresabit(cblPrurito1.Items[9].Selected);


                string Efiebre_tifoidea = regresabit(cbliebreotras.Items[0].Selected);
                string Eotras_enfermedades = regresabit(cbliebreotras.Items[1].Selected);
                string Eotras_enfermedades1 = txtotrasenfer.Text;

                string Cninguna = regresabit(cblcirugias.Items[0].Selected);
                string Cadenoides = regresabit(cblcirugias.Items[1].Selected);
                string Camigdalas = regresabit(cblcirugias.Items[2].Selected);
                string Ccornetes = regresabit(cblcirugias.Items[3].Selected);
                string Crinoplastia = regresabit(cblcirugias.Items[4].Selected);
                string Capendice = regresabit(cblcirugias.Items[5].Selected);
                string Cotras = regresabit(cblcirugias.Items[6].Selected);
                string Cotras1 = txtotrscirugias.Text;

                consulta = " Update Antecedentes_Patologicos set " +
                            " Eninguna= " + Eninguna +
                            ",Evaricela= " +Evaricela +
                            ",Esarampión= " +Esarampión +
                            ",Erubeola= " + Erubeola +
                            ",Eparodititis= " + Eparodititis +
                            ",Ehepatitis_A= " + Ehepatitis_A +
                            ",Ehepatitis_B= " + Ehepatitis_B +
                            ",EDengue= " + EDengue +
                            ",ECOVID= " + ECOVID +
                            ",EInfluenza= " + EInfluenza +
                            ",Efiebre_tifoidea= " +Efiebre_tifoidea +
                            ",Eotras_enfermedades= " +Eotras_enfermedades +
                            ",Eotras_enfermedades1= '" + Eotras_enfermedades1 + "'" +
                            ",Cninguna= " +Cninguna +
                            ",Cadenoides= " +Cadenoides +
                            ",Camigdalas= " +Camigdalas +
                            ",Ccornetes= " +Ccornetes +
                            ",Crinoplastia= " +Crinoplastia +
                            ",Capendice= " +Capendice +
                            ",Cotras =" +Cotras +
                            ",Cotras1= '" + Cotras1 + "' Where Expediente=" + expediente;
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
    public void actulizarMedio_Ambiente(string expediente)
    {
        try
        {
            string Expediente = expediente;
            string Guarderia = regresabit(cbguarderia.Checked);
            string Fninguno = "0";
            string Fpadre = "0";
            string Fmadre = "0";
            string Fambos = "0";


            string FpacienteSI = "0";
            string FpacienteNO = "0";
            string FpacienteDescripcion = "";
            string FpacienteCantidad = "";

            switch (rblfomador.SelectedIndex)
            {
                case 0:
                    FpacienteNO = "1";
                    break;
                case 1:
                    FpacienteSI = "1";
                    break;
            }

            FpacienteCantidad = this.txtcantidad.Text;
            FpacienteDescripcion = this.txtdescripcion.Text;
            if (string.IsNullOrEmpty(FpacienteCantidad)) { FpacienteCantidad = "0"; }

            switch (rbltipoevo.SelectedIndex)
            {
                case 0:
                    Fninguno = "1";
                    break;
                case 1:
                    Fpadre = "1";
                    break;
                case 2:
                    Fmadre = "1";
                    break;
                case 3:
                    Fambos = "1";
                    break;
            }

            string Pno_tiene = regresabit(cbnotiene.Checked);
            string Phojas = regresabit(cbhojas.Checked);
            string Pflores = regresabit(cbflores.Checked);
            string Pplanta = txtplantas.Text;

            string Ano_tiene = "0";
            string Apelo = "0";
            string Aperro = "0";
            string Agato = "0";
            string Aotro = "0";
            string Aotro1 = "";
            string Aplumas = "0";
            string Aambos = "0";

            switch (this.rblanimales.SelectedIndex)
            {
                case 0: // no tiene
                    Ano_tiene = "1";
                    break;
                case 1: // pelo
                    Apelo = "1";
                 
                    break;
                case 2: // plumna
                    Aplumas = "1";
                    break;
                case 3: // ambos
                    Aambos = "1";
                    break;
            }
            Aperro = regresabit(this.cbperro.Checked);
            Agato = regresabit(this.cbgato.Checked);
            Aotro = regresabit(this.cbpelootro.Checked);
            Aotro1 = txtpelootro.Text;

            string Infecciones = regresabit(cbinfecciones.Checked);
            string Infecciones1 = txtinfecciones.Text;

            string Alno_tiene = "0";
            string Aldelcron = "0";
            string Alplumas = "0";
            string Alpochota = "0";
            string Alhule = "0";
            string Alotros = "0";
            string Alotros1 = "";

            switch (rbalmohada.SelectedIndex)
            {
                case 0:
                    Alno_tiene = "1";
                    break;
                case 1:
                    Aldelcron = "1";
                    break;
                case 2:
                    Alplumas = "1";
                    break;
                case 3:
                    Alpochota = "1";
                    break;
                case 4:
                    Alhule = "1";
                    break;
                case 5:
                    Alotros = "1";
                    Alotros1 = txtalmohadaotro.Text;
                    break;
            }

            string Vnormal = regresabit(cblventilzacion.Items[0].Selected);
            string Vventiladores = regresabit(cblventilzacion.Items[1].Selected);
            string Vaire_acondicionado = regresabit(cblventilzacion.Items[2].Selected);

            string Cnormal = regresabit(cblcondiexternas.Items[0].Selected);
            string Chumedad = regresabit(cblcondiexternas.Items[1].Selected);
            string Cpolvo_en_casa = regresabit(cblcondiexternas.Items[2].Selected);

            string Rsin_reaccion = regresabit(cblreccionacon.Items[0].Selected);
            string Rejercicio = regresabit(cblreccionacon.Items[1].Selected);
            string Remociones = regresabit(cblreccionacon.Items[2].Selected);
            string RcambiosTemp = regresabit(cblreccionacon.Items[3].Selected);
            string Rinfecciones1 = regresabit(cblreccionacon.Items[4].Selected);
            string Rotros = regresabit(cblreccionacon.Items[5].Selected);
            string Rotros1 = txtrecconotros.Text;

            string Amno = regresabit(cblalergicoamedic.Items[0].Selected);
            string Ampenicilina = regresabit(cblalergicoamedic.Items[1].Selected);
            string Amsulfas = regresabit(cblalergicoamedic.Items[2].Selected);
            string Ammacrolidos = regresabit(cblalergicoamedic.Items[3].Selected);
            string Amasa = regresabit(cblalergicoamedic.Items[4].Selected);
            string Amdipirona = regresabit(cblalergicoamedic.Items[5].Selected);
            string Amaminoglocucido = regresabit(cblalergicoamedic.Items[6].Selected);
            string Ammedios_de_contraste = regresabit(cblalergicoamedic.Items[7].Selected);
            string Amanestesicos = regresabit(cblalergicoamedic.Items[8].Selected);
            string Amaines = regresabit(cblalergicoamedic.Items[9].Selected);
            string Amquinolonas = regresabit(cblalergicoamedic.Items[10].Selected);
            string Amotros = regresabit(cblalergicoamedic.Items[11].Selected);
            string Amotros1 = txtalergicomedicotros.Text;

            string Claminazing = regresabit(cbtipotecho.Items[0].Selected);
            string Claminasbesto = regresabit(cbtipotecho.Items[1].Selected);
            string Cconcreto = regresabit(cbtipotecho.Items[2].Selected);
            string Ctipotecho = txttipotecho.Text;

            string consulta = "Update Medio_Ambiente SET " +                                
                                "Guarderia =" +Guarderia + " " +
                                ",Fninguno =" +   Fninguno + " " +
                                ",Fpadre =" +   Fpadre + " " +
                                ",Fmadre =" +   Fmadre + " " +
                                ",Fambos =" +   Fambos + " " +
                                ",Pno_tiene =" +   Pno_tiene + " " +
                                ",Phojas =" +   Phojas + " " +
                                ",Pflores =" +   Pflores + " " +
                                ",Pplanta ='" +   Pplanta + "' " +
                                ",Ano_tiene =" +   Ano_tiene + " " +
                                ",Apelo =" +   Apelo + " " +
                                ",Aperro =" +   Aperro + " " +
                                ",Agato =" +   Agato + " " +
                                ",Aotro =" +   Aotro + " " +
                                ",Aotro1 ='" +   Aotro1 + "' " +
                                ",Aplumas =" +   Aplumas + " " +
                                ",Aambos =" +   Aambos + " " +
                                ",Infecciones =" +   Infecciones + " " +
                                ",Infecciones1 ='" +   Infecciones1 + "' " +
                                ",Alno_tiene =" +   Alno_tiene + " " +
                                ",Aldelcron =" +   Aldelcron + " " +
                                ",Alplumas =" +   Alplumas + " " +
                                ",Alpochota =" +   Alpochota + " " +
                                ",Alhule =" +   Alhule + " " +
                                ",Alotros =" +   Alotros + " " +
                                ",Alotros1 ='" +   Alotros1 + "' " +
                                ",Vnormal =" +   Vnormal + " " +
                                ",Vventiladores =" +   Vventiladores + " " +
                                ",Vaire_acondicionado =" +   Vaire_acondicionado + " " +
                                ",Cnormal =" +   Cnormal + " " +
                                ",Chumedad =" +   Chumedad + " " +
                                ",Cpolvo_en_casa =" +   Cpolvo_en_casa + " " +
                                ",Rsin_reaccion =" +   Rsin_reaccion + " " +
                                ",Rejercicio =" +   Rejercicio + " " +
                                ",Remociones =" +   Remociones + " " +
                                ",RcambiosTemp =" +   RcambiosTemp + " " +
                                ",Rinfecciones1 ='" +   Rinfecciones1 + "'" +
                                ",Rotros =" +   Rotros + " " +
                                ",Rotros1 ='" +   Rotros1 + "'" +
                                ",Amno =" +   Amno + " " +
                                ",Ampenicilina =" +   Ampenicilina + " " +
                                ",Amsulfas =" +   Amsulfas + " " +
                                ",Ammacrolidos =" +   Ammacrolidos + " " +
                                ",Amasa =" +   Amasa + " " +
                                ",Amdipirona =" +   Amdipirona + " " +
                                ",Amaminoglocucido =" +   Amaminoglocucido + " " +
                                ",Ammedios_de_contraste =" +   Ammedios_de_contraste + " " +
                                ",Amanestesicos =" +   Amanestesicos + " " +
                                ",Amaines =" +  Amaines + " " +
                                ",Amquinolonas =" + Amquinolonas + " " +                                
                                ",Amotros =" +   Amotros + " " +
                                ",Amotros1 ='" +   Amotros1 + "' " +
                                ",Claminazing=" + Claminazing + "" +
                                ",Claminasbesto=" + Claminasbesto + "" +
                                ",Cconcreto=" + Cconcreto + "" +
                                ",Ctipotecho='" + Ctipotecho + "' " +
                                ", FpacienteSI=" + FpacienteSI + " " +
                                ",FpacienteNO=" + FpacienteNO + " " +
                                ",FpacienteCantidad=" + FpacienteCantidad + " " +
                                ",FpacienteDescripcion='" + FpacienteDescripcion + "' " +
                             
                                " where Expediente=" + expediente;

            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt(consulta);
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

    
    // para ponerlo en el visor de alergias

    public void cargaralergicoa(string expediente)
    {
        datos d = new datos();
        //TextBox txt_alegicoVisora = (TextBox)Page.Master.FindControl("txt_alegicoVisor");
        DataTable dt = new DataTable();
        string query = "select * from Medio_Ambiente Where Expediente=" + expediente;
        dt = d.obtenerdt(query);
        string alergico = "";
        if (dt.Rows.Count > 0)
        {
            if (dt.Rows[0]["Ampenicilina"].ToString() == "1") { alergico = alergico + "PENICILINA" + " | "; }
            if (dt.Rows[0]["Amsulfas"].ToString() == "1") { alergico = alergico + "SULFAS" + "  | "; }
            if (dt.Rows[0]["Ammacrolidos"].ToString() == "1") { alergico = alergico + "MACROLIDOS" + "  | "; }
            if (dt.Rows[0]["Amasa"].ToString() == "1") { alergico = alergico + "ASA" + " | "; }
            if (dt.Rows[0]["Amdipirona"].ToString() == "1") { alergico = alergico + "DIPIRONA" + " | "; }
            if (dt.Rows[0]["Amaminoglocucido"].ToString() == "1") { alergico = alergico + "AMINOGLOCUCIDOS" + " | "; }
            if (dt.Rows[0]["Ammedios_de_contraste"].ToString() == "1") { alergico = alergico + "MEDIOS DE CONTRASTE" + " | "; }
            if (dt.Rows[0]["Amanestesicos"].ToString() == "1") { alergico = alergico + "ANESTESICOS" + " | "; }
            if (dt.Rows[0]["Amaines"].ToString() == "1") { alergico = alergico + "AINES" + " | "; }
            if (dt.Rows[0]["Amquinolonas"].ToString() == "1") { alergico = alergico + "QUINOLONA" + " | "; }
            //  txtotrosmedicamentosmas.Text = alergico;
            if (dt.Rows[0]["Amotros"].ToString() == "1") { alergico = alergico + dt.Rows[0]["Amotros1"].ToString().ToUpper(); }
        }

        Session.Add("alergico", alergico);

        // poner codigo para guardar en Diagnosticos0_Historia las alergias a medicamentos
        //Dalergia_a_medicamentos y 1

        GuardaAlergias(expediente);


        // AHORA PONER A LOS ALIMENTOS
        
        query = "select Dalergia_a_alimentos1 from Diagnostico0_Historia Where Expediente=" + expediente;
        dt = d.obtenerdt(query);


        if (dt.Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(dt.Rows[0][0].ToString()))
            {

                alergico += " ALIMENTOS: " + dt.Rows[0][0].ToString();
            }

        }
        TextBox txt_alegicoVisora = (TextBox)Page.Master.FindControl("txt_alegicoVisor");
        txt_alegicoVisora.Text = alergico;
    }


    //Guardar en tabla Diagnosticos0_Historia para que aparezcan las alergias en los diagnosticos de las consultas

    public void GuardaAlergias(string exp) 
    {

        if (Request.QueryString["exp"] != null)
        {
           
            //Llamar metodo de guardar o Actualizar
            if (verificarDiagComunes(exp))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizar_Diagnostico0_Historia(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardar_Diagnostico0_Historia(exp);
            }


        }
    }


    public string ListadoAlergiasMedicamentos() {

        string alergico = "";
        if (cblalergicoamedic.Items[1].Selected == true) { alergico = alergico + "Penicilina" + " | "; }
        if (cblalergicoamedic.Items[2].Selected == true) { alergico = alergico + "Sulfas" + " | "; }
        if (cblalergicoamedic.Items[3].Selected == true) { alergico = alergico + "Macrolidos" + " | "; }
        if (cblalergicoamedic.Items[4].Selected == true) { alergico = alergico + "ASA" + " | "; }
        if (cblalergicoamedic.Items[5].Selected == true) { alergico = alergico + "Dipirona" + " | "; }
        if (cblalergicoamedic.Items[6].Selected == true) { alergico = alergico + "Aminoglocúcidos" + " | "; }
        if (cblalergicoamedic.Items[7].Selected == true) { alergico = alergico + "Medios de c." + " | "; }
        if (cblalergicoamedic.Items[8].Selected == true) { alergico = alergico + "Anestesicos" + " | "; }
        if (cblalergicoamedic.Items[9].Selected == true) { alergico = alergico + "AINES" + " | "; }
        if (cblalergicoamedic.Items[10].Selected == true) { alergico = alergico + "Quinolonas" + " | "; }

        return alergico;
    }
    
    // se agregan las alergias a los medicamentos en la tabla para que aparezcan en los diagnosticos
    public void guardar_Diagnostico0_Historia(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;


                string Dalergia_a_medicamentos = "0";
                string Dalergia_a_medicamentos1 = "";
                if (cblalergicoamedic.Items[0].Selected != true)
                {  //si tiene alergias
                    Dalergia_a_medicamentos = "1";
                    Dalergia_a_medicamentos1 = ListadoAlergiasMedicamentos();
                }


                consulta = "INSERT INTO Diagnostico0_Historia (Expediente,Dalergia_a_medicamentos,Dalergia_a_medicamentos1) " + 
                    "VALUES('" + Expediente + "','" + Dalergia_a_medicamentos + "','" + Dalergia_a_medicamentos1 + "'); ";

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

    // se Actualizan las alergias a los medicamentos en la tabla para que aparezcan en los diagnosticos
    public void actulizar_Diagnostico0_Historia(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;


                string Dalergia_a_medicamentos = "0";
                string Dalergia_a_medicamentos1 ="";
                if (cblalergicoamedic.Items[0].Selected != true) {  //si tiene alergias
                    Dalergia_a_medicamentos = "1";
                    Dalergia_a_medicamentos1 = ListadoAlergiasMedicamentos();
                }
               

                consulta = "UPDATE Diagnostico0_Historia SET " +
                            " Dalergia_a_medicamentos = " + Dalergia_a_medicamentos + " " +
                            " ,Dalergia_a_medicamentos1 = '" + Dalergia_a_medicamentos1 + "' " +

                            " Where Expediente = " + Expediente;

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


    public Boolean verificarDiagComunes(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {

            DataTable dt = new DataTable();
            datos d = new datos();
            dt = d.obtenerdt("select Expediente from Diagnostico0_Historia where Expediente=" + exp);
            if (dt.Rows.Count > 0)
            {
                expGuardado = true;
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
        return expGuardado;
    }


    //Guardar
    public void guardar()
    {
        if (Request.QueryString["exp"] != null)
        {
            string exp = Request.QueryString["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarAntecedentes_Patologicos(exp))
            {
                //llamar Actualizar 
                actulizarAntecedentes_Patologicos(exp);
            }
            else
            {
                //llamar insertar 
                guardarAntecedentes_Patologicos(exp);
            }
            if (verificarMedio_Ambiente(exp))
            {
                //llamar Actualizar 
                actulizarMedio_Ambiente(exp);
            }
            else
            {
                //llamar insertar 
                guardarMedio_Ambiente(exp);
            }
           
              
                cargaralergicoa(exp); // actualizar el visor de arriba
          
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarAntecedentes_Patologicos(exp))
            {
                //llamar Actualizar 
                actulizarAntecedentes_Patologicos(exp);
            }
            else
            {
                //llamar insertar 
                guardarAntecedentes_Patologicos(exp);
            }
            if (verificarMedio_Ambiente(exp))
            {
                //llamar Actualizar 
                actulizarMedio_Ambiente(exp);
            }
            else
            {
                //llamar insertar 
                guardarMedio_Ambiente(exp);
            }
        }
    }

    public Boolean verificarAntecedentes_Patologicos(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Antecedentes_Patologicos where Expediente=" + exp;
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
    public Boolean verificarMedio_Ambiente(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Evolucion
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Medio_Ambiente where Expediente=" + exp;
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
    //Para guardado
    public string regresabit(Boolean cboxtrue)
    {
        string regresa = "0";
        if (cboxtrue) { regresa = "1"; }
        return regresa;
    }
    //Para llenado
    public Boolean regresaBool(string dtbool)
    {
        Boolean regresa = false;
        if (dtbool == "1") { regresa = true; }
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
    protected void cblalergicoamedic_SelectedIndexChanged(object sender, EventArgs e)
    {
        //TextBox txt_alegicoVisora = (TextBox)Page.Master.FindControl("txt_alegicoVisor");
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblalergicoamedic, result);

        string alergico="";

       // txt_alegicoVisora.Text = "";

        if (cblalergicoamedic.Items[1].Selected == true) { alergico = alergico + "Penicilina" + " | "; }
        if (cblalergicoamedic.Items[2].Selected == true) { alergico = alergico + "Sulfas" + " | "; }
        if (cblalergicoamedic.Items[3].Selected == true) { alergico = alergico + "Macrolidos" + " | "; }
        if (cblalergicoamedic.Items[4].Selected == true) { alergico = alergico + "ASA" + " | "; }
        if (cblalergicoamedic.Items[5].Selected == true) { alergico = alergico + "Dipirona" + " | "; }
        if (cblalergicoamedic.Items[6].Selected == true) { alergico = alergico + "Aminoglocúcidos" + " | "; }
        if (cblalergicoamedic.Items[7].Selected == true) { alergico = alergico + "Medios de c." + " | "; }
        if (cblalergicoamedic.Items[8].Selected == true) { alergico = alergico + "Anestesicos" + " | "; }
        if (cblalergicoamedic.Items[9].Selected == true) { alergico = alergico + "AINES" + " | "; }
        if (cblalergicoamedic.Items[10].Selected == true) { alergico = alergico + "Quinolonas" + " | "; }
        
        txtotrosmedicamentosmas.Text = alergico;
        
      //**  txt_alegicoVisora.Text = alergico + txtalergicomedicotros.Text;

        Session.Add("alergico", alergico + txtalergicomedicotros.Text);


    }
  
    protected void cblPrurito1_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblPrurito1, result);
       // if (cblPrurito1.Items[7].Selected) { textotrotipohep.Focus(); }
        if (cblPrurito1.Items[0].Selected) { cbliebreotras.Items[0].Selected = false; cbliebreotras.Items[1].Selected = false; }        
    }
    protected void cbliebreotras_SelectedIndexChanged(object sender, EventArgs e)
    {        
        if (cbliebreotras.Items[1].Selected) { txtotrasenfer.Focus(); }
    }
    protected void cblcirugias_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblcirugias, result);
        if (cblcirugias.Items[6].Selected) { txtotrscirugias.Focus(); } else { txtotrscirugias.Text = ""; }
        if (cblcirugias.Items[0].Selected) { txtotrscirugias.Text = ""; txtotrscirugias.ReadOnly=true; }
    }

    protected void cbinfecciones_CheckedChanged(object sender, EventArgs e)
    {

        if (cbinfecciones.Checked)
        {
            txtinfecciones.ReadOnly = false;
            txtinfecciones.Focus();
        }
        else
        {
            txtinfecciones.Text = "";    
            txtinfecciones.ReadOnly = true;                    
        }
    }
    protected void cblreccionacon_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblreccionacon, result);
        if (cblreccionacon.Items[5].Selected)
        { txtrecconotros.ReadOnly = false; txtrecconotros.Focus(); }
        else
        { txtrecconotros.ReadOnly = true; txtrecconotros.Text=""; }
        
    }
    protected void rbalmohada_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbalmohada.SelectedIndex == 5)
        { txtalmohadaotro.ReadOnly = false; txtalmohadaotro.Focus(); }
        else
        { txtalmohadaotro.ReadOnly = true; txtalmohadaotro.Text = ""; }

    }

    protected void rblfomador_IndexChanged(object sender, EventArgs e)
    {
        if (rblfomador.SelectedIndex == 1)
        {
            txtcantidad.Focus();
            txtcantidad.Enabled = true;
        }
        else { txtcantidad.Enabled = false; txtcantidad.Text = ""; }
        
    }
    protected void rblanimales_IndexChanged(object sender, EventArgs e)
    {
        if (rblanimales.SelectedIndex == 1 || rblanimales.SelectedIndex==3)
        {
            cbperro.Enabled = true;
            cbgato.Enabled = true;
            cbpelootro.Enabled = true;            
        }
        else
        {
            cbperro.Checked = false;
            cbgato.Checked = false;
            cbpelootro.Checked = false;
            cbperro.Enabled = false;
            cbgato.Enabled = false;
            cbpelootro.Enabled = false;
            txtpelootro.Text = "";
            txtpelootro.Enabled = false;
        }

    }

    protected void cbpelootro_CheckedChanged(object sender, EventArgs e)
    {
        if (cbpelootro.Checked)
        {
            txtpelootro.Enabled = true;
            txtpelootro.Focus();
        }
        else {
            txtpelootro.Text = "";
            txtpelootro.Enabled = false;
        }
    }

    protected void cbnotiene_CheckedChanged(object sender, EventArgs e)
    {
        if (cbnotiene.Checked)
        {
            cbhojas.Checked = false;
            cbflores.Checked = false;
        }
          
    }
    protected void cbhojas_CheckedChanged(object sender, EventArgs e)
    {
        if (cbhojas.Checked)
        {
            cbnotiene.Checked = false;
            txtplantas.Focus();
        }
      
    }
    protected void cbflores_CheckedChanged(object sender, EventArgs e)
    {
        if (cbflores.Checked)
        {
            cbnotiene.Checked = false;
            txtplantas.Focus();
        }
      
    }

    protected void cblventilzacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblventilzacion, result);
    }
}