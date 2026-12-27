using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class sintomasprinevol : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //ibtn_guardar.PostBackUrl="";
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["exp"] != null)
            {
                cargarsintomasprin(Request.QueryString["exp"]);
                cargarevolucion(Request.QueryString["exp"]);
                //ibtn_guardar.OnClientClick = "ibtn_guardar_Click";

                //verificarcbotros();
                //verificarcbotrospiel();

            }
            //cbdolor.Attributes.Add("onclick", "checkme(this);");
        }
    }   
    //Cargar Informacion
    public void cargarsintomasprin(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Sintomas_principales where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        txttiempoevolucion.Text = "";
                        if (dt.Rows[0]["TiempoEvolucion"].ToString() != "0" && dt.Rows[0]["TiempoEvolucion"].ToString() != "") 
                        { txttiempoevolucion.Text = dt.Rows[0]["TiempoEvolucion"].ToString(); }
                        //Rinorreas 
                        if (dt.Rows[0]["Rno_tiene"].ToString() == "True")
                        {
                            rblrinorreas.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Rhialina"].ToString() == "True")
                        {
                            rblrinorreas.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Rmucosa"].ToString() == "True")
                        {
                            rblrinorreas.SelectedIndex = 2;
                        }
                        if (dt.Rows[0]["Rpurulenta"].ToString() == "True")
                        {
                            rblrinorreas.SelectedIndex = 3;
                        }
                        //Estornudos 
                        if (dt.Rows[0]["Eno_tiene"].ToString() == "True")
                        {
                            rblestornudos.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Esalva"].ToString() == "True")
                        {
                            rblestornudos.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Eesporadicos"].ToString() == "True")
                        {
                            rblestornudos.SelectedIndex = 2;
                        }
                        //Prurito
                        if (dt.Rows[0]["Pno_tiene"].ToString() == "1")
                        {
                            cblprurito.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Pnasal"].ToString() == "1")
                        {
                            cblprurito.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Potico"].ToString() == "1")
                        {
                            cblprurito.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Pocular"].ToString() == "1")
                        {
                            cblprurito.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Ppiel"].ToString() == "1")
                        {
                            cblprurito.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Ppaladar"].ToString() == "1")
                        {
                            cblprurito.Items[5].Selected = true;
                        }
                        //Tos
                        if (dt.Rows[0]["Tno_tiene"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Tseca"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Tesporadica"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 2;
                        }
                        if (dt.Rows[0]["Tcontinua"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 3;
                        }
                        if (dt.Rows[0]["Tbroncoespasmo"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 4;
                        }
                        if (dt.Rows[0]["Tflemosa"].ToString() == "True")
                        {
                            rbltos.SelectedIndex = 5;
                        }
                        //Ojos
                        if (dt.Rows[0]["Onormales"].ToString() == "1")
                        {
                            cblojos.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Oprurito"].ToString() == "1")
                        {
                            cblojos.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Olagrimeo"].ToString() == "1")
                        {
                            cblojos.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Ofotofobia"].ToString() == "1")
                        {
                            cblojos.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Ofotofobia"].ToString() == "1")
                        {
                            cblojos.Items[4].Selected = true;
                        }
                        //Oidos
                        if (dt.Rows[0]["Oinormales"].ToString() == "True")
                        {
                            rbloidos.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Oiotalgia"].ToString() == "True")
                        {
                            rbloidos.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Oihipoacucia"].ToString() == "True")
                        {
                            rbloidos.SelectedIndex = 2;
                        }
                        if (dt.Rows[0]["Oiotros"].ToString() == "True")
                        {
                            cbotros.Checked = true;
                            txtosecrecion.ReadOnly = false;
                        }
                        txtosecrecion.Text = dt.Rows[0]["Oiotros1"].ToString();
                        
                        //Cafelea
                        if (dt.Rows[0]["Cno_tiene"].ToString() == "True")
                        {
                            rblcefalea.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Cfrontal"].ToString() == "True")
                        {
                            rblcefalea.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Ccoronal"].ToString() == "True")
                        {
                            rblcefalea.SelectedIndex = 2;
                        }
                        if (dt.Rows[0]["Cuniversal"].ToString() == "True")
                        {
                            rblcefalea.SelectedIndex = 3;
                        }
                        //Abdomen 
                        if (dt.Rows[0]["Adolor"].ToString() == "1")
                        {
                            cbdolor.Checked = true;
                            rbldolor.Enabled = true;
                        }
                        if (dt.Rows[0]["Acolico"].ToString() == "1")
                        {
                            rbldolor.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Acontinuo"].ToString() == "1")
                        {
                            rbldolor.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Arelacion_alimentos"].ToString() == "1")
                        {
                            cbdolor2.Checked = true;
                            cbldolor2.Enabled = true;
                        }
                        if (dt.Rows[0]["Aantes"].ToString() == "1")
                        {
                            cbldolor2.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Adurante"].ToString() == "1")
                        {
                            cbldolor2.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Adespues"].ToString() == "1")
                        {
                            cbldolor2.Items[2].Selected = true;
                        }
                        //Piel
                        if (dt.Rows[0]["Pnormal"].ToString() == "1")
                        {
                            cblpiel.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Ppustula"].ToString() == "1")
                        {
                            cblpiel.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Ppapula"].ToString() == "1")
                        {
                            cblpiel.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Pronchas"].ToString() == "1")
                        {
                            cblpiel.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Prash"].ToString() == "1")
                        {
                            cblpiel.Items[4].Selected = true;
                        }
                        if (dt.Rows[0]["Peczema"].ToString() == "1")
                        {
                            cblpiel.Items[5].Selected = true;
                        }
                        if (dt.Rows[0]["Ppurpura"].ToString() == "1")
                        {
                            cblpiel.Items[6].Selected = true;
                        }
                        if (dt.Rows[0]["Potros"].ToString() == "1")
                        {
                            cbotrospiel.Checked = true;
                            txtotorspiel.ReadOnly = false;
                            txtotorspiel.Text = "";
                            if (dt.Rows[0]["Potros"].ToString() != "0") { txtotorspiel.Text = dt.Rows[0]["Potros"].ToString(); }
                        }                                              

                        //Inmunoterapia
                        if (dt.Rows[0]["Inmunoterapia"].ToString().Trim() != "") { cbInmunoTerSi.Checked = true; } else { cbInmunoTerNo.Checked = false; }
                        txtInmunoterapia.Text = dt.Rows[0]["Inmunoterapia"].ToString().Trim();                        
                            
                    }
                    else
                    {
                        cbInmunoTerNo.Checked = true;
                        rblrinorreas.SelectedIndex = 0;
                        rblestornudos.SelectedIndex = 0;
                        cblprurito.Items[0].Selected = true;
                        rbltos.SelectedIndex = 0;
                        cblojos.Items[0].Selected = true;
                        rbloidos.SelectedIndex = 0;
                        rblcefalea.SelectedIndex = 0;
                        cblpiel.Items[0].Selected = true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void cargarevolucion(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Evolucion where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);                    
                    //Tipo de evolucion
                    if (dt.Rows.Count > 0)
                    {
                        if (dt.Rows[0]["Tigual"].ToString() == "True")
                        {
                            rbltipoevo.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Tdisminuye"].ToString() == "True")
                        {
                            rbltipoevo.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Taumenta"].ToString() == "True")
                        {
                            rbltipoevo.SelectedIndex = 2;
                        }
                        //Hosp. previas  
                        if (dt.Rows[0]["Hno"].ToString() == "True")
                        {
                            dblhospprevias.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Hsi"].ToString() == "True")
                        {
                            dblhospprevias.SelectedIndex = 1;
                        }
                        txthospitalisacion.Text = "";
                        if (dt.Rows[0]["Hhospitalizaciones"].ToString() != "0" && dt.Rows[0]["Hhospitalizaciones"].ToString() != "") 
                        {
                            txthospitalisacion.Text = dt.Rows[0]["Hhospitalizaciones"].ToString(); 
                        }
                        //Medicamentos
                        if (dt.Rows[0]["Mninguno"].ToString() == "1")
                        {
                            cblmedicamentos.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Mbeta"].ToString() == "1")
                        {
                            cblmedicamentos.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Mxantinas"].ToString() == "1")
                        {
                            cblmedicamentos.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Mantihistaminicos"].ToString() == "1")
                        {
                            cbantihistaminico.Checked = true;
                            if (dt.Rows[0]["Mh1"].ToString() == "1")
                            {
                                cbh1.Checked = true;
                            }
                            if (dt.Rows[0]["Mh2"].ToString() == "1")
                            {
                                cbh2.Checked = true;
                            }
                            if (dt.Rows[0]["Mh3"].ToString() == "1")
                            {
                                cbh3.Checked = true;
                            }
                        }
                        else 
                        {
                            cbh1.Checked = false;
                            cbh2.Checked = false;
                            cbh3.Checked = false;
                            cbh1.Enabled = false;
                            cbh2.Enabled = false;
                            cbh3.Enabled = false;
                        }
                        
                        if (dt.Rows[0]["Motros"].ToString() == "1")
                        {
                            cbotrosmedicamentos.Checked = true;
                            txtmedicamentos.ReadOnly = false;
                            txtmedicamentos.Text = dt.Rows[0]["Motros1"].ToString();
                        }                        
                        //Antibióticos 
                        if (dt.Rows[0]["Aninguno"].ToString() == "1")
                        {
                            cblantibioticos.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Asulfas"].ToString() == "1")
                        {
                            cblantibioticos.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Apenicilina"].ToString() == "1")
                        {
                            cblantibioticos.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Acefalosporina"].ToString() == "1")
                        {
                            cblantibioticos.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Aotra_penicilina"].ToString() == "1")
                        {
                            cbotrapen.Checked = true;
                            txtantibioticos.ReadOnly = false;
                            txtantibioticos.Text = dt.Rows[0]["Aotra_penicilina1"].ToString();
                        }                        
                        if (dt.Rows[0]["Amacrolido"].ToString() == "1")
                        {
                            cbmacrolido.Checked = true;
                        }
                        if (dt.Rows[0]["Aaminoglocucido"].ToString() == "1")
                        {
                            cbmacrolido.Checked = true;
                        }
                        if (dt.Rows[0]["Aotros_antibioticos"].ToString() == "1")
                        {
                            cbotrosantibioticos.Checked = true;
                            txtotroantibioticos.ReadOnly = false;
                            txtotroantibioticos.Text = dt.Rows[0]["Aotros_antibioticos1"].ToString();
                        }                        
                        //Antiflamatorios
                        if (dt.Rows[0]["Ano_esteroideos"].ToString() == "True")
                        {
                            rblantifla.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Aesteroideos"].ToString() == "True")
                        {
                            rblantifla.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Asistemicos"].ToString() == "1")
                        {
                            cblantifla.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Ainhalados"].ToString() == "1")
                        {
                            cblantifla.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Atopicos"].ToString() == "1")
                        {
                            cblantifla.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Aotros_inflamatorios"].ToString() == "1")
                        {
                            cbotrosantiflamatorios.Checked = true;
                            txtotrosanti.ReadOnly = false;
                            txtotrosanti.Text = dt.Rows[0]["Aotros_inflamatorios1"].ToString();
                        }                        
                        //Preventivos 
                        if (dt.Rows[0]["Pno"].ToString() == "1")
                        {
                            cblpreventivos.Items[0].Selected = true;
                        }
                        if (dt.Rows[0]["Pcromoglicato"].ToString() == "1")
                        {
                            cblpreventivos.Items[1].Selected = true;
                        }
                        if (dt.Rows[0]["Pnedocromilo"].ToString() == "1")
                        {
                            cblpreventivos.Items[2].Selected = true;
                        }
                        if (dt.Rows[0]["Pantileucotrienos"].ToString() == "1")
                        {
                            cblpreventivos.Items[3].Selected = true;
                        }
                        if (dt.Rows[0]["Pketotifeno"].ToString() == "1")
                        {
                            cblpreventivos.Items[4].Selected = true;
                        }
                        //Otros
                        if (dt.Rows[0]["otros_medicamentos"].ToString() == "1")
                        {
                            cbotrosmedi.Checked = true;
                            txtotrosmedica.ReadOnly = false;
                            txtotrosmedica.Text = dt.Rows[0]["otros_medicamentos1"].ToString();
                        }                        
                    }
                    else
                    {
                        dblhospprevias.SelectedIndex = 0;
                        cblantibioticos.SelectedIndex = 0;
                        cblpreventivos.SelectedIndex = 0;
                        cblmedicamentos.SelectedIndex = 0;
                        rbltipoevo.SelectedIndex = 0;
                        rblantifla.SelectedIndex = 0;            
                        cbh1.Enabled = false;
                        cbh2.Enabled = false;
                        cbh3.Enabled = false;
                    }
                }                
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Gaurdar Informacion
    public void guardarsintomasprin(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string tiempoevolucion = "0";
                if (txttiempoevolucion.Text != "") { tiempoevolucion = txttiempoevolucion.Text; }
                string rblrinorreas0 = "0";
                string rblrinorreas1 = "0";
                string rblrinorreas2 = "0";
                string rblrinorreas3 = "0";
                switch (rblrinorreas.SelectedIndex)
                {
                    case 0:
                        rblrinorreas0 = "1";
                        break;
                    case 1:
                        rblrinorreas1 = "1";
                        break;
                    case 3:
                        rblrinorreas2 = "1";
                        break;
                    default:
                        rblrinorreas3 = "1";
                        break;
                }
                string rblestornudos0 = "0";
                string rblestornudos1 = "0";
                string rblestornudos2 = "0";
                switch (rblestornudos.SelectedIndex)
                {
                    case 0:
                        rblestornudos0 = "1";
                        break;
                    case 1:
                        rblestornudos1 = "1";
                        break;                    
                    default:
                        rblestornudos2 = "1";
                        break;
                }
                string cblprurito0 = "0";
                string cblprurito1 = "0";
                string cblprurito2 = "0";
                string cblprurito3 = "0";
                string cblprurito4 = "0";
                string cblprurito5 = "0";

                cblprurito0 = regresabit(cblprurito.Items[0].Selected);
                cblprurito1 = regresabit(cblprurito.Items[1].Selected);
                cblprurito2 = regresabit(cblprurito.Items[2].Selected);
                cblprurito3 = regresabit(cblprurito.Items[3].Selected);
                cblprurito4 = regresabit(cblprurito.Items[4].Selected);
                cblprurito5 = regresabit(cblprurito.Items[5].Selected);
                
                string rbltos0 = "0";
                string rbltos1 = "0";
                string rbltos2 = "0";
                string rbltos3 = "0";
                string rbltos4 = "0";
                string rbltos5 = "0";

                rbltos0 = regresabit(rbltos.Items[0].Selected);
                rbltos1 = regresabit(rbltos.Items[1].Selected);
                rbltos2 = regresabit(rbltos.Items[2].Selected);
                rbltos3 = regresabit(rbltos.Items[3].Selected);
                rbltos4 = regresabit(rbltos.Items[4].Selected);
                rbltos5 = regresabit(rbltos.Items[5].Selected);

                string cblojos0 = "0";
                string cblojos1 = "0";
                string cblojos2 = "0";
                string cblojos3 = "0";
                string cblojos4 = "0";

                cblojos0 = regresabit(cblojos.Items[0].Selected);
                cblojos1 = regresabit(cblojos.Items[1].Selected);
                cblojos2 = regresabit(cblojos.Items[2].Selected);
                cblojos3 = regresabit(cblojos.Items[3].Selected);
                cblojos4 = regresabit(cblojos.Items[4].Selected);
                                
                string rbloidos0 = "0";
                string rbloidos1 = "0";
                string rbloidos2 = "0";

                switch (rbloidos.SelectedIndex)
                {
                    case 0:
                        rbloidos0 = "1";
                        break;
                    case 1:
                        rbloidos1 = "1";
                        break;
                    default:
                        rbloidos2 = "1";
                        break;                    
                }
                string cbotros0 = "0";
                if (cbotros.Checked)
                {
                    cbotros0 = "1";
                }
                string rblcefalea0 = "0";
                string rblcefalea1 = "0";
                string rblcefalea2 = "0";
                string rblcefalea3 = "0";
                switch (rblcefalea.SelectedIndex)
                {
                    case 0:
                        rblcefalea0 = "1";
                        break;
                    case 1:
                        rblcefalea1 = "1";
                        break;
                    case 2:
                        rblcefalea2 = "1";
                        break;                    
                    default:
                        rblcefalea3 = "1";
                        break;
                }
                string cbdolor0 = "0";
                if (cbdolor.Checked)
                {
                    cbdolor0 = "1";                    
                }
                string rbldolor0 = "0";
                string rbldolor1 = "0";
                switch (rbldolor.SelectedIndex)
                {
                    case 0:
                        rbldolor0 = "1";
                        break;
                    default :
                        rbldolor1 = "1";
                        break;
                }
                string cbdolor20="0";
                if (cbdolor2.Checked)
                {
                    cbdolor20 = "1";
                }
                string cbldolor20 = "0";
                string cbldolor21 = "0";
                string cbldolor22 = "0";

                cbldolor20 = regresabit(cbldolor2.Items[0].Selected);
                cbldolor21 = regresabit(cbldolor2.Items[1].Selected);
                cbldolor22 = regresabit(cbldolor2.Items[2].Selected);
                               
                string cblpiel0 = "0";
                string cblpiel1 = "0";
                string cblpiel2 = "0";
                string cblpiel3 = "0";
                string cblpiel4 = "0";
                string cblpiel5 = "0";
                string cblpiel6 = "0";

                cblpiel0 = regresabit(cblpiel.Items[0].Selected);
                cblpiel1 = regresabit(cblpiel.Items[1].Selected);
                cblpiel2 = regresabit(cblpiel.Items[2].Selected);
                cblpiel3 = regresabit(cblpiel.Items[3].Selected);
                cblpiel4 = regresabit(cblpiel.Items[4].Selected);
                cblpiel5 = regresabit(cblpiel.Items[5].Selected);
                cblpiel6 = regresabit(cblpiel.Items[6].Selected);
                                
                string cbotrospiel0 = "0";
                if (cbotrospiel.Checked)
                {
                    cbotrospiel0 = "1";
                }
                string Inmunoterapia = txtInmunoterapia.Text;
                
                consulta = "INSERT INTO Sintomas_principales" +
                        "           (Expediente" +
                        "           ,TiempoEvolucion" +
                        "           ,Rno_tiene" +
                        "           ,Rhialina" +
                        "           ,Rmucosa" +
                        "           ,Rpurulenta" +
                        "           ,Eno_tiene" +
                        "           ,Esalva" +
                        "           ,Eesporadicos" +
                        "           ,Pno_tiene" +
                        "           ,Pnasal" +
                        "           ,Potico" +
                        "           ,Pocular" +
                        "           ,Ppiel" +
                        "           ,Ppaladar" +
                        "           ,Tno_tiene" +
                        "           ,Tseca" +
                        "           ,Tesporadica" +
                        "           ,Tcontinua" +
                        "           ,Tbroncoespasmo" +
                        "           ,Tflemosa" +
                        "           ,Onormales" +
                        "           ,Oprurito" +
                        "           ,Olagrimeo" +
                        "           ,Ofotofobia" +
                        "           ,Osecrecion" +
                        "           ,Oinormales" +
                        "           ,Oiotalgia" +
                        "           ,Oihipoacucia" +
                        "           ,Oiotros" +
                        "           ,Oiotros1" +
                        "           ,Cno_tiene" +
                        "           ,Cfrontal" +
                        "           ,Ccoronal" +
                        "           ,Cuniversal" +
                        "           ,Adolor" +
                        "           ,Acolico" +
                        "           ,Acontinuo" +
                        "           ,Arelacion_alimentos" +
                        "           ,Aantes" +
                        "           ,Adurante" +
                        "           ,Adespues" +
                        "           ,Pnormal" +
                        "           ,Ppustula" +
                        "           ,Ppapula" +
                        "           ,Pronchas" +
                        "           ,Prash" +
                        "           ,Peczema" +
                        "           ,Ppurpura" +
                        "           ,Potros" +
                        "           ,Inmunoterapia" +
                        "           ,Potros1)" +
                        "     VALUES" +
                        "           (" + expediente + 
                        "           ," + tiempoevolucion +
                        "           ," + rblrinorreas0 +
                        "           ," + rblrinorreas1 +
                        "           ," + rblrinorreas2 +
                        "           ," + rblrinorreas3 +
                        "           ," + rblestornudos0 +
                        "           ," + rblestornudos1 +
                        "           ," + rblestornudos0 +
                        "           ," + cblprurito0 +
                        "           ," + cblprurito1 +
                        "           ," + cblprurito2 +
                        "           ," + cblprurito3 +
                        "           ," + cblprurito4 +
                        "           ," + cblprurito5 +
                        "           ," + rbltos0 +
                        "           ," + rbltos1 +
                        "           ," + rbltos2 +
                        "           ," + rbltos3 +
                        "           ," + rbltos4 +
                        "           ," + rbltos5 +
                        "           ," + cblojos0 +
                        "           ," + cblojos1 +
                        "           ," + cblojos2 +
                        "           ," + cblojos3 +
                        "           ," + cblojos4 +
                        "           ," + rbloidos0 +
                        "           ," + rbloidos1 +
                        "           ," + rbloidos2 +
                        "           ," + cbotros0 +
                        "           ,'" + txtosecrecion.Text + "'" +
                        "           ," + rblcefalea0 +
                        "           ," + rblcefalea1 +
                        "           ," + rblcefalea2 +
                        "           ," + rblcefalea3 +
                        "           ," + cbdolor0 +
                        "           ," + rbldolor0 +
                        "           ," + rbldolor1 +
                        "           ," + cbdolor20 +
                        "           ," + cbldolor20 +
                        "           ," + cbldolor21 +
                        "           ," + cbldolor22 +
                        "           ," + cblpiel0 +
                        "           ," + cblpiel1 +
                        "           ," + cblpiel2 +
                        "           ," + cblpiel3 +
                        "           ," + cblpiel4 +
                        "           ," + cblpiel5 +
                        "           ," + cblpiel6 +
                        "           ," + cbotrospiel0 +
                        "           ,'" + Inmunoterapia + "' "+
                        "           ,'" + txtotorspiel.Text + "')";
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
    public void guardarevolucion(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {              
                string Tigual = "0";
                string Tdisminuye = "0";
                string Taumenta = "0";
                switch (rbltipoevo.SelectedIndex)
                {
                    case 0:
                        Tigual = "1";
                        break;
                    case 1:
                        Tdisminuye = "1";
                        break;
                    default :
                        Taumenta = "1";
                        break;
                }
                string Hno = "0";
                string Hsi = "0";                
                switch (dblhospprevias.SelectedIndex)
                {
                    case 0:
                        Hno = "1";
                        break;
                    default:
                        Hsi = "1";
                        break;
                }
                string Hhospitalizaciones = "0";
                if (txthospitalisacion.Text != "") { Hhospitalizaciones = txthospitalisacion.Text; }
                string Mninguno = regresabit(cblmedicamentos.Items[0].Selected);
                string Mbeta = regresabit(cblmedicamentos.Items[1].Selected);
                string Mxantinas = regresabit(cblmedicamentos.Items[2].Selected);
                string Mantihistaminicos = regresabit(cbantihistaminico.Checked);
                string Mh1 = regresabit(cbh1.Checked);
                string Mh2 = regresabit(cbh2.Checked);
                string Mh3 = regresabit(cbh3.Checked);
                string Motros = regresabit(cbotrosmedicamentos.Checked);
                string Motros1 = "";
                
                Motros1 = txtmedicamentos.Text;

                string Aninguno = regresabit(cblantibioticos.Items[0].Selected);
                string Asulfas = regresabit(cblantibioticos.Items[1].Selected);
                string Apenicilina = regresabit(cblantibioticos.Items[2].Selected);
                string Acefalosporina = regresabit(cblantibioticos.Items[3].Selected);
                string Aotra_penicilina = regresabit(cbotrapen.Checked);
                string Aotra_penicilina1 = "";
                string Amacrolido = regresabit(cbmacrolido.Checked);
                string Aaminoglocucido = regresabit(cbamino.Checked);
                string Aotros_antibioticos = regresabit(cbotrosantibioticos.Checked);
                string Aotros_antibioticos1 = "";
            
                Aotra_penicilina1=txtantibioticos.Text;
                                         
                Aotros_antibioticos1 = txtotroantibioticos.Text;
               
                string Ano_esteroideos = "0";
                string Aesteroideos = "0";
                string Asistemicos = regresabit(cblantifla.Items[0].Selected);
                string Ainhalados = regresabit(cblantifla.Items[1].Selected);
                string Atopicos = regresabit(cblantifla.Items[2].Selected);
                string Aotros_inflamatorios = regresabit(cbotrosantiflamatorios.Checked);
                string Aotros_inflamatorios1 = "";
                if (rblantifla.SelectedIndex == 0)
                {
                    Ano_esteroideos = "1";
                }
                else
                {
                    Aesteroideos="1";
                }
                            
                Aotros_inflamatorios1 = txtotrosanti.Text;

                string Pno = regresabit(cblpreventivos.Items[0].Selected);
                string Pcromoglicato = regresabit(cblpreventivos.Items[1].Selected);
                string Pnedocromilo = regresabit(cblpreventivos.Items[2].Selected);
                string Pantileucotrienos = regresabit(cblpreventivos.Items[3].Selected);
                string Pketotifeno = regresabit(cblpreventivos.Items[4].Selected);
                string otros_medicamentos = regresabit(cbotrosmedi.Checked);
                string otros_medicamentos1 = "0";
                                
                otros_medicamentos1 = txtotrosmedica.Text;

                string consulta = "INSERT INTO Evolucion" +
                "(Expediente" +
                ",Tigual" +
                ",Tdisminuye" +
                ",Taumenta" +
                ",Hno" +
                ",Hsi" +
                ",Hhospitalizaciones" +
                ",Mninguno" +
                ",Mbeta" +
                ",Mxantinas" +
                ",Mantihistaminicos" +
                ",Mh1" +
                ",Mh2" +
                ",Mh3" +
                ",Motros" +
                ",Motros1" +
                ",Aninguno" +
                ",Asulfas" +
                ",Apenicilina" +
                ",Acefalosporina" +
                ",Aotra_penicilina" +
                ",Aotra_penicilina1" +
                ",Amacrolido" +
                ",Aaminoglocucido" +
                ",Aotros_antibioticos" +
                ",Aotros_antibioticos1" +
                ",Ano_esteroideos" +
                ",Aesteroideos" +
                ",Asistemicos" +
                ",Ainhalados" +
                ",Atopicos" +
                ",Aotros_inflamatorios" +
                ",Aotros_inflamatorios1" +
                ",Pno" +
                ",Pcromoglicato" +
                ",Pnedocromilo" +
                ",Pantileucotrienos" +
                ",Pketotifeno" +
                ",otros_medicamentos" +
                ",otros_medicamentos1)" +
                "VALUES" +
                "(" + expediente +
                "," + Tigual +
                ", " + Tdisminuye +
                ", " + Taumenta +
                ", " + Hno +
                ", " + Hsi +
                ", '" + Hhospitalizaciones +"' " +
                ", " + Mninguno +
                ", " + Mbeta +
                ", " + Mxantinas +
                ", " + Mantihistaminicos +
                ", " + Mh1 +
                ", " + Mh2 +
                ", " + Mh3 +
                ", " + Motros +
                ", '" + Motros1 + "'" +
                ", " + Aninguno +
                ", " + Asulfas +
                ", " + Apenicilina +
                ", " + Acefalosporina +
                ", " + Aotra_penicilina +
                ", '" + Aotra_penicilina1 + "'" +
                ", " + Amacrolido +
                ", " + Aaminoglocucido +
                ", " + Aotros_antibioticos +
                ", '" + Aotros_antibioticos1 + "'" +
                ", " + Ano_esteroideos +
                ", " + Aesteroideos +
                ", " + Asistemicos +
                ", " + Ainhalados +
                ", " + Atopicos +
                ", " + Aotros_inflamatorios +
                ", '" + Aotros_inflamatorios1 + "'"+
                ", " + Pno +
                ", " + Pcromoglicato +
                ", " + Pnedocromilo +
                ", " + Pantileucotrienos +
                ", " + Pketotifeno +
                ", " + otros_medicamentos +
                ", '" + otros_medicamentos1 + "')";
                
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
    public void actulizarsintomasprin(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string tiempoevolucion = "0";
                if (txttiempoevolucion.Text !="")
                {
                    tiempoevolucion = txttiempoevolucion.Text;
                }
                string rblrinorreas0 = "0";
                string rblrinorreas1 = "0";
                string rblrinorreas2 = "0";
                string rblrinorreas3 = "0";
                switch (rblrinorreas.SelectedIndex)
                {
                    case 0:
                        rblrinorreas0 = "1";
                        break;
                    case 1:
                        rblrinorreas1 = "1";
                        break;
                    case 3:
                        rblrinorreas2 = "1";
                        break;
                    default:
                        rblrinorreas3 = "1";
                        break;
                }
                string rblestornudos0 = "0";
                string rblestornudos1 = "0";
                string rblestornudos2 = "0";
                switch (rblestornudos.SelectedIndex)
                {
                    case 0:
                        rblestornudos0 = "1";
                        break;
                    case 1:
                        rblestornudos1 = "1";
                        break;
                    default:
                        rblestornudos2 = "1";
                        break;
                }
                string cblprurito0 = "0";
                string cblprurito1 = "0";
                string cblprurito2 = "0";
                string cblprurito3 = "0";
                string cblprurito4 = "0";
                string cblprurito5 = "0";

                cblprurito0 = regresabit(cblprurito.Items[0].Selected);
                cblprurito1 = regresabit(cblprurito.Items[1].Selected);
                cblprurito2 = regresabit(cblprurito.Items[2].Selected);
                cblprurito3 = regresabit(cblprurito.Items[3].Selected);
                cblprurito4 = regresabit(cblprurito.Items[4].Selected);
                cblprurito5 = regresabit(cblprurito.Items[5].Selected);

                string rbltos0 = "0";
                string rbltos1 = "0";
                string rbltos2 = "0";
                string rbltos3 = "0";
                string rbltos4 = "0";
                string rbltos5 = "0";

                rbltos0 = regresabit(rbltos.Items[0].Selected);
                rbltos1 = regresabit(rbltos.Items[1].Selected);
                rbltos2 = regresabit(rbltos.Items[2].Selected);
                rbltos3 = regresabit(rbltos.Items[3].Selected);
                rbltos4 = regresabit(rbltos.Items[4].Selected);
                rbltos5 = regresabit(rbltos.Items[5].Selected);

                string cblojos0 = "0";
                string cblojos1 = "0";
                string cblojos2 = "0";
                string cblojos3 = "0";
                string cblojos4 = "0";

                cblojos0 = regresabit(cblojos.Items[0].Selected);
                cblojos1 = regresabit(cblojos.Items[1].Selected);
                cblojos2 = regresabit(cblojos.Items[2].Selected);
                cblojos3 = regresabit(cblojos.Items[3].Selected);
                cblojos4 = regresabit(cblojos.Items[4].Selected);

                string rbloidos0 = "0";
                string rbloidos1 = "0";
                string rbloidos2 = "0";

                switch (rbloidos.SelectedIndex)
                {
                    case 0:
                        rbloidos0 = "1";
                        break;
                    case 1:
                        rbloidos1 = "1";
                        break;
                    default:
                        rbloidos2 = "1";
                        break;
                }
                string cbotros0 = "0";
                if (cbotros.Checked)
                {
                    cbotros0 = "1";
                }
                string rblcefalea0 = "0";
                string rblcefalea1 = "0";
                string rblcefalea2 = "0";
                string rblcefalea3 = "0";
                switch (rblcefalea.SelectedIndex)
                {
                    case 0:
                        rblcefalea0 = "1";
                        break;
                    case 1:
                        rblcefalea1 = "1";
                        break;
                    case 2:
                        rblcefalea2 = "1";
                        break;
                    default:
                        rblcefalea3 = "1";
                        break;
                }
                string cbdolor0 = "0";
                if (cbdolor.Checked)
                {
                    cbdolor0 = "1";
                }
                string rbldolor0 = "0";
                string rbldolor1 = "0";
                switch (rbldolor.SelectedIndex)
                {
                    case 0:
                        rbldolor0 = "1";
                        break;
                    default:
                        rbldolor1 = "1";
                        break;
                }
                string cbdolor20 = "0";
                if (cbdolor2.Checked)
                {
                    cbdolor20 = "1";
                }
                string cbldolor20 = "0";
                string cbldolor21 = "0";
                string cbldolor22 = "0";

                cbldolor20 = regresabit(cbldolor2.Items[0].Selected);
                cbldolor21 = regresabit(cbldolor2.Items[1].Selected);
                cbldolor22 = regresabit(cbldolor2.Items[2].Selected);

                string cblpiel0 = "0";
                string cblpiel1 = "0";
                string cblpiel2 = "0";
                string cblpiel3 = "0";
                string cblpiel4 = "0";
                string cblpiel5 = "0";
                string cblpiel6 = "0";

                cblpiel0 = regresabit(cblpiel.Items[0].Selected);
                cblpiel1 = regresabit(cblpiel.Items[1].Selected);
                cblpiel2 = regresabit(cblpiel.Items[2].Selected);
                cblpiel3 = regresabit(cblpiel.Items[3].Selected);
                cblpiel4 = regresabit(cblpiel.Items[4].Selected);
                cblpiel5 = regresabit(cblpiel.Items[5].Selected);
                cblpiel6 = regresabit(cblpiel.Items[6].Selected);

                string cbotrospiel0 = "0";
                if (cbotrospiel.Checked)
                {
                    cbotrospiel0 = "1";
                }
                string Inmunoterapia = txtInmunoterapia.Text;
                consulta = "UPDATE Sintomas_principales" +
                    "      SET TiempoEvolucion ='"  + tiempoevolucion + "'" +
                    "      ,Rno_tiene =" + rblrinorreas0 +
                    "      ,Rhialina = " + rblrinorreas1 +
                    "      ,Rmucosa =" + rblrinorreas2 +
                    "      ,Rpurulenta = " + rblrinorreas3 +
                    "      ,Eno_tiene = " + rblestornudos0 +
                    "      ,Esalva = " + rblestornudos1 +
                    "      ,Eesporadicos = " + rblestornudos2 +
                    "      ,Pno_tiene = " + cblprurito0 +
                    "      ,Pnasal = " + cblprurito1 +
                    "      ,Potico = " + cblprurito2 +
                    "      ,Pocular = " + cblprurito3 +
                    "      ,Ppiel = " + cblprurito4 +
                    "      ,Ppaladar = " + cblprurito5 +
                    "      ,Tno_tiene =" + rbltos0 +
                    "      ,Tseca = " + rbltos1 +
                    "      ,Tesporadica = " + rbltos2 +
                    "      ,Tcontinua = " + rbltos3 +
                    "      ,Tbroncoespasmo = " + rbltos4 +
                    "      ,Tflemosa = " + rbltos5 +
                    "      ,Onormales = " + cblojos0 +
                    "      ,Oprurito = " + cblojos1 +
                    "      ,Olagrimeo = " + cblojos2 +
                    "      ,Ofotofobia = " + cblojos3 +
                    "      ,Osecrecion = " + cblojos4 +
                    "      ,Oinormales = " + rbloidos0 +
                    "      ,Oiotalgia = " + rbloidos1 +
                    "      ,Oihipoacucia = " + rbloidos2 +
                    "      ,Oiotros = " + cbotros0 +
                    "      ,Oiotros1 = '" + txtosecrecion.Text + "'" +
                    "      ,Cno_tiene = " + rblcefalea0 +
                    "      ,Cfrontal = " + rblcefalea1 +
                    "      ,Ccoronal = " + rblcefalea2 +
                    "      ,Cuniversal = " + rblcefalea3 +
                    "      ,Adolor = " + cbdolor0 +
                    "      ,Acolico = " + rbldolor0 +
                    "      ,Acontinuo = " + rbldolor1 +
                    "      ,Arelacion_alimentos = " + cbdolor20 +
                    "      ,Aantes = " + cbldolor20 +
                    "      ,Adurante = " + cbldolor21 +
                    "      ,Adespues = " + cbldolor22 +
                    "      ,Pnormal = " + cblpiel0 +
                    "      ,Ppustula = " + cblpiel1 +
                    "      ,Ppapula = " + cblpiel2 +
                    "      ,Pronchas = " + cblpiel3 +
                    "      ,Prash = " + cblpiel4 +
                    "      ,Peczema = " + cblpiel5 +
                    "      ,Ppurpura = " + cblpiel6 +
                    "      ,Potros = " + cbotrospiel0 +
                    "      ,Potros1 = '" + txtotorspiel.Text + "'" +
                    "      ,Inmunoterapia = '" + Inmunoterapia + "'" +
                    " WHERE Expediente=" + expediente;                        
                                                                       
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
    public void actulizarevolucion(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string Tigual = "0";
                string Tdisminuye = "0";
                string Taumenta = "0";
                switch (rbltipoevo.SelectedIndex)
                {
                    case 0:
                        Tigual = "1";
                        break;
                    case 1:
                        Tdisminuye = "1";
                        break;
                    default:
                        Taumenta = "1";
                        break;
                }
                string Hno = "0";
                string Hsi = "0";
                switch (dblhospprevias.SelectedIndex)
                {
                    case 0:
                        Hno = "1";
                        break;
                    default:
                        Hsi = "1";
                        break;
                }
                string Hhospitalizaciones = "0"; //txthospitalisacion.Text;
                if (txthospitalisacion.Text != "") { Hhospitalizaciones = txthospitalisacion.Text; }

                string Mninguno = regresabit(cblmedicamentos.Items[0].Selected);
                string Mbeta = regresabit(cblmedicamentos.Items[1].Selected);
                string Mxantinas = regresabit(cblmedicamentos.Items[2].Selected);
                string Mantihistaminicos = regresabit(cbantihistaminico.Checked);
                string Mh1 = regresabit(cbh1.Checked);
                string Mh2 = regresabit(cbh2.Checked);
                string Mh3 = regresabit(cbh3.Checked);
                string Motros = regresabit(cbotrosmedicamentos.Checked);
                string Motros1 = "";

                Motros1 = txtmedicamentos.Text;

                string Aninguno = regresabit(cblantibioticos.Items[0].Selected);
                string Asulfas = regresabit(cblantibioticos.Items[1].Selected);
                string Apenicilina = regresabit(cblantibioticos.Items[2].Selected);
                string Acefalosporina = regresabit(cblantibioticos.Items[3].Selected);
                string Aotra_penicilina = regresabit(cbotrapen.Checked);
                string Aotra_penicilina1 = "";
                string Amacrolido = regresabit(cbmacrolido.Checked);
                string Aaminoglocucido = regresabit(cbamino.Checked);
                string Aotros_antibioticos = regresabit(cbotrosantibioticos.Checked);
                string Aotros_antibioticos1 = "";

                Aotra_penicilina1 = txtantibioticos.Text;

                Aotros_antibioticos1 = txtotroantibioticos.Text;

                string Ano_esteroideos = "0";
                string Aesteroideos = "0";
                string Asistemicos = regresabit(cblantifla.Items[0].Selected);
                string Ainhalados = regresabit(cblantifla.Items[1].Selected);
                string Atopicos = regresabit(cblantifla.Items[2].Selected);
                string Aotros_inflamatorios = regresabit(cbotrosantiflamatorios.Checked);
                string Aotros_inflamatorios1 = "";
                if (rblantifla.SelectedIndex == 0)
                {
                    Ano_esteroideos = "1";
                }
                else
                {
                    Aesteroideos = "1";
                }

                Aotros_inflamatorios1 = txtotrosanti.Text;

                string Pno = regresabit(cblpreventivos.Items[0].Selected);
                string Pcromoglicato = regresabit(cblpreventivos.Items[1].Selected);
                string Pnedocromilo = regresabit(cblpreventivos.Items[2].Selected);
                string Pantileucotrienos = regresabit(cblpreventivos.Items[3].Selected);
                string Pketotifeno = regresabit(cblpreventivos.Items[4].Selected);
                string otros_medicamentos = regresabit(cbotrosmedi.Checked);
                string otros_medicamentos1 = "0";

                otros_medicamentos1 = txtotrosmedica.Text;

                string consulta = "Update Evolucion SET " +
                "Tigual =" + Tigual +
                ",Tdisminuye=" + Tdisminuye +
                ",Taumenta=" + Taumenta +
                ",Hno=" + Hno +
                ",Hsi=" + Hsi +
                ",Hhospitalizaciones=" + Hhospitalizaciones +
                ",Mninguno=" + Mninguno +
                ",Mbeta=" + Mbeta +
                ",Mxantinas=" + Mxantinas +
                ",Mantihistaminicos=" + Mantihistaminicos +
                ",Mh1=" + Mh1 +
                ",Mh2=" + Mh2 +
                ",Mh3=" + Mh3 +
                ",Motros=" + Motros +
                ",Motros1='" + Motros1 + "'" +
                ",Aninguno=" + Aninguno +
                ",Asulfas=" + Asulfas +
                ",Apenicilina=" + Apenicilina +
                ",Acefalosporina=" + Acefalosporina +
                ",Aotra_penicilina=" + Aotra_penicilina +
                ",Aotra_penicilina1='" + Aotra_penicilina1 + "'" +
                ",Amacrolido=" + Amacrolido +
                ",Aaminoglocucido=" + Aaminoglocucido +
                ",Aotros_antibioticos=" + Aotros_antibioticos +
                ",Aotros_antibioticos1='" + Aotros_antibioticos1 + "'" +
                ",Ano_esteroideos=" + Ano_esteroideos +
                ",Aesteroideos=" + Aesteroideos +
                ",Asistemicos=" + Asistemicos +
                ",Ainhalados=" + Ainhalados +
                ",Atopicos=" + Atopicos +
                ",Aotros_inflamatorios=" + Aotros_inflamatorios +
                ",Aotros_inflamatorios1='" + Aotros_inflamatorios1 + "'" +
                ",Pno=" + Pno +
                ",Pcromoglicato=" + Pcromoglicato +
                ",Pnedocromilo=" + Pnedocromilo +
                ",Pantileucotrienos=" + Pantileucotrienos +
                ",Pketotifeno=" + Pketotifeno +
                ",otros_medicamentos=" + otros_medicamentos +
                ",otros_medicamentos1 ='" + otros_medicamentos1 + "'" +
                " WHERE Expediente=" + expediente;
                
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
            if (verificarExpSintomas(exp))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarsintomasprin(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarsintomasprin(exp);
            }
            if (verificarExpEvolucion(exp))
            {
                //llamar Actualizar actulizarevolucion()
                actulizarevolucion(exp);
            }
            else
            {
                //llamar insertar guardarevolucion()
                guardarevolucion(exp);
            }
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();
            //Llamar metodo de guardar o Actualizar
            if (verificarExpSintomas(exp))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarsintomasprin(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarsintomasprin(exp);
            }
            if (verificarExpEvolucion(exp))
            {
                //llamar Actualizar actulizarevolucion()
                actulizarevolucion(exp);
            }
            else
            {
                //llamar insertar guardarevolucion()
                guardarevolucion(exp);
            }
        }
    }
    protected void cbotros_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotros, txtosecrecion);
    }
    protected void cbotrospiel_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrospiel, txtotorspiel);
        if (cbotrospiel.Checked)
        {
            cblpiel.Items[0].Selected = false;
        }
    }

    public void verificarcbotros(CheckBox control, TextBox texto)
    {
        if (control.Checked) { texto.ReadOnly = false; }
        else { texto.Text = ""; texto.ReadOnly = true; }
    }
    public void verificarcbotrospiel()
    {
        if (cbotrospiel.Checked) { txtotorspiel.ReadOnly = false; }
        else { txtotorspiel.ReadOnly = true; }
    }

    public Boolean verificarExpSintomas(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select Expediente from Sintomas_principales where Expediente=" + exp;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (Convert.ToString(command.ExecuteScalar()) == exp)
                    {
                        expGuardado = true;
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
    public Boolean verificarExpEvolucion(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Evolucion
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Evolucion where Expediente=" + exp;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (Convert.ToString(command.ExecuteScalar()) == exp)
                    {
                        expGuardado = true;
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
    protected override void OnUnload(EventArgs e)
    {
        if (Page.IsPostBack == true)
        {
            guardarCerrar();
        }
    }
    protected void cblprurito_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblprurito,result);        
    }
    protected void cblojos_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblojos, result);

    }
    protected void cblpiel_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblpiel, result);
        if (cblpiel.SelectedIndex == 0)
        {
            cbotrospiel.Checked = false;
            this.cbotrospiel_CheckedChanged(sender, e);
        }
    }

    protected void cbotrosmedicamentos_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrosmedicamentos, txtmedicamentos);
        cblmedicamentos.Items[0].Selected = false;

    }
    protected void cbotrapen_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrapen, txtantibioticos);
        cblantibioticos.Items[0].Selected = false;
    }
    protected void cbotrosantibioticos_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrosantibioticos, txtotroantibioticos);
        cblantibioticos.Items[0].Selected = false;
    }
    protected void cbotrosantiflamatorios_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrosantiflamatorios, txtotrosanti);
    }
    protected void cbotrosmedi_CheckedChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        c.verificarcb(cbotrosmedi, txtotrosmedica);
        cblpreventivos.Items[0].Selected = false;
    }

    protected void cbantihistaminico_CheckedChanged(object sender, EventArgs e)
    {
        cblmedicamentos.Items[0].Selected = false;
        if (!cbantihistaminico.Checked)
        {
            cbh1.Checked = false;
            cbh2.Checked = false;
            cbh3.Checked = false;
            cbh1.Enabled = false;
            cbh2.Enabled = false;
            cbh3.Enabled = false;
        }
        else
        {
            cbh1.Enabled = true;
            cbh2.Enabled = true;
            cbh3.Enabled = true;
        }
    }
    protected void cbh1_CheckedChanged(object sender, EventArgs e)
    {
        cblmedicamentos.Items[0].Selected = false;
    }
    protected void cbh2_CheckedChanged(object sender, EventArgs e)
    {
        cblmedicamentos.Items[0].Selected = false;
    }
    protected void cbh3_CheckedChanged(object sender, EventArgs e)
    {
        cblmedicamentos.Items[0].Selected = false;
    }
    protected void cbmacrolido_CheckedChanged(object sender, EventArgs e)
    {
        cblantibioticos.Items[0].Selected = false;
    }
    protected void cbamino_CheckedChanged(object sender, EventArgs e)
    {
        cblantibioticos.Items[0].Selected = false;
    }

    protected void cblmedicamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblmedicamentos, result);
        if (cblmedicamentos.SelectedIndex == 0)
        {
            cbantihistaminico.Checked = false;
            cbh1.Checked = false;
            cbh2.Checked = false;
            cbh3.Checked = false;
            cbotrosmedicamentos.Checked = false;
            this.cbotrosmedicamentos_CheckedChanged(sender, e);
            cblmedicamentos.Items[0].Selected = true;
        }
    }
    protected void cblantibioticos_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblantibioticos, result);
        if (cblantibioticos.SelectedIndex == 0)
        {
            cbotrapen.Checked = false;
            this.cbotrapen_CheckedChanged(sender, e);
            cbmacrolido.Checked = false;            
            cbamino.Checked = false;
            cbotrosantibioticos.Checked = false;
            this.cbotrosantibioticos_CheckedChanged(sender, e);
            cblantibioticos.Items[0].Selected = true;
        }
    }
    protected void cblpreventivos_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblpreventivos, result);
        if (cblpreventivos.SelectedIndex == 0)
        {
            cbotrosmedi.Checked = false;
            this.cbotrosmedi_CheckedChanged(sender, e);
            cblpreventivos.Items[0].Selected = true;
        }
    }
    protected void cbdolor_CheckedChanged(object sender, EventArgs e)
    {
        if (cbdolor.Checked) { rbldolor.Enabled = true; rbldolor.SelectedIndex = 0; } else { rbldolor.Enabled = false; rbldolor.ClearSelection(); }

    }
    protected void cbdolor2_CheckedChanged(object sender, EventArgs e)
    {
        if (cbdolor2.Checked) { cbldolor2.Enabled = true; } else { cbldolor2.Enabled = false; cbldolor2.ClearSelection(); }
    }
    protected void rblantifla_IndexChanged(object sender, EventArgs e)
    {
        if (rblantifla.SelectedIndex == 1) { cblantifla.Enabled = true; cbotrosantiflamatorios.Enabled = true; }
        else 
        {
            cblantifla.Items[0].Selected = false;
            cblantifla.Items[1].Selected = false;
            cblantifla.Items[2].Selected = false;
            cblantifla.Enabled = false;
            txtotrosanti.Text = ""; 
            txtotrosanti.ReadOnly = true;
            cbotrosantiflamatorios.Checked = false; 
            cbotrosantiflamatorios.Enabled = false;
        }
    }
    protected void dblhospprevias_IndexChanged(object sender, EventArgs e)
    {
        if (dblhospprevias.SelectedIndex == 1) 
        {
            txthospitalisacion.ReadOnly = false;
            txthospitalisacion.Focus();
        }
        else
        {
            txthospitalisacion.Text = "";
            txthospitalisacion.ReadOnly = true;
        }
    }

    protected void cbInmunoTerSi_CheckedChanged(object sender, EventArgs e)
    {

        if (cbInmunoTerSi.Checked)
        {
            txtInmunoterapia.ReadOnly = false;
            cbInmunoTerNo.Checked = false;
            txtInmunoterapia.Focus();
        }
        else
        {
            txtInmunoterapia.ReadOnly = true;
            txtInmunoterapia.Text = "";
        }
    }
    protected void cbInmunoTerNo_CheckedChanged(object sender, EventArgs e)
    {

        if (!cbInmunoTerNo.Checked)
        {
            txtInmunoterapia.ReadOnly = false;            
        }
        else
        {
            txtInmunoterapia.ReadOnly = true;
            txtInmunoterapia.Text = "";
            cbInmunoTerSi.Checked = false;
        }
    }
}
