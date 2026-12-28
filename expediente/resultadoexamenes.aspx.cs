using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class resultadoexamenes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Request.QueryString["exp"] != null)
            {

                cargarResultadoLaboratorios(Request.QueryString["exp"]);// pestaña 1
                cargarResultadoexamenes(Request.QueryString["exp"]); // pestaña 2
                cargarResultadoFuncionPulmonar(Request.QueryString["exp"]); // pestaña3
            }
        }
    }   
    protected void grid_diagnosticos_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    e.Row.Attributes["onmouseover"] = "this.style.background = '#CCCCCC';";
        //    e.Row.Attributes["onmouseout"] = "this.style.background = '#FFFFFF';";
        //    e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.grid_diagnosticos, "Select$" + e.Row.RowIndex);
        //}
    }
    protected void grid_diagnosticos_SelectedIndexChanged(object sender, EventArgs e)
    {
        //txt_alegicoVisor.Text = txt_alegicoVisor.Text + grid_diagnosticos.SelectedRow.Cells[0].Text + " ";
    }
    
    
    // primer pestaña
    public void cargarResultadoLaboratorios(string expediente)
    {

        int idLaboratorio = 0;


        // buscar los datos de ese id 

        datos dati = new datos();
        idLaboratorio = dati.ObtenerInteger("SELECT COUNT(idLaboratorio) FROM Resultados_ExamenesLaboratorios WHERE expediente=" + expediente);

        if (idLaboratorio > 0)
        {
            idLaboratorio = dati.ObtenerInteger("SELECT MAX(idLaboratorio) FROM Resultados_ExamenesLaboratorios WHERE expediente=" + expediente);
        }
        else
        {
            // no hay datos aun
            // solo se ponen los datos de hoy y la edad actual del paciente
            this.txtFechaCaptura.Text = DateTime.Now.ToString("dd/MM/yyyy");



            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCaptura.Text = cli.calcularEdad(this.txtFechaCaptura.Text, xfechanacimiento);
            return;
        }




        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from Resultados_ExamenesLaboratorios where idLaboratorio=" + idLaboratorio;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        txthemoglobina1.Text = getString0(dt.Rows[0]["Bhemoglobina"].ToString());
                        txthemoglobina2.Text = dt.Rows[0]["Bhemoglobina1"].ToString();
                        txtleocusitos1.Text = getString0(dt.Rows[0]["Bleucositos"].ToString());
                        txtleocusitos2.Text = dt.Rows[0]["Bleucositos1"].ToString();
                        txtEoscinofilos1.Text = getString0(dt.Rows[0]["Beoscinofilos"].ToString());
                        txtEoscinofilos2.Text = dt.Rows[0]["Beoscinofilos1"].ToString();
                        txtNeuros1.Text = getString0(dt.Rows[0]["Bneutros"].ToString());
                        txtNeuros2.Text = dt.Rows[0]["Bneutros1"].ToString();

                        txtVitaminaD.Text = getString0(dt.Rows[0]["vitaminad"].ToString()); ;
                        txtVitaminaD2.Text = dt.Rows[0]["vitaminad2"].ToString();

                        cbOtrasalteraciones.Checked = regresaBool(dt.Rows[0]["Botras_alteraciones"].ToString());

                        txtOtrasalteraciones.Text = dt.Rows[0]["Botras_alteraciones1"].ToString();

                        cblCopros.Items[0].Selected = regresaBool(dt.Rows[0]["Cno_tiene"].ToString());
                        cblCopros.Items[1].Selected = regresaBool(dt.Rows[0]["Cascaris"].ToString());
                        cblCopros.Items[2].Selected = regresaBool(dt.Rows[0]["Ctricocefalos"].ToString());
                        cblCopros.Items[3].Selected = regresaBool(dt.Rows[0]["Camibas"].ToString());
                        cblCopros.Items[4].Selected = regresaBool(dt.Rows[0]["Cguiardia"].ToString());
                        cblCopros.Items[5].Selected = regresaBool(dt.Rows[0]["Cuncinaria"].ToString());
                        cblCopros.Items[6].Selected = regresaBool(dt.Rows[0]["Cotros"].ToString());
                        txtcomprootro.Text = dt.Rows[0]["Cotros1"].ToString();

                        cblEGO.Items[0].Selected = regresaBool(dt.Rows[0]["Enormal"].ToString());
                        cblEGO.Items[1].Selected = regresaBool(dt.Rows[0]["Einfeccion"].ToString());
                        cblEGO.Items[2].Selected = regresaBool(dt.Rows[0]["Eeritrocituria"].ToString());
                        cblEGO.Items[3].Selected = regresaBool(dt.Rows[0]["Ealbuminaria"].ToString());
                        cblEGO.Items[4].Selected = regresaBool(dt.Rows[0]["Eotro"].ToString());
                        cbegotro.Text = dt.Rows[0]["Eotro1"].ToString();

                        ddlCitologianasal.SelectedValue = dt.Rows[0]["CitologiaNasal"].ToString();
                        string xfecha = dt.Rows[0]["FC"].ToString();
                        // si no tiene fecha captura entonces se pone la de hoy
                        if (!string.IsNullOrEmpty(xfecha) && xfecha != "01/01/1900")
                        {
                            this.txtFechaCaptura.Text = xfecha;
                            this.txtEdadCaptura.Text = dt.Rows[0]["edadactual"].ToString();
                        }
                        else
                        {
                            this.txtFechaCaptura.Text = DateTime.Now.ToString("dd/MM/yyyy");
                            clinica cli = new clinica();

                            datos datia = new datos();
                            string xfechanacimiento = datia.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
                            this.txtEdadCaptura.Text = cli.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), xfechanacimiento);
                        }


                        txtIGEserica1.Text = getString0(dt.Rows[0]["Lige"].ToString());
                        txtIGEserica2.Text = dt.Rows[0]["Lige1"].ToString();
                        txtIGA.Text = getString0(dt.Rows[0]["Liga"].ToString());
                        txtIGA1.Text = dt.Rows[0]["Liga1"].ToString();
                        txtIGM1.Text = getString0(dt.Rows[0]["Ligm"].ToString());
                        txtIGM2.Text = getString0(dt.Rows[0]["Ligm1"].ToString());
                        txtIGG1.Text = getString0(dt.Rows[0]["Ligg"].ToString());
                        txtIGG2.Text = dt.Rows[0]["Ligg1"].ToString();
                        txtSubtipos.Text = getString0(dt.Rows[0]["Lsubtipos"].ToString());
                        txtNotasIGG.Text = getString0(dt.Rows[0]["Lnotas_igg"].ToString());
                        if (dt.Rows[0]["Rpositivas"].ToString() == "False")
                        {
                           rblreaccionfebriles.SelectedValue = "1";
                        }
                        else
                        {
                            rblreaccionfebriles.SelectedValue = "2";
                        }
                      

                        txt_sintomas.Text = dt.Rows[0]["Rotros"].ToString();
                        cbphadiatop.Checked = regresaBool(dt.Rows[0]["phadiatop"].ToString());
                        cbfx5.Checked = regresaBool(dt.Rows[0]["fx5"].ToString());
                        cbotrosstudiosexa.Checked = regresaBool(dt.Rows[0]["Lotros_estudios"].ToString());
                        txtotrosresultadosexa.Text = dt.Rows[0]["Lotros_estudios1"].ToString();
                        this.inmunotext.Text = dt.Rows[0]["inmunotext"].ToString();
                       

                    }
                   
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

     //Cargar Informacion
    // segunda pestaña
    public void cargarResultadoexamenes(string expediente)
    {

        int idGabinete = 0;


        // buscar los datos de ese id 

        datos dati = new datos();
        idGabinete = dati.ObtenerInteger("SELECT COUNT(idGabinete) FROM Resultados_Examenes WHERE expediente=" + expediente);

        if (idGabinete > 0)
        {
            idGabinete = dati.ObtenerInteger("SELECT MAX(idGabinete) FROM Resultados_Examenes WHERE expediente=" + expediente);
        }
        else
        {
            // no hay datos aun
            // solo se ponen los datos de hoy y la edad actual del paciente
            this.txtFechaCapturaGabinete.Text = DateTime.Now.ToString("dd/MM/yyyy");



            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCapturaGabinete.Text = cli.calcularEdad(this.txtFechaCapturaGabinete.Text, xfechanacimiento);
            return;
        }

        
        
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from Resultados_Examenes where IdGabinete=" + idGabinete;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {


                        string xfecha = dt.Rows[0]["FC"].ToString();
                        // si no tiene fecha captura entonces se pone la de hoy
                        if (!string.IsNullOrEmpty(xfecha) && xfecha != "01/01/1900")
                        {
                            this.txtFechaCapturaGabinete.Text = xfecha;
                            this.txtEdadCapturaGabinete.Text = dt.Rows[0]["edadactual"].ToString();
                        }
                        else
                        {
                            this.txtFechaCapturaGabinete.Text = DateTime.Now.ToString("dd/MM/yyyy");
                            clinica cli = new clinica();

                            datos datia = new datos();
                            string xfechanacimiento = datia.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
                            this.txtEdadCapturaGabinete.Text = cli.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), xfechanacimiento);
                        }




                        if (dt.Rows[0]["Lanormal"].ToString() == "True")
                        {
                            rbllateralcuello.SelectedValue = "1";
                            cbobstructiva.Enabled = true;
                            cbnoobstructiva.Enabled = true;
                        }
                        else
                        {
                            cbobstructiva.Checked = false;
                            cbnoobstructiva.Checked = false;
                            cbobstructiva.Enabled = false;
                            cbnoobstructiva.Enabled = false;
                        }
                        if (dt.Rows[0]["Laadenoiditis"].ToString() == "True")
                        {
                            rbllateralcuello.SelectedValue = "2";
                        }
                        cbobstructiva.Checked = regresaBool(dt.Rows[0]["Laobstructiva"].ToString());
                        cbnoobstructiva.Checked = regresaBool(dt.Rows[0]["Lano_obstrutiva"].ToString());

                        cbl_senosparan.Items[0].Selected = regresaBool(dt.Rows[0]["Sno_tiene"].ToString());
                        cbl_senosparan.Items[1].Selected = regresaBool(dt.Rows[0]["Scmto_de_cornetes"].ToString());
                        cbl_senosparan.Items[2].Selected = regresaBool(dt.Rows[0]["Ssenos_velados"].ToString());
                        cbl_senosparan.Items[3].Selected = regresaBool(dt.Rows[0]["Squiste"].ToString());
                        cbl_senosparan.Items[4].Selected = regresaBool(dt.Rows[0]["Spolipos"].ToString());
                        cbl_senosparan.Items[5].Selected = regresaBool(dt.Rows[0]["Sdesviacion_septal"].ToString());
                        cbl_senosparan.Items[6].Selected = regresaBool(dt.Rows[0]["Sotros"].ToString());
                        txt_otrossenospara.Text = dt.Rows[0]["Sotros1"].ToString();

                        cbl_torax.Items[0].Selected = regresaBool(dt.Rows[0]["Tnormal"].ToString());
                        cbl_torax.Items[1].Selected = regresaBool(dt.Rows[0]["Tsobredistencion"].ToString());
                        cbl_torax.Items[2].Selected = regresaBool(dt.Rows[0]["Tbronquitis"].ToString());
                        cbl_torax.Items[3].Selected = regresaBool(dt.Rows[0]["Tneumonia"].ToString());
                        cbl_torax.Items[4].Selected = regresaBool(dt.Rows[0]["Tcuerpo_extraño"].ToString());
                        cbl_torax.Items[5].Selected = regresaBool(dt.Rows[0]["Tderrame"].ToString());
                        cbl_torax.Items[6].Selected = regresaBool(dt.Rows[0]["Tatelectasia"].ToString());
                        cbl_torax.Items[7].Selected = regresaBool(dt.Rows[0]["Tcardiomegalia"].ToString());
                        cbl_torax.Items[8].Selected = regresaBool(dt.Rows[0]["Tpulmonar"].ToString());

                        cbgabineteotros.Checked = regresaBool(dt.Rows[0]["Gotros_estudios"].ToString());
                        txtgabineteotros.Text = dt.Rows[0]["Gotros_estudios1"].ToString();
                     
                    }
                  
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //tercer pestaña
    protected void cargarResultadoFuncionPulmonar(string expediente)
    {
        int idFuncionPulmonar = 0;

       
        // buscar los datos de ese id 
     
             datos dati = new datos();
             idFuncionPulmonar = dati.ObtenerInteger("SELECT COUNT(idFuncionPulmonar) FROM ResultadosPruebasFuncionPulmonar WHERE expediente=" + expediente );

             if (idFuncionPulmonar > 0)
             {
                 idFuncionPulmonar = dati.ObtenerInteger("SELECT MAX(idFuncionPulmonar) FROM ResultadosPruebasFuncionPulmonar WHERE expediente=" + expediente);
             }
             else
             { 
             // no hay datos aun
                 // solo se ponen los datos de hoy y la edad actual del paciente
                 this.txtfecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

               
                
                 string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
                 clinica cli = new clinica();
                 this.txtEdadCapturaFuncion.Text = cli.calcularEdad(this.txtfecha.Text, xfechanacimiento);
                 return ;
             }
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from ResultadosPruebasFuncionPulmonar where idFuncionPulmonar=" + idFuncionPulmonar;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {

                        this.txtfecha.Text = dt.Rows[0]["FC"].ToString();
                        this.txtEdadCapturaFuncion.Text = dt.Rows[0]["edadactual"].ToString();
                        txt_saturaciono2.Text = ""; if (dt.Rows[0]["saturacion_02"].ToString() != "0") { txt_saturaciono2.Text = dt.Rows[0]["saturacion_02"].ToString(); }
                        txt_saturacionoCo.Text = ""; if (dt.Rows[0]["saturacion_CO"].ToString() != "0") { txt_saturacionoCo.Text = dt.Rows[0]["saturacion_CO"].ToString(); }

                        //pre
                        // lts
                        txtFVC.Text = ""; if (dt.Rows[0]["P_fvc"].ToString() != "0") { txtFVC.Text = dt.Rows[0]["P_fvc"].ToString(); }
                        txtFVE1.Text = ""; if (dt.Rows[0]["P_fve1"].ToString() != "0") { txtFVE1.Text = dt.Rows[0]["P_fve1"].ToString(); }
                        txtFV3.Text = ""; if (dt.Rows[0]["P_fv3"].ToString() != "0") { txtFV3.Text = dt.Rows[0]["P_fv3"].ToString(); }
                        txtFEF.Text = ""; if (dt.Rows[0]["P_fef50"].ToString() != "0") { txtFEF.Text = dt.Rows[0]["P_fef50"].ToString(); }
                        txtpreFV1FVC.Text = ""; if (dt.Rows[0]["P_fv1_fvc"].ToString() != "0") { txtpreFV1FVC.Text = dt.Rows[0]["P_fv1_fvc"].ToString(); }

                        // %

                        txtFVCp.Text = ""; if (dt.Rows[0]["P_fvcporcen"].ToString() != "0") { txtFVCp.Text = dt.Rows[0]["P_fvcporcen"].ToString(); }
                        txtFVE1p.Text = ""; if (dt.Rows[0]["P_fve1porcen"].ToString() != "0") { txtFVE1p.Text = dt.Rows[0]["P_fve1porcen"].ToString(); }
                        txtFV3p.Text = ""; if (dt.Rows[0]["P_fv3porcen"].ToString() != "0") { txtFV3p.Text = dt.Rows[0]["P_fv3porcen"].ToString(); }
                        txtFEFp.Text = ""; if (dt.Rows[0]["P_fef50porcen"].ToString() != "0") { txtFEFp.Text = dt.Rows[0]["P_fef50porcen"].ToString(); }
                        // txtpreFV1FVCp.Text = ""; if (dt.Rows[0]["P_fv1_fvcporcen"].ToString() != "0") { txtpreFV1FVCp.Text = dt.Rows[0]["P_fv1_fvcporcen"].ToString(); }


                        // pos
                        // lts

                        txtposFVC.Text = ""; if (dt.Rows[0]["Po_fvc"].ToString() != "0") { txtposFVC.Text = dt.Rows[0]["Po_fvc"].ToString(); }
                        txtposFVE1.Text = ""; if (dt.Rows[0]["Po_fve1"].ToString() != "0") { txtposFVE1.Text = dt.Rows[0]["Po_fve1"].ToString(); }
                        txtposFV3.Text = ""; if (dt.Rows[0]["Po_fv3"].ToString() != "0") { txtposFV3.Text = dt.Rows[0]["Po_fv3"].ToString(); }
                        txtposFEF.Text = ""; if (dt.Rows[0]["Po_fef50"].ToString() != "0") { txtposFEF.Text = dt.Rows[0]["Po_fef50"].ToString(); }
                        txtposFV1FVC.Text = ""; if (dt.Rows[0]["Po_fv1_fvc"].ToString() != "0") { txtposFV1FVC.Text = dt.Rows[0]["Po_fv1_fvc"].ToString(); }


                        // %

                        txtposFVCp.Text = ""; if (dt.Rows[0]["Po_fvcporcen"].ToString() != "0") { txtposFVCp.Text = dt.Rows[0]["Po_fvcporcen"].ToString(); }
                        txtposFVE1p.Text = ""; if (dt.Rows[0]["Po_fve1porcen"].ToString() != "0") { txtposFVE1p.Text = dt.Rows[0]["Po_fve1porcen"].ToString(); }
                        txtposFV3p.Text = ""; if (dt.Rows[0]["Po_fv3porcen"].ToString() != "0") { txtposFV3p.Text = dt.Rows[0]["Po_fv3porcen"].ToString(); }
                        txtposFEFp.Text = ""; if (dt.Rows[0]["Po_fef50porcen"].ToString() != "0") { txtposFEFp.Text = dt.Rows[0]["Po_fef50porcen"].ToString(); }
                        //     txtposFV1FVCp.Text = ""; if (dt.Rows[0]["Po_fv1_fvcporcen"].ToString() != "0") { txtposFV1FVCp.Text = dt.Rows[0]["Po_fv1_fvcporcen"].ToString(); }


                        // Resultados

                        this.RBResultado.SelectedValue = dt.Rows[0]["ResulNormalAnormal"].ToString();

                        if (dt.Rows[0]["ResulObstruccion"].ToString() == "False")
                        {
                            this.chkobstruccion.Checked = false;
                        }
                        else
                        {
                            this.chkobstruccion.Checked = true;
                        }

                        if (dt.Rows[0]["ResulRestriccion"].ToString() == "False")
                        {
                            this.chkRestriccion.Checked = false;
                        }
                        else
                        {
                            this.chkRestriccion.Checked = true;
                        }



                        if (dt.Rows[0]["feno"].ToString() != "0")
                        {
                            txtfeno.Text = dt.Rows[0]["feno"].ToString();
                        }
                        else
                        {
                            txtfeno.Text = "";
                        }

                        HabilitaChecks();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }

        // fin de buscar los datos
    }

    public String getString0(String valor)
    {
        String regresa="";
        if (valor != "0")
            regresa = valor;
        return regresa;
    }
   
    //INSERTA  Informacion ya que valido que no existe

    //primer pestaña
    public void guardarResultadoLaboratorios(string expediente)
    {
        try
        {
            // Parseo seguro de la fecha
            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCaptura.Text);
            string edadactual = this.txtEdadCaptura.Text;

            string consulta = "";
            string Bhemoglobina = getStringVacio(txthemoglobina1.Text);
            string Bhemoglobina1 = txthemoglobina2.Text;
            string Bleucositos = getStringVacio(txtleocusitos1.Text);
            string Bleucositos1 = txtleocusitos2.Text;
            string Beoscinofilos = getStringVacio(txtEoscinofilos1.Text);
            string Beoscinofilos1 = txtEoscinofilos2.Text;
            string Bneutros = getStringVacio(txtNeuros1.Text);
            string Bneutros1 = txtNeuros2.Text;

            string vitaminad = getStringVacio(txtVitaminaD.Text);
            string vitaminad2 = txtVitaminaD2.Text;

            string Botras_alteraciones = regresabit(cbOtrasalteraciones.Checked);
            string Botras_alteraciones1 = txtOtrasalteraciones.Text;

            string Cno_tiene = regresabit(cblCopros.Items[0].Selected);
            string Cascaris = regresabit(cblCopros.Items[1].Selected);
            string Ctricocefalos = regresabit(cblCopros.Items[2].Selected);
            string Camibas = regresabit(cblCopros.Items[3].Selected);
            string Cguiardia = regresabit(cblCopros.Items[4].Selected);
            string Cuncinaria = regresabit(cblCopros.Items[5].Selected);
            string Cotros = regresabit(cblCopros.Items[6].Selected);
            string Cotros1 = txtcomprootro.Text;

            string Enormal = regresabit(cblEGO.Items[0].Selected);
            string Einfeccion = regresabit(cblEGO.Items[1].Selected);
            string Eeritrocituria = regresabit(cblEGO.Items[2].Selected);
            string Ealbuminaria = regresabit(cblEGO.Items[3].Selected);
            string Eotro = regresabit(cblEGO.Items[4].Selected);
            string Eotro1 = cbegotro.Text;

            string CitologiaNasal = ddlCitologianasal.SelectedValue;

            string Lige = getStringVacio(txtIGEserica1.Text);
            string Lige1 = txtIGEserica2.Text;
            string Liga = getStringVacio(txtIGA.Text);
            string Liga1 = txtIGA1.Text;
            string Ligm = getStringVacio(txtIGM1.Text);
            string Ligm1 = txtIGM2.Text;
            string Ligg = getStringVacio(txtIGG1.Text);
            string Ligg1 = txtIGG2.Text;
            string Lsubtipos = getStringVacio(txtSubtipos.Text);
            string Lnotas_igg = getStringVacio(txtNotasIGG.Text);

            string Rnegativas = "0";
            string Rpositivas = "0";

            if (rblreaccionfebriles.SelectedValue == "1")
            {
                Rnegativas = "1";
            }
            if (rblreaccionfebriles.SelectedValue == "2")
            {
                Rpositivas = "1";
            }

            string Rotros = txt_sintomas.Text;

            string Lphadiatop = regresabit(cbphadiatop.Checked);
            string Lfx5 = regresabit(cbfx5.Checked);

            string Lotros_estudios = regresabit(cbotrosstudiosexa.Checked);
            string Lotros_estudios1 = txtotrosresultadosexa.Text;

            string Linmunotext = this.inmunotext.Text;

            consulta = " INSERT INTO Resultados_ExamenesLaboratorios " +
                        " (Expediente " +
                        " ,Bhemoglobina " +
                        " ,Bhemoglobina1 " +
                        " ,Bleucositos " +
                        " ,Bleucositos1 " +
                        " ,Beoscinofilos " +
                        " ,Beoscinofilos1 " +
                        " ,Bneutros " +
                        " ,Bneutros1 " +
                        " ,Botras_alteraciones " +
                        " ,Botras_alteraciones1 " +
                        " ,Cno_tiene " +
                        " ,Cascaris " +
                        " ,Ctricocefalos " +
                        " ,Camibas " +
                        " ,Cguiardia " +
                        " ,Cuncinaria " +
                        " ,Cotros " +
                        " ,Cotros1 " +
                        " ,Enormal " +
                        " ,Einfeccion " +
                        " ,Eeritrocituria " +
                        " ,Ealbuminaria " +
                        " ,Eotro " +
                        " ,Eotro1 " +
                        " ,CitologiaNasal " +
                        " ,Lige " +
                        " ,Lige1 " +
                        " ,Liga " +
                        " ,Liga1 " +
                        " ,Ligm " +
                        " ,Ligm1 " +
                        " ,Ligg " +
                        " ,Ligg1 " +
                        " ,Lsubtipos " +
                        " ,Lnotas_igg " +
                        " ,Rnegativas " +
                        " ,Rpositivas " +
                        " ,Rotros " +
                        " ,Lotros_estudios " +
                        " ,Lotros_estudios1 " +
                        " ,FechaCaptura,phadiatop,fx5,inmunotext,edadactual,vitaminad,vitaminad2) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + Bhemoglobina + " " +
                        ",'" + Bhemoglobina1 + "' " +
                        "," + Bleucositos + " " +
                        ",'" + Bleucositos1 + "' " +
                        "," + Beoscinofilos + " " +
                        ",'" + Beoscinofilos1 + "' " +
                        "," + Bneutros + " " +
                        ",'" + Bneutros1 + "' " +
                        "," + Botras_alteraciones + " " +
                        ",'" + Botras_alteraciones1 + "' " +
                        "," + Cno_tiene + " " +
                        "," + Cascaris + " " +
                        "," + Ctricocefalos + " " +
                        "," + Camibas + " " +
                        "," + Cguiardia + " " +
                        "," + Cuncinaria + " " +
                        "," + Cotros + " " +
                        ",'" + Cotros1 + "' " +
                        "," + Enormal + " " +
                        "," + Einfeccion + " " +
                        "," + Eeritrocituria + " " +
                        "," + Ealbuminaria + " " +
                        "," + Eotro + " " +
                        ",'" + Eotro1 + "' " +
                        "," + CitologiaNasal + " " +
                        "," + Lige + " " +
                        ",'" + Lige1 + "' " +
                        "," + Liga + " " +
                        ",'" + Liga1 + "' " +
                        "," + Ligm + " " +
                        ",'" + Ligm1 + "' " +
                        "," + Ligg + " " +
                        ",'" + Ligg1 + "' " +
                        ",'" + Lsubtipos + "' " +
                        ",'" + Lnotas_igg + "' " +
                        "," + Rnegativas + " " +
                        "," + Rpositivas + " " +
                        ",'" + Rotros + "' " +
                        "," + Lotros_estudios + " " +
                        ",'" + Lotros_estudios1 + "' " +
                        ",'" + xfechacaptura.ToString("yyyy-MM-dd") + "' " +
                        "," + Lphadiatop + " " +
                        "," + Lfx5 + " " +
                        ",'" + Linmunotext + "' " +
                        ",'" + edadactual + "'" +
                        "," + vitaminad + " " +
                        ",'" + vitaminad2 + "' " +
                        ") ";

            datos d = new datos();
            d.obtenerdt(consulta);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void guardarResultadoLaboratoriosOLD(string expediente)
    {
        try
        {
            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCaptura.Text);
            string edadactual = this.txtEdadCaptura.Text;
            
            string consulta = "";
            string Bhemoglobina = getStringVacio(txthemoglobina1.Text);
            string Bhemoglobina1 = txthemoglobina2.Text;
            string Bleucositos = getStringVacio(txtleocusitos1.Text);
            string Bleucositos1 = txtleocusitos2.Text;
            string Beoscinofilos = getStringVacio(txtEoscinofilos1.Text);
            string Beoscinofilos1 = txtEoscinofilos2.Text;
            string Bneutros = getStringVacio(txtNeuros1.Text);
            string Bneutros1 = txtNeuros2.Text;

            string vitaminad = getStringVacio(txtVitaminaD.Text);
            string vitaminad2 = txtVitaminaD2.Text;


            string Botras_alteraciones = regresabit(cbOtrasalteraciones.Checked);
            string Botras_alteraciones1 = txtOtrasalteraciones.Text;

            string Cno_tiene = regresabit(cblCopros.Items[0].Selected);
            string Cascaris = regresabit(cblCopros.Items[1].Selected);
            string Ctricocefalos = regresabit(cblCopros.Items[2].Selected);
            string Camibas = regresabit(cblCopros.Items[3].Selected);
            string Cguiardia = regresabit(cblCopros.Items[4].Selected);
            string Cuncinaria = regresabit(cblCopros.Items[5].Selected);
            string Cotros = regresabit(cblCopros.Items[6].Selected);
            string Cotros1 = txtcomprootro.Text;

            string Enormal = regresabit(cblEGO.Items[0].Selected);
            string Einfeccion = regresabit(cblEGO.Items[1].Selected);
            string Eeritrocituria = regresabit(cblEGO.Items[2].Selected);
            string Ealbuminaria = regresabit(cblEGO.Items[3].Selected);
            string Eotro = regresabit(cblEGO.Items[4].Selected);
            string Eotro1 = cbegotro.Text;

            string CitologiaNasal = ddlCitologianasal.SelectedValue;

            string Lige = getStringVacio(txtIGEserica1.Text);
            string Lige1 = txtIGEserica2.Text;
            string Liga = getStringVacio(txtIGA.Text);
            string Liga1 = txtIGA1.Text;
            string Ligm = getStringVacio(txtIGM1.Text);
            string Ligm1 = txtIGM2.Text;
            string Ligg = getStringVacio(txtIGG1.Text);
            string Ligg1 = txtIGG2.Text;
            string Lsubtipos = getStringVacio(txtSubtipos.Text);
            string Lnotas_igg = getStringVacio(txtNotasIGG.Text);

            string Rnegativas = "0";
            string Rpositivas = "0";
          


            if (rblreaccionfebriles.SelectedValue == "1")
            {
                Rnegativas = "1";
            }
            if (rblreaccionfebriles.SelectedValue == "2")
            {
                Rpositivas = "1";
            }

            string Rotros = txt_sintomas.Text;


            string Lphadiatop = regresabit(cbphadiatop.Checked);
            string Lfx5 = regresabit(cbfx5.Checked);

            string Lotros_estudios = regresabit(cbotrosstudiosexa.Checked);
            string Lotros_estudios1 = txtotrosresultadosexa.Text;
            
            string Linmunotext = this.inmunotext.Text;


            consulta = " INSERT INTO Resultados_ExamenesLaboratorios " +
                        " (Expediente " +
                        " ,Bhemoglobina " +
                        " ,Bhemoglobina1 " +
                        " ,Bleucositos " +
                        " ,Bleucositos1 " +
                        " ,Beoscinofilos " +
                        " ,Beoscinofilos1 " +
                        " ,Bneutros " +
                        " ,Bneutros1 " +
                        " ,Botras_alteraciones " +
                        " ,Botras_alteraciones1 " +
                        " ,Cno_tiene " +
                        " ,Cascaris " +
                        " ,Ctricocefalos " +
                        " ,Camibas " +
                        " ,Cguiardia " +
                        " ,Cuncinaria " +
                        " ,Cotros " +
                        " ,Cotros1 " +
                        " ,Enormal " +
                        " ,Einfeccion " +
                        " ,Eeritrocituria " +
                        " ,Ealbuminaria " +
                        " ,Eotro " +
                        " ,Eotro1 " +
                        " ,CitologiaNasal " +
                        " ,Lige " +
                        " ,Lige1 " +
                        " ,Liga " +
                        " ,Liga1 " +
                        " ,Ligm " +
                        " ,Ligm1 " +
                        " ,Ligg " +
                        " ,Ligg1 " +
                        " ,Lsubtipos " +
                        " ,Lnotas_igg " +
                        " ,Rnegativas " +
                        " ,Rpositivas " +
                        " ,Rotros " +
                        " ,Lotros_estudios " +
                        " ,Lotros_estudios1 " +
                        " ,FechaCaptura,phadiatop,fx5,inmunotext,edadactual,vitaminad,vitaminad2) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + Bhemoglobina + " " +
                        ",'" + Bhemoglobina1 + "' " +
                        "," + Bleucositos + " " +
                        ",'" + Bleucositos1 + "' " +
                        "," + Beoscinofilos + " " +
                        ",'" + Beoscinofilos1 + "' " +
                        "," + Bneutros + " " +
                        ",'" + Bneutros1 + "' " +
                        "," + Botras_alteraciones + " " +
                        ",'" + Botras_alteraciones1 + "' " +
                        "," + Cno_tiene + " " +
                        "," + Cascaris + " " +
                        "," + Ctricocefalos + " " +
                        "," + Camibas + " " +
                        "," + Cguiardia + " " +
                        "," + Cuncinaria + " " +
                        "," + Cotros + " " +
                        ",'" + Cotros1 + "' " +
                        "," + Enormal + " " +
                        "," + Einfeccion + " " +
                        "," + Eeritrocituria + " " +
                        "," + Ealbuminaria + " " +
                        "," + Eotro + " " +
                        ",'" + Eotro1 + "' " +
                        "," + CitologiaNasal + " " +
                        "," + Lige + " " +
                        ",'" + Lige1 + "' " +
                        "," + Liga + " " +
                        ",'" + Liga1 + "' " +
                        "," + Ligm + " " +
                        ",'" + Ligm1 + "' " +
                        "," + Ligg + " " +
                        ",'" + Ligg1 + "' " +
                        ",'" + Lsubtipos + "' " +
                        ",'" + Lnotas_igg + "' " +
                        "," + Rnegativas + " " +
                        "," + Rpositivas + " " +
                        ",'" + Rotros + "' " +
                        "," + Lotros_estudios + " " +
                        ",'" + Lotros_estudios1 + "' " +
                        ",'" + xfechacaptura.ToString("yyyy/MM/dd") + "' " +
                         "," + Lphadiatop + " " +
                          "," + Lfx5 + " " +
                          ",'" + Linmunotext + "' " +
                         ",'" + edadactual + "'" +
                         "," + vitaminad + " " +
                        ",'" + vitaminad2 + "' " +
                        ") ";
            datos d = new datos();
            d.obtenerdt(consulta);

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //segunda pestaña
    public void guardarResultadoexamenes(string expediente)
    {
        try
        {
            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCapturaGabinete.Text);
            string edadactual = this.txtEdadCapturaGabinete.Text;

            string consulta = "";

            int Lanormal = 0;
            int Laadenoiditis = 0;
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = 1;
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = 1;
                Laobstructiva = regresabit(cbobstructiva.Checked);
                Lano_obstrutiva = regresabit(cbnoobstructiva.Checked);
            }

            string Sno_tiene = regresabit(cbl_senosparan.Items[0].Selected);
            string Scmto_de_cornetes = regresabit(cbl_senosparan.Items[1].Selected);
            string Ssenos_velados = regresabit(cbl_senosparan.Items[2].Selected);
            string Squiste = regresabit(cbl_senosparan.Items[3].Selected);
            string Spolipos = regresabit(cbl_senosparan.Items[4].Selected);
            string Sdesviacion_septal = regresabit(cbl_senosparan.Items[5].Selected);
            string Sotros = regresabit(cbl_senosparan.Items[6].Selected);
            string Sotros1 = txt_otrossenospara.Text;

            string Tnormal = regresabit(cbl_torax.Items[0].Selected);
            string Tsobredistencion = regresabit(cbl_torax.Items[1].Selected);
            string Tbronquitis = regresabit(cbl_torax.Items[2].Selected);
            string Tneumonia = regresabit(cbl_torax.Items[3].Selected);
            string Tcuerpo_extraño = regresabit(cbl_torax.Items[4].Selected);
            string Tderrame = regresabit(cbl_torax.Items[5].Selected);
            string Tatelectasia = regresabit(cbl_torax.Items[6].Selected);
            string Tcardiomegalia = regresabit(cbl_torax.Items[7].Selected);
            string Tpulmonar = regresabit(cbl_torax.Items[8].Selected);

            string Gotros_estudios = regresabit(cbgabineteotros.Checked);
            string Gotros_estudios1 = txtgabineteotros.Text;

            consulta = " INSERT INTO Resultados_Examenes " +
                        " (Expediente " +
                        " ,Lanormal " +
                        " ,Laadenoiditis " +
                        " ,Laobstructiva " +
                        " ,Lano_obstrutiva " +
                        " ,Sno_tiene " +
                        " ,Scmto_de_cornetes " +
                        " ,Ssenos_velados " +
                        " ,Squiste " +
                        " ,Spolipos " +
                        " ,Sdesviacion_septal " +
                        " ,Sotros " +
                        " ,Sotros1 " +
                        " ,Tnormal " +
                        " ,Tsobredistencion " +
                        " ,Tbronquitis " +
                        " ,Tneumonia " +
                        " ,Tcuerpo_extraño " +
                        " ,Tderrame " +
                        " ,Tatelectasia " +
                        " ,Tcardiomegalia " +
                        " ,Tpulmonar " +
                        " ,Gotros_estudios " +
                        " ,Gotros_estudios1 " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + Lanormal + " " +
                        "," + Laadenoiditis + " " +
                        "," + Laobstructiva + " " +
                        "," + Lano_obstrutiva + " " +
                        "," + Sno_tiene + " " +
                        "," + Scmto_de_cornetes + " " +
                        "," + Ssenos_velados + " " +
                        "," + Squiste + " " +
                        "," + Spolipos + " " +
                        "," + Sdesviacion_septal + " " +
                        "," + Sotros + " " +
                        ",'" + Sotros1 + "' " +
                        "," + Tnormal + " " +
                        "," + Tsobredistencion + " " +
                        "," + Tbronquitis + " " +
                        "," + Tneumonia + " " +
                        "," + Tcuerpo_extraño + " " +
                        "," + Tderrame + " " +
                        "," + Tatelectasia + " " +
                        "," + Tcardiomegalia + " " +
                        "," + Tpulmonar + " " +
                        "," + Gotros_estudios + " " +
                        ",'" + Gotros_estudios1 + "' " +
                        ",'" + xfechacaptura.ToString("yyyy-MM-dd") + "'" +
                        ",'" + edadactual + "') ";

            datos d = new datos();
            d.obtenerdt(consulta);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    public void guardarResultadoexamenesOLD(string expediente)
    {
        try
        {

            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCapturaGabinete.Text);
            string edadactual = this.txtEdadCapturaGabinete.Text;

            string consulta = "";
          

            int Lanormal = 0;
            int Laadenoiditis = 0;
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = 1;
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = 1;
                Laobstructiva = regresabit(cbobstructiva.Checked);
                Lano_obstrutiva = regresabit(cbnoobstructiva.Checked);
            }

            string Sno_tiene = regresabit(cbl_senosparan.Items[0].Selected);
            string Scmto_de_cornetes = regresabit(cbl_senosparan.Items[1].Selected);
            string Ssenos_velados = regresabit(cbl_senosparan.Items[2].Selected);
            string Squiste = regresabit(cbl_senosparan.Items[3].Selected);
            string Spolipos = regresabit(cbl_senosparan.Items[4].Selected);
            string Sdesviacion_septal = regresabit(cbl_senosparan.Items[5].Selected);
            string Sotros = regresabit(cbl_senosparan.Items[6].Selected);
            string Sotros1 = txt_otrossenospara.Text;

            string Tnormal = regresabit(cbl_torax.Items[0].Selected);
            string Tsobredistencion = regresabit(cbl_torax.Items[1].Selected);
            string Tbronquitis = regresabit(cbl_torax.Items[2].Selected);
            string Tneumonia = regresabit(cbl_torax.Items[3].Selected);
            string Tcuerpo_extraño = regresabit(cbl_torax.Items[4].Selected);
            string Tderrame = regresabit(cbl_torax.Items[5].Selected);
            string Tatelectasia = regresabit(cbl_torax.Items[6].Selected);
            string Tcardiomegalia = regresabit(cbl_torax.Items[7].Selected);
            string Tpulmonar = regresabit(cbl_torax.Items[8].Selected);

            string Gotros_estudios = regresabit(cbgabineteotros.Checked);
            string Gotros_estudios1 = txtgabineteotros.Text;

           


            consulta = " INSERT INTO Resultados_Examenes " +
                        " (Expediente " +
                      
                        " ,Lanormal " +
                        " ,Laadenoiditis " +
                        " ,Laobstructiva " +
                        " ,Lano_obstrutiva " +
                        " ,Sno_tiene " +
                        " ,Scmto_de_cornetes " +
                        " ,Ssenos_velados " +
                        " ,Squiste " +
                        " ,Spolipos " +
                        " ,Sdesviacion_septal " +
                        " ,Sotros " +
                        " ,Sotros1 " +
                        " ,Tnormal " +
                        " ,Tsobredistencion " +
                        " ,Tbronquitis " +
                        " ,Tneumonia " +
                        " ,Tcuerpo_extraño " +
                        " ,Tderrame " +
                        " ,Tatelectasia " +
                        " ,Tcardiomegalia " +
                        " ,Tpulmonar " +
                        " ,Gotros_estudios " +
                        " ,Gotros_estudios1 " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" +expediente + " " +
                       
                        ","+Lanormal + " " +
                        ","+Laadenoiditis + " " +
                        ","+Laobstructiva + " " +
                        ","+Lano_obstrutiva + " " +
                        ","+Sno_tiene + " " +
                        ","+Scmto_de_cornetes + " " +
                        ","+Ssenos_velados + " " +
                        ","+Squiste + " " +
                        ","+Spolipos + " " +
                        ","+Sdesviacion_septal + " " +
                        ","+Sotros + " " +
                        ",'"+Sotros1 + "' " +
                        ","+Tnormal + " " +
                        ","+Tsobredistencion + " " +
                        ","+Tbronquitis + " " +
                        "," +Tneumonia + " " +
                        "," +Tcuerpo_extraño + " " +
                        "," +Tderrame + " " +
                        "," +Tatelectasia + " " +
                        "," +Tcardiomegalia + " " +
                        "," +Tpulmonar + " " +
                        "," +Gotros_estudios + " " +
                        ",'" + Gotros_estudios1 + "' " +
                        ",'" + xfechacaptura.ToString("yyyy/MM/dd") + "'" +
                        ",'" + edadactual + "') ";
            datos d = new datos();
            d.obtenerdt(consulta);
        
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    public void guardarResultadoFuncionPulmonar(string expediente)
    {
        try
        {
            string consulta = "";

            DateTime xfechacaptura = DateTime.Parse(this.txtfecha.Text);
            string edadactual = this.txtEdadCapturaFuncion.Text;
            string feno = "0";

            if (txtfeno.Text != "")
            {
                feno = txtfeno.Text;
            }

            string saturacion_02 = "0"; if (txt_saturaciono2.Text != "0" && txt_saturaciono2.Text != "") { saturacion_02 = txt_saturaciono2.Text; }
            string saturacion_CO = "0"; if (txt_saturacionoCo.Text != "0" && txt_saturacionoCo.Text != "") { saturacion_CO = txt_saturacionoCo.Text; }

            //pre
            //lts
            string P_fvc = "0"; if (txtFVC.Text != "0" && txtFVC.Text != "") { P_fvc = txtFVC.Text; }
            string P_fve1 = "0"; if (txtFVE1.Text != "0" && txtFVE1.Text != "") { P_fve1 = txtFVE1.Text; }
            string P_fv3 = "0"; if (txtFV3.Text != "0" && txtFV3.Text != "") { P_fv3 = txtFV3.Text; }
            string P_fef50 = "0"; if (txtFEF.Text != "0" && txtFEF.Text != "") { P_fef50 = txtFEF.Text; }
            string P_fv1_fvc = "0"; if (txtpreFV1FVC.Text != "0" && txtpreFV1FVC.Text != "") { P_fv1_fvc = txtpreFV1FVC.Text; }

            //%
            string P_fvcp = "0"; if (txtFVCp.Text != "0" && txtFVCp.Text != "") { P_fvcp = txtFVCp.Text; }
            string P_fve1p = "0"; if (txtFVE1p.Text != "0" && txtFVE1p.Text != "") { P_fve1p = txtFVE1p.Text; }
            string P_fv3p = "0"; if (txtFV3p.Text != "0" && txtFV3p.Text != "") { P_fv3p = txtFV3p.Text; }
            string P_fef50p = "0"; if (txtFEFp.Text != "0" && txtFEFp.Text != "") { P_fef50p = txtFEFp.Text; }
            string P_fv1_fvcp = "0";

            //pos
            //lts 
            string Po_fvc = "0"; if (txtposFVC.Text != "0" && txtposFVC.Text != "") { Po_fvc = txtposFVC.Text; }
            string Po_fve1 = "0"; if (txtposFVE1.Text != "0" && txtposFVE1.Text != "") { Po_fve1 = txtposFVE1.Text; }
            string Po_fv3 = "0"; if (txtposFV3.Text != "0" && txtposFV3.Text != "") { Po_fv3 = txtposFV3.Text; }
            string Po_fef50 = "0"; if (txtposFEF.Text != "0" && txtposFEF.Text != "") { Po_fef50 = txtposFEF.Text; }
            string Po_fv1_fvc = "0"; if (txtposFV1FVC.Text != "0" && txtposFV1FVC.Text != "") { Po_fv1_fvc = txtposFV1FVC.Text; }

            //%
            string Po_fvcp = "0"; if (txtposFVCp.Text != "0" && txtposFVCp.Text != "") { Po_fvcp = txtposFVCp.Text; }
            string Po_fve1p = "0"; if (txtposFVE1p.Text != "0" && txtposFVE1p.Text != "") { Po_fve1p = txtposFVE1p.Text; }
            string Po_fv3p = "0"; if (txtposFV3p.Text != "0" && txtposFV3p.Text != "") { Po_fv3p = txtposFV3p.Text; }
            string Po_fef50p = "0"; if (txtposFEFp.Text != "0" && txtposFEFp.Text != "") { Po_fef50p = txtposFEFp.Text; }
            string Po_fv1_fvcp = "0";

            string ResulNormalAnormal = "1"; if (this.RBResultado.SelectedValue != "1") { ResulNormalAnormal = this.RBResultado.SelectedValue; }
            int ResulObstruccion = 0;
            if (this.chkobstruccion.Checked == true)
            {
                ResulObstruccion = 1;
            }
            else
            {
                ResulObstruccion = 0;
            }

            int ResulRestriccion = 0;
            if (this.chkRestriccion.Checked == true)
            {
                ResulRestriccion = 1;
            }
            else
            {
                ResulRestriccion = 0;
            }

            consulta = " INSERT INTO ResultadosPruebasFuncionPulmonar " +
                        " (Expediente " +
                        " ,saturacion_02 " +
                        " ,saturacion_CO " +
                        " ,P_fvc " +
                        " ,P_fve1 " +
                        " ,P_fv3 " +
                        " ,P_fef50 " +
                        " ,P_fv1_fvc " +
                        " ,P_fvcporcen " +
                        " ,P_fve1porcen " +
                        " ,P_fv3porcen " +
                        " ,P_fef50porcen " +
                        " ,P_fv1_fvcporcen " +
                        " ,Po_fvc " +
                        " ,Po_fve1 " +
                        " ,Po_fv3 " +
                        " ,Po_fef50 " +
                        " ,Po_fv1_fvc " +
                        " ,Po_fvcporcen " +
                        " ,Po_fve1porcen " +
                        " ,Po_fv3porcen " +
                        " ,Po_fef50porcen " +
                        " ,Po_fv1_fvcporcen " +
                        " ,ResulNormalAnormal " +
                        " ,ResulObstruccion " +
                        " ,ResulRestriccion " +
                        " ,feno " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + saturacion_02 + " " +
                        "," + saturacion_CO + " " +
                        "," + P_fvc + " " +
                        "," + P_fve1 + " " +
                        "," + P_fv3 + " " +
                        "," + P_fef50 + " " +
                        "," + P_fv1_fvc + " " +
                        "," + P_fvcp + " " +
                        "," + P_fve1p + " " +
                        "," + P_fv3p + " " +
                        "," + P_fef50p + " " +
                        "," + P_fv1_fvcp + " " +
                        "," + Po_fvc + " " +
                        "," + Po_fve1 + " " +
                        "," + Po_fv3 + " " +
                        "," + Po_fef50 + " " +
                        "," + Po_fv1_fvc + " " +
                        "," + Po_fvcp + " " +
                        "," + Po_fve1p + " " +
                        "," + Po_fv3p + " " +
                        "," + Po_fef50p + " " +
                        "," + Po_fv1_fvcp + " " +
                        "," + ResulNormalAnormal + " " +
                        "," + ResulObstruccion + " " +
                        "," + ResulRestriccion + " " +
                        "," + feno + " " +
                        ",'" + xfechacaptura.ToString("yyyy-MM-dd") + "' " +
                        ",'" + edadactual + "') ";

            datos d = new datos();
            d.obtenerdt(consulta);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void guardarResultadoFuncionPulmonarOLD(string expediente)
    {
        try
        {
            string consulta = "";


            DateTime xfechacaptura = DateTime.Parse(this.txtfecha.Text);
            string edadactual = this.txtEdadCapturaFuncion.Text;
            string feno = "0";

            if (txtfeno.Text != "")
            {
                feno = txtfeno.Text;
            }

           

            string saturacion_02 = "0"; if (txt_saturaciono2.Text != "0" && txt_saturaciono2.Text != "") { saturacion_02 = txt_saturaciono2.Text; }
            string saturacion_CO = "0"; if (txt_saturacionoCo.Text != "0" && txt_saturacionoCo.Text != "") { saturacion_CO = txt_saturacionoCo.Text; }


            //pre
            //lts
            string P_fvc = "0"; if (txtFVC.Text != "0" && txtFVC.Text != "") { P_fvc = txtFVC.Text; }
            string P_fve1 = "0"; if (txtFVE1.Text != "0" && txtFVE1.Text != "") { P_fve1 = txtFVE1.Text; }
            string P_fv3 = "0"; if (txtFV3.Text != "0" && txtFV3.Text != "") { P_fv3 = txtFV3.Text; }
            string P_fef50 = "0"; if (txtFEF.Text != "0" && txtFEF.Text != "") { P_fef50 = txtFEF.Text; }
            string P_fv1_fvc = "0"; if (txtpreFV1FVC.Text != "0" && txtpreFV1FVC.Text != "") { P_fv1_fvc = txtpreFV1FVC.Text; }

            //%
            string P_fvcp = "0"; if (txtFVCp.Text != "0" && txtFVCp.Text != "") { P_fvcp = txtFVCp.Text; }
            string P_fve1p = "0"; if (txtFVE1p.Text != "0" && txtFVE1p.Text != "") { P_fve1p = txtFVE1p.Text; }
            string P_fv3p = "0"; if (txtFV3p.Text != "0" && txtFV3p.Text != "") { P_fv3p = txtFV3p.Text; }
            string P_fef50p = "0"; if (txtFEFp.Text != "0" && txtFEFp.Text != "") { P_fef50p = txtFEFp.Text; }
            string P_fv1_fvcp = "0";// if (txtpreFV1FVCp.Text != "0" && txtpreFV1FVCp.Text != "") { P_fv1_fvcp = txtpreFV1FVCp.Text; }



            //pos
            //lts 
            string Po_fvc = "0"; if (txtposFVC.Text != "0" && txtposFVC.Text != "") { Po_fvc = txtposFVC.Text; }
            string Po_fve1 = "0"; if (txtposFVE1.Text != "0" && txtposFVE1.Text != "") { Po_fve1 = txtposFVE1.Text; }
            string Po_fv3 = "0"; if (txtposFV3.Text != "0" && txtposFV3.Text != "") { Po_fv3 = txtposFV3.Text; }
            string Po_fef50 = "0"; if (txtposFEF.Text != "0" && txtposFEF.Text != "") { Po_fef50 = txtposFEF.Text; }
            string Po_fv1_fvc = "0"; if (txtposFV1FVC.Text != "0" && txtposFV1FVC.Text != "") { Po_fv1_fvc = txtposFV1FVC.Text; }

            //%
            string Po_fvcp = "0"; if (txtposFVCp.Text != "0" && txtposFVCp.Text != "") { Po_fvcp = txtposFVCp.Text; }
            string Po_fve1p = "0"; if (txtposFVE1p.Text != "0" && txtposFVE1p.Text != "") { Po_fve1p = txtposFVE1p.Text; }
            string Po_fv3p = "0"; if (txtposFV3p.Text != "0" && txtposFV3p.Text != "") { Po_fv3p = txtposFV3p.Text; }
            string Po_fef50p = "0"; if (txtposFEFp.Text != "0" && txtposFEFp.Text != "") { Po_fef50p = txtposFEFp.Text; }
            string Po_fv1_fvcp = "0";// if (txtposFV1FVCp.Text != "0" && txtposFV1FVCp.Text != "") { Po_fv1_fvcp = txtposFV1FVCp.Text; }



            string ResulNormalAnormal = "1"; if (this.RBResultado.SelectedValue != "1") { ResulNormalAnormal = this.RBResultado.SelectedValue; }
            int ResulObstruccion = 0;
            if (this.chkobstruccion.Checked == true)
            {
                ResulObstruccion = 1;
            }
            else
            {
                ResulObstruccion = 0;
            }

            int ResulRestriccion = 0;

            if (this.chkRestriccion.Checked == true)
            {
                ResulRestriccion = 1;
            }
            else
            {
                ResulRestriccion = 0;
            }



            consulta = " INSERT INTO ResultadosPruebasFuncionPulmonar " +
                        " (Expediente " +
                        " ,saturacion_02 " +
                        " ,saturacion_CO " +

                        " ,P_fvc " +
                        " ,P_fve1 " +
                        " ,P_fv3 " +
                        " ,P_fef50 " +
                        " ,P_fv1_fvc " +

                        " ,P_fvcporcen " +
                        " ,P_fve1porcen " +
                        " ,P_fv3porcen " +
                        " ,P_fef50porcen " +
                        " ,P_fv1_fvcporcen " +

                        " ,Po_fvc " +
                        " ,Po_fve1 " +
                        " ,Po_fv3 " +
                        " ,Po_fef50 " +
                        " ,Po_fv1_fvc " +

                        " ,Po_fvcporcen " +
                        " ,Po_fve1porcen " +
                        " ,Po_fv3porcen " +
                        " ,Po_fef50porcen " +
                        " ,Po_fv1_fvcporcen " +

                        " ,ResulNormalAnormal " +
                        " ,ResulObstruccion " +
                        " ,ResulRestriccion " +



                        " ,feno " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +
                       
                        "," + saturacion_02 + " " +
                        "," + saturacion_CO + " " +

                        "," + P_fvc + " " +
                        "," + P_fve1 + " " +
                        "," + P_fv3 + " " +
                        "," + P_fef50 + " " +
                        "," + P_fv1_fvc + " " +

                        "," + P_fvcp + " " +
                        "," + P_fve1p + " " +
                        "," + P_fv3p + " " +
                        "," + P_fef50p + " " +
                        "," + P_fv1_fvcp + " " +

                        "," + Po_fvc + " " +
                        "," + Po_fve1 + " " +
                        "," + Po_fv3 + " " +
                        "," + Po_fef50 + " " +
                        "," + Po_fv1_fvc + " " +

                        "," + Po_fvcp + " " +
                        "," + Po_fve1p + " " +
                        "," + Po_fv3p + " " +
                        "," + Po_fef50p + " " +
                        "," + Po_fv1_fvcp + " " +

                        "," + ResulNormalAnormal + " " +
                        "," + ResulObstruccion + " " +
                        "," + ResulRestriccion + " " +



                        "," + feno + " " +
                        ",'" + xfechacaptura.ToString("yyyy/MM/dd") + "' " +
                        ",'" + edadactual + "') ";
            datos d = new datos();
            d.obtenerdt(consulta);

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }



    public void NuevoResultadoFuncionPulmonar(string expediente)
    {
        // si ya existe el dia entonces manda error
        datos dati = new datos();
        int idFuncionPulmonar = 0;
        idFuncionPulmonar = dati.ObtenerInteger("SELECT COUNT(idFuncionPulmonar) FROM ResultadosPruebasFuncionPulmonar WHERE expediente=" + expediente + " AND Convert(varchar(10),FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

        if (idFuncionPulmonar != 0)
        {
            this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
            return;
        }

        try
        {
            string consulta = "";

            this.txtfecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCapturaFuncion.Text = cli.calcularEdad(this.txtfecha.Text, xfechanacimiento);

            string edadactual = this.txtEdadCapturaFuncion.Text;

            string saturacion_02 = "0";
            string saturacion_CO = "0";

            //pre lts
            string P_fvc = "0";
            string P_fve1 = "0";
            string P_fv3 = "0";
            string P_fef50 = "0";
            string P_fv1_fvc = "0";

            //%
            string P_fvcp = "0";
            string P_fve1p = "0";
            string P_fv3p = "0";
            string P_fef50p = "0";
            string P_fv1_fvcp = "0";

            //pos lts 
            string Po_fvc = "0";
            string Po_fve1 = "0";
            string Po_fv3 = "0";
            string Po_fef50 = "0";
            string Po_fv1_fvc = "0";

            //%
            string Po_fvcp = "0";
            string Po_fve1p = "0";
            string Po_fv3p = "0";
            string Po_fef50p = "0";
            string Po_fv1_fvcp = "0";

            consulta = " INSERT INTO ResultadosPruebasFuncionPulmonar " +
                        " (Expediente " +
                        " ,saturacion_02 " +
                        " ,saturacion_CO " +

                        " ,P_fvc " +
                        " ,P_fve1 " +
                        " ,P_fv3 " +
                        " ,P_fef50 " +
                        " ,P_fv1_fvc " +

                        " ,P_fvcporcen " +
                        " ,P_fve1porcen " +
                        " ,P_fv3porcen " +
                        " ,P_fef50porcen " +
                        " ,P_fv1_fvcporcen " +

                        " ,Po_fvc " +
                        " ,Po_fve1 " +
                        " ,Po_fv3 " +
                        " ,Po_fef50 " +
                        " ,Po_fv1_fvc " +

                        " ,Po_fvcporcen " +
                        " ,Po_fve1porcen " +
                        " ,Po_fv3porcen " +
                        " ,Po_fef50porcen " +
                        " ,Po_fv1_fvcporcen " +

                        " ,ResulNormalAnormal " +
                        " ,ResulObstruccion " +
                        " ,ResulRestriccion " +

                        " ,feno " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +

                        "," + saturacion_02 + " " +
                        "," + saturacion_CO + " " +

                        "," + P_fvc + " " +
                        "," + P_fve1 + " " +
                        "," + P_fv3 + " " +
                        "," + P_fef50 + " " +
                        "," + P_fv1_fvc + " " +

                        "," + P_fvcp + " " +
                        "," + P_fve1p + " " +
                        "," + P_fv3p + " " +
                        "," + P_fef50p + " " +
                        "," + P_fv1_fvcp + " " +

                        "," + Po_fvc + " " +
                        "," + Po_fve1 + " " +
                        "," + Po_fv3 + " " +
                        "," + Po_fef50 + " " +
                        "," + Po_fv1_fvc + " " +

                        "," + Po_fvcp + " " +
                        "," + Po_fve1p + " " +
                        "," + Po_fv3p + " " +
                        "," + Po_fef50p + " " +
                        "," + Po_fv1_fvcp + " " +

                        ", 1  " +
                        ", 0 " +
                        ",0 " +

                        ",0 " +
                        ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "' " +
                        ",'" + edadactual + "') ";

            datos d = new datos();
            d.obtenerdt(consulta);
            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();
            this.txt_saturaciono2.Focus();
            cargarResultadoFuncionPulmonar(expediente);
            this.RBResultado.SelectedValue = "1";
            this.chkobstruccion.Checked = false;
            this.chkRestriccion.Checked = false;
            HabilitaChecks();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void NuevoResultadoLaboratorio(string expediente)
    {
        // si ya existe el dia entonces manda error
        datos dati = new datos();
        int idLaboratorio = 0;
        idLaboratorio = dati.ObtenerInteger("SELECT COUNT(idLaboratorio) FROM Resultados_ExamenesLaboratorios WHERE expediente=" + expediente + " AND Convert(varchar(10),FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

        if (idLaboratorio != 0)
        {
            this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
            return;
        }

        try
        {
            string consulta = "";

            this.txtFechaCaptura.Text = DateTime.Now.ToString("dd/MM/yyyy");

            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCaptura.Text = cli.calcularEdad(this.txtFechaCaptura.Text, xfechanacimiento);

            string edadactual = this.txtEdadCaptura.Text;

            string Bhemoglobina = getStringVacio("");
            string Bhemoglobina1 = "";
            string Bleucositos = getStringVacio("");
            string Bleucositos1 = "";
            string Beoscinofilos = getStringVacio("");
            string Beoscinofilos1 = "";
            string Bneutros = getStringVacio("");
            string Bneutros1 = "";
            string Botras_alteraciones = regresabit(false);
            string Botras_alteraciones1 = "";

            string Cno_tiene = regresabit(false);
            string Cascaris = regresabit(false);
            string Ctricocefalos = regresabit(false);
            string Camibas = regresabit(false);
            string Cguiardia = regresabit(false);
            string Cuncinaria = regresabit(false);
            string Cotros = regresabit(false);
            string Cotros1 = "";

            string Enormal = regresabit(false);
            string Einfeccion = regresabit(false);
            string Eeritrocituria = regresabit(false);
            string Ealbuminaria = regresabit(false);
            string Eotro = regresabit(false);
            string Eotro1 = "";

            string CitologiaNasal = "1";

            string Lige = getStringVacio("");
            string Lige1 = "";
            string Liga = getStringVacio("");
            string Liga1 = "";
            string Ligm = getStringVacio("");
            string Ligm1 = "";
            string Ligg = getStringVacio("");
            string Ligg1 = txtIGG2.Text;
            string Lsubtipos = getStringVacio("");
            string Lnotas_igg = getStringVacio("");

            string Rnegativas = "0";
            string Rpositivas = "0";

            string Rotros = "";
            string Lotros_estudios = regresabit(false);

            string Lphadiatop = regresabit(false);
            string Lfx5 = regresabit(false);

            string Lotros_estudios1 = "";

            consulta = " INSERT INTO Resultados_ExamenesLaboratorios " +
                        " (Expediente " +
                        " ,Bhemoglobina " +
                        " ,Bhemoglobina1 " +
                        " ,Bleucositos " +
                        " ,Bleucositos1 " +
                        " ,Beoscinofilos " +
                        " ,Beoscinofilos1 " +
                        " ,Bneutros " +
                        " ,Bneutros1 " +
                        " ,Botras_alteraciones " +
                        " ,Botras_alteraciones1 " +
                        " ,Cno_tiene " +
                        " ,Cascaris " +
                        " ,Ctricocefalos " +
                        " ,Camibas " +
                        " ,Cguiardia " +
                        " ,Cuncinaria " +
                        " ,Cotros " +
                        " ,Cotros1 " +
                        " ,Enormal " +
                        " ,Einfeccion " +
                        " ,Eeritrocituria " +
                        " ,Ealbuminaria " +
                        " ,Eotro " +
                        " ,Eotro1 " +
                        " ,CitologiaNasal " +
                        " ,Lige " +
                        " ,Lige1 " +
                        " ,Liga " +
                        " ,Liga1 " +
                        " ,Ligm " +
                        " ,Ligm1 " +
                        " ,Ligg " +
                        " ,Ligg1 " +
                        " ,Lsubtipos " +
                        " ,Lnotas_igg " +
                        " ,Rnegativas " +
                        " ,Rpositivas " +
                        " ,Rotros " +
                        " ,Lotros_estudios " +
                        " ,Lotros_estudios1 " +
                        " ,FechaCaptura,phadiatop,fx5,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + Bhemoglobina + " " +
                        ",'" + Bhemoglobina1 + "' " +
                        "," + Bleucositos + " " +
                        ",'" + Bleucositos1 + "' " +
                        "," + Beoscinofilos + " " +
                        ",'" + Beoscinofilos1 + "' " +
                        "," + Bneutros + " " +
                        ",'" + Bneutros1 + "' " +
                        "," + Botras_alteraciones + " " +
                        ",'" + Botras_alteraciones1 + "' " +
                        "," + Cno_tiene + " " +
                        "," + Cascaris + " " +
                        "," + Ctricocefalos + " " +
                        "," + Camibas + " " +
                        "," + Cguiardia + " " +
                        "," + Cuncinaria + " " +
                        "," + Cotros + " " +
                        ",'" + Cotros1 + "' " +
                        "," + Enormal + " " +
                        "," + Einfeccion + " " +
                        "," + Eeritrocituria + " " +
                        "," + Ealbuminaria + " " +
                        "," + Eotro + " " +
                        ",'" + Eotro1 + "' " +
                        "," + CitologiaNasal + " " +
                        "," + Lige + " " +
                        ",'" + Lige1 + "' " +
                        "," + Liga + " " +
                        ",'" + Liga1 + "' " +
                        "," + Ligm + " " +
                        ",'" + Ligm1 + "' " +
                        "," + Ligg + " " +
                        ",'" + Ligg1 + "' " +
                        ",'" + Lsubtipos + "' " +
                        ",'" + Lnotas_igg + "' " +
                        "," + Rnegativas + " " +
                        "," + Rpositivas + " " +
                        ",'" + Rotros + "' " +
                        "," + Lotros_estudios + " " +
                        ",'" + Lotros_estudios1 + "' " +
                        ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "' " +
                        "," + Lphadiatop + " " +
                        "," + Lfx5 + " " +
                        ",'" + edadactual + "') ";

            datos d = new datos();
            d.obtenerdt(consulta);

            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();

            cargarResultadoLaboratorios(expediente);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    public void NuevoResultadoGabinete(string expediente)
    {
        // si ya existe el dia entonces manda error
        datos dati = new datos();
        int idGabinete = 0;
        idGabinete = dati.ObtenerInteger("SELECT COUNT(idGabinete) FROM Resultados_Examenes WHERE expediente=" + expediente + " AND Convert(varchar(10),FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

        if (idGabinete != 0)
        {
            this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
            return;
        }

        try
        {
            string consulta = "";

            this.txtFechaCapturaGabinete.Text = DateTime.Now.ToString("dd/MM/yyyy");

            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCapturaGabinete.Text = cli.calcularEdad(this.txtFechaCapturaGabinete.Text, xfechanacimiento);

            string edadactual = this.txtEdadCapturaGabinete.Text;

            int Lanormal = 0;
            int Laadenoiditis = 0;
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = 1;
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = 1;
                Laobstructiva = regresabit(false);
                Lano_obstrutiva = regresabit(false);
            }

            string Sno_tiene = regresabit(false);
            string Scmto_de_cornetes = regresabit(false);
            string Ssenos_velados = regresabit(false);
            string Squiste = regresabit(false);
            string Spolipos = regresabit(false);
            string Sdesviacion_septal = regresabit(false);
            string Sotros = regresabit(false);
            string Sotros1 = "";

            string Tnormal = regresabit(false);
            string Tsobredistencion = regresabit(false);
            string Tbronquitis = regresabit(false);
            string Tneumonia = regresabit(false);
            string Tcuerpo_extraño = regresabit(false);
            string Tderrame = regresabit(false);
            string Tatelectasia = regresabit(false);
            string Tcardiomegalia = regresabit(false);
            string Tpulmonar = regresabit(false);

            string Gotros_estudios = regresabit(false);
            string Gotros_estudios1 = "";

            consulta = " INSERT INTO Resultados_Examenes " +
                        " (Expediente " +

                        " ,Lanormal " +
                        " ,Laadenoiditis " +
                        " ,Laobstructiva " +
                        " ,Lano_obstrutiva " +
                        " ,Sno_tiene " +
                        " ,Scmto_de_cornetes " +
                        " ,Ssenos_velados " +
                        " ,Squiste " +
                        " ,Spolipos " +
                        " ,Sdesviacion_septal " +
                        " ,Sotros " +
                        " ,Sotros1 " +
                        " ,Tnormal " +
                        " ,Tsobredistencion " +
                        " ,Tbronquitis " +
                        " ,Tneumonia " +
                        " ,Tcuerpo_extraño " +
                        " ,Tderrame " +
                        " ,Tatelectasia " +
                        " ,Tcardiomegalia " +
                        " ,Tpulmonar " +
                        " ,Gotros_estudios " +
                        " ,Gotros_estudios1 " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +

                        "," + Lanormal + " " +
                        "," + Laadenoiditis + " " +
                        "," + Laobstructiva + " " +
                        "," + Lano_obstrutiva + " " +
                        "," + Sno_tiene + " " +
                        "," + Scmto_de_cornetes + " " +
                        "," + Ssenos_velados + " " +
                        "," + Squiste + " " +
                        "," + Spolipos + " " +
                        "," + Sdesviacion_septal + " " +
                        "," + Sotros + " " +
                        ",'" + Sotros1 + "' " +
                        "," + Tnormal + " " +
                        "," + Tsobredistencion + " " +
                        "," + Tbronquitis + " " +
                        "," + Tneumonia + " " +
                        "," + Tcuerpo_extraño + " " +
                        "," + Tderrame + " " +
                        "," + Tatelectasia + " " +
                        "," + Tcardiomegalia + " " +
                        "," + Tpulmonar + " " +
                        "," + Gotros_estudios + " " +
                        ",'" + Gotros_estudios1 + "' " +
                        ",'" + DateTime.Now.ToString("yyyy-MM-dd") + "'" +
                        ",'" + edadactual + "') ";

            datos d = new datos();
            d.obtenerdt(consulta);

            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();

            cargarResultadoexamenes(expediente);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    public void NuevoResultadoFuncionPulmonarOLD(string expediente)
    {

        // si ya existe el dia entonces manda error

           datos dati = new datos();
           int idFuncionPulmonar = 0;
             idFuncionPulmonar = dati.ObtenerInteger("SELECT COUNT(idFuncionPulmonar) FROM ResultadosPruebasFuncionPulmonar WHERE expediente=" + expediente + " AND  Convert(varchar,FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

             if (idFuncionPulmonar != 0)
             {
                 this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
                 return;
             }

        // 




        try
        {
            string consulta = "";


           
           

            this.txtfecha.Text = DateTime.Now.ToString("dd/MM/yyyy");



            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCapturaFuncion.Text = cli.calcularEdad(this.txtfecha.Text, xfechanacimiento);

            string edadactual = this.txtEdadCapturaFuncion.Text;
           
      

            string saturacion_02 = "0";// if (txt_saturaciono2.Text != "0" && txt_saturaciono2.Text != "") { saturacion_02 = txt_saturaciono2.Text; }
            string saturacion_CO = "0"; //if (txt_saturacionoCo.Text != "0" && txt_saturacionoCo.Text != "") { saturacion_CO = txt_saturacionoCo.Text; }


            //pre
            //lts
            string P_fvc = "0";// if (txtFVC.Text != "0" && txtFVC.Text != "") { P_fvc = txtFVC.Text; }
            string P_fve1 = "0";// if (txtFVE1.Text != "0" && txtFVE1.Text != "") { P_fve1 = txtFVE1.Text; }
            string P_fv3 = "0"; //if (txtFV3.Text != "0" && txtFV3.Text != "") { P_fv3 = txtFV3.Text; }
            string P_fef50 = "0";// if (txtFEF.Text != "0" && txtFEF.Text != "") { P_fef50 = txtFEF.Text; }
            string P_fv1_fvc = "0"; //if (txtpreFV1FVC.Text != "0" && txtpreFV1FVC.Text != "") { P_fv1_fvc = txtpreFV1FVC.Text; }

            //%
            string P_fvcp = "0"; //if (txtFVCp.Text != "0" && txtFVCp.Text != "") { P_fvcp = txtFVCp.Text; }
            string P_fve1p = "0";// if (txtFVE1p.Text != "0" && txtFVE1p.Text != "") { P_fve1p = txtFVE1p.Text; }
            string P_fv3p = "0"; //if (txtFV3p.Text != "0" && txtFV3p.Text != "") { P_fv3p = txtFV3p.Text; }
            string P_fef50p = "0";// if (txtFEFp.Text != "0" && txtFEFp.Text != "") { P_fef50p = txtFEFp.Text; }
            string P_fv1_fvcp = "0";// if (txtpreFV1FVCp.Text != "0" && txtpreFV1FVCp.Text != "") { P_fv1_fvcp = txtpreFV1FVCp.Text; }



            //pos
            //lts 
            string Po_fvc = "0";// if (txtposFVC.Text != "0" && txtposFVC.Text != "") { Po_fvc = txtposFVC.Text; }
            string Po_fve1 = "0";// if (txtposFVE1.Text != "0" && txtposFVE1.Text != "") { Po_fve1 = txtposFVE1.Text; }
            string Po_fv3 = "0"; //if (txtposFV3.Text != "0" && txtposFV3.Text != "") { Po_fv3 = txtposFV3.Text; }
            string Po_fef50 = "0";// if (txtposFEF.Text != "0" && txtposFEF.Text != "") { Po_fef50 = txtposFEF.Text; }
            string Po_fv1_fvc = "0"; //if (txtposFV1FVC.Text != "0" && txtposFV1FVC.Text != "") { Po_fv1_fvc = txtposFV1FVC.Text; }

            //%
            string Po_fvcp = "0"; //if (txtposFVCp.Text != "0" && txtposFVCp.Text != "") { Po_fvcp = txtposFVCp.Text; }
            string Po_fve1p = "0";// if (txtposFVE1p.Text != "0" && txtposFVE1p.Text != "") { Po_fve1p = txtposFVE1p.Text; }
            string Po_fv3p = "0";// if (txtposFV3p.Text != "0" && txtposFV3p.Text != "") { Po_fv3p = txtposFV3p.Text; }
            string Po_fef50p = "0"; //if (txtposFEFp.Text != "0" && txtposFEFp.Text != "") { Po_fef50p = txtposFEFp.Text; }
            string Po_fv1_fvcp = "0";// if (txtposFV1FVCp.Text != "0" && txtposFV1FVCp.Text != "") { Po_fv1_fvcp = txtposFV1FVCp.Text; }



       

     
    


            consulta = " INSERT INTO ResultadosPruebasFuncionPulmonar " +
                        " (Expediente " +
                        " ,saturacion_02 " +
                        " ,saturacion_CO " +

                        " ,P_fvc " +
                        " ,P_fve1 " +
                        " ,P_fv3 " +
                        " ,P_fef50 " +
                        " ,P_fv1_fvc " +

                        " ,P_fvcporcen " +
                        " ,P_fve1porcen " +
                        " ,P_fv3porcen " +
                        " ,P_fef50porcen " +
                        " ,P_fv1_fvcporcen " +

                        " ,Po_fvc " +
                        " ,Po_fve1 " +
                        " ,Po_fv3 " +
                        " ,Po_fef50 " +
                        " ,Po_fv1_fvc " +

                        " ,Po_fvcporcen " +
                        " ,Po_fve1porcen " +
                        " ,Po_fv3porcen " +
                        " ,Po_fef50porcen " +
                        " ,Po_fv1_fvcporcen " +

                        " ,ResulNormalAnormal " +
                        " ,ResulObstruccion " +
                        " ,ResulRestriccion " +



                        " ,feno " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +

                        "," + saturacion_02 + " " +
                        "," + saturacion_CO + " " +

                        "," + P_fvc + " " +
                        "," + P_fve1 + " " +
                        "," + P_fv3 + " " +
                        "," + P_fef50 + " " +
                        "," + P_fv1_fvc + " " +

                        "," + P_fvcp + " " +
                        "," + P_fve1p + " " +
                        "," + P_fv3p + " " +
                        "," + P_fef50p + " " +
                        "," + P_fv1_fvcp + " " +

                        "," + Po_fvc + " " +
                        "," + Po_fve1 + " " +
                        "," + Po_fv3 + " " +
                        "," + Po_fef50 + " " +
                        "," + Po_fv1_fvc + " " +

                        "," + Po_fvcp + " " +
                        "," + Po_fve1p + " " +
                        "," + Po_fv3p + " " +
                        "," + Po_fef50p + " " +
                        "," + Po_fv1_fvcp + " " +

                        ", 1  " +
                        ", 0 " +
                        ",0 " +



                        ",0 " +
                        ",'" + DateTime.Now.ToString("yyyy/MM/dd") + "' " +
                        ",'" + edadactual + "') ";
            datos d = new datos();
            d.obtenerdt(consulta);
            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();
           // PonDatosFuncionPulmonar();
            this.txt_saturaciono2.Focus();
            cargarResultadoFuncionPulmonar(expediente);
            this.RBResultado.SelectedValue = "1";
            this.chkobstruccion.Checked = false;
            this.chkRestriccion.Checked = false;
            HabilitaChecks();
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    public void NuevoResultadoLaboratorioOLD(string expediente)
    {

        // si ya existe el dia entonces manda error

        datos dati = new datos();
        int idLaboratorio = 0;
        idLaboratorio = dati.ObtenerInteger("SELECT COUNT(idLaboratorio) FROM Resultados_ExamenesLaboratorios WHERE expediente=" + expediente + " AND  Convert(varchar,FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

        if (idLaboratorio != 0)
        {
            this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
            return;
        }

        // 




        try
        {
            string consulta = "";


            this.txtFechaCaptura.Text = DateTime.Now.ToString("dd/MM/yyyy");



            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCaptura.Text = cli.calcularEdad(this.txtFechaCaptura.Text, xfechanacimiento);

            string edadactual = this.txtEdadCaptura.Text;
           //'''''
         
            string Bhemoglobina = getStringVacio("");
            string Bhemoglobina1 = "";
            string Bleucositos = getStringVacio("");
            string Bleucositos1 = "";
            string Beoscinofilos = getStringVacio("");
            string Beoscinofilos1 = "";
            string Bneutros = getStringVacio("");
            string Bneutros1 ="";
            string Botras_alteraciones = regresabit(false);
            string Botras_alteraciones1 = "";

            string Cno_tiene = regresabit(false);
            string Cascaris = regresabit(false);
            string Ctricocefalos = regresabit(false);
            string Camibas = regresabit(false);
            string Cguiardia = regresabit(false);
            string Cuncinaria = regresabit(false);
            string Cotros = regresabit(false);
            string Cotros1 = "";

            string Enormal = regresabit(false);
            string Einfeccion = regresabit(false);
            string Eeritrocituria = regresabit(false);
            string Ealbuminaria = regresabit(false);
            string Eotro = regresabit(false);
            string Eotro1 = "";

            string CitologiaNasal = "1";

            string Lige = getStringVacio("");
            string Lige1 = "";
            string Liga = getStringVacio("");
            string Liga1 = "";
            string Ligm = getStringVacio("");
            string Ligm1 = "";
            string Ligg = getStringVacio("");
            string Ligg1 = txtIGG2.Text;
            string Lsubtipos = getStringVacio("");
            string Lnotas_igg = getStringVacio("");

            string Rnegativas = "0";
            string Rpositivas = "0";

            string Rotros = "";
            string Lotros_estudios = regresabit(false);
            
            string Lphadiatop = regresabit(false);
            string Lfx5 = regresabit(false);

            string Lotros_estudios1 = "";

        

            consulta = " INSERT INTO Resultados_ExamenesLaboratorios " +
                        " (Expediente " +
                        " ,Bhemoglobina " +
                        " ,Bhemoglobina1 " +
                        " ,Bleucositos " +
                        " ,Bleucositos1 " +
                        " ,Beoscinofilos " +
                        " ,Beoscinofilos1 " +
                        " ,Bneutros " +
                        " ,Bneutros1 " +
                        " ,Botras_alteraciones " +
                        " ,Botras_alteraciones1 " +
                        " ,Cno_tiene " +
                        " ,Cascaris " +
                        " ,Ctricocefalos " +
                        " ,Camibas " +
                        " ,Cguiardia " +
                        " ,Cuncinaria " +
                        " ,Cotros " +
                        " ,Cotros1 " +
                        " ,Enormal " +
                        " ,Einfeccion " +
                        " ,Eeritrocituria " +
                        " ,Ealbuminaria " +
                        " ,Eotro " +
                        " ,Eotro1 " +
                        " ,CitologiaNasal " +
                        " ,Lige " +
                        " ,Lige1 " +
                        " ,Liga " +
                        " ,Liga1 " +
                        " ,Ligm " +
                        " ,Ligm1 " +
                        " ,Ligg " +
                        " ,Ligg1 " +
                        " ,Lsubtipos " +
                        " ,Lnotas_igg " +
                        " ,Rnegativas " +
                        " ,Rpositivas " +
                        " ,Rotros " +
                        " ,Lotros_estudios " +
                        " ,Lotros_estudios1 " +
                        " ,FechaCaptura,phadiatop,fx5,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +
                        "," + Bhemoglobina + " " +
                        ",'" + Bhemoglobina1 + "' " +
                        "," + Bleucositos + " " +
                        ",'" + Bleucositos1 + "' " +
                        "," + Beoscinofilos + " " +
                        ",'" + Beoscinofilos1 + "' " +
                        "," + Bneutros + " " +
                        ",'" + Bneutros1 + "' " +
                        "," + Botras_alteraciones + " " +
                        ",'" + Botras_alteraciones1 + "' " +
                        "," + Cno_tiene + " " +
                        "," + Cascaris + " " +
                        "," + Ctricocefalos + " " +
                        "," + Camibas + " " +
                        "," + Cguiardia + " " +
                        "," + Cuncinaria + " " +
                        "," + Cotros + " " +
                        ",'" + Cotros1 + "' " +
                        "," + Enormal + " " +
                        "," + Einfeccion + " " +
                        "," + Eeritrocituria + " " +
                        "," + Ealbuminaria + " " +
                        "," + Eotro + " " +
                        ",'" + Eotro1 + "' " +
                        "," + CitologiaNasal + " " +
                        "," + Lige + " " +
                        ",'" + Lige1 + "' " +
                        "," + Liga + " " +
                        ",'" + Liga1 + "' " +
                        "," + Ligm + " " +
                        ",'" + Ligm1 + "' " +
                        "," + Ligg + " " +
                        ",'" + Ligg1 + "' " +
                        ",'" + Lsubtipos + "' " +
                        ",'" + Lnotas_igg + "' " +
                        "," + Rnegativas + " " +
                        "," + Rpositivas + " " +
                        ",'" + Rotros + "' " +
                        "," + Lotros_estudios + " " +
                        ",'" + Lotros_estudios1 + "' " +
                        ",'" + DateTime.Now.ToString("yyyy/MM/dd") + "' " +
                         "," + Lphadiatop + " " +
                        "," + Lfx5 + " " +
                        ",'" + edadactual + "') ";
            datos d = new datos();
            d.obtenerdt(consulta);

            //''''
            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();

            cargarResultadoLaboratorios(expediente);

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void NuevoResultadoGabineteOLD(string expediente)
    {

        // si ya existe el dia entonces manda error

        datos dati = new datos();
        int idGabinete = 0;
        idGabinete = dati.ObtenerInteger("SELECT COUNT(idGabinete) FROM Resultados_Examenes WHERE expediente=" + expediente + " AND  Convert(varchar,FechaCaptura,103)='" + DateTime.Now.ToString("dd/MM/yyyy") + "'");

        if (idGabinete != 0)
        {
            this.lb_error.Text = "No puede agregar otro registro porque ya existe un registro en esa fecha, Proceda a actualizar los datos";
            return;
        }

        // 




        try
        {
            string consulta = "";


            this.txtFechaCapturaGabinete.Text = DateTime.Now.ToString("dd/MM/yyyy");



            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
            clinica cli = new clinica();
            this.txtEdadCapturaGabinete.Text = cli.calcularEdad(this.txtFechaCapturaGabinete.Text, xfechanacimiento);

            string edadactual = this.txtEdadCapturaGabinete.Text;
            //'''''
            

            int Lanormal = 0;
            int  Laadenoiditis = 0;
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = 1;
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = 1;
                Laobstructiva = regresabit(false);
                Lano_obstrutiva = regresabit(false);
            }

            string Sno_tiene = regresabit(false);
            string Scmto_de_cornetes = regresabit(false);
            string Ssenos_velados = regresabit(false);
            string Squiste = regresabit(false);
            string Spolipos = regresabit(false);
            string Sdesviacion_septal = regresabit(false);
            string Sotros = regresabit(false);
            string Sotros1 = "";

            string Tnormal = regresabit(false);
            string Tsobredistencion = regresabit(false);
            string Tbronquitis = regresabit(false);
            string Tneumonia = regresabit(false);
            string Tcuerpo_extraño = regresabit(false);
            string Tderrame = regresabit(false);
            string Tatelectasia = regresabit(false);
            string Tcardiomegalia = regresabit(false);
            string Tpulmonar = regresabit(false);

            string Gotros_estudios = regresabit(false);
            string Gotros_estudios1 = "";




            consulta = " INSERT INTO Resultados_Examenes " +
                        " (Expediente " +

                        " ,Lanormal " +
                        " ,Laadenoiditis " +
                        " ,Laobstructiva " +
                        " ,Lano_obstrutiva " +
                        " ,Sno_tiene " +
                        " ,Scmto_de_cornetes " +
                        " ,Ssenos_velados " +
                        " ,Squiste " +
                        " ,Spolipos " +
                        " ,Sdesviacion_septal " +
                        " ,Sotros " +
                        " ,Sotros1 " +
                        " ,Tnormal " +
                        " ,Tsobredistencion " +
                        " ,Tbronquitis " +
                        " ,Tneumonia " +
                        " ,Tcuerpo_extraño " +
                        " ,Tderrame " +
                        " ,Tatelectasia " +
                        " ,Tcardiomegalia " +
                        " ,Tpulmonar " +
                        " ,Gotros_estudios " +
                        " ,Gotros_estudios1 " +
                        " ,FechaCaptura,edadactual) " +
                        " VALUES " +
                        "(" + expediente + " " +

                        "," + Lanormal + " " +
                        "," + Laadenoiditis + " " +
                        "," + Laobstructiva + " " +
                        "," + Lano_obstrutiva + " " +
                        "," + Sno_tiene + " " +
                        "," + Scmto_de_cornetes + " " +
                        "," + Ssenos_velados + " " +
                        "," + Squiste + " " +
                        "," + Spolipos + " " +
                        "," + Sdesviacion_septal + " " +
                        "," + Sotros + " " +
                        ",'" + Sotros1 + "' " +
                        "," + Tnormal + " " +
                        "," + Tsobredistencion + " " +
                        "," + Tbronquitis + " " +
                        "," + Tneumonia + " " +
                        "," + Tcuerpo_extraño + " " +
                        "," + Tderrame + " " +
                        "," + Tatelectasia + " " +
                        "," + Tcardiomegalia + " " +
                        "," + Tpulmonar + " " +
                        "," + Gotros_estudios + " " +
                        ",'" + Gotros_estudios1 + "' " +
                        ",'" + DateTime.Now.ToString("yyyy/MM/dd") + "'" +
                        ",'" + edadactual + "') ";
            //aqui
            datos d = new datos();
            d.obtenerdt(consulta);

            //''''
            this.lstFechas.DataBind();
            this.lstFechasGabinete.DataBind();
            this.lstFechasLaboratorio.DataBind();

            cargarResultadoexamenes(expediente);

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public String getStringVacio(String valor)
    {
        String regresa = valor;
        if (valor == "")
            regresa = "0";
        return regresa;
    }



    //Actualizar Informacion 2da pestaña

    // cambio 14/10/2026 por un error en la concatenacion de la fecha
    // se deja el codigo anterior abajo con el postfijo OLD
    public void actulizarResultadoexamenes(string expediente)
    {
        try
        {
            string Lanormal = "0";
            string Laadenoiditis = "0";
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCapturaGabinete.Text);
            string edadactual = this.txtEdadCapturaGabinete.Text;

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = "1";
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = "1";
                Laobstructiva = regresabit(cbobstructiva.Checked);
                Lano_obstrutiva = regresabit(cbnoobstructiva.Checked);
            }

            string Sno_tiene = regresabit(cbl_senosparan.Items[0].Selected);
            string Scmto_de_cornetes = regresabit(cbl_senosparan.Items[1].Selected);
            string Ssenos_velados = regresabit(cbl_senosparan.Items[2].Selected);
            string Squiste = regresabit(cbl_senosparan.Items[3].Selected);
            string Spolipos = regresabit(cbl_senosparan.Items[4].Selected);
            string Sdesviacion_septal = regresabit(cbl_senosparan.Items[5].Selected);
            string Sotros = regresabit(cbl_senosparan.Items[6].Selected);
            string Sotros1 = txt_otrossenospara.Text.Replace("'", "''"); // Evitar error de comillas

            string Tnormal = regresabit(cbl_torax.Items[0].Selected);
            string Tsobredistencion = regresabit(cbl_torax.Items[1].Selected);
            string Tbronquitis = regresabit(cbl_torax.Items[2].Selected);
            string Tneumonia = regresabit(cbl_torax.Items[3].Selected);
            string Tcuerpo_extraño = regresabit(cbl_torax.Items[4].Selected);
            string Tderrame = regresabit(cbl_torax.Items[5].Selected);
            string Tatelectasia = regresabit(cbl_torax.Items[6].Selected);
            string Tcardiomegalia = regresabit(cbl_torax.Items[7].Selected);
            string Tpulmonar = regresabit(cbl_torax.Items[8].Selected);

            string Gotros_estudios = regresabit(cbgabineteotros.Checked);
            string Gotros_estudios1 = txtgabineteotros.Text.Replace("'", "''");

            string consulta = "UPDATE Resultados_Examenes SET " +
                              "  Lanormal =" + Lanormal + " " +
                              " ,Laadenoiditis =" + Laadenoiditis + " " +
                              " ,Laobstructiva =" + Laobstructiva + " " +
                              " ,Lano_obstrutiva =" + Lano_obstrutiva + " " +
                              " ,Sno_tiene =" + Sno_tiene + " " +
                              " ,Scmto_de_cornetes =" + Scmto_de_cornetes + " " +
                              " ,Ssenos_velados =" + Ssenos_velados + " " +
                              " ,Squiste =" + Squiste + " " +
                              " ,Spolipos =" + Spolipos + " " +
                              " ,Sdesviacion_septal =" + Sdesviacion_septal + " " +
                              " ,Sotros =" + Sotros + " " +
                              " ,Sotros1 ='" + Sotros1 + "' " +
                              " ,Tnormal =" + Tnormal + " " +
                              " ,Tsobredistencion =" + Tsobredistencion + " " +
                              " ,Tbronquitis =" + Tbronquitis + " " +
                              " ,Tneumonia =" + Tneumonia + " " +
                              " ,Tcuerpo_extraño =" + Tcuerpo_extraño + " " +
                              " ,Tderrame =" + Tderrame + " " +
                              " ,Tatelectasia =" + Tatelectasia + " " +
                              " ,Tcardiomegalia =" + Tcardiomegalia + " " +
                              " ,Tpulmonar =" + Tpulmonar + " " +
                              " ,Gotros_estudios =" + Gotros_estudios + " " +
                              " ,Gotros_estudios1 ='" + Gotros_estudios1 + "' " +
                              " ,FechaCaptura ='" + xfechacaptura.ToString("yyyy-MM-dd") + "' " +
                              " ,edadactual ='" + edadactual + "' " +
                              " WHERE Expediente = " + expediente +
                              " AND CONVERT(varchar(10), FechaCaptura, 103) = '" + xfechacaptura.ToString("dd/MM/yyyy") + "'";

            datos d = new datos();
            d.obtenerdt(consulta);
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    public void actulizarResultadoexamenesOLD(string expediente)
    {
        try
        {
            string consulta = "";
         

            string Lanormal = "0";
            string Laadenoiditis = "0";
            string Laobstructiva = "0";
            string Lano_obstrutiva = "0";

            DateTime xfechacaptura = DateTime.Parse(this.txtFechaCapturaGabinete.Text);
            string edadactual = this.txtEdadCapturaGabinete.Text;

            if (rbllateralcuello.SelectedValue == "1")
            {
                Lanormal = "1";
            }
            if (rbllateralcuello.SelectedValue == "2")
            {
                Laadenoiditis = "1";
                Laobstructiva = regresabit(cbobstructiva.Checked);
                Lano_obstrutiva = regresabit(cbnoobstructiva.Checked);
            }

            string Sno_tiene = regresabit(cbl_senosparan.Items[0].Selected);
            string Scmto_de_cornetes = regresabit(cbl_senosparan.Items[1].Selected);
            string Ssenos_velados = regresabit(cbl_senosparan.Items[2].Selected);
            string Squiste = regresabit(cbl_senosparan.Items[3].Selected);
            string Spolipos = regresabit(cbl_senosparan.Items[4].Selected);
            string Sdesviacion_septal = regresabit(cbl_senosparan.Items[5].Selected);
            string Sotros = regresabit(cbl_senosparan.Items[6].Selected);
            string Sotros1 = txt_otrossenospara.Text;

            string Tnormal = regresabit(cbl_torax.Items[0].Selected);
            string Tsobredistencion = regresabit(cbl_torax.Items[1].Selected);
            string Tbronquitis = regresabit(cbl_torax.Items[2].Selected);
            string Tneumonia = regresabit(cbl_torax.Items[3].Selected);
            string Tcuerpo_extraño = regresabit(cbl_torax.Items[4].Selected);
            string Tderrame = regresabit(cbl_torax.Items[5].Selected);
            string Tatelectasia = regresabit(cbl_torax.Items[6].Selected);
            string Tcardiomegalia = regresabit(cbl_torax.Items[7].Selected);
            string Tpulmonar = regresabit(cbl_torax.Items[8].Selected);

            string Gotros_estudios = regresabit(cbgabineteotros.Checked);
            string Gotros_estudios1 = txtgabineteotros.Text;

           



            consulta = "UPDATE Resultados_Examenes SET " +
                       
                        "  Lanormal =" + Lanormal + " " +
                        " ,Laadenoiditis =" + Laadenoiditis + " " +
                        " ,Laobstructiva =" + Laobstructiva + " " +
                        " ,Lano_obstrutiva =" + Lano_obstrutiva + " " +
                        " ,Sno_tiene =" + Sno_tiene + " " +
                        " ,Scmto_de_cornetes =" + Scmto_de_cornetes + " " +
                        " ,Ssenos_velados =" + Ssenos_velados + " " +
                        " ,Squiste =" + Squiste + " " +
                        " ,Spolipos =" + Spolipos + " " +
                        " ,Sdesviacion_septal =" + Sdesviacion_septal + " " +
                        " ,Sotros =" + Sotros + " " +
                        " ,Sotros1 ='" + Sotros1 + "' " +
                        " ,Tnormal =" + Tnormal + " " +
                        " ,Tsobredistencion =" + Tsobredistencion + " " +
                        " ,Tbronquitis =" + Tbronquitis + " " +
                        " ,Tneumonia =" + Tneumonia + " " +
                        " ,Tcuerpo_extraño =" + Tcuerpo_extraño + " " +
                        " ,Tderrame =" + Tderrame + " " +
                        " ,Tatelectasia =" + Tatelectasia + " " +
                        " ,Tcardiomegalia =" + Tcardiomegalia + " " +
                        " ,Tpulmonar =" + Tpulmonar + " " +
                        " ,Gotros_estudios =" + Gotros_estudios + " " +
                        " ,Gotros_estudios1 ='" + Gotros_estudios1 + "' " +
                      
                        " ,FechaCaptura ='" + xfechacaptura.ToString("yyyy/MM/dd") + "'" +
                        " ,edadactual ='" + edadactual + "' " +
                        " Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + xfechacaptura + "'";
            datos d = new datos();
            d.obtenerdt(consulta);
    
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }
    //Actualizar Informacion 1ra pestaña
   
public void actulizarResultadoLaboratorios(string expediente)
{
    try
    {
        // Parsear la fecha del TextBox para asegurar formato estricto
        DateTime dtFechaCaptura = DateTime.Parse(this.txtFechaCaptura.Text);
        string edadactual = this.txtEdadCaptura.Text;
        
        string consulta = "";
        string Bhemoglobina = getStringVacio(txthemoglobina1.Text);
        string Bhemoglobina1 = txthemoglobina2.Text;
        string Bleucositos = getStringVacio(txtleocusitos1.Text);
        string Bleucositos1 = txtleocusitos2.Text;
        string Beoscinofilos = getStringVacio(txtEoscinofilos1.Text);
        string Beoscinofilos1 = txtEoscinofilos2.Text;
        string Bneutros = getStringVacio(txtNeuros1.Text);
        string Bneutros1 = txtNeuros2.Text;

        string vitaminad = getStringVacio(txtVitaminaD.Text);
        string vitaminad2 = txtVitaminaD2.Text;

        string Botras_alteraciones = regresabit(cbOtrasalteraciones.Checked);
        string Botras_alteraciones1 = txtOtrasalteraciones.Text;

        string Cno_tiene = regresabit(cblCopros.Items[0].Selected);
        string Cascaris = regresabit(cblCopros.Items[1].Selected);
        string Ctricocefalos = regresabit(cblCopros.Items[2].Selected);
        string Camibas = regresabit(cblCopros.Items[3].Selected);
        string Cguiardia = regresabit(cblCopros.Items[4].Selected);
        string Cuncinaria = regresabit(cblCopros.Items[5].Selected);
        string Cotros = regresabit(cblCopros.Items[6].Selected);
        string Cotros1 = txtcomprootro.Text;

        string Enormal = regresabit(cblEGO.Items[0].Selected);
        string Einfeccion = regresabit(cblEGO.Items[1].Selected);
        string Eeritrocituria = regresabit(cblEGO.Items[2].Selected);
        string Ealbuminaria = regresabit(cblEGO.Items[3].Selected);
        string Eotro = regresabit(cblEGO.Items[4].Selected);
        string Eotro1 = cbegotro.Text;

        string CitologiaNasal = ddlCitologianasal.SelectedValue;

        string Lige = getStringVacio(txtIGEserica1.Text);
        string Lige1 = txtIGEserica2.Text;
        string Liga = getStringVacio(txtIGA.Text);
        string Liga1 = txtIGA1.Text;
        string Ligm = getStringVacio(txtIGM1.Text);
        string Ligm1 = txtIGM2.Text;
        string Ligg = getStringVacio(txtIGG1.Text);
        string Ligg1 = txtIGG2.Text;
        string Lsubtipos = getStringVacio(txtSubtipos.Text);
        string Lnotas_igg = getStringVacio(txtNotasIGG.Text);
      
        string Rnegativas = "0";
        string Rpositivas = "0";
        if (rblreaccionfebriles.SelectedValue == "1")
        {
            Rnegativas = "1";
        }
        if (rblreaccionfebriles.SelectedValue == "2")
        {
            Rpositivas = "1";
        }

        string Rotros = txt_sintomas.Text;

        string Lotros_estudios = regresabit(cbotrosstudiosexa.Checked);

        string Lphadiatop = regresabit(cbphadiatop.Checked);
        string Lfx5 = regresabit(cbfx5.Checked);

        string Lotros_estudios1 = txtotrosresultadosexa.Text;

        string Linmunotext = this.inmunotext.Text;

        consulta = "UPDATE Resultados_ExamenesLaboratorios SET " +
                    " Bhemoglobina =" + Bhemoglobina + " " +
                    " ,Bhemoglobina1 ='" + Bhemoglobina1 + "' " +
                    " ,Bleucositos =" + Bleucositos + " " +
                    " ,Bleucositos1 ='" + Bleucositos1 + "' " +
                    " ,Beoscinofilos =" + Beoscinofilos + " " +
                    " ,Beoscinofilos1 ='" + Beoscinofilos1 + "' " +
                    " ,Bneutros =" + Bneutros + " " +
                    " ,Bneutros1 ='" + Bneutros1 + "' " +
                    " ,Botras_alteraciones =" + Botras_alteraciones + " " +
                    " ,Botras_alteraciones1 ='" + Botras_alteraciones1 + "' " +
                    " ,Cno_tiene =" + Cno_tiene + " " +
                    " ,Cascaris =" + Cascaris + " " +
                    " ,Ctricocefalos =" + Ctricocefalos + " " +
                    " ,Camibas =" + Camibas + " " +
                    " ,Cguiardia =" + Cguiardia + " " +
                    " ,Cuncinaria =" + Cuncinaria + " " +
                    " ,Cotros =" + Cotros + " " +
                    " ,Cotros1 ='" + Cotros1 + "' " +
                    " ,Enormal =" + Enormal + " " +
                    " ,Einfeccion =" + Einfeccion + " " +
                    " ,Eeritrocituria =" + Eeritrocituria + " " +
                    " ,Ealbuminaria =" + Ealbuminaria + " " +
                    " ,Eotro =" + Eotro + " " +
                    " ,Eotro1 ='" + Eotro1 + "' " +
                    " ,CitologiaNasal =" + CitologiaNasal + " " +
                    " ,Lige =" + Lige + " " +
                    " ,Lige1 ='" + Lige1 + "' " +
                    " ,Liga =" + Liga + " " +
                    " ,Liga1 ='" + Liga1 + "' " +
                    " ,Ligm =" + Ligm + " " +
                    " ,Ligm1 ='" + Ligm1 + "' " +
                    " ,Ligg =" + Ligg + " " +
                    " ,Ligg1 ='" + Ligg1 + "' " +
                    " ,Lsubtipos ='" + Lsubtipos + "' " +
                    " ,Lnotas_igg ='" + Lnotas_igg + "' " +
                    " ,Rnegativas =" + Rnegativas + " " +
                    " ,Rpositivas =" + Rpositivas + " " +
                    " ,Rotros ='" + Rotros + "' " +
                    " ,Lotros_estudios =" + Lotros_estudios + " " +
                    " ,Lotros_estudios1 ='" + Lotros_estudios1 + "' " +
                    " ,phadiatop =" + Lphadiatop + " " +
                    " ,fx5 =" + Lfx5 + " " +
                    " ,inmunotext ='" + Linmunotext + "' " +
                    " ,vitaminad =" + vitaminad + " " +
                    " ,vitaminad2 ='" + vitaminad2 + "' " +
                    " Where Expediente=" + expediente +
                    " AND Convert(varchar(10),FechaCaptura,103)='" + dtFechaCaptura.ToString("dd/MM/yyyy") + "'";

        datos d = new datos();
        d.obtenerdt(consulta);
    }
    catch (Exception ex)
    {
        lb_error.Text = ex.Message;
    }
}


    public void actulizarResultadoLaboratoriosOLD(string expediente)
    {
        try
        {

            string xfechacaptura = this.txtFechaCaptura.Text.ToString();
            string edadactual = this.txtEdadCaptura.Text;
            
            string consulta = "";
            string Bhemoglobina = getStringVacio(txthemoglobina1.Text);
            string Bhemoglobina1 = txthemoglobina2.Text;
            string Bleucositos = getStringVacio(txtleocusitos1.Text);
            string Bleucositos1 = txtleocusitos2.Text;
            string Beoscinofilos = getStringVacio(txtEoscinofilos1.Text);
            string Beoscinofilos1 = txtEoscinofilos2.Text;
            string Bneutros = getStringVacio(txtNeuros1.Text);
            string Bneutros1 = txtNeuros2.Text;

            string vitaminad = getStringVacio(txtVitaminaD.Text);
            string vitaminad2 = txtVitaminaD2.Text;

            string Botras_alteraciones = regresabit(cbOtrasalteraciones.Checked);
            string Botras_alteraciones1 = txtOtrasalteraciones.Text;

            string Cno_tiene = regresabit(cblCopros.Items[0].Selected);
            string Cascaris = regresabit(cblCopros.Items[1].Selected);
            string Ctricocefalos = regresabit(cblCopros.Items[2].Selected);
            string Camibas = regresabit(cblCopros.Items[3].Selected);
            string Cguiardia = regresabit(cblCopros.Items[4].Selected);
            string Cuncinaria = regresabit(cblCopros.Items[5].Selected);
            string Cotros = regresabit(cblCopros.Items[6].Selected);
            string Cotros1 = txtcomprootro.Text;

            string Enormal = regresabit(cblEGO.Items[0].Selected);
            string Einfeccion = regresabit(cblEGO.Items[1].Selected);
            string Eeritrocituria = regresabit(cblEGO.Items[2].Selected);
            string Ealbuminaria = regresabit(cblEGO.Items[3].Selected);
            string Eotro = regresabit(cblEGO.Items[4].Selected);
            string Eotro1 = cbegotro.Text;

            string CitologiaNasal = ddlCitologianasal.SelectedValue;

            string Lige = getStringVacio(txtIGEserica1.Text);
            string Lige1 = txtIGEserica2.Text;
            string Liga = getStringVacio(txtIGA.Text);
            string Liga1 = txtIGA1.Text;
            string Ligm = getStringVacio(txtIGM1.Text);
            string Ligm1 = txtIGM2.Text;
            string Ligg = getStringVacio(txtIGG1.Text);
            string Ligg1 = txtIGG2.Text;
            string Lsubtipos = getStringVacio(txtSubtipos.Text);
            string Lnotas_igg = getStringVacio(txtNotasIGG.Text);
          
            string Rnegativas = "0";
            string Rpositivas = "0";
            if (rblreaccionfebriles.SelectedValue == "1")
            {
                Rnegativas = "1";
            }
            if (rblreaccionfebriles.SelectedValue == "2")
            {
                Rpositivas = "1";
            }

            string Rotros = txt_sintomas.Text;

            string Lotros_estudios = regresabit(cbotrosstudiosexa.Checked);

            string Lphadiatop = regresabit(cbphadiatop.Checked);
            string Lfx5 = regresabit(cbfx5.Checked);


            string Lotros_estudios1 = txtotrosresultadosexa.Text;

            string Linmunotext = this.inmunotext.Text;



            consulta = "UPDATE Resultados_ExamenesLaboratorios SET " +
                        " Bhemoglobina =" + Bhemoglobina + " " +
                        " ,Bhemoglobina1 ='" + Bhemoglobina1 + "' " +
                        " ,Bleucositos =" + Bleucositos + " " +
                        " ,Bleucositos1 ='" + Bleucositos1 + "' " +
                        " ,Beoscinofilos =" + Beoscinofilos + " " +
                        " ,Beoscinofilos1 ='" + Beoscinofilos1 + "' " +
                        " ,Bneutros =" + Bneutros + " " +
                        " ,Bneutros1 ='" + Bneutros1 + "' " +
                        " ,Botras_alteraciones =" + Botras_alteraciones + " " +
                        " ,Botras_alteraciones1 ='" + Botras_alteraciones1 + "' " +
                        " ,Cno_tiene =" + Cno_tiene + " " +
                        " ,Cascaris =" + Cascaris + " " +
                        " ,Ctricocefalos =" + Ctricocefalos + " " +
                        " ,Camibas =" + Camibas + " " +
                        " ,Cguiardia =" + Cguiardia + " " +
                        " ,Cuncinaria =" + Cuncinaria + " " +
                        " ,Cotros =" + Cotros + " " +
                        " ,Cotros1 ='" + Cotros1 + "' " +
                        " ,Enormal =" + Enormal + " " +
                        " ,Einfeccion =" + Einfeccion + " " +
                        " ,Eeritrocituria =" + Eeritrocituria + " " +
                        " ,Ealbuminaria =" + Ealbuminaria + " " +
                        " ,Eotro =" + Eotro + " " +
                        " ,Eotro1 ='" + Eotro1 + "' " +
                        " ,CitologiaNasal =" + CitologiaNasal + " " +
                        " ,Lige =" + Lige + " " +
                        " ,Lige1 ='" + Lige1 + "' " +
                        " ,Liga =" + Liga + " " +
                        " ,Liga1 ='" + Liga1 + "' " +
                        " ,Ligm =" + Ligm + " " +
                        " ,Ligm1 ='" + Ligm1 + "' " +
                        " ,Ligg =" + Ligg + " " +
                        " ,Ligg1 ='" + Ligg1 + "' " +
                        " ,Lsubtipos ='" + Lsubtipos + "' " +
                        " ,Lnotas_igg ='" + Lnotas_igg + "' " +
                        " ,Rnegativas =" + Rnegativas + " " +
                        " ,Rpositivas =" + Rpositivas + " " +
                        " ,Rotros ='" + Rotros + "' " +
                        " ,Lotros_estudios =" + Lotros_estudios + " " +
                        " ,Lotros_estudios1 ='" + Lotros_estudios1 + "' " +
                        " ,phadiatop =" + Lphadiatop + " " +
                        " ,fx5 =" + Lfx5 + " " +
                        " ,inmunotext ='" + Linmunotext + "' " +
                        " ,vitaminad =" + vitaminad + " " +
                        " ,vitaminad2 ='" + vitaminad2 + "' " +
                        " Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + xfechacaptura + "'";
            datos d = new datos();
            d.obtenerdt(consulta);

        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    // tercer pestaña
    public void actulizarResultadoFuncionPulmonar(string expediente)
{
    try
    {
        string consulta = "";

        // Parseo seguro de la fecha del TextBox
        DateTime dtFechaCaptura = DateTime.Parse(this.txtfecha.Text);
        string edadactual = this.txtEdadCapturaFuncion.Text;

        string feno = "0";
        if (txtfeno.Text != "")
        {
            feno = txtfeno.Text;
        }

        string saturacion_02 = "0"; if (txt_saturaciono2.Text != "0" && txt_saturaciono2.Text != "") { saturacion_02 = txt_saturaciono2.Text; }
        string saturacion_CO = "0"; if (txt_saturacionoCo.Text != "0" && txt_saturacionoCo.Text != "") { saturacion_CO = txt_saturacionoCo.Text; }

        //pre lts
        string P_fvc = "0"; if (txtFVC.Text != "0" && txtFVC.Text != "") { P_fvc = txtFVC.Text; }
        string P_fve1 = "0"; if (txtFVE1.Text != "0" && txtFVE1.Text != "") { P_fve1 = txtFVE1.Text; }
        string P_fv3 = "0"; if (txtFV3.Text != "0" && txtFV3.Text != "") { P_fv3 = txtFV3.Text; }
        string P_fef50 = "0"; if (txtFEF.Text != "0" && txtFEF.Text != "") { P_fef50 = txtFEF.Text; }
        string P_fv1_fvc = "0"; if (txtpreFV1FVC.Text != "0" && txtpreFV1FVC.Text != "") { P_fv1_fvc = txtpreFV1FVC.Text; }

        //pre %
        string P_fvcp = "0"; if (txtFVCp.Text != "0" && txtFVCp.Text != "") { P_fvcp = txtFVCp.Text; }
        string P_fve1p = "0"; if (txtFVE1p.Text != "0" && txtFVE1p.Text != "") { P_fve1p = txtFVE1p.Text; }
        string P_fv3p = "0"; if (txtFV3p.Text != "0" && txtFV3p.Text != "") { P_fv3p = txtFV3p.Text; }
        string P_fef50p = "0"; if (txtFEFp.Text != "0" && txtFEFp.Text != "") { P_fef50p = txtFEFp.Text; }
        string P_fv1_fvcp = "0";

        //pro lts
        string Po_fvc = "0"; if (txtposFVC.Text != "0" && txtposFVC.Text != "") { Po_fvc = txtposFVC.Text; }
        string Po_fve1 = "0"; if (txtposFVE1.Text != "0" && txtposFVE1.Text != "") { Po_fve1 = txtposFVE1.Text; }
        string Po_fv3 = "0"; if (txtposFV3.Text != "0" && txtposFV3.Text != "") { Po_fv3 = txtposFV3.Text; }
        string Po_fef50 = "0"; if (txtposFEF.Text != "0" && txtposFEF.Text != "") { Po_fef50 = txtposFEF.Text; }
        string Po_fv1_fvc = "0"; if (txtposFV1FVC.Text != "0" && txtposFV1FVC.Text != "") { Po_fv1_fvc = txtposFV1FVC.Text; }

        //pro %
        string Po_fvcp = "0"; if (txtposFVCp.Text != "0" && txtposFVCp.Text != "") { Po_fvcp = txtposFVCp.Text; }
        string Po_fve1p = "0"; if (txtposFVE1p.Text != "0" && txtposFVE1p.Text != "") { Po_fve1p = txtposFVE1p.Text; }
        string Po_fv3p = "0"; if (txtposFV3p.Text != "0" && txtposFV3p.Text != "") { Po_fv3p = txtposFV3p.Text; }
        string Po_fef50p = "0"; if (txtposFEFp.Text != "0" && txtposFEFp.Text != "") { Po_fef50p = txtposFEFp.Text; }
        string Po_fv1_fvcp = "0";

        string ResulNormalAnormal = "1"; if (this.RBResultado.SelectedValue != "1") { ResulNormalAnormal = this.RBResultado.SelectedValue; }
        
        int ResulObstruccion = 0;
        if (this.chkobstruccion.Checked == true)
        {
            ResulObstruccion = 1;
        }
        else
        {
            ResulObstruccion = 0;
        }

        int ResulRestriccion = 0;
        if (this.chkRestriccion.Checked == true)
        {
            ResulRestriccion = 1;
        }
        else
        {
            ResulRestriccion = 0;
        }

        consulta = "UPDATE ResultadosPruebasFuncionPulmonar SET " +
                    " saturacion_02 =" + saturacion_02 + " " +
                    " ,saturacion_CO =" + saturacion_CO + " " +
                    " ,P_fvc =" + P_fvc + " " +
                    " ,P_fve1 =" + P_fve1 + " " +
                    " ,P_fv3 =" + P_fv3 + " " +
                    " ,P_fef50 =" + P_fef50 + " " +
                    " ,P_fv1_fvc =" + P_fv1_fvc + " " +
                    " ,P_fvcporcen =" + P_fvcp + " " +
                    " ,P_fve1porcen =" + P_fve1p + " " +
                    " ,P_fv3porcen =" + P_fv3p + " " +
                    " ,P_fef50porcen =" + P_fef50p + " " +
                    " ,P_fv1_fvcporcen =" + P_fv1_fvcp + " " +
                    " ,Po_fvc =" + Po_fvc + " " +
                    " ,Po_fve1 =" + Po_fve1 + " " +
                    " ,Po_fv3 =" + Po_fv3 + " " +
                    " ,Po_fef50 =" + Po_fef50 + " " +
                    " ,Po_fv1_fvc =" + Po_fv1_fvc + " " +
                    " ,Po_fvcporcen =" + Po_fvcp + " " +
                    " ,Po_fve1porcen =" + Po_fve1p + " " +
                    " ,Po_fv3porcen =" + Po_fv3p + " " +
                    " ,Po_fef50porcen =" + Po_fef50p + " " +
                    " ,Po_fv1_fvcporcen =" + Po_fv1_fvcp + " " +
                    " ,ResulNormalAnormal =" + ResulNormalAnormal + " " +
                    ", ResulObstruccion =" + ResulObstruccion + " " +
                    ", ResulRestriccion =" + ResulRestriccion + " " +
                    " ,feno =" + feno + " " +
                    " Where Expediente=" + expediente +
                    " AND Convert(varchar(10),FechaCaptura,103)='" + dtFechaCaptura.ToString("dd/MM/yyyy") + "'";

        datos d = new datos();
        d.obtenerdt(consulta);
    }
    catch (Exception ex)
    {
        lb_error.Text = ex.Message;
    }
}

    public void actulizarResultadoFuncionPulmonarOLD(string expediente)
    {
        try
        {
            string consulta = "";
                     

           
        
            string xfechacaptura = this.txtfecha.Text.ToString();
            string edadactual = this.txtEdadCapturaFuncion.Text;
          
        

         

            string feno = "0";

            if (txtfeno.Text != "")
            {
                feno = txtfeno.Text;
            }

    
            string saturacion_02 = "0"; if (txt_saturaciono2.Text != "0" && txt_saturaciono2.Text != "") { saturacion_02 = txt_saturaciono2.Text; }
            string saturacion_CO = "0"; if (txt_saturacionoCo.Text != "0" && txt_saturacionoCo.Text != "") { saturacion_CO = txt_saturacionoCo.Text; }

            //pre lts
            string P_fvc = "0"; if (txtFVC.Text != "0" && txtFVC.Text != "") { P_fvc = txtFVC.Text; }
            string P_fve1 = "0"; if (txtFVE1.Text != "0" && txtFVE1.Text != "") { P_fve1 = txtFVE1.Text; }
            string P_fv3 = "0"; if (txtFV3.Text != "0" && txtFV3.Text != "") { P_fv3 = txtFV3.Text; }
            string P_fef50 = "0"; if (txtFEF.Text != "0" && txtFEF.Text != "") { P_fef50 = txtFEF.Text; }
            string P_fv1_fvc = "0"; if (txtpreFV1FVC.Text != "0" && txtpreFV1FVC.Text != "") { P_fv1_fvc = txtpreFV1FVC.Text; }

            //pre %
            string P_fvcp = "0"; if (txtFVCp.Text != "0" && txtFVCp.Text != "") { P_fvcp = txtFVCp.Text; }
            string P_fve1p = "0"; if (txtFVE1p.Text != "0" && txtFVE1p.Text != "") { P_fve1p = txtFVE1p.Text; }
            string P_fv3p = "0"; if (txtFV3p.Text != "0" && txtFV3p.Text != "") { P_fv3p = txtFV3p.Text; }
            string P_fef50p = "0"; if (txtFEFp.Text != "0" && txtFEFp.Text != "") { P_fef50p = txtFEFp.Text; }
            string P_fv1_fvcp = "0";// if (txtpreFV1FVCp.Text != "0" && txtpreFV1FVCp.Text != "") { P_fv1_fvcp = txtpreFV1FVCp.Text; }

            //pro lts

            string Po_fvc = "0"; if (txtposFVC.Text != "0" && txtposFVC.Text != "") { Po_fvc = txtposFVC.Text; }
            string Po_fve1 = "0"; if (txtposFVE1.Text != "0" && txtposFVE1.Text != "") { Po_fve1 = txtposFVE1.Text; }
            string Po_fv3 = "0"; if (txtposFV3.Text != "0" && txtposFV3.Text != "") { Po_fv3 = txtposFV3.Text; }
            string Po_fef50 = "0"; if (txtposFEF.Text != "0" && txtposFEF.Text != "") { Po_fef50 = txtposFEF.Text; }
            string Po_fv1_fvc = "0"; if (txtposFV1FVC.Text != "0" && txtposFV1FVC.Text != "") { Po_fv1_fvc = txtposFV1FVC.Text; }


            //pro %

            string Po_fvcp = "0"; if (txtposFVCp.Text != "0" && txtposFVCp.Text != "") { Po_fvcp = txtposFVCp.Text; }
            string Po_fve1p = "0"; if (txtposFVE1p.Text != "0" && txtposFVE1p.Text != "") { Po_fve1p = txtposFVE1p.Text; }
            string Po_fv3p = "0"; if (txtposFV3p.Text != "0" && txtposFV3p.Text != "") { Po_fv3p = txtposFV3p.Text; }
            string Po_fef50p = "0"; if (txtposFEFp.Text != "0" && txtposFEFp.Text != "") { Po_fef50p = txtposFEFp.Text; }
            string Po_fv1_fvcp = "0"; //if (txtposFV1FVCp.Text != "0" && txtposFV1FVCp.Text != "") { Po_fv1_fvcp = txtposFV1FVCp.Text; }



            string ResulNormalAnormal = "1"; if (this.RBResultado.SelectedValue != "1") { ResulNormalAnormal = this.RBResultado.SelectedValue; }
            int ResulObstruccion = 0;
            if (this.chkobstruccion.Checked == true)
            {
                ResulObstruccion = 1;
            }
            else
            {
                ResulObstruccion = 0;
            }

            int ResulRestriccion = 0;

            if (this.chkRestriccion.Checked == true)
            {
                ResulRestriccion = 1;
            }
            else
            {
                ResulRestriccion = 0;
            }




            consulta = "UPDATE ResultadosPruebasFuncionPulmonar SET " +
                       
                        " saturacion_02 =" + saturacion_02 + " " +
                        " ,saturacion_CO =" + saturacion_CO + " " +


                        " ,P_fvc =" + P_fvc + " " +
                        " ,P_fve1 =" + P_fve1 + " " +
                        " ,P_fv3 =" + P_fv3 + " " +
                        " ,P_fef50 =" + P_fef50 + " " +
                        " ,P_fv1_fvc =" + P_fv1_fvc + " " +

                        " ,P_fvcporcen =" + P_fvcp + " " +
                        " ,P_fve1porcen =" + P_fve1p + " " +
                        " ,P_fv3porcen =" + P_fv3p + " " +
                        " ,P_fef50porcen =" + P_fef50p + " " +
                        " ,P_fv1_fvcporcen =" + P_fv1_fvcp + " " +

                        " ,Po_fvc =" + Po_fvc + " " +
                        " ,Po_fve1 =" + Po_fve1 + " " +
                        " ,Po_fv3 =" + Po_fv3 + " " +
                        " ,Po_fef50 =" + Po_fef50 + " " +
                        " ,Po_fv1_fvc =" + Po_fv1_fvc + " " +

                        " ,Po_fvcporcen =" + Po_fvcp + " " +
                        " ,Po_fve1porcen =" + Po_fve1p + " " +
                        " ,Po_fv3porcen =" + Po_fv3p + " " +
                        " ,Po_fef50porcen =" + Po_fef50p + " " +
                        " ,Po_fv1_fvcporcen =" + Po_fv1_fvcp + " " +


                          " ,ResulNormalAnormal =" + ResulNormalAnormal + " " +
                          ", ResulObstruccion =" + ResulObstruccion + " " +
                          ", ResulRestriccion =" + ResulRestriccion + " " +



                        " ,feno =" + feno + " " +
                
                        " Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + xfechacaptura + "'";
            datos d = new datos();
            d.obtenerdt(consulta);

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


            //pestaña 1
            if (verificarResultadoLaboratorios(exp,this.txtFechaCaptura.Text))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarResultadoLaboratorios(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarResultadoLaboratorios(exp);
            }
            
            
             //pestaña 2

            if (verificarResultadoexamenes(exp, this.txtFechaCapturaGabinete.Text))
           {
               //llamar Actualizar guardarsintomasprin()
               actulizarResultadoexamenes(exp);
           }
           else
           {
               //llamar insertar actulizarsintomasprin()
               guardarResultadoexamenes(exp);
              
            }


            if (verificarResultadoFuncionPulmonar(exp,this.txtfecha.Text))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarResultadoFuncionPulmonar(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarResultadoFuncionPulmonar(exp);

            }
            this.lstFechas.DataBind();
            this.lstFechasLaboratorio.DataBind();
            this.lstFechasGabinete.DataBind();

        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();


            if (verificarResultadoLaboratorios(exp,this.txtFechaCaptura.Text))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarResultadoLaboratorios(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarResultadoLaboratorios(exp);
            }



            //Llamar metodo de guardar o Actualizar
            if (verificarResultadoexamenes(exp,this.txtFechaCapturaGabinete.Text))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarResultadoexamenes(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarResultadoexamenes(exp);
            }


            if (verificarResultadoFuncionPulmonar(exp, this.txtfecha.Text))
            {
                //llamar Actualizar guardarsintomasprin()
                actulizarResultadoFuncionPulmonar(exp);
            }
            else
            {
                //llamar insertar actulizarsintomasprin()
                guardarResultadoFuncionPulmonar(exp);

            }

        }
    }

    public Boolean verificarResultadoexamenes(string exp,string xfecha)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "SELECT Expediente FROM Resultados_Examenes where Expediente=" + exp + " and  Convert(varchar,FechaCaptura,103)='" + xfecha + "'";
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
            lb_error.Text = ex.Message + "--" ;
        }
        return expGuardado;
    }

    public Boolean verificarResultadoLaboratorios(string exp, string xfecha)
    {
   
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "SELECT Expediente FROM Resultados_ExamenesLaboratorios where Expediente=" + exp + " and  Convert(varchar,FechaCaptura,103)='" + xfecha + "'";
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
            lb_error.Text = ex.Message + "--";
        }
        return expGuardado;
    }


    public Boolean verificarResultadoFuncionPulmonar(string exp, string xfecha)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "SELECT Expediente FROM ResultadosPruebasFuncionPulmonar where Expediente=" + exp + " and  Convert(varchar,FechaCaptura,103)='" + xfecha + "'";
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
            lb_error.Text = ex.Message + "--";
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

    protected void cblCopros_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblCopros, result);
        if (cblCopros.Items[6].Selected) { txtcomprootro.Focus(); txtcomprootro.Enabled = true; } else { txtcomprootro.Text = ""; txtcomprootro.Enabled = false; }

    }
    protected void cblEGO_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cblEGO, result);
        if (cblEGO.Items[4].Selected) { cbegotro.Focus(); cbegotro.Enabled = true; } else { cbegotro.Text = ""; cbegotro.Enabled = false; }

    }
    protected void cbl_senosparan_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbl_senosparan, result);
        if (cbl_senosparan.Items[6].Selected) { txt_otrossenospara.Focus(); txt_otrossenospara.Enabled = true; } else { txt_otrossenospara.Text = ""; txt_otrossenospara.Enabled = false; }

    }
    protected void cbl_torax_SelectedIndexChanged(object sender, EventArgs e)
    {
        clinica c = new clinica();
        string result = Request.Form["__EVENTTARGET"];
        c.controlcbl(cbl_torax, result); 
    }

    protected void rbllateralcuello_IndexChanged(object sender, EventArgs e)
    {
        if (rbllateralcuello.SelectedIndex == 1)
        {
            cbobstructiva.Enabled = true;
            cbnoobstructiva.Enabled = true;
        }
        else
        {
            cbobstructiva.Checked = false;
            cbnoobstructiva.Checked = false;
            cbobstructiva.Enabled = false;
            cbnoobstructiva.Enabled = false;
        }
    }
    protected void cbOtrasalteraciones_CheckedChanged(object sender, EventArgs e)
    {
        if (cbOtrasalteraciones.Checked)
        {
            txtOtrasalteraciones.Enabled = true;
            txtOtrasalteraciones.Focus();
        }
        else
        {
            txtOtrasalteraciones.Text = "";
            txtOtrasalteraciones.Enabled = false;
            
        }
    }
    protected void rblreaccionfebriles_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblreaccionfebriles.SelectedIndex == 0)
        {
            txt_sintomas.Enabled = false;
            txt_sintomas.Text = "";
        }
        else
        {
            txt_sintomas.Enabled = true;            
            txt_sintomas.Focus();
        }

    }
    protected void cbotrosstudiosexa_CheckedChanged(object sender, EventArgs e)
    {
        if (cbotrosstudiosexa.Checked)
        {
            txtotrosresultadosexa.Enabled = true;
            txtotrosresultadosexa.Focus();
        }
        else
        {
            txtotrosresultadosexa.Text = "";
            txtotrosresultadosexa.Enabled = false;

        }
    }
    protected void cbgabineteotros_CheckedChanged(object sender, EventArgs e)
    {
        if (cbgabineteotros.Checked)
        {
            txtgabineteotros.Enabled = true;
            txtgabineteotros.Focus();
        }
        else
        {
            txtgabineteotros.Text = "";
            txtgabineteotros.Enabled = false;

        }
    }

    protected void txtFechaCaptura_TextChanged(object sender, EventArgs e)
    {
        try
        {

       


        string expediente = Request.QueryString["exp"];
        datos dati = new datos();
        string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + expediente + "'");
        clinica cli = new clinica();
        this.txtEdadCaptura.Text = cli.calcularEdad(txtFechaCaptura.Text, xfechanacimiento);
        PonIGE();
        PonIGA();
        PonIGM();
        PonIGG();
        }
        catch (Exception xError)
        {

            this.lb_error.Text =  xError.Message;
        }
           
    }

    protected void PonIGE()
    {
        float valor = ChecaFloat(this.txtIGEserica1.Text);
      
            string sexo = ((TextBox) Master.FindControl("txt_sexoVisor")).Text;
            string edadcompleta = txtEdadCaptura.Text;


            string texto = "---";

            if (valor == 0)
            {
                goto salta;
            }

           // alert(edadcompleta.value);        
            string[] edad = edadcompleta.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
            int a=0;
            
            int m = 0;
           
            
            //Edad mas grande 
              if (edad[0].Length == 2) {
                    a = Convert.ToInt32( edad[0].Substring(0, 1));
                }
                if (edad[0].Length == 3) {
                    a = Convert.ToInt32( edad[0].Substring(0, 2));
                }
                if (edad[1].Length == 2) {
                    m =Convert.ToInt32(  edad[1].Substring(0, 1));
                }
                if (edad[1].Length == 3) {
                    m = Convert.ToInt32( edad[1].Substring(0, 2));
                }

                if (a == 0 && m >= 0)
                {
                    if (m >= 0)
                    {//0 -  1 año

                        if (valor < 1)
                        {
                            texto = "BAJOS";
                        }
                        if (valor >= 1 && valor <= 10)
                        {
                            texto = "NORMAL";
                        }
                        if (valor > 10)
                        {
                            texto = "ALTOS";
                        }


                    } // if del (a == 0 && m > 0)
                }// FIN if a == 0 && m > 0)


                // edad de 1 a 6 años
                if (a >= 1 && a <= 5)
                {

                    if (valor < 10)
                    {
                        texto = "BAJOS";
                    }
                    if (valor >= 10 && valor <= 28)
                    {
                        texto = "NORMAL";
                    }
                    if (valor > 28)
                    {
                        texto = "ALTOS";
                    }


                }  //FIN  



                //Edad de 6 a 10 años
                if (a <= 9 && a >= 6)
                {

                    if (valor < 28)
                    {
                        texto = "BAJOS";
                    }
                    if (valor >= 28 && valor <= 58)
                    {
                        texto = "NORMAL";
                    }
                    if (valor > 58)
                    {
                        texto = "ALTOS";
                    }


                } // FIn 

                //Edad de 10 o mas
                //*****
                if (a >= 10)
                {

                    if (valor < 58)
                    {
                        texto = "BAJOS";
                    }
                    if (valor >= 58 && valor <= 97)
                    {
                        texto = "NORMAL";
                    }
                    if (valor > 97)
                    {
                        texto = "ALTOS";
                    }


                } //FIN 
        salta:
                    this.txtIGEserica2.Text = texto;

    }
    protected void PonIGA ()
    {
        float valor = ChecaFloat(this.txtIGA.Text);

            string sexo = ((TextBox) Master.FindControl("txt_sexoVisor")).Text;
            string edadcompleta = txtEdadCaptura.Text;


            string texto = "---";

            if (valor == 0)
            {
                goto salta;
            }
           // alert(edadcompleta.value);        
            string[] edad = edadcompleta.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
         
          
           
            int a = 0;
            int m = 0;
            int d = 0;
           
            //Edad mas grande 
            //if (edad[0] != "0a") {
           
                if (edad[0].Length == 2) {
                    a = Convert.ToInt32(edad[0].Substring(0, 1));
                }
                if (edad[0].Length == 3) {
                    a = Convert.ToInt32(edad[0].Substring(0, 2));
                }
                if (edad[1].Length == 2) {
                    m =Convert.ToInt32( edad[1].Substring(0, 1));
                }
                if (edad[1].Length == 3) {
                    m = Convert.ToInt32(edad[1].Substring(0, 2));
                }
                if (edad[2].Length == 2) {
                    d =Convert.ToInt32( edad[2].Substring(0, 1));
                }
                if (edad[2].Length == 3) {
                    d = Convert.ToInt32(edad[2].Substring(0, 1));
                }
                //alert(a + "- "  + m + "- " +  d );
                // de 1 -30 dias
                if (a == 0 && m == 0 && d >= 1 && d <= 30) {
                  
                        if (sexo == "MASCULINO") {
                            if (valor < 0.11) {
                                texto = "BAJOS";
                            }
                            if (valor == 0.11) {
                                texto = "NORMAL";
                            }
                            if (valor > 0.11) {
                                texto = "ALTOS";
                            }
                        } else {
                            if (valor < 0.10) {
                                texto = "BAJOS";
                            }
                            if (valor == 0.10) {
                                texto = "NORMAL";
                            }
                            if (valor > 0.10) {
                                texto = "ALTOS";
                            }
                        }
                   
                }

                // fin de 1 - 30 dias

                // de 31 - 182

                if (a == 0 && m >= 1 && m <= 6) {

                    if (sexo == "MASCULINO") {
                        if (valor < 0) {
                            texto = "BAJOS";
                        }
                        if (valor >= 0 && valor <= 40) {
                            texto = "NORMAL";
                        }
                        if (valor > 40) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 0) {
                            texto = "BAJOS";
                        }
                        if (valor >= 1 && valor <= 42) {
                            texto = "NORMAL";
                        }
                        if (valor > 42) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin de 31-182

                // de 183-365 dias


                if (a==0 && m >= 6 && m <= 11) {
                  
                    if (sexo == "MASCULINO") {
                        if (valor < 1) {
                            texto = "BAJOS";
                        }
                        if (valor >= 1 && valor <= 82) {
                            texto = "NORMAL";
                        }
                        if (valor > 82) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 6) {
                            texto = "BAJOS";
                        }
                        if (valor >= 6 && valor <= 68) {
                            texto = "NORMAL";
                        }
                        if (valor > 68) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin 183 - 365 dias


                // de 1-3 años
                if (a <= 3 && a >= 1) {
                    if (sexo == "MASCULINO") {
                        if (valor < 9) {
                            texto = "BAJOS";
                        }
                        if (valor >= 9 && valor <= 137) {
                            texto = "NORMAL";
                        }
                        if (valor > 137) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 15) {
                            texto = "BAJOS";
                        }
                        if (valor >= 15 && valor <= 111) {
                            texto = "NORMAL";
                        }
                        if (valor > 111) {
                            texto = "ALTOS";
                        }
                    }
                }
// fin de 1-3 años

                // de 4-6 años

                //Edad de 4-6 años
                if (a <= 6 && a >= 4) {
                    if (sexo == "MASCULINO") {
                        if (valor < 44) {
                            texto = "BAJOS";
                        }
                        if (valor >= 44 && valor <= 187) {
                            texto = "NORMAL";
                        }
                        if (valor > 187) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 33) {
                            texto = "BAJOS";
                        }
                        if (valor >= 33 && valor <= 166) {
                            texto = "NORMAL";
                        }
                        if (valor > 166) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin de 4-6 años

                // de 7 - 9 años

                if (a <= 9 && a >= 7) {
                    if (sexo == "MASCULINO") {
                        if (valor < 58) {
                            texto = "BAJOS";
                        }
                        if (valor >= 58 && valor <= 204) {
                            texto = "NORMAL";
                        }
                        if (valor > 204) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 28) {
                            texto = "BAJOS";
                        }
                        if (valor >= 28 && valor <= 180) {
                            texto = "NORMAL";
                        }
                        if (valor > 180) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin de 7 - 9 

                // de 10 - 12 

                if (a >= 10 && a <= 12) {
                    if (sexo == "MASCULINO") {
                        if (valor < 46) {
                            texto = "BAJOS";
                        }
                        if (valor >= 46 && valor <= 218) {
                            texto = "NORMAL";
                        }
                        if (valor > 218) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 55) {
                            texto = "BAJOS";
                        }
                        if (valor >= 55 && valor <= 193) {
                            texto = "NORMAL";
                        }
                        if (valor > 193) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin de 10-12

                // de 13 - 15 años
                //Edad de 13-15 años
                if (a >= 13 && a <= 15) {
                    if (sexo == "MASCULINO") {
                        if (valor < 29) {
                            texto = "BAJOS";
                        }
                        if (valor >= 29 && valor <= 251) {
                            texto = "NORMAL";
                        }
                        if (valor > 251) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 62) {
                            texto = "BAJOS";
                        }
                        if (valor >= 62 && valor <= 241) {
                            texto = "NORMAL";
                        }
                        if (valor > 241) {
                            texto = "ALTOS";
                        }
                    }
                }
                // fin de 13-15 años 

                //Edad de 16-18 años
                if (a >= 16 && a<=100) {
                    if (sexo == "MASCULINO") {
                        if (valor < 68) {
                            texto = "BAJOS";
                        }
                        if (valor >= 68 && valor <= 259) {
                            texto = "NORMAL";
                        }
                        if (valor > 259) {
                            texto = "ALTOS";
                        }
                    } else {
                        if (valor < 69) {
                            texto = "BAJOS";
                        }
                        if (valor >= 69 && valor <= 262) {
                            texto = "NORMAL";
                        }
                        if (valor > 262) {
                            texto = "ALTOS";
                        }
                    }
                }
        salta:
            this.txtIGA1.Text = texto;
    }
    protected void PonIGM()
    {
        float valor = ChecaFloat(this.txtIGM1.Text);

        string sexo = ((TextBox)Master.FindControl("txt_sexoVisor")).Text;
        string edadcompleta = txtEdadCaptura.Text;


        string texto = "---";
        if (valor == 0)
        {
            goto salta;
        }
        // alert(edadcompleta.value);        
        string[] edad = edadcompleta.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);



        int a = 0;
        int m = 0;
        int d = 0;

        //Edad mas grande 
        //if (edad[0] != "0a") {

        if (edad[0].Length == 2)
        {
            a = Convert.ToInt32(edad[0].Substring(0, 1));
        }
        if (edad[0].Length == 3)
        {
            a = Convert.ToInt32(edad[0].Substring(0, 2));
        }
        if (edad[1].Length == 2)
        {
            m = Convert.ToInt32(edad[1].Substring(0, 1));
        }
        if (edad[1].Length == 3)
        {
            m = Convert.ToInt32(edad[1].Substring(0, 2));
        }
        if (edad[2].Length == 2)
        {
            d = Convert.ToInt32(edad[2].Substring(0, 1));
        }
        if (edad[2].Length == 3)
        {
            d = Convert.ToInt32(edad[2].Substring(0, 1));
        }
        //alert(a + "- "  + m + "- " +  d );
        // de 1 -30 dias 
             // de 1 -30 dias
             if (a == 0 && m == 0 && d >= 1 && d <= 30) {

                 if (sexo == "MASCULINO") {
                     if (valor < 0) {
                         texto = "BAJOS";
                     }
                     if (valor >= 0 && valor <=65) {
                         texto = "NORMAL";
                     }
                     if (valor > 65) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 1) {
                         texto = "BAJOS";
                     }
                     if (valor >= 1 && valor <= 57) {
                         texto = "NORMAL";
                     }
                     if (valor > 57) {
                         texto = "ALTOS";
                     }
                 }

             }

             // fin de 1 - 30 dias

             // de 31 - 182

             if (a == 0 && m >= 1 && m <= 6) {

                 if (sexo == "MASCULINO") {
                     if (valor < 31) {
                         texto = "BAJOS";
                     }
                     if (valor >= 31 && valor <=182) {
                         texto = "NORMAL";
                     }
                     if (valor > 182) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 0) {
                         texto = "BAJOS";
                     }
                     if (valor >= 0 && valor <= 127) {
                         texto = "NORMAL";
                     }
                     if (valor > 127) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 31-182

             // de 183-365 dias


             if (a == 0 && m >= 6 && m <= 11) {

                 if (sexo == "MASCULINO") {
                     if (valor < 15) {
                         texto = "BAJOS";
                     }
                     if (valor >= 15 && valor <= 117) {
                         texto = "NORMAL";
                     }
                     if (valor > 117) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 0) {
                         texto = "BAJOS";
                     }
                     if (valor >= 0 && valor <= 130) {
                         texto = "NORMAL";
                     }
                     if (valor > 130) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin 183 - 365 dias


             // de 1-3 años
             if (a <= 3 && a >= 1) {
                 if (sexo == "MASCULINO") {
                     if (valor < 30) {
                         texto = "BAJOS";
                     }
                     if (valor >= 30 && valor <= 146) {
                         texto = "NORMAL";
                     }
                     if (valor > 146) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 35) {
                         texto = "BAJOS";
                     }
                     if (valor >= 35 && valor <= 184) {
                         texto = "NORMAL";
                     }
                     if (valor > 184) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 1-3 años

             // de 4-6 años

             //Edad de 4-6 años
             if (a <= 6 && a >= 4) {
                 if (sexo == "MASCULINO") {
                     if (valor < 31) {
                         texto = "BAJOS";
                     }
                     if (valor >= 31 && valor <= 151) {
                         texto = "NORMAL";
                     }
                     if (valor > 151) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 42) {
                         texto = "BAJOS";
                     }
                     if (valor >= 42 && valor <= 184) {
                         texto = "NORMAL";
                     }
                     if (valor > 184) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 4-6 años

             // de 7 - 9 años

             if (a <= 9 && a >= 7) {
                 if (sexo == "MASCULINO") {
                     if (valor < 21) {
                         texto = "BAJOS";
                     }
                     if (valor >= 21 && valor <= 140) {
                         texto = "NORMAL";
                     }
                     if (valor > 140) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 30) {
                         texto = "BAJOS";
                     }
                     if (valor >= 30 && valor <= 165) {
                         texto = "NORMAL";
                     }
                     if (valor > 165) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 7 - 9 

             // de 10 - 12 

             if (a >= 10 && a <= 12) {
                 if (sexo == "MASCULINO") {
                     if (valor < 27) {
                         texto = "BAJOS";
                     }
                     if (valor >= 27 && valor <= 151) {
                         texto = "NORMAL";
                     }
                     if (valor > 151) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 42) {
                         texto = "BAJOS";
                     }
                     if (valor >= 42 && valor <= 211) {
                         texto = "NORMAL";
                     }
                     if (valor > 211) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 10-12

             // de 13 - 15 años
             //Edad de 13-15 años
             if (a >= 13 && a <= 15) {
                 if (sexo == "MASCULINO") {
                     if (valor < 26) {
                         texto = "BAJOS";
                     }
                     if (valor >= 26 && valor <= 184) {
                         texto = "NORMAL";
                     }
                     if (valor > 184) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 34) {
                         texto = "BAJOS";
                     }
                     if (valor >= 34 && valor <= 225) {
                         texto = "NORMAL";
                     }
                     if (valor > 225) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 13-15 años 

             //Edad de 16-18 años
             if (a >= 16 && a <=100) {
                 if (sexo == "MASCULINO") {
                     if (valor < 28) {
                         texto = "BAJOS";
                     }
                     if (valor >= 28 && valor <= 179) {
                         texto = "NORMAL";
                     }
                     if (valor > 179) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 45) {
                         texto = "BAJOS";
                     }
                     if (valor >= 45 && valor <= 224) {
                         texto = "NORMAL";
                     }
                     if (valor > 224) {
                         texto = "ALTOS";
                     }
                 }
             }
        salta:
             this.txtIGM2.Text = texto;
    }
    protected void PonIGG()
    {
        float valor = ChecaFloat(this.txtIGG1.Text);

        string sexo = ((TextBox)Master.FindControl("txt_sexoVisor")).Text;
        string edadcompleta = txtEdadCaptura.Text;


        string texto = "---";
        if (valor == 0)
        {
            goto salta;
        }
        // alert(edadcompleta.value);        
        string[] edad = edadcompleta.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);



        int a = 0;
        int m = 0;
        int d = 0;

        //Edad mas grande 
        //if (edad[0] != "0a") {

        if (edad[0].Length == 2)
        {
            a = Convert.ToInt32(edad[0].Substring(0, 1));
        }
        if (edad[0].Length == 3)
        {
            a = Convert.ToInt32(edad[0].Substring(0, 2));
        }
        if (edad[1].Length == 2)
        {
            m = Convert.ToInt32(edad[1].Substring(0, 1));
        }
        if (edad[1].Length == 3)
        {
            m = Convert.ToInt32(edad[1].Substring(0, 2));
        }
        if (edad[2].Length == 2)
        {
            d = Convert.ToInt32(edad[2].Substring(0, 1));
        }
        if (edad[2].Length == 3)
        {
            d = Convert.ToInt32(edad[2].Substring(0, 1));
        }

         // de 1 -30 dias
             if (a == 0 && m == 0 && d >= 1 && d <= 30) {

                 if (sexo == "MASCULINO") {
                     if (valor <197) {
                         texto = "BAJOS";
                     }
                     if (valor >= 197 && valor <=833) {
                         texto = "NORMAL";
                     }
                     if (valor >833) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 162) {
                         texto = "BAJOS";
                     }
                     if (valor >= 162 && valor <= 872) {
                         texto = "NORMAL";
                     }
                     if (valor > 872) {
                         texto = "ALTOS";
                     }
                 }

             }

             // fin de 1 - 30 dias

             // de 31 - 182

             if (a == 0 && m >= 1 && m <= 6) {

                 if (sexo == "MASCULINO") {
                     if (valor < 140) {
                         texto = "BAJOS";
                     }
                     if (valor >= 140 && valor <= 533) {
                         texto = "NORMAL";
                     }
                     if (valor > 533) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 311) {
                         texto = "BAJOS";
                     }
                     if (valor >= 311 && valor <= 664) {
                         texto = "NORMAL";
                     }
                     if (valor > 664) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 31-182

             // de 183-365 dias


             if (a == 0 && m >= 6 && m <= 11) {

                 if (sexo == "MASCULINO") {
                     if (valor < 130) {
                         texto = "BAJOS";
                     }
                     if (valor >= 130 && valor <= 823) {
                         texto = "NORMAL";
                     }
                     if (valor > 823) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 325) {
                         texto = "BAJOS";
                     }
                     if (valor >= 325 && valor <= 647) {
                         texto = "NORMAL";
                     }
                     if (valor > 647) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin 183 - 365 dias


             // de 1-3 años
             if (a <= 3 && a >= 1) {
                 if (sexo == "MASCULINO") {
                     if (valor < 413) {
                         texto = "BAJOS";
                     }
                     if (valor >= 413 && valor <= 1112) {
                         texto = "NORMAL";
                     }
                     if (valor > 1112) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 451) {
                         texto = "BAJOS";
                     }
                     if (valor >= 451 && valor <= 1202) {
                         texto = "NORMAL";
                     }
                     if (valor > 1202) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 1-3 años

             // de 4-6 años

             //Edad de 4-6 años
             if (a <= 6 && a >= 4) {
                 if (sexo == "MASCULINO") {
                     if (valor < 468) {
                         texto = "BAJOS";
                     }
                     if (valor >= 468 && valor <= 1328) {
                         texto = "NORMAL";
                     }
                     if (valor > 1328) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 560) {
                         texto = "BAJOS";
                     }
                     if (valor >= 560 && valor <= 1319) {
                         texto = "NORMAL";
                     }
                     if (valor > 1319) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 4-6 años

             // de 7 - 9 años

             if (a <= 9 && a >= 7) {
                 if (sexo == "MASCULINO") {
                     if (valor <582) {
                         texto = "BAJOS";
                     }
                     if (valor >= 582 && valor <= 1441) {
                         texto = "NORMAL";
                     }
                     if (valor > 1441) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 485) {
                         texto = "BAJOS";
                     }
                     if (valor >= 485 && valor <= 1473) {
                         texto = "NORMAL";
                     }
                     if (valor > 1473) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 7 - 9 

             // de 10 - 12 

             if (a >= 10 && a <= 12) {
                 if (sexo == "MASCULINO") {
                     if (valor < 685) {
                         texto = "BAJOS";
                     }
                     if (valor >= 685 && valor <= 1620) {
                         texto = "NORMAL";
                     }
                     if (valor > 1620) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 586) {
                         texto = "BAJOS";
                     }
                     if (valor >= 586 && valor <= 1609) {
                         texto = "NORMAL";
                     }
                     if (valor > 1609) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 10-12

             // de 13 - 15 años
             //Edad de 13-15 años
             if (a >= 13 && a <= 15) {
                 if (sexo == "MASCULINO") {
                     if (valor < 590) {
                         texto = "BAJOS";
                     }
                     if (valor >= 590 && valor <= 1600) {
                         texto = "NORMAL";
                     }
                     if (valor > 1600) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 749) {
                         texto = "BAJOS";
                     }
                     if (valor >= 749 && valor <= 1640) {
                         texto = "NORMAL";
                     }
                     if (valor > 1640) {
                         texto = "ALTOS";
                     }
                 }
             }
             // fin de 13-15 años 

             //Edad de 16-18 años
             if (a >= 16 && a <= 100) {
                 if (sexo == "MASCULINO") {
                     if (valor < 522) {
                         texto = "BAJOS";
                     }
                     if (valor >= 522 && valor <= 1703) {
                         texto = "NORMAL";
                     }
                     if (valor > 1703) {
                         texto = "ALTOS";
                     }
                 } else {
                     if (valor < 804) {
                         texto = "BAJOS";
                     }
                     if (valor >= 804 && valor <= 1817) {
                         texto = "NORMAL";
                     }
                     if (valor > 1817) {
                         texto = "ALTOS";
                     }
                 }
             }
        salta:
             this.txtIGG2.Text = texto;
    }

    protected float ChecaFloat(string valor)
    {

        if (valor == null || valor=="")
        {
            return 0;
        }
        else
        {
            return float.Parse(valor);
        }

    }
    // primer pesta
    protected void PonDatosLaboratorio() {

        try
        {
            int idLaboratorio = 0;
            idLaboratorio = Convert.ToInt32(this.lstFechasLaboratorio.SelectedValue);
            // buscar los datos de ese id 

            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from Resultados_ExamenesLaboratorios where idLaboratorio=" + idLaboratorio;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        txthemoglobina1.Text = getString0(dt.Rows[0]["Bhemoglobina"].ToString());
                        txthemoglobina2.Text = dt.Rows[0]["Bhemoglobina1"].ToString();
                        txtleocusitos1.Text = getString0(dt.Rows[0]["Bleucositos"].ToString());
                        txtleocusitos2.Text = dt.Rows[0]["Bleucositos1"].ToString();
                        txtEoscinofilos1.Text = getString0(dt.Rows[0]["Beoscinofilos"].ToString());
                        txtEoscinofilos2.Text = dt.Rows[0]["Beoscinofilos1"].ToString();
                        txtNeuros1.Text = getString0(dt.Rows[0]["Bneutros"].ToString());
                        txtNeuros2.Text = dt.Rows[0]["Bneutros1"].ToString();

                       txtVitaminaD.Text = getString0(dt.Rows[0]["vitaminad"].ToString());
                        txtVitaminaD2.Text = dt.Rows[0]["vitaminad2"].ToString();

                        cbOtrasalteraciones.Checked = regresaBool(dt.Rows[0]["Botras_alteraciones"].ToString());

                        txtOtrasalteraciones.Text = dt.Rows[0]["Botras_alteraciones1"].ToString();

                        cblCopros.Items[0].Selected = regresaBool(dt.Rows[0]["Cno_tiene"].ToString());
                        cblCopros.Items[1].Selected = regresaBool(dt.Rows[0]["Cascaris"].ToString());
                        cblCopros.Items[2].Selected = regresaBool(dt.Rows[0]["Ctricocefalos"].ToString());
                        cblCopros.Items[3].Selected = regresaBool(dt.Rows[0]["Camibas"].ToString());
                        cblCopros.Items[4].Selected = regresaBool(dt.Rows[0]["Cguiardia"].ToString());
                        cblCopros.Items[5].Selected = regresaBool(dt.Rows[0]["Cuncinaria"].ToString());
                        cblCopros.Items[6].Selected = regresaBool(dt.Rows[0]["Cotros"].ToString());
                        txtcomprootro.Text = dt.Rows[0]["Cotros1"].ToString();

                        cblEGO.Items[0].Selected = regresaBool(dt.Rows[0]["Enormal"].ToString());
                        cblEGO.Items[1].Selected = regresaBool(dt.Rows[0]["Einfeccion"].ToString());
                        cblEGO.Items[2].Selected = regresaBool(dt.Rows[0]["Eeritrocituria"].ToString());
                        cblEGO.Items[3].Selected = regresaBool(dt.Rows[0]["Ealbuminaria"].ToString());
                        cblEGO.Items[4].Selected = regresaBool(dt.Rows[0]["Eotro"].ToString());
                        cbegotro.Text = dt.Rows[0]["Eotro1"].ToString();

                        ddlCitologianasal.SelectedValue = dt.Rows[0]["CitologiaNasal"].ToString();
                        string xfecha = dt.Rows[0]["FC"].ToString();
                        // si no tiene fecha captura entonces se pone la de hoy
                        if (!string.IsNullOrEmpty(xfecha) && xfecha != "01/01/1900")
                        {
                            this.txtFechaCaptura.Text = xfecha;
                            this.txtEdadCaptura.Text = dt.Rows[0]["edadactual"].ToString();
                        }
                        else
                        {
                            this.txtFechaCaptura.Text = DateTime.Now.ToString("dd/MM/yyyy");
                            clinica cli = new clinica();

                            datos dati = new datos();
                            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + dt.Rows[0]["expediente"].ToString() + "'");
                            this.txtEdadCaptura.Text = cli.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), xfechanacimiento);
                        }


                        txtIGEserica1.Text = getString0(dt.Rows[0]["Lige"].ToString());
                        txtIGEserica2.Text = dt.Rows[0]["Lige1"].ToString();
                        txtIGA.Text = getString0(dt.Rows[0]["Liga"].ToString());
                        txtIGA1.Text = dt.Rows[0]["Liga1"].ToString();
                        txtIGM1.Text = getString0(dt.Rows[0]["Ligm"].ToString());
                        txtIGM2.Text = getString0(dt.Rows[0]["Ligm1"].ToString());
                        txtIGG1.Text = getString0(dt.Rows[0]["Ligg"].ToString());
                        txtIGG2.Text = dt.Rows[0]["Ligg1"].ToString();
                        txtSubtipos.Text = getString0(dt.Rows[0]["Lsubtipos"].ToString());
                        txtNotasIGG.Text = getString0(dt.Rows[0]["Lnotas_igg"].ToString());
                        if (dt.Rows[0]["Rpositivas"].ToString() == "False")
                        {
                           rblreaccionfebriles.SelectedValue = "1";
                        }else
                        {
                           rblreaccionfebriles.SelectedValue = "2";
                        }

                        txt_sintomas.Text = dt.Rows[0]["Rotros"].ToString();
                        cbotrosstudiosexa.Checked = regresaBool(dt.Rows[0]["Lotros_estudios"].ToString());

                       this.cbphadiatop.Checked = regresaBool(dt.Rows[0]["phadiatop"].ToString());
                       this.cbfx5.Checked = regresaBool(dt.Rows[0]["fx5"].ToString());



                        txtotrosresultadosexa.Text = dt.Rows[0]["Lotros_estudios1"].ToString();

                        inmunotext.Text = dt.Rows[0]["inmunotext"].ToString();
                    }
                  
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }

    protected void PonDatosGabinete() 
    {
        int idGabinete = 0;
        idGabinete = Convert.ToInt32(this.lstFechasGabinete.SelectedValue);
        // buscar los datos de ese id 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from Resultados_Examenes where  idGabinete=" + idGabinete;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {


                        string xfecha = dt.Rows[0]["FC"].ToString();
                        // si no tiene fecha captura entonces se pone la de hoy
                        if (!string.IsNullOrEmpty(xfecha) && xfecha != "01/01/1900")
                        {
                            this.txtFechaCapturaGabinete.Text = xfecha;
                            this.txtEdadCapturaGabinete.Text = dt.Rows[0]["edadactual"].ToString();
                        }
                        else
                        {
                            this.txtFechaCapturaGabinete.Text = DateTime.Now.ToString("dd/MM/yyyy");
                            clinica cli = new clinica();

                            datos dati = new datos();
                            string xfechanacimiento = dati.ObtenerString("SELECT convert(varchar,tFnac,103) as tFnac FROM datos_generales WHERE expediente='" + dt.Rows[0]["expediente"].ToString() + "'");
                            this.txtEdadCapturaGabinete.Text = cli.calcularEdad(DateTime.Now.ToString("dd/MM/yyyy"), xfechanacimiento);
                        }




                        if (dt.Rows[0]["Lanormal"].ToString() == "True")
                        {
                            rbllateralcuello.SelectedValue = "1";
                            cbobstructiva.Enabled = true;
                            cbnoobstructiva.Enabled = true;
                        }
                        else
                        {
                            cbobstructiva.Checked = false;
                            cbnoobstructiva.Checked = false;
                            cbobstructiva.Enabled = false;
                            cbnoobstructiva.Enabled = false;
                        }
                        if (dt.Rows[0]["Laadenoiditis"].ToString() == "True")
                        {
                            rbllateralcuello.SelectedValue = "2";
                        }
                        cbobstructiva.Checked = regresaBool(dt.Rows[0]["Laobstructiva"].ToString());
                        cbnoobstructiva.Checked = regresaBool(dt.Rows[0]["Lano_obstrutiva"].ToString());

                        cbl_senosparan.Items[0].Selected = regresaBool(dt.Rows[0]["Sno_tiene"].ToString());
                        cbl_senosparan.Items[1].Selected = regresaBool(dt.Rows[0]["Scmto_de_cornetes"].ToString());
                        cbl_senosparan.Items[2].Selected = regresaBool(dt.Rows[0]["Ssenos_velados"].ToString());
                        cbl_senosparan.Items[3].Selected = regresaBool(dt.Rows[0]["Squiste"].ToString());
                        cbl_senosparan.Items[4].Selected = regresaBool(dt.Rows[0]["Spolipos"].ToString());
                        cbl_senosparan.Items[5].Selected = regresaBool(dt.Rows[0]["Sdesviacion_septal"].ToString());
                        cbl_senosparan.Items[6].Selected = regresaBool(dt.Rows[0]["Sotros"].ToString());
                        txt_otrossenospara.Text = dt.Rows[0]["Sotros1"].ToString();

                        cbl_torax.Items[0].Selected = regresaBool(dt.Rows[0]["Tnormal"].ToString());
                        cbl_torax.Items[1].Selected = regresaBool(dt.Rows[0]["Tsobredistencion"].ToString());
                        cbl_torax.Items[2].Selected = regresaBool(dt.Rows[0]["Tbronquitis"].ToString());
                        cbl_torax.Items[3].Selected = regresaBool(dt.Rows[0]["Tneumonia"].ToString());
                        cbl_torax.Items[4].Selected = regresaBool(dt.Rows[0]["Tcuerpo_extraño"].ToString());
                        cbl_torax.Items[5].Selected = regresaBool(dt.Rows[0]["Tderrame"].ToString());
                        cbl_torax.Items[6].Selected = regresaBool(dt.Rows[0]["Tatelectasia"].ToString());
                        cbl_torax.Items[7].Selected = regresaBool(dt.Rows[0]["Tcardiomegalia"].ToString());
                        cbl_torax.Items[8].Selected = regresaBool(dt.Rows[0]["Tpulmonar"].ToString());

                        cbgabineteotros.Checked = regresaBool(dt.Rows[0]["Gotros_estudios"].ToString());
                        txtgabineteotros.Text = dt.Rows[0]["Gotros_estudios1"].ToString();

                    }
                   // else
                   // {
                   //     cblCopros.Items[0].Selected = true;
                   //     cblEGO.Items[0].Selected = true;
                   //     cbl_senosparan.Items[0].Selected = true;
                   //     cbl_torax.Items[0].Selected = true;
                   //     rbllateralcuello.SelectedIndex = 0;
                   //     cbobstructiva.Checked = false;
                   //     cbnoobstructiva.Checked = false;
                   //     cbobstructiva.Enabled = false;
                   //     cbnoobstructiva.Enabled = false;
                   // }
                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    }


    // tercer pestaña
    protected void PonDatosFuncionPulmonar() 
    {
        int idFuncionPulmonar = 0;

        idFuncionPulmonar = Convert.ToInt32(this.lstFechas.SelectedValue);
        // buscar los datos de ese id 


        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select *,Convert(varchar,FechaCaptura,103) as FC from ResultadosPruebasFuncionPulmonar where idFuncionPulmonar=" + idFuncionPulmonar;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {

                        this.txtfecha.Text = dt.Rows[0]["FC"].ToString();
                        this.txtEdadCapturaFuncion.Text = dt.Rows[0]["edadactual"].ToString();
                        txt_saturaciono2.Text = ""; if (dt.Rows[0]["saturacion_02"].ToString() != "0") { txt_saturaciono2.Text = dt.Rows[0]["saturacion_02"].ToString(); }
                        txt_saturacionoCo.Text = ""; if (dt.Rows[0]["saturacion_CO"].ToString() != "0") { txt_saturacionoCo.Text = dt.Rows[0]["saturacion_CO"].ToString(); }

                        //pre
                        // lts
                        txtFVC.Text = ""; if (dt.Rows[0]["P_fvc"].ToString() != "0") { txtFVC.Text = dt.Rows[0]["P_fvc"].ToString(); }
                        txtFVE1.Text = ""; if (dt.Rows[0]["P_fve1"].ToString() != "0") { txtFVE1.Text = dt.Rows[0]["P_fve1"].ToString(); }
                        txtFV3.Text = ""; if (dt.Rows[0]["P_fv3"].ToString() != "0") { txtFV3.Text = dt.Rows[0]["P_fv3"].ToString(); }
                        txtFEF.Text = ""; if (dt.Rows[0]["P_fef50"].ToString() != "0") { txtFEF.Text = dt.Rows[0]["P_fef50"].ToString(); }
                        txtpreFV1FVC.Text = ""; if (dt.Rows[0]["P_fv1_fvc"].ToString() != "0") { txtpreFV1FVC.Text = dt.Rows[0]["P_fv1_fvc"].ToString(); }

                        // %

                        txtFVCp.Text = ""; if (dt.Rows[0]["P_fvcporcen"].ToString() != "0") { txtFVCp.Text = dt.Rows[0]["P_fvcporcen"].ToString(); }
                        txtFVE1p.Text = ""; if (dt.Rows[0]["P_fve1porcen"].ToString() != "0") { txtFVE1p.Text = dt.Rows[0]["P_fve1porcen"].ToString(); }
                        txtFV3p.Text = ""; if (dt.Rows[0]["P_fv3porcen"].ToString() != "0") { txtFV3p.Text = dt.Rows[0]["P_fv3porcen"].ToString(); }
                        txtFEFp.Text = ""; if (dt.Rows[0]["P_fef50porcen"].ToString() != "0") { txtFEFp.Text = dt.Rows[0]["P_fef50porcen"].ToString(); }
                        // txtpreFV1FVCp.Text = ""; if (dt.Rows[0]["P_fv1_fvcporcen"].ToString() != "0") { txtpreFV1FVCp.Text = dt.Rows[0]["P_fv1_fvcporcen"].ToString(); }


                        // pos
                        // lts

                        txtposFVC.Text = ""; if (dt.Rows[0]["Po_fvc"].ToString() != "0") { txtposFVC.Text = dt.Rows[0]["Po_fvc"].ToString(); }
                        txtposFVE1.Text = ""; if (dt.Rows[0]["Po_fve1"].ToString() != "0") { txtposFVE1.Text = dt.Rows[0]["Po_fve1"].ToString(); }
                        txtposFV3.Text = ""; if (dt.Rows[0]["Po_fv3"].ToString() != "0") { txtposFV3.Text = dt.Rows[0]["Po_fv3"].ToString(); }
                        txtposFEF.Text = ""; if (dt.Rows[0]["Po_fef50"].ToString() != "0") { txtposFEF.Text = dt.Rows[0]["Po_fef50"].ToString(); }
                        txtposFV1FVC.Text = ""; if (dt.Rows[0]["Po_fv1_fvc"].ToString() != "0") { txtposFV1FVC.Text = dt.Rows[0]["Po_fv1_fvc"].ToString(); }


                        // %

                        txtposFVCp.Text = ""; if (dt.Rows[0]["Po_fvcporcen"].ToString() != "0") { txtposFVCp.Text = dt.Rows[0]["Po_fvcporcen"].ToString(); }
                        txtposFVE1p.Text = ""; if (dt.Rows[0]["Po_fve1porcen"].ToString() != "0") { txtposFVE1p.Text = dt.Rows[0]["Po_fve1porcen"].ToString(); }
                        txtposFV3p.Text = ""; if (dt.Rows[0]["Po_fv3porcen"].ToString() != "0") { txtposFV3p.Text = dt.Rows[0]["Po_fv3porcen"].ToString(); }
                        txtposFEFp.Text = ""; if (dt.Rows[0]["Po_fef50porcen"].ToString() != "0") { txtposFEFp.Text = dt.Rows[0]["Po_fef50porcen"].ToString(); }
                        //     txtposFV1FVCp.Text = ""; if (dt.Rows[0]["Po_fv1_fvcporcen"].ToString() != "0") { txtposFV1FVCp.Text = dt.Rows[0]["Po_fv1_fvcporcen"].ToString(); }


                        // Resultados

                        this.RBResultado.SelectedValue = dt.Rows[0]["ResulNormalAnormal"].ToString();

                        if (dt.Rows[0]["ResulObstruccion"].ToString() == "False")
                        {
                            this.chkobstruccion.Checked = false;
                        }
                        else
                        {
                            this.chkobstruccion.Checked = true;
                        }

                        if (dt.Rows[0]["ResulRestriccion"].ToString() == "False")
                        {
                            this.chkRestriccion.Checked = false;
                        }
                        else
                        {
                            this.chkRestriccion.Checked = true;
                        }



                        if (dt.Rows[0]["feno"].ToString() != "0")
                        {
                            txtfeno.Text = dt.Rows[0]["feno"].ToString();
                        }
                    }

                }
            }
        }
        catch (Exception ex)
        {
            lb_error.Text = ex.Message;
        }
    
    }


    protected void lstFechas_SelectedIndexChanged(object sender, EventArgs e)
    {
        PonDatosFuncionPulmonar();

        // fin de buscar los datos
    }

    protected void lstFechasLaboratorio_SelectedIndexChanged(object sender, EventArgs e)
    {
        PonDatosLaboratorio();

        // fin de buscar los datos
    }

    protected void lstFechasGabinete_SelectedIndexChanged(object sender, EventArgs e)
    {
        PonDatosGabinete();

        // fin de buscar los datos
    }

    protected void btnAlta_Click(object sender, ImageClickEventArgs e)
    {
        string expediente = Request.QueryString["exp"];
        NuevoResultadoFuncionPulmonar(expediente);
    }


    protected void btnAltaLaboratorio_Click(object sender, ImageClickEventArgs e)
    {
        string expediente = Request.QueryString["exp"];
        NuevoResultadoLaboratorio(expediente);
    }


    protected void btnAltaGabinete_Click(object sender, ImageClickEventArgs e)
    {
        string expediente = Request.QueryString["exp"];
        NuevoResultadoGabinete(expediente);
    }

    protected void ReiniciarFuncionPulmonar()
    {
        this.txtfecha.Text = "";
        this.txtEdadCapturaFuncion.Text = "";


        txtfeno.Text = "";
      



        txt_saturaciono2.Text="";
       txt_saturacionoCo.Text ="";


        //pre
        //lts
       txtFVC.Text = "";
        txtFVE1.Text ="";
       txtFV3.Text ="";
       txtFEF.Text ="";
        txtpreFV1FVC.Text ="";

        //%
     txtFVCp.Text ="";
        txtFVE1p.Text ="";
        txtFV3p.Text="";
        txtFEFp.Text ="";
       


        //pos
        //lts 
       txtposFVC.Text ="";
        txtposFVE1.Text ="";
        txtposFV3.Text ="";
        txtposFEF.Text ="";
        txtposFV1FVC.Text ="";

        //%
        txtposFVCp.Text ="";
         txtposFVE1p.Text ="";
        txtposFV3p.Text ="";
        txtposFEFp.Text = "";
    
    
    }

    protected void ReiniciarGabinetes()
    {

        this.txtFechaCapturaGabinete.Text = "";
        this.txtEdadCapturaGabinete.Text = "";

            cbobstructiva.Checked = false;
            cbnoobstructiva.Checked = false;
            cbobstructiva.Enabled = false;
            cbnoobstructiva.Enabled = false;
       
      
            rbllateralcuello.SelectedValue = "1";
       
        cbobstructiva.Checked = regresaBool("0");
        cbnoobstructiva.Checked = regresaBool("0");

        cbl_senosparan.Items[0].Selected = regresaBool("0");
        cbl_senosparan.Items[1].Selected = regresaBool("0");
        cbl_senosparan.Items[2].Selected = regresaBool("0");
        cbl_senosparan.Items[3].Selected = regresaBool("0");
        cbl_senosparan.Items[4].Selected = regresaBool("0");
        cbl_senosparan.Items[5].Selected = regresaBool("0");
        cbl_senosparan.Items[6].Selected = regresaBool("0");
        txt_otrossenospara.Text = "";

        cbl_torax.Items[0].Selected = regresaBool("0");
        cbl_torax.Items[1].Selected = regresaBool("0");
        cbl_torax.Items[2].Selected = regresaBool("0");
        cbl_torax.Items[3].Selected = regresaBool("0");
        cbl_torax.Items[4].Selected = regresaBool("0");
        cbl_torax.Items[5].Selected = regresaBool("0");
        cbl_torax.Items[6].Selected = regresaBool("0");
        cbl_torax.Items[7].Selected = regresaBool("0");
        cbl_torax.Items[8].Selected = regresaBool("0");

        cbgabineteotros.Checked = regresaBool("0");
        txtgabineteotros.Text = "";


    }
    protected void ReiniciarLaboratorios()
    {
        this.txtFechaCaptura.Text = "";
        this.txtEdadCaptura.Text = "";

        txthemoglobina1.Text ="";
        txthemoglobina2.Text = "";
        txtleocusitos1.Text = "";
        txtleocusitos2.Text = "";
        txtEoscinofilos1.Text = "";
        txtEoscinofilos2.Text = "";
        txtNeuros1.Text ="";
        txtNeuros2.Text = "";

        txtVitaminaD.Text = "";
        txtVitaminaD2.Text = "";

        cbOtrasalteraciones.Checked = regresaBool("0");

        txtOtrasalteraciones.Text = "";

        cblCopros.Items[0].Selected = regresaBool("0");
        cblCopros.Items[1].Selected = regresaBool("0");
        cblCopros.Items[2].Selected = regresaBool("0");
        cblCopros.Items[3].Selected = regresaBool("0");
        cblCopros.Items[4].Selected = regresaBool("0");
        cblCopros.Items[5].Selected = regresaBool("0");
        cblCopros.Items[6].Selected = regresaBool("0");
        txtcomprootro.Text = "";

        cblEGO.Items[0].Selected = regresaBool("0");
        cblEGO.Items[1].Selected = regresaBool("0");
        cblEGO.Items[2].Selected = regresaBool("0");
        cblEGO.Items[3].Selected = regresaBool("0");
        cblEGO.Items[4].Selected = regresaBool("0");
        cbegotro.Text = "";

        ddlCitologianasal.SelectedValue = "";
  
        txtIGEserica1.Text = "";
        txtIGEserica2.Text ="";
        txtIGA.Text ="";
        txtIGA1.Text = "";
        txtIGM1.Text = "";
        txtIGM2.Text = "";
        txtIGG1.Text ="";
        txtIGG2.Text = "";
        txtSubtipos.Text = "";
        txtNotasIGG.Text = "";
      
            rblreaccionfebriles.SelectedValue = "1";
       
       

        txt_sintomas.Text ="";
        cbotrosstudiosexa.Checked = false;
        txtotrosresultadosexa.Text ="";

        this.inmunotext.Text = "";


    }


    protected void btnBorrar_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string expediente = Request.QueryString["exp"];
            string xsql = "DELETE FROM ResultadosPruebasFuncionPulmonar Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + this.txtfecha.Text + "'";

            datos d = new datos();
            d.obtenerdt(xsql);
           
            ReiniciarFuncionPulmonar();
            cargarResultadoFuncionPulmonar(expediente);
            this.lstFechas.DataBind();
            this.RBResultado.SelectedValue = "1";
            this.chkobstruccion.Checked = false;
            this.chkRestriccion.Checked = false;
            HabilitaChecks();
        }
        catch (Exception ex)
        {

            this.lb_error.Text = ex.Message;
        }
       
    }


    protected void btnBorrarLaboratorio_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string expediente = Request.QueryString["exp"];
            string xsql = "DELETE FROM Resultados_ExamenesLaboratorios Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + this.txtFechaCaptura.Text + "'";

            datos d = new datos();
            d.obtenerdt(xsql);

            ReiniciarLaboratorios();
            cargarResultadoLaboratorios(expediente);
            this.lstFechasLaboratorio.DataBind();

           
        }
        catch (Exception ex)
        {

            this.lb_error.Text = ex.Message;
        }

    }

    protected void btnBorrarGabinete_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string expediente = Request.QueryString["exp"];
            string xsql = "DELETE FROM Resultados_Examenes Where Expediente=" + expediente +
                        " AND Convert(varchar,FechaCaptura,103)='" + this.txtFechaCapturaGabinete.Text + "'";

            datos d = new datos();
            d.obtenerdt(xsql);

            ReiniciarGabinetes();
            cargarResultadoexamenes(expediente);
            this.lstFechasGabinete.DataBind();


        }
        catch (Exception ex)
        {

            this.lb_error.Text = ex.Message;
        }

    }


    protected void HabilitaChecks()
    {
        if (this.RBResultado.SelectedValue == "2")
        {
            this.chkobstruccion.Enabled = true;
            this.chkRestriccion.Enabled = true;
        }
        else
        {
            this.chkobstruccion.Checked = false;
            this.chkRestriccion.Checked = false;
            this.chkobstruccion.Enabled = false;
            this.chkRestriccion.Enabled = false;
        }
    }
    protected void RBResultado_SelectedIndexChanged(object sender, EventArgs e)
    {
        HabilitaChecks();
    }
}