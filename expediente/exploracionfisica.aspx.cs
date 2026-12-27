using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

public partial class exploracionfisica : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //ibtn_visor.PostBackUrl = "~/expediente.aspx";
            if (Request.QueryString["exp"] != null)
            {
                //llenarSession(
                cargar_ExploracionFisica(Request.QueryString["exp"].ToString());
            }
        }
        //lb_error.Text = "";
    }

    //Cargar Informacion
    public void cargar_ExploracionFisica(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select * from Exploracion_Fisica where Expediente=" + expediente;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                   
                    if (dt.Rows.Count > 0)
                    {

                        txt_peso.Text = dt.Rows[0]["peso"].ToString();
                        txt_talla.Text = dt.Rows[0]["talla"].ToString();
                        txt_tarterial2.Text = dt.Rows[0]["diastolica"].ToString();
                        txt_tarterial.Text = dt.Rows[0]["sistolica"].ToString();
                        txt_temp.Text = dt.Rows[0]["temperatura"].ToString();

                        if (dt.Rows[0]["Eninguno"].ToString() == "1")
                        {
                            cb_ninguno.Checked = true;
                        }
                        if (dt.Rows[0]["Eojeras"].ToString() == "1")
                        {
                            cb_ojeras.Checked = true;
                        }
                        if (dt.Rows[0]["Elengua_geografica"].ToString() == "1")
                        {
                            cb_ldenimorgan.Checked = true;
                        }
                        if (dt.Rows[0]["Elinea_de_deni_morgan"].ToString() == "1")
                        {
                            cb_lengeogarfica.Checked = true;
                        }
                        if (dt.Rows[0]["Efascia_adenoidea"].ToString() == "1")
                        {
                            cb_fasiaadenoidea.Checked = true;
                        }
                        if (dt.Rows[0]["Mnormal"].ToString() == "1")
                        {
                            cb_Mnormal.Checked = true;
                        }
                        if (dt.Rows[0]["Mpalida"].ToString() == "1")
                        {
                            cb_Mpalida.Checked = true;
                        }
                        if (dt.Rows[0]["Mhiperemica"].ToString() == "1")
                        {
                            cb_Mhiperemica.Checked = true;
                        }
                        if (dt.Rows[0]["Sno_tiene"].ToString() == "1")
                        {
                            cb_Sno_tiene.Checked = true;
                        }

                        cb_Spurulenta.Checked = regresaBool(dt.Rows[0]["Spurulenta"].ToString());
                        cb_Smucosa.Checked = regresaBool(dt.Rows[0]["Smucosa"].ToString());
                        cb_Shialina.Checked = regresaBool(dt.Rows[0]["Shialina"].ToString());

                        cb_Cnormales.Checked = regresaBool(dt.Rows[0]["Cnormales"].ToString());
                        cb_Cobstructivos.Checked = regresaBool(dt.Rows[0]["Cobstructivos"].ToString());
                        cb_Chipertroficos.Checked = regresaBool(dt.Rows[0]["Chipertroficos"].ToString());

                        cb_Bnormal.Checked = regresaBool(dt.Rows[0]["Bnormal"].ToString());
                        cb_Bcaries_dentales.Checked = regresaBool(dt.Rows[0]["Bcaries_dentales"].ToString());
                        cb_Bdescarga_retronasal.Checked = regresaBool(dt.Rows[0]["Bdescarga_retronasal"].ToString());

                        if (dt.Rows[0]["Anormales"].ToString() == "True")
                        {
                            rbl_amigadalas.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Ano_tiene"].ToString() == "True")
                        {
                            rbl_amigadalas.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Ahipertrofica"].ToString() == "True")
                        {
                            rbl_amigadalas.SelectedIndex = 2;
                        }

                        ddl_Agrado_de_hipertrofia.SelectedIndex = Convert.ToInt32(dt.Rows[0]["Agrado_de_hipertrofia"].ToString());

                        cb_Dnormal.Checked = regresaBool(dt.Rows[0]["Dnormal"].ToString());
                        cb_Dotitis_serosa.Checked = regresaBool(dt.Rows[0]["Dotitis_serosa"].ToString());
                        cb_Dpurulenta.Checked = regresaBool(dt.Rows[0]["Dpurulenta"].ToString());
                        cb_Dexterna.Checked = regresaBool(dt.Rows[0]["Dexterna"].ToString());
                        cb_Dperforacion.Checked = regresaBool(dt.Rows[0]["Dperforacion"].ToString());

                        cb_Inormal.Checked = regresaBool(dt.Rows[0]["Inormal"].ToString());
                        cb_Iotitis_serosa.Checked = regresaBool(dt.Rows[0]["Iotitis_serosa"].ToString());
                        cb_Ipurulenta.Checked = regresaBool(dt.Rows[0]["Ipurulenta"].ToString());
                        cb_Iexterna.Checked = regresaBool(dt.Rows[0]["Iexterna"].ToString());
                        cb_Iperforacion.Checked = regresaBool(dt.Rows[0]["Iperforacion"].ToString());

                        cb_Anormal.Checked = regresaBool(dt.Rows[0]["Anormal"].ToString());
                        cb_Aotitis_serosa.Checked = regresaBool(dt.Rows[0]["Aotitis_serosa"].ToString());
                        cb_Apurulenta.Checked = regresaBool(dt.Rows[0]["Apurulenta"].ToString());
                        cb_Aexterna.Checked = regresaBool(dt.Rows[0]["Aexterna"].ToString());
                        cb_Aperforacion.Checked = regresaBool(dt.Rows[0]["Aperforacion"].ToString());

                        cb_Cnormal.Checked = regresaBool(dt.Rows[0]["Cnormal"].ToString());
                        cb_Cgranulosas.Checked = regresaBool(dt.Rows[0]["Cgranulosas"].ToString());
                        cb_Cotros.Checked = regresaBool(dt.Rows[0]["Cotros"].ToString());
                        txt_Cotros1.Text = dt.Rows[0]["Cotros1"].ToString();

                        cb_Eotros.Checked = regresaBool(dt.Rows[0]["Eotros"].ToString());
                        txt_Eotros1.Text = dt.Rows[0]["Eotros1"].ToString();


                        cb_Cunormal.Checked = regresaBool(dt.Rows[0]["Cunormal"].ToString());
                        cb_Cuadenopatias.Checked = regresaBool(dt.Rows[0]["Cuadenopatias"].ToString());
                        cb_Cuotros.Checked = regresaBool(dt.Rows[0]["Cuotros"].ToString());
                        txt_Cuotros1.Text = dt.Rows[0]["Cuotros1"].ToString();

                        if (dt.Rows[0]["Fnormal"].ToString() == "True")
                        {
                            rbl_forma.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Fquilla"].ToString() == "True")
                        {
                            rbl_forma.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Fescabado"].ToString() == "True")
                        {
                            rbl_forma.SelectedIndex = 2;
                        }

                        cb_Asibilancias.Checked = regresaBool(dt.Rows[0]["Asibilancias"].ToString());
                        cb_Arudeza.Checked = regresaBool(dt.Rows[0]["Arudeza"].ToString());

                        cb_Abroncoarbeolarios.Checked = regresaBool(dt.Rows[0]["Abroncoarbeolarios"].ToString());
                        cb_Agruesos.Checked = regresaBool(dt.Rows[0]["Agruesos"].ToString());

                        if (dt.Rows[0]["Pnormal"].ToString() == "True")
                        {
                            rbl_percusion.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Pmatidez"].ToString() == "True")
                        {
                            rbl_percusion.SelectedIndex = 1;
                        }
                        if (dt.Rows[0]["Ptimpanismo"].ToString() == "True")
                        {
                            rbl_percusion.SelectedIndex = 2;
                        }

                        if (dt.Rows[0]["Arnormal"].ToString() == "True")
                        {
                            rbl_area_cardiaca.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Aranormal"].ToString() == "True")
                        {
                            rbl_area_cardiaca.SelectedIndex = 1;
                        }
                        txt_Arrazon_anormal.Text = dt.Rows[0]["Arrazon_anormal"].ToString();

                        ddlsilverman.Text = dt.Rows[0]["Silverman"].ToString();

                        if (dt.Rows[0]["Abnormal"].ToString() == "True")
                        {
                            rblabdmen.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Abanormal"].ToString() == "True")
                        {
                            rblabdmen.SelectedIndex = 1;
                        }
                        cb_Abmegalias.Checked = regresaBool(dt.Rows[0]["Abmegalias"].ToString());
                        txt_Abmegalias1.Text = dt.Rows[0]["Abmegalias1"].ToString();
                        cb_Abdolor.Checked = regresaBool(dt.Rows[0]["Abdolor"].ToString());
                        txt_Abdolor1.Text = dt.Rows[0]["Abdolor1"].ToString();
                        cb_Abperistalsis.Checked = regresaBool(dt.Rows[0]["Abperistalsis"].ToString());
                        txt_Abperistalsis1.Text = dt.Rows[0]["Abperistalsis"].ToString();

                        if (dt.Rows[0]["Gnormales"].ToString() == "True")
                        {
                            rblgenitales.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Ganormales"].ToString() == "True")
                        {
                            rblgenitales.SelectedIndex = 1;
                        }
                        txt_Ganormales1.Text = dt.Rows[0]["Ganormales1"].ToString();

                        if (dt.Rows[0]["Enormales"].ToString() == "True")
                        {
                            rblextremidades.SelectedIndex = 0;
                        }
                        if (dt.Rows[0]["Eanormales"].ToString() == "True")
                        {
                            rblextremidades.SelectedIndex = 1;
                        }
                        txt_Eanormales1.Text = dt.Rows[0]["Eanormales1"].ToString();

                        cb_Pinormal.Checked = regresaBool(dt.Rows[0]["Pinormal"].ToString());
                        cb_Pieczema.Checked = regresaBool(dt.Rows[0]["Pieczema"].ToString());
                        cb_Piurticaria.Checked = regresaBool(dt.Rows[0]["Piurticaria"].ToString());
                        cb_Piangioedema.Checked = regresaBool(dt.Rows[0]["Piangioedema"].ToString());
                        cb_Piprurigo.Checked = regresaBool(dt.Rows[0]["Piprurigo"].ToString());
                        cb_Pieritema_fijo.Checked = regresaBool(dt.Rows[0]["Pieritema_fijo"].ToString());
                        cb_Pieritema_figurado.Checked = regresaBool(dt.Rows[0]["Pieritema_figurado"].ToString());
                        cb_Piexantema_simple.Checked = regresaBool(dt.Rows[0]["Piexantema_simple"].ToString());
                        cb_Piotras.Checked = regresaBool(dt.Rows[0]["Piotras"].ToString());
                        txt_Piotras1.Text = dt.Rows[0]["Piotras1"].ToString();
                    }
                    else
                    {
                        cb_ninguno.Checked = true;
                        cb_Mnormal.Checked = true;
                        cb_Sno_tiene.Checked = true;
                        cb_Cnormales.Checked = true;
                        cb_Bnormal.Checked = true;
                        rbl_amigadalas.Items[0].Selected = true;
                        cb_Dnormal.Checked = true;
                        cb_Inormal.Checked = true;
                        cb_Anormal.Checked = true;
                        cb_Cnormal.Checked = true;
                        cb_Cunormal.Checked = true;
                        cb_Pinormal.Checked = true;
                        rbl_forma.SelectedIndex = 0;
                        rbl_percusion.SelectedIndex = 0;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            //lb_error.Text = ex.Message;
        }
    }
    //Gaurdar Informacion
    public void guardar_ExploracionFisica(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string peso = "0";
                if (txt_peso.Text != "") { peso = txt_peso.Text; }
                string talla = "0";
                if (txt_talla.Text != "") { talla = txt_talla.Text; }
                string diastolica = "0";
                if (txt_tarterial.Text != "") { diastolica = txt_tarterial.Text; }
                string sistolica = "0";
                if (txt_tarterial2.Text != "") { sistolica = txt_tarterial2.Text; }
                string temperatura = "0";
                if (txt_temp.Text != "") { temperatura = txt_temp.Text; }

                string Eninguno = regresabit(cb_ninguno.Checked);
                string Eojeras = regresabit(cb_ojeras.Checked);
                string Elengua_geografica = regresabit(cb_ldenimorgan.Checked);
                string Elinea_de_deni_morgan = regresabit(cb_lengeogarfica.Checked);
                string Efascia_adenoidea = regresabit(cb_fasiaadenoidea.Checked);

                string Mnormal = regresabit(cb_Mnormal.Checked);
                string Mpalida = regresabit(cb_Mpalida.Checked);
                string Mhiperemica = regresabit(cb_Mhiperemica.Checked);

                string Sno_tiene = regresabit(cb_Sno_tiene.Checked);
                string Spurulenta = regresabit(cb_Spurulenta.Checked);
                string Smucosa = regresabit(cb_Smucosa.Checked);
                string Shialina = regresabit(cb_Shialina.Checked);

                string Cnormales = regresabit(cb_Cnormales.Checked);
                string Cobstructivos = regresabit(cb_Cobstructivos.Checked);
                string Chipertroficos = regresabit(cb_Chipertroficos.Checked);

                string Bnormal = regresabit(cb_Bnormal.Checked);
                string Bcaries_dentales = regresabit(cb_Bcaries_dentales.Checked);
                string Bdescarga_retronasal = regresabit(cb_Bdescarga_retronasal.Checked);

                string Anormales = "0";
                string Ano_tiene = "0";
                string Ahipertrofica = "0";
                string Agrado_de_hipertrofia = "";

                switch (rbl_amigadalas.SelectedIndex)
                {
                    case 0:
                        Anormales = "1";
                        break;
                    case 1:
                        Ano_tiene = "1";
                        break;
                    case 2:
                        Ahipertrofica = "1";
                        break;
                }
                Agrado_de_hipertrofia = ddl_Agrado_de_hipertrofia.SelectedValue;

                string Dnormal = regresabit(cb_Dnormal.Checked);
                string Dotitis_serosa = regresabit(cb_Dotitis_serosa.Checked);
                string Dpurulenta = regresabit(cb_Dpurulenta.Checked);
                string Dexterna = regresabit(cb_Dexterna.Checked);
                string Dperforacion = regresabit(cb_Dperforacion.Checked);

                string Inormal = regresabit(cb_Inormal.Checked);
                string Iotitis_serosa = regresabit(cb_Iotitis_serosa.Checked);
                string Ipurulenta = regresabit(cb_Ipurulenta.Checked);
                string Iexterna = regresabit(cb_Iexterna.Checked);
                string Iperforacion = regresabit(cb_Iperforacion.Checked);

                string Anormal = regresabit(cb_Anormal.Checked);
                string Aotitis_serosa = regresabit(cb_Aotitis_serosa.Checked);
                string Apurulenta = regresabit(cb_Apurulenta.Checked);
                string Aexterna = regresabit(cb_Aexterna.Checked);
                string Aperforacion = regresabit(cb_Aperforacion.Checked);

                string Cnormal = regresabit(cb_Cnormal.Checked);
                string Cgranulosas = regresabit(cb_Cgranulosas.Checked);
                string Cotros = regresabit(cb_Cotros.Checked);
                string Cotros1 = txt_Cotros1.Text;

                string Eotros = regresabit(cb_Eotros.Checked);
                string Eotros1 = txt_Eotros1.Text;

                string Cunormal = regresabit(cb_Cunormal.Checked);
                string Cuadenopatias = regresabit(cb_Cuadenopatias.Checked);
                string Cuotros = regresabit(cb_Cuotros.Checked);
                string Cuotros1 = txt_Cuotros1.Text;

                string Fnormal = "0";
                string Fquilla = "0";
                string Fescabado = "0";

                switch (rbl_forma.SelectedIndex)
                {
                    case 0:
                        Fnormal = "1";
                        break;
                    case 1:
                        Fquilla = "1";
                        break;
                    case 2:
                        Fescabado = "1";
                        break;
                }

                string Asibilancias = regresabit(cb_Asibilancias.Checked);
                string Arudeza = regresabit(cb_Arudeza.Checked);

                string Abroncoarbeolarios = regresabit(cb_Abroncoarbeolarios.Checked);
                string Agruesos = regresabit(cb_Agruesos.Checked);

                string Pnormal = "0";
                string Pmatidez = "0";
                string Ptimpanismo = "0";

                switch (rbl_percusion.SelectedIndex)
                {
                    case 0:
                        Pnormal = "1";
                        break;
                    case 1:
                        Pmatidez = "1";
                        break;
                    case 2:
                        Ptimpanismo = "1";
                        break;
                }

                string Arnormal = "0";
                string Aranormal = "0";

                if (rbl_area_cardiaca.SelectedIndex == 1)
                {
                    Arnormal = "1";
                }
                else
                {
                    Aranormal = "1";
                }

                string Arrazon_anormal = txt_Arrazon_anormal.Text;

                string Silverman = "0";
                Silverman = ddlsilverman.SelectedValue;

                string Abnormal = "0";
                string Abanormal = "0";

                if (rblabdmen.SelectedIndex == 1)
                {
                    Abnormal = "1";
                }
                else
                {
                    Abanormal = "1";
                }
                string Abmegalias = regresabit(cb_Abmegalias.Checked);
                string Abmegalias1 = txt_Abmegalias1.Text;
                string Abdolor = regresabit(cb_Abdolor.Checked);
                string Abdolor1 = txt_Abdolor1.Text;
                string Abperistalsis = regresabit(cb_Abdolor.Checked);
                string Abperistalsis1 = txt_Abperistalsis1.Text;

                string Gnormales = "0";
                string Ganormales = "0";

                if (rblgenitales.SelectedIndex == 1)
                {
                    Gnormales = "1";
                }
                else
                {
                    Ganormales = "1";
                }

                string Ganormales1 = txt_Ganormales1.Text;

                string Enormales = "0";
                string Eanormales = "0";

                if (rblextremidades.SelectedIndex == 1)
                {
                    Enormales = "1";
                }
                else
                {
                    Eanormales = "1";
                }

                string Eanormales1 = txt_Eanormales1.Text;

                string Pinormal = regresabit(cb_Pinormal.Checked);
                string Pieczema = regresabit(cb_Pieczema.Checked);
                string Piurticaria = regresabit(cb_Piurticaria.Checked);
                string Piangioedema = regresabit(cb_Piangioedema.Checked);
                string Piprurigo = regresabit(cb_Piprurigo.Checked);
                string Pieritema_fijo = regresabit(cb_Pieritema_fijo.Checked);
                string Pieritema_figurado = regresabit(cb_Pieritema_figurado.Checked);
                string Piexantema_simple = regresabit(cb_Piexantema_simple.Checked);
                string Piotras = regresabit(cb_Piotras.Checked);
                string Piotras1 = txt_Piotras1.Text;

                consulta = " INSERT INTO Exploracion_Fisica " +
                            " (Expediente " +
                            " ,peso " +
                            " ,talla " +
                            " ,diastolica " +
                            " ,sistolica " +
                            " ,temperatura " +
                            " ,Eninguno " +
                            " ,Eojeras " +
                            " ,Elengua_geografica " +
                            " ,Elinea_de_deni_morgan " +
                            " ,Efascia_adenoidea " +
                            " ,Mnormal " +
                            " ,Mpalida " +
                            " ,Mhiperemica " +
                            " ,Sno_tiene " +
                            " ,Spurulenta " +
                            " ,Smucosa " +
                            " ,Shialina " +
                            " ,Cnormales " +
                            " ,Cobstructivos " +
                            " ,Chipertroficos " +
                            " ,Bnormal " +
                            " ,Bcaries_dentales " +
                            " ,Bdescarga_retronasal " +
                            " ,Anormales " +
                            " ,Ano_tiene " +
                            " ,Ahipertrofica " +
                            " ,Agrado_de_hipertrofia " +
                            " ,Dnormal " +
                            " ,Dotitis_serosa " +
                            " ,Dpurulenta " +
                            " ,Dexterna " +
                            " ,Dperforacion " +
                            " ,Inormal " +
                            " ,Iotitis_serosa " +
                            " ,Ipurulenta " +
                            " ,Iexterna " +
                            " ,Iperforacion " +
                            " ,Anormal " +
                            " ,Aotitis_serosa " +
                            " ,Apurulenta " +
                            " ,Aexterna " +
                            " ,Aperforacion " +
                            " ,Cnormal " +
                            " ,Cgranulosas " +
                            " ,Cotros " +
                            " ,Cotros1 " +
                            " ,Eotros " +
                            " ,Eotros1 " +
                            " ,Cunormal " +
                            " ,Cuadenopatias " +
                            " ,Cuotros " +
                            " ,Cuotros1 " +
                            " ,Fnormal " +
                            " ,Fquilla " +
                            " ,Fescabado " +
                            " ,Asibilancias " +
                            " ,Arudeza " +
                            " ,Abroncoarbeolarios " +
                            " ,Agruesos " +
                            " ,Pnormal " +
                            " ,Pmatidez " +
                            " ,Ptimpanismo " +
                            " ,Arnormal " +
                            " ,Aranormal " +
                            " ,Arrazon_anormal " +
                            " ,Silverman " +
                            " ,Abnormal " +
                            " ,Abanormal " +
                            " ,Abmegalias " +
                            " ,Abmegalias1 " +
                            " ,Abdolor " +
                            " ,Abdolor1 " +
                            " ,Abperistalsis " +
                            " ,Abperistalsis1 " +
                            " ,Gnormales " +
                            " ,Ganormales " +
                            " ,Ganormales1 " +
                            " ,Enormales " +
                            " ,Eanormales " +
                            " ,Eanormales1 " +
                            " ,Pinormal " +
                            " ,Pieczema " +
                            " ,Piurticaria " +
                            " ,Piangioedema " +
                            " ,Piprurigo " +
                            " ,Pieritema_fijo " +
                            " ,Pieritema_figurado " +
                            " ,Piexantema_simple " +
                            " ,Piotras " +
                            " ,Piotras1) " +
                            "  VALUES " +
                            " (" + Expediente + " " +
                            " , " + peso + " " +
                            " , " + talla + " " +
                            " , " + diastolica + " " +
                            " , " + sistolica + " " +
                            " , " + temperatura + " " +
                            " , " + Eninguno + " " +
                            " , " + Eojeras + " " +
                            " , " + Elengua_geografica + " " +
                            " , " + Elinea_de_deni_morgan + " " +
                            " , " + Efascia_adenoidea + " " +
                            " , " + Mnormal + " " +
                            " , " + Mpalida + " " +
                            " , " + Mhiperemica + " " +
                            " , " + Sno_tiene + " " +
                            " , " + Spurulenta + " " +
                            " , " + Smucosa + " " +
                            " , " + Shialina + " " +
                            " , " + Cnormales + " " +
                            " , " + Cobstructivos + " " +
                            " , " + Chipertroficos + " " +
                            " , " + Bnormal + " " +
                            " , " + Bcaries_dentales + " " +
                            " , " + Bdescarga_retronasal + " " +
                            " , " + Anormales + " " +
                            " , " + Ano_tiene + " " +
                            " , " + Ahipertrofica + " " +
                            " , " + Agrado_de_hipertrofia + " " +
                            " , " + Dnormal + " " +
                            " , " + Dotitis_serosa + " " +
                            " , " + Dpurulenta + " " +
                            " , " + Dexterna + " " +
                            " , " + Dperforacion + " " +
                            " , " + Inormal + " " +
                            " , " + Iotitis_serosa + " " +
                            " , " + Ipurulenta + " " +
                            " , " + Iexterna + " " +
                            " , " + Iperforacion + " " +
                            " , " + Anormal + " " +
                            " , " + Aotitis_serosa + " " +
                            " , " + Apurulenta + " " +
                            " , " + Aexterna + " " +
                            " , " + Aperforacion + " " +
                            " , " + Cnormal + " " +
                            " , " + Cgranulosas + " " +
                            " , " + Cotros + " " +
                            " , '" + Cotros1 + "' " +
                            " , " + Eotros + " " +
                            " , '" + Eotros1 + "' " +
                            " , " + Cunormal + " " +
                            " , " + Cuadenopatias + " " +
                            " , " + Cuotros + " " +
                            " , '" + Cuotros1 + "' " +
                            " , " + Fnormal + " " +
                            " , " + Fquilla + " " +
                            " , " + Fescabado + " " +
                            " , " + Asibilancias + " " +
                            " , " + Arudeza + " " +
                            " , " + Abroncoarbeolarios + " " +
                            " , " + Agruesos + " " +
                            " , " + Pnormal + " " +
                            " , " + Pmatidez + " " +
                            " , " + Ptimpanismo + " " +
                            " , " + Arnormal + " " +
                            " , " + Aranormal + " " +
                            " , '" + Arrazon_anormal + "' " +
                            " , " + Silverman + " " +
                            " , " + Abnormal + " " +
                            " , " + Abanormal + " " +
                            " , " + Abmegalias + " " +
                            " , '" + Abmegalias1 + "' " +
                            " , " + Abdolor + " " +
                            " , '" + Abdolor1 + "' " +
                            " , " + Abperistalsis + " " +
                            " , '" + Abperistalsis1 + "' " +
                            " , " + Gnormales + " " +
                            " , " + Ganormales + " " +
                            " , '" + Ganormales1 + "' " +
                            " , " + Enormales + " " +
                            " , " + Eanormales + " " +
                            " , '" + Eanormales1 + "' " +
                            " , " + Pinormal + " " +
                            " , " + Pieczema + " " +
                            " , " + Piurticaria + " " +
                            " , " + Piangioedema + " " +
                            " , " + Piprurigo + " " +
                            " , " + Pieritema_fijo + " " +
                            " , " + Pieritema_figurado + " " +
                            " , " + Piexantema_simple + " " +
                            " , " + Piotras + " " +
                            " , '" + Piotras1 + "') ";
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
    public void actulizar_ExploracionFisica(string expediente)
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "";
                string Expediente = expediente;
                string peso = "0";
                if (txt_peso.Text != "") { peso = txt_peso.Text; }
                string talla = "0";
                if (txt_talla.Text != "") { talla = txt_talla.Text; }
                string diastolica = "0";
                if (txt_tarterial.Text != "") { diastolica = txt_tarterial.Text; }
                string sistolica = "0";
                if (txt_tarterial2.Text != "") { sistolica = txt_tarterial2.Text; }
                string temperatura = "0";
                if (txt_temp.Text != "") { temperatura = txt_temp.Text; }

                string Eninguno = regresabit(cb_ninguno.Checked);
                string Eojeras = regresabit(cb_ojeras.Checked);
                string Elengua_geografica = regresabit(cb_ldenimorgan.Checked);
                string Elinea_de_deni_morgan = regresabit(cb_lengeogarfica.Checked);
                string Efascia_adenoidea = regresabit(cb_fasiaadenoidea.Checked);

                string Mnormal = regresabit(cb_Mnormal.Checked);
                string Mpalida = regresabit(cb_Mpalida.Checked);
                string Mhiperemica = regresabit(cb_Mhiperemica.Checked);

                string Sno_tiene = regresabit(cb_Sno_tiene.Checked);
                string Spurulenta = regresabit(cb_Spurulenta.Checked);
                string Smucosa = regresabit(cb_Smucosa.Checked);
                string Shialina = regresabit(cb_Shialina.Checked);

                string Cnormales = regresabit(cb_Cnormales.Checked);
                string Cobstructivos = regresabit(cb_Cobstructivos.Checked);
                string Chipertroficos = regresabit(cb_Chipertroficos.Checked);

                string Bnormal = regresabit(cb_Bnormal.Checked);
                string Bcaries_dentales = regresabit(cb_Bcaries_dentales.Checked);
                string Bdescarga_retronasal = regresabit(cb_Bdescarga_retronasal.Checked);

                string Anormales = "0";
                string Ano_tiene = "0";
                string Ahipertrofica = "0";
                string Agrado_de_hipertrofia = "";

                switch (rbl_amigadalas.SelectedIndex)
                {
                    case 0:
                        Anormales = "1";
                        break;
                    case 1:
                        Ano_tiene = "1";
                        break;
                    case 2:
                        Ahipertrofica = "1";
                        break;
                }
                Agrado_de_hipertrofia = ddl_Agrado_de_hipertrofia.SelectedValue;

                string Dnormal = regresabit(cb_Dnormal.Checked);
                string Dotitis_serosa = regresabit(cb_Dotitis_serosa.Checked);
                string Dpurulenta = regresabit(cb_Dpurulenta.Checked);
                string Dexterna = regresabit(cb_Dexterna.Checked);
                string Dperforacion = regresabit(cb_Dperforacion.Checked);

                string Inormal = regresabit(cb_Inormal.Checked);
                string Iotitis_serosa = regresabit(cb_Iotitis_serosa.Checked);
                string Ipurulenta = regresabit(cb_Ipurulenta.Checked);
                string Iexterna = regresabit(cb_Iexterna.Checked);
                string Iperforacion = regresabit(cb_Iperforacion.Checked);

                string Anormal = regresabit(cb_Anormal.Checked);
                string Aotitis_serosa = regresabit(cb_Aotitis_serosa.Checked);
                string Apurulenta = regresabit(cb_Apurulenta.Checked);
                string Aexterna = regresabit(cb_Aexterna.Checked);
                string Aperforacion = regresabit(cb_Aperforacion.Checked);

                string Cnormal = regresabit(cb_Cnormal.Checked);
                string Cgranulosas = regresabit(cb_Cgranulosas.Checked);
                string Cotros = regresabit(cb_Cotros.Checked);
                string Cotros1 = txt_Cotros1.Text;

                string Eotros = regresabit(cb_Eotros.Checked);
                string Eotros1 = txt_Eotros1.Text;

                string Cunormal = regresabit(cb_Cunormal.Checked);
                string Cuadenopatias = regresabit(cb_Cuadenopatias.Checked);
                string Cuotros = regresabit(cb_Cuotros.Checked);
                string Cuotros1 = txt_Cuotros1.Text;

                string Fnormal = "0";
                string Fquilla = "0";
                string Fescabado = "0";

                switch (rbl_forma.SelectedIndex)
                {
                    case 0:
                        Fnormal = "1";
                        break;
                    case 1:
                        Fquilla = "1";
                        break;
                    case 2:
                        Fescabado = "1";
                        break;
                }

                string Asibilancias = regresabit(cb_Asibilancias.Checked);
                string Arudeza = regresabit(cb_Arudeza.Checked);

                string Abroncoarbeolarios = regresabit(cb_Abroncoarbeolarios.Checked);
                string Agruesos = regresabit(cb_Agruesos.Checked);

                string Pnormal = "0";
                string Pmatidez = "0";
                string Ptimpanismo = "0";

                switch (rbl_percusion.SelectedIndex)
                {
                    case 0:
                        Pnormal = "1";
                        break;
                    case 1:
                        Pmatidez = "1";
                        break;
                    case 2:
                        Ptimpanismo = "1";
                        break;
                }

                string Arnormal = "0";
                string Aranormal = "0";

                if (rbl_area_cardiaca.SelectedIndex == 1)
                {
                    Arnormal = "1";
                }
                else
                {
                    Aranormal = "1";
                }

                string Arrazon_anormal = txt_Arrazon_anormal.Text;

                string Silverman = "0";
                Silverman = ddlsilverman.SelectedValue;

                string Abnormal = "0";
                string Abanormal = "0";

                if (rblabdmen.SelectedIndex == 1)
                {
                    Abnormal = "1";
                }
                else
                {
                    Abanormal = "1";
                }
                string Abmegalias = regresabit(cb_Abmegalias.Checked);
                string Abmegalias1 = txt_Abmegalias1.Text;
                string Abdolor = regresabit(cb_Abdolor.Checked);
                string Abdolor1 = txt_Abdolor1.Text;
                string Abperistalsis = regresabit(cb_Abdolor.Checked);
                string Abperistalsis1 = txt_Abperistalsis1.Text;

                string Gnormales = "0";
                string Ganormales = "0";

                if (rblgenitales.SelectedIndex == 1)
                {
                    Gnormales = "1";
                }
                else
                {
                    Ganormales = "1";
                }

                string Ganormales1 = txt_Ganormales1.Text;

                string Enormales = "0";
                string Eanormales = "0";

                if (rblextremidades.SelectedIndex == 1)
                {
                    Enormales = "1";
                }
                else
                {
                    Eanormales = "1";
                }

                string Eanormales1 = txt_Eanormales1.Text;

                string Pinormal = regresabit(cb_Pinormal.Checked);
                string Pieczema = regresabit(cb_Pieczema.Checked);
                string Piurticaria = regresabit(cb_Piurticaria.Checked);
                string Piangioedema = regresabit(cb_Piangioedema.Checked);
                string Piprurigo = regresabit(cb_Piprurigo.Checked);
                string Pieritema_fijo = regresabit(cb_Pieritema_fijo.Checked);
                string Pieritema_figurado = regresabit(cb_Pieritema_figurado.Checked);
                string Piexantema_simple = regresabit(cb_Piexantema_simple.Checked);
                string Piotras = regresabit(cb_Piotras.Checked);
                string Piotras1 = txt_Piotras1.Text;
                consulta = "UPDATE Exploracion_Fisica SET " +
                            " peso = " + peso.Replace(",", ".") +
                            ",talla = " + talla +
                            ",diastolica = " + diastolica +
                            ",sistolica = " + sistolica +
                            ",temperatura = " + temperatura +
                            ",Eninguno = " + Eninguno +
                            ",Eojeras = " + Eojeras +
                            ",Elengua_geografica = " + Elengua_geografica +
                            ",Elinea_de_deni_morgan = " + Elinea_de_deni_morgan +
                            ",Efascia_adenoidea = " + Efascia_adenoidea +
                            ",Mnormal = " + Mnormal +
                            ",Mpalida = " + Mpalida +
                            ",Mhiperemica = " + Mhiperemica +
                            ",Sno_tiene = " + Sno_tiene +
                            ",Spurulenta = " + Spurulenta +
                            ",Smucosa = " + Smucosa +
                            ",Shialina = " + Shialina +
                            ",Cnormales = " + Cnormales +
                            ",Cobstructivos = " + Cobstructivos +
                            ",Chipertroficos = " + Chipertroficos +
                            ",Bnormal = " + Bnormal +
                            ",Bcaries_dentales = " + Bcaries_dentales +
                            ",Bdescarga_retronasal = " + Bdescarga_retronasal +
                            ",Anormales = " + Anormales +
                            ",Ano_tiene = " + Ano_tiene +
                            ",Ahipertrofica = " + Ahipertrofica +
                            ",Agrado_de_hipertrofia = " + Agrado_de_hipertrofia +
                            ",Dnormal = " + Dnormal +
                            ",Dotitis_serosa = " + Dotitis_serosa +
                            ",Dpurulenta = " + Dpurulenta + "" +
                            ",Dexterna = " + Dexterna +
                            ",Dperforacion = " + Dperforacion +
                            ",Inormal = " + Inormal +
                            ",Iotitis_serosa = " + Iotitis_serosa +
                            ",Ipurulenta = " + Ipurulenta +
                            ",Iexterna = " + Iexterna +
                            ",Iperforacion = " + Iperforacion +
                            ",Anormal = " + Anormal +
                            ",Aotitis_serosa = " + Aotitis_serosa +
                            ",Apurulenta = " + Apurulenta +
                            ",Aexterna = " + Aexterna +
                            ",Aperforacion = " + Aperforacion +
                            ",Cnormal = " + Cnormal +
                            ",Cgranulosas = " + Cgranulosas +
                            ",Cotros = " + Cotros +
                            ",Cotros1 = '" + Cotros1 + "'" +
                            ",Eotros = " + Eotros +
                            ",Eotros1 = '" + Eotros1 + "'" +
                            ",Cunormal = " + Cunormal +
                            ",Cuadenopatias = " + Cuadenopatias +
                            ",Cuotros = " + Cuotros +
                            ",Cuotros1 = '" + Cuotros1 + "'" +
                            ",Fnormal = " + Fnormal +
                            ",Fquilla = " + Fquilla +
                            ",Fescabado = " + Fescabado +
                            ",Asibilancias = " + Asibilancias +
                            ",Arudeza = " + Arudeza +
                            ",Abroncoarbeolarios = " + Abroncoarbeolarios +
                            ",Agruesos = " + Agruesos +
                            ",Pnormal = " + Pnormal +
                            ",Pmatidez = " + Pmatidez +
                            ",Ptimpanismo = " + Ptimpanismo +
                            ",Arnormal = " + Arnormal +
                            ",Aranormal = " + Aranormal +
                            ",Arrazon_anormal = '" + Arrazon_anormal + "'" +
                            ",Silverman = " + Silverman +
                            ",Abnormal = " + Abnormal +
                            ",Abanormal = " + Abanormal +
                            ",Abmegalias = " + Abmegalias +
                            ",Abmegalias1 = '" + Abmegalias1 + "'" +
                            ",Abdolor = " + Abdolor +
                            ",Abdolor1 = '" + Abdolor1 + "'" +
                            ",Abperistalsis = " + Abperistalsis +
                            ",Abperistalsis1 = '" + Abperistalsis1 + "'" +
                            ",Gnormales = " + Gnormales +
                            ",Ganormales = " + Ganormales +
                            ",Ganormales1 = '" + Ganormales1 + "'" +
                            ",Enormales = " + Enormales +
                            ",Eanormales = " + Eanormales +
                            ",Eanormales1 = '" + Eanormales1 + "'" +
                            ",Pinormal = " + Pinormal +
                            ",Pieczema = " + Pieczema +
                            ",Piurticaria = " + Piurticaria +
                            ",Piangioedema = " + Piangioedema +
                            ",Piprurigo = " + Piprurigo +
                            ",Pieritema_fijo = " + Pieritema_fijo +
                            ",Pieritema_figurado = " + Pieritema_figurado +
                            ",Piexantema_simple = " + Piexantema_simple +
                            ",Piotras = " + Piotras +
                            ",Piotras1 = '" + Piotras1 + "' Where Expediente=" + expediente;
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

            if (verificarExploracionFisica(exp))
            {
                //llamar Actualizar actulizarevolucion()
                actulizar_ExploracionFisica(exp);
            }
            else
            {
                //llamar insertar guardarevolucion()
                guardar_ExploracionFisica(exp);
            }
        }
    }
    public void guardarCerrar()
    {
        if (Session["exp"] != null)
        {
            string exp = Session["exp"].ToString();

            if (verificarExploracionFisica(exp))
            {
                //llamar Actualizar actulizarevolucion()
                actulizar_ExploracionFisica(exp);
            }
            else
            {
                //llamar insertar guardarevolucion()
                guardar_ExploracionFisica(exp);
            }
        }
    }

    public Boolean verificarExploracionFisica(string exp)
    {
        Boolean expGuardado = false;
        //Verificar si el expediente ya existe en Sintomas_principales 
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string consulta = "select Expediente from Exploracion_Fisica where Expediente=" + exp;
                using (SqlCommand command = new SqlCommand(consulta, con))
                {
                    con.Open();
                    if (command.ExecuteScalar().ToString() == exp)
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

    protected void cb_ninguno_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_ninguno.Checked)
        {
            cb_ojeras.Checked = false;
            cb_ldenimorgan.Checked = false;
            cb_lengeogarfica.Checked = false;
            cb_fasiaadenoidea.Checked = false;
        }
    }
    protected void cb_ojeras_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_ojeras.Checked)
        {
            cb_ninguno.Checked = false;
        }
        else
        {
            verificarcbninguno();
        }
    }
    protected void cb_ldenimorgan_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_lengeogarfica.Checked)
        {
            cb_ninguno.Checked = false;
        }
        else
        {
            verificarcbninguno();
        }
    }
    protected void cb_lengeogarfica_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_lengeogarfica.Checked)
        {
            cb_ninguno.Checked = false;
        }
        else
        {
            verificarcbninguno();
        }
    }
    protected void cb_fasiaadenoidea_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_fasiaadenoidea.Checked)
        {
            cb_ninguno.Checked = false;
        }
        else
        {
            verificarcbninguno();
        }
    }
    public void verificarcbninguno()
    {
        if (!cb_ojeras.Checked && !cb_ldenimorgan.Checked && !cb_lengeogarfica.Checked && !cb_fasiaadenoidea.Checked)
        {
            cb_ninguno.Checked = true;
        }
    }

    # region Checbox Mucosa
    protected void cb_Mnormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Mnormal.Checked)
        {
            cb_Mpalida.Checked = false;
            cb_Mhiperemica.Checked = false;
        }
    }
    protected void cb_Mpalida_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Mpalida.Checked)
        {
            cb_Mnormal.Checked = false;
        }
        else
        { if (!cb_Mhiperemica.Checked) cb_Mnormal.Checked = true; }
    }
    protected void cb_Mhiperemica_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Mhiperemica.Checked)
        {
            cb_Mnormal.Checked = false;
        }
        else
        { if (!cb_Mpalida.Checked) cb_Mnormal.Checked = true; }
    }
    #endregion

    # region Checbox Secrecion
    protected void cb_Sno_tiene_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Sno_tiene.Checked)
        {
            cb_Spurulenta.Checked = false;
            cb_Smucosa.Checked = false;
            cb_Shialina.Checked = false;
        }
    }
    protected void cb_Spurulenta_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Spurulenta.Checked)
        {
            cb_Sno_tiene.Checked = false;
        }

    }
    protected void cb_Smucosa_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Smucosa.Checked)
        {
            cb_Sno_tiene.Checked = false;
        }

    }
    protected void cb_Shialina_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Shialina.Checked)
        {
            cb_Sno_tiene.Checked = false;
        }

    }
    #endregion

    # region Checbox Cornetes
    protected void cb_Cnormales_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cnormales.Checked)
        {
            cb_Cobstructivos.Checked = false;
            cb_Chipertroficos.Checked = false;
        }
        else { vercb_Cnormales(); }
    }
    protected void cb_Cobstructivos_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cobstructivos.Checked)
        {
            cb_Cnormales.Checked = false;
        }
        else { vercb_Cnormales(); }
    }
    protected void cb_Chipertroficos_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Chipertroficos.Checked)
        {
            cb_Cnormales.Checked = false;
        }
        else { vercb_Cnormales(); }
    }
    public void vercb_Cnormales()
    {
        if (!cb_Chipertroficos.Checked && !cb_Cobstructivos.Checked)
        {
            cb_Cnormales.Checked = true;

        }
    }
    #endregion

    # region Boca
    protected void cb_Bnormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Bnormal.Checked)
        {
            cb_Bcaries_dentales.Checked = false;
            cb_Bdescarga_retronasal.Checked = false;
        }
    }
    protected void cb_Bcaries_dentales_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Bcaries_dentales.Checked)
        {
            cb_Bnormal.Checked = false;
        }
        else
        { cbnormal(); }
    }
    protected void cb_Bdescarga_retronasal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Bdescarga_retronasal.Checked)
        {
            cb_Bnormal.Checked = false;
        }
        else
        { cbnormal(); }
    }
    public void cbnormal()
    {
        if (!cb_Bcaries_dentales.Checked && !cb_Bdescarga_retronasal.Checked)
        {
            cb_Bnormal.Checked = true;
        }
    }
    #endregion

    # region Checbox Oido Derecho
    protected void cb_Dnormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dnormal.Checked)
        {
            cb_Dotitis_serosa.Checked = false;
            cb_Dpurulenta.Checked = false;
            cb_Dexterna.Checked = false;
            cb_Dperforacion.Checked = false;

            cb_Aotitis_serosa.Checked = false;
            cb_Apurulenta.Checked = false;
            cb_Aexterna.Checked = false;
            cb_Aperforacion.Checked = false;
        }
        if (cb_Dnormal.Checked && cb_Inormal.Checked) { cb_Anormal.Checked = true; }
    }
    protected void cb_Dotitis_serosa_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dotitis_serosa.Checked)
        {
            cb_Dnormal.Checked = false;
        }
        if (cb_Dotitis_serosa.Checked && cb_Iotitis_serosa.Checked)
        {
            cb_Aotitis_serosa.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Aotitis_serosa.Checked = false;

        }
    }
    protected void cb_Dpurulenta_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dpurulenta.Checked)
        {
            cb_Dnormal.Checked = false;
        }
        if (cb_Dpurulenta.Checked && cb_Ipurulenta.Checked)
        {
            cb_Apurulenta.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Apurulenta.Checked = false;

        }
    }
    protected void cb_Dexterna_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dexterna.Checked)
        {
            cb_Dnormal.Checked = false;
        }
        if (cb_Dexterna.Checked && cb_Iexterna.Checked)
        {
            cb_Aexterna.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {

            cb_Aexterna.Checked = false;


        }
    }
    protected void cb_Dperforacion_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Dperforacion.Checked)
        {
            cb_Dnormal.Checked = false;
        }
        if (cb_Dperforacion.Checked && cb_Iperforacion.Checked)
        {
            cb_Aperforacion.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Aperforacion.Checked = false;
        }
    }
    #endregion

    # region Checbox Oido Izquierdo
    protected void cb_Inormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Inormal.Checked)
        {
            cb_Iotitis_serosa.Checked = false;
            cb_Ipurulenta.Checked = false;
            cb_Iexterna.Checked = false;
            cb_Iperforacion.Checked = false;

            cb_Aotitis_serosa.Checked = false;
            cb_Apurulenta.Checked = false;
            cb_Aexterna.Checked = false;
            cb_Aperforacion.Checked = false;
        }
    }
    protected void cb_Iotitis_serosa_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Iotitis_serosa.Checked)
        {
            cb_Inormal.Checked = false;
        }
        if (cb_Dotitis_serosa.Checked && cb_Iotitis_serosa.Checked)
        {
            cb_Aotitis_serosa.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Aotitis_serosa.Checked = false;

        }
    }
    protected void cb_Ipurulenta_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Ipurulenta.Checked)
        {
            cb_Inormal.Checked = false;
        }
        if (cb_Dpurulenta.Checked && cb_Ipurulenta.Checked)
        {
            cb_Apurulenta.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {

            cb_Apurulenta.Checked = false;

        }
    }
    protected void cb_Iexterna_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Iexterna.Checked)
        {
            cb_Inormal.Checked = false;
        }
        else { }
        if (cb_Dexterna.Checked && cb_Iexterna.Checked)
        {
            cb_Aexterna.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Aexterna.Checked = false;
        }
    }
    protected void cb_Iperforacion_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Iperforacion.Checked)
        {
            cb_Inormal.Checked = false;
        }
        if (cb_Dperforacion.Checked && cb_Iperforacion.Checked)
        {
            cb_Aperforacion.Checked = true;
            cb_Anormal.Checked = false;
        }
        else
        {
            cb_Aperforacion.Checked = false;
        }
    }
    #endregion

    # region Checbox Ambos
    protected void cb_Anormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Anormal.Checked)
        {
            cb_Aotitis_serosa.Checked = false;
            cb_Apurulenta.Checked = false;
            cb_Aexterna.Checked = false;
            cb_Aperforacion.Checked = false;
            cb_Anormal.Checked = true;
            cb_Dnormal.Checked = true;
            cb_Inormal.Checked = true;
            cb_Inormal_CheckedChanged(sender, e);
            cb_Dnormal_CheckedChanged(sender, e);
        }
    }
    protected void cb_Aotitis_serosa_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Aotitis_serosa.Checked)
        {
            cb_Anormal.Checked = false;
            cb_Dnormal.Checked = false;
            cb_Inormal.Checked = false;
            cb_Dotitis_serosa.Checked = true; cb_Iotitis_serosa.Checked = true;
        }
        else { cb_Dotitis_serosa.Checked = false; cb_Iotitis_serosa.Checked = false; }
    }
    protected void cb_Apurulenta_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Apurulenta.Checked)
        {
            cb_Anormal.Checked = false;
            cb_Bnormal.Checked = false;
            cb_Inormal.Checked = false;
            cb_Ipurulenta.Checked = true; cb_Dpurulenta.Checked = true;
        }
        else { cb_Ipurulenta.Checked = false; cb_Dpurulenta.Checked = false; }
    }
    protected void cb_Aexterna_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Aexterna.Checked)
        {
            cb_Anormal.Checked = false;
            cb_Bnormal.Checked = false;
            cb_Inormal.Checked = false;
            cb_Dexterna.Checked = true; cb_Iexterna.Checked = true;
        }
        else { cb_Dexterna.Checked = false; cb_Iexterna.Checked = false; }
    }
    protected void cb_Aperforacion_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Aperforacion.Checked)
        {
            cb_Anormal.Checked = false;
            cb_Bnormal.Checked = false;
            cb_Inormal.Checked = false;
            cb_Iperforacion.Checked = true; cb_Dperforacion.Checked = true;
        }
        else { cb_Iperforacion.Checked = false; cb_Dperforacion.Checked = false; }
    }
    #endregion

    # region Checbox Ojos Conjuntivitis
    protected void cb_Cnormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cnormal.Checked)
        {
            cb_Cgranulosas.Checked = false;
            cb_Cotros.Checked = false;
        }
    }
    protected void cb_Cgranulosas_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cgranulosas.Checked)
        {
            cb_Cnormal.Checked = false;
        }
        else { vercbcnormal(); }
    }
    protected void cb_Cotros_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cotros.Checked)
        {
            cb_Cnormal.Checked = false;
            txt_Cotros1.ReadOnly = false;
            txt_Cotros1.Focus();
        }
        else { vercbcnormal(); txt_Cotros1.ReadOnly = true; }
    }
    public void vercbcnormal()
    {
        if (!cb_Cotros.Checked && !cb_Cgranulosas.Checked)
        {
            cb_Cnormal.Checked = true;
        }
    }
    #endregion

    # region Checbox Otros
    protected void cb_Eotros_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Eotros.Checked)
        {
            txt_Eotros1.ReadOnly = false;
            txt_Eotros1.Focus();
        }
        else { txt_Eotros1.ReadOnly = true; txt_Eotros1.Text = ""; }
    }
    #endregion

    # region Piel

    protected void cb_Pinormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Pinormal.Checked)
        {
            cb_Pieczema.Checked = false;
            cb_Piurticaria.Checked = false;
            cb_Piangioedema.Checked = false;
            cb_Piprurigo.Checked = false;
            cb_Pieritema_fijo.Checked = false;
            cb_Pieritema_figurado.Checked = false;
            cb_Piexantema_simple.Checked = false;
            cb_Piotras.Checked = false;
        }
    }
    protected void cb_Pieczema_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Pieczema.Checked)
        {
            cb_Pinormal.Checked = false;
        }

    }
    protected void cb_Piurticaria_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Piurticaria.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Piangioedema_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Piangioedema.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Piprurigo_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Piprurigo.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Pieritema_fijo_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Pieritema_fijo.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Pieritema_figurado_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Pieritema_figurado.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Piexantema_simple_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Piexantema_simple.Checked)
        {
            cb_Pinormal.Checked = false;
        }
    }
    protected void cb_Piotras_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Piotras.Checked)
        {
            cb_Pinormal.Checked = false;
            txt_Piotras1.ReadOnly = false;
            txt_Piotras1.Focus();
        }
        else
        {
            txt_Piotras1.ReadOnly = true;
            txt_Piotras1.Text = "";
        }
    }
    #endregion

    protected void rbl_amigadalas_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbl_amigadalas.SelectedIndex == 2)
        {
            ddl_Agrado_de_hipertrofia.Enabled = true;
            ddl_Agrado_de_hipertrofia.Focus();
            ddl_Agrado_de_hipertrofia.SelectedIndex = 1;
        }
        else
        {
            ddl_Agrado_de_hipertrofia.SelectedIndex = 0;
            ddl_Agrado_de_hipertrofia.Enabled = false;
        }
    }

    # region Checbox Cuello
    protected void cb_Cunormal_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cunormal.Checked)
        {
            cb_Cuadenopatias.Checked = false;
            cb_Cuotros.Checked = false;
        }

    }
    protected void cb_Cuadenopatias_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cuadenopatias.Checked)
        {
            cb_Cunormal.Checked = false;
        }
        else { cbcuello(); }
    }
    protected void cb_Cuotros_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Cuotros.Checked)
        {
            cb_Cunormal.Checked = false;
            txt_Cuotros1.ReadOnly = false;
            txt_Cuotros1.Focus();
        }
        else { cbcuello(); txt_Cuotros1.Text = ""; txt_Cuotros1.ReadOnly = true; }
    }
    public void cbcuello()
    {
        if (!cb_Cuadenopatias.Checked && !cb_Cuotros.Checked)
        {
            cb_Cunormal.Checked = true;
        }
    }
    #endregion

    protected void rbl_area_cardiaca_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbl_area_cardiaca.SelectedIndex == 1)
        {
            txt_Arrazon_anormal.Enabled = true;
            txt_Arrazon_anormal.Focus();
        }
        else
        {
            txt_Arrazon_anormal.Text = "";
            txt_Arrazon_anormal.Enabled = false;
        }
    }

    # region Checbox Abdómen
    protected void rblabdmen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblabdmen.SelectedIndex == 1)
        {
            cb_Abmegalias.Enabled = true;
            cb_Abdolor.Enabled = true;
            cb_Abperistalsis.Enabled = true;
        }
        else
        {
            cb_Abmegalias.Checked = false;
            cb_Abmegalias.Enabled = false;
            txt_Abmegalias1.Text = "";
            txt_Abmegalias1.Enabled = false;
            //txt_Abmegalias1.BackColor=System.Drawing.Color.LightGray;
            cb_Abdolor.Checked = false;
            cb_Abdolor.Enabled = false;
            txt_Abdolor1.Text = "";
            txt_Abdolor1.Enabled = false;
            cb_Abperistalsis.Checked = false;
            cb_Abperistalsis.Enabled = false;
            txt_Abperistalsis1.Text = "";
            txt_Abperistalsis1.Enabled = false;
        }
    }
    protected void cb_Abmegalias_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Abmegalias.Checked)
        {
            txt_Abmegalias1.Enabled = true;
            txt_Abmegalias1.Focus();
        }
        else
        {
            txt_Abmegalias1.Enabled = false;
            txt_Abmegalias1.Text = "";
        }
    }
    protected void cb_Abdolor_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Abdolor.Checked)
        {
            txt_Abdolor1.Enabled = true;
            txt_Abdolor1.Focus();
        }
        else
        {
            txt_Abdolor1.Enabled = false;
            txt_Abdolor1.Text = "";
        }
    }
    protected void cb_Abperistalsis_CheckedChanged(object sender, EventArgs e)
    {
        if (cb_Abperistalsis.Checked)
        {
            txt_Abperistalsis1.Enabled = true;
            txt_Abperistalsis1.Focus();
        }
        else
        {
            txt_Abperistalsis1.Enabled = false;
            txt_Abperistalsis1.Text = "";
        }
    }
    #endregion

    protected void rblgenitales_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblgenitales.SelectedIndex == 1)
        {
            txt_Ganormales1.Enabled = true;
            txt_Ganormales1.Focus();
        }
        else
        {
            txt_Ganormales1.Text = "";
            txt_Ganormales1.Enabled = false;
        }
    }
    protected void rblextremidades_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rblextremidades.SelectedIndex == 1)
        {
            txt_Eanormales1.Enabled = true;
            txt_Eanormales1.Focus();
        }
        else
        {
            txt_Eanormales1.Text = "";
            txt_Eanormales1.Enabled = false;
        }
    }
}