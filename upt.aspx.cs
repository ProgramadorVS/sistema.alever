using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data.SqlClient;
using System.Configuration;
using System.Data;



public partial class upt1_EdadConsulta : System.Web.UI.Page
{

    protected void btnEdadConsulta_Click(object sender, EventArgs e)
    {
        // aqui jalar todos los datos de Notas_Evolucion y actualizar uno a uno el campo edadConsulta
        string xsql = "";
        string xEdad = "";
        string xFecha;
        string xExpediente = "";
        int x = 0;

        xsql = "SELECT d.Expediente, Convert(nvarchar,d.tFnac,103) as tFnac, Convert(nvarchar,n.TFecha,103) as TFecha,n.NFecha";
        xsql +=" FROM Notas_Evolucion n join Datos_generales d on n.Expediente=d.Expediente order by Expediente";


        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();
            
            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {



                for (int i = 0; i < datos.Rows.Count; i++)
                {


                    // convertir la edad en decimal Ejemplo 10 años 0 meses 0 dias  = 10
                    DateTime xfecha1 = DateTime.ParseExact(datos.Rows[i]["tFnac"].ToString(),"dd/MM/yyyy", null);
                    DateTime xfecha2 = DateTime.ParseExact(datos.Rows[i]["TFecha"].ToString(),"dd/MM/yyyy",null);
                    TimeSpan dias = xfecha2.Subtract(xfecha1);

                    float xaños = (float)dias.Days / 365;
                    

                    xExpediente = datos.Rows[i]["Expediente"].ToString();
                    xFecha = datos.Rows[i]["TFecha"].ToString();

                    xEdad = new clinica().calcularEdad( xFecha,datos.Rows[i]["tFnac"].ToString());
                    xsql = "UPDATE Notas_Evolucion SET edadactual='" + xEdad + "',edadactualdecimal='" + xaños + "' WHERE Expediente='" + xExpediente + "' AND NFecha='" + datos.Rows[i]["Nfecha"].ToString() + "'";
                    datos cl = new datos();
                    try { 
                    x = cl.EjecutaComando(xsql);
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }

                    
                }
            }
        }

        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }
        ///////

    }

    protected void btnResultadosTablas_Click(object sender, EventArgs e)
    {
        // aqui jalar todos los datos de Notas_Evolucion y actualizar uno a uno el campo edadConsulta
        string xsql = "";
        string xEdad = "";
        string xFecha;
        string xExpediente = "";
        int x = 0;

        xsql = "SELECT        DG.Expediente, convert(varchar,DG.tFnac,103) as tFnac, convert(varchar,RE.FechaCaptura,103) as TFecha, RE.edadactual";
        xsql = xsql + ",DG.sexo,RE.lige,RE.liga,RE.ligm,RE.ligg,RE.BHemoglobina,RE.Bleucositos,RE.Beoscinofilos,RE.Bneutros";
        xsql = xsql + " FROM          Datos_generales AS DG INNER JOIN";
        xsql = xsql + " Resultados_Examenes AS RE ON DG.Expediente = RE.Expediente";
        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {
            string xsexo = "";


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();
            //SqlDataReader datos2 = new SqlDataReader();
            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {
                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    if (datos.Rows[i]["sexo"].ToString() == "True" || datos.Rows[i]["sexo"].ToString() == "1" || datos.Rows[i]["sexo"].ToString() == "true")
                    {
                        xsexo = "MASCULINO";
                    }
                    else
                    {
                        xsexo = "FEMENINO";
                    }

                    xExpediente = datos.Rows[i]["Expediente"].ToString();
                    xFecha = datos.Rows[i]["TFecha"].ToString(); // fecha captura

                    xEdad = new clinica().calcularEdad(xFecha, datos.Rows[i]["tFnac"].ToString());
                    xsql = "UPDATE Resultados_Examenes SET edadactual='" + xEdad + "' ";
                    xsql = xsql + ",lige1='" + PonIGE(datos.Rows[i]["Lige"].ToString(), xsexo, xEdad) + "'";
                    xsql = xsql + ",liga1='" + PonIGA(datos.Rows[i]["Liga"].ToString(), xsexo, xEdad) + "'";
                    xsql = xsql + ",ligm1='" + PonIGM(datos.Rows[i]["Ligm"].ToString(), xsexo, xEdad) + "'";
                    xsql = xsql + ",ligg1='" + PonIGG(datos.Rows[i]["Ligg"].ToString(), xsexo, xEdad) + "'";

                    xsql = xsql + ",BHemoglobina1='" + ponervalor(datos.Rows[i]["BHemoglobina"].ToString()) + "'";
                    xsql = xsql + ",Bleucositos1='" + ponervalor2(datos.Rows[i]["Bleucositos"].ToString()) + "'";
                    xsql = xsql + ",Beoscinofilos1='" + ponervalor3(datos.Rows[i]["Beoscinofilos"].ToString()) + "'";
                    xsql = xsql + ",Bneutros1='" + ponervalor4(datos.Rows[i]["Bneutros"].ToString()) + "'";

                    xsql = xsql + " WHERE Expediente='" + xExpediente + "'";
                    datos cl = new datos();
                   
                    try
                    {
                        x = cl.EjecutaComando(xsql);
                       
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message  + " " +  i;
                    }


                }
            }
        }

        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }
        ///////
    }

    
    // hemogoblina de 10 a 13.4: NORMAL
          protected string ponervalor(string valo) {
           
             float  valor = ChecaFloat(valo);

            string texto = "";
            if (valor == 0)
            {
                return "---";
            }
            if (valor < 10) {
                texto = "BAJOS";
            }
            if (valor >= 10 && valor <= 13.4) {
                texto = "NORMALES";
            }
            if (valor > 13.4) {
                texto = "ALTOS";
            }
          
              return texto;
        } 
   
    // leucocitos de 5000 a 10000: NORMALES
         protected string ponervalor2(string valo) {
             float valor = ChecaFloat(valo);
             string texto = "";
            if (valor == 0)
            {
                return "---";
            }
             if (valor < 5000) {
                texto = "BAJOS";
            }
            if (valor >= 5000 && valor <= 10000) {
                texto = "NORMALES";
            }
            if (valor > 10000) {
                texto = "ALTOS";
            }
           return texto;

        } 

    // Eoscinoilos de 0 a 200: NORMAL
        protected string ponervalor3(string valo) {
            float valor = ChecaFloat(valo);
            string texto = "";
           if (valor ==0)
           {
               return "---";
           }
            if (valor <= 200) {
                texto = "NORMALES";
            }
       
            if (valor > 200) {
                texto = "ALTOS";
            }
           
            return texto;
        } 


    // Neuros: de 2000 a 4000:NORMALES
       protected string ponervalor4(string valo) {
            string texto = "";
            float valor = ChecaFloat(valo);
            if (valor == 0)
            {
                return "---";
            }
            if (valor < 2000) {
                texto = "BAJOS";
            }
            if (valor >= 2000 && valor <= 4000) {
                texto = "NORMALES";
            }
            if (valor > 4000) {
                texto = "ALTOS";
            }
            return texto;

        } 

    // funciones para poner los valores de IG

    protected string PonIGE(string valo, string sexo, string edadcompleta)
    {
        float valor = ChecaFloat(valo);
       if (valor==0)
        {
            return "---";
       }
        string texto = "";
        // alert(edadcompleta.value);        
        string[] edad = edadcompleta.Split(default(string[]), StringSplitOptions.RemoveEmptyEntries);
        int a = 0;

        int m = 0;


        //Edad mas grande 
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

        if (a == 0 && m >= 0)
        {
            if (m >= 0 )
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
                if (valor >= 58 && valor <=97)
                {
                    texto = "NORMAL";
                }
                if (valor > 97)
                {
                    texto = "ALTOS";
                }
           
           
        } //FIN 

        //*******

      
       return texto;

    }
    protected string PonIGA(string valo, string sexo, string edadcompleta)
    {
        float valor = ChecaFloat(valo);
        if (valor == 0)
        {
            return "---";
        }
        string texto = "";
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
        if (a == 0 && m == 0 && d >= 1 && d <= 30)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 0.11)
                {
                    texto = "BAJOS";
                }
                if (valor == 0.11)
                {
                    texto = "NORMAL";
                }
                if (valor > 0.11)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 0.10)
                {
                    texto = "BAJOS";
                }
                if (valor == 0.10)
                {
                    texto = "NORMAL";
                }
                if (valor > 0.10)
                {
                    texto = "ALTOS";
                }
            }

        }

        // fin de 1 - 30 dias

        // de 31 - 182

        if (a == 0 && m >= 1 && m <= 6)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 0)
                {
                    texto = "BAJOS";
                }
                if (valor >= 0 && valor <= 40)
                {
                    texto = "NORMAL";
                }
                if (valor > 40)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 0)
                {
                    texto = "BAJOS";
                }
                if (valor >= 1 && valor <= 42)
                {
                    texto = "NORMAL";
                }
                if (valor > 42)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 31-182

        // de 183-365 dias


        if (a == 0 && m >= 6 && m <= 11)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 1)
                {
                    texto = "BAJOS";
                }
                if (valor >= 1 && valor <= 82)
                {
                    texto = "NORMAL";
                }
                if (valor > 82)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 6)
                {
                    texto = "BAJOS";
                }
                if (valor >= 6 && valor <= 68)
                {
                    texto = "NORMAL";
                }
                if (valor > 68)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin 183 - 365 dias


        // de 1-3 años
        if (a <= 3 && a >= 1)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 9)
                {
                    texto = "BAJOS";
                }
                if (valor >= 9 && valor <= 137)
                {
                    texto = "NORMAL";
                }
                if (valor > 137)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 15)
                {
                    texto = "BAJOS";
                }
                if (valor >= 15 && valor <= 111)
                {
                    texto = "NORMAL";
                }
                if (valor > 111)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 1-3 años

        // de 4-6 años

        //Edad de 4-6 años
        if (a <= 6 && a >= 4)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 44)
                {
                    texto = "BAJOS";
                }
                if (valor >= 44 && valor <= 187)
                {
                    texto = "NORMAL";
                }
                if (valor > 187)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 33)
                {
                    texto = "BAJOS";
                }
                if (valor >= 33 && valor <= 166)
                {
                    texto = "NORMAL";
                }
                if (valor > 166)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 4-6 años

        // de 7 - 9 años

        if (a <= 9 && a >= 7)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 58)
                {
                    texto = "BAJOS";
                }
                if (valor >= 58 && valor <= 204)
                {
                    texto = "NORMAL";
                }
                if (valor > 204)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 28)
                {
                    texto = "BAJOS";
                }
                if (valor >= 28 && valor <= 180)
                {
                    texto = "NORMAL";
                }
                if (valor > 180)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 7 - 9 

        // de 10 - 12 

        if (a >= 10 && a <= 12)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 46)
                {
                    texto = "BAJOS";
                }
                if (valor >= 46 && valor <= 218)
                {
                    texto = "NORMAL";
                }
                if (valor > 218)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 55)
                {
                    texto = "BAJOS";
                }
                if (valor >= 55 && valor <= 193)
                {
                    texto = "NORMAL";
                }
                if (valor > 193)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 10-12

        // de 13 - 15 años
        //Edad de 13-15 años
        if (a >= 13 && a <= 15)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 29)
                {
                    texto = "BAJOS";
                }
                if (valor >= 29 && valor <= 251)
                {
                    texto = "NORMAL";
                }
                if (valor > 251)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 62)
                {
                    texto = "BAJOS";
                }
                if (valor >= 62 && valor <= 241)
                {
                    texto = "NORMAL";
                }
                if (valor > 241)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 13-15 años 

        //Edad de 16-18 años
        if (a >= 16 && a <= 100)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 68)
                {
                    texto = "BAJOS";
                }
                if (valor >= 68 && valor <= 259)
                {
                    texto = "NORMAL";
                }
                if (valor > 259)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 69)
                {
                    texto = "BAJOS";
                }
                if (valor >= 69 && valor <= 262)
                {
                    texto = "NORMAL";
                }
                if (valor > 262)
                {
                    texto = "ALTOS";
                }
            }
        }
        return  texto;
    }
    protected string PonIGM(string valo, string sexo, string edadcompleta)
    {
        float valor = ChecaFloat(valo);
        if (valor == 0)
        {
            return "---";
        }
        string texto = "";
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
        if (a == 0 && m == 0 && d >= 1 && d <= 30)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 0)
                {
                    texto = "BAJOS";
                }
                if (valor >= 0 && valor <= 65)
                {
                    texto = "NORMAL";
                }
                if (valor > 65)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 1)
                {
                    texto = "BAJOS";
                }
                if (valor >= 1 && valor <= 57)
                {
                    texto = "NORMAL";
                }
                if (valor > 57)
                {
                    texto = "ALTOS";
                }
            }

        }

        // fin de 1 - 30 dias

        // de 31 - 182

        if (a == 0 && m >= 1 && m <= 6)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 31)
                {
                    texto = "BAJOS";
                }
                if (valor >= 31 && valor <= 182)
                {
                    texto = "NORMAL";
                }
                if (valor > 182)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 0)
                {
                    texto = "BAJOS";
                }
                if (valor >= 0 && valor <= 127)
                {
                    texto = "NORMAL";
                }
                if (valor > 127)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 31-182

        // de 183-365 dias


        if (a == 0 && m >= 6 && m <= 11)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 15)
                {
                    texto = "BAJOS";
                }
                if (valor >= 15 && valor <= 117)
                {
                    texto = "NORMAL";
                }
                if (valor > 117)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 0)
                {
                    texto = "BAJOS";
                }
                if (valor >= 0 && valor <= 130)
                {
                    texto = "NORMAL";
                }
                if (valor > 130)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin 183 - 365 dias


        // de 1-3 años
        if (a <= 3 && a >= 1)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 30)
                {
                    texto = "BAJOS";
                }
                if (valor >= 30 && valor <= 146)
                {
                    texto = "NORMAL";
                }
                if (valor > 146)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 35)
                {
                    texto = "BAJOS";
                }
                if (valor >= 35 && valor <= 184)
                {
                    texto = "NORMAL";
                }
                if (valor > 184)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 1-3 años

        // de 4-6 años

        //Edad de 4-6 años
        if (a <= 6 && a >= 4)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 31)
                {
                    texto = "BAJOS";
                }
                if (valor >= 31 && valor <= 151)
                {
                    texto = "NORMAL";
                }
                if (valor > 151)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 42)
                {
                    texto = "BAJOS";
                }
                if (valor >= 42 && valor <= 184)
                {
                    texto = "NORMAL";
                }
                if (valor > 184)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 4-6 años

        // de 7 - 9 años

        if (a <= 9 && a >= 7)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 21)
                {
                    texto = "BAJOS";
                }
                if (valor >= 21 && valor <= 140)
                {
                    texto = "NORMAL";
                }
                if (valor > 140)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 30)
                {
                    texto = "BAJOS";
                }
                if (valor >= 30 && valor <= 165)
                {
                    texto = "NORMAL";
                }
                if (valor > 165)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 7 - 9 

        // de 10 - 12 

        if (a >= 10 && a <= 12)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 27)
                {
                    texto = "BAJOS";
                }
                if (valor >= 27 && valor <= 151)
                {
                    texto = "NORMAL";
                }
                if (valor > 151)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 42)
                {
                    texto = "BAJOS";
                }
                if (valor >= 42 && valor <= 211)
                {
                    texto = "NORMAL";
                }
                if (valor > 211)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 10-12

        // de 13 - 15 años
        //Edad de 13-15 años
        if (a >= 13 && a <= 15)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 26)
                {
                    texto = "BAJOS";
                }
                if (valor >= 26 && valor <= 184)
                {
                    texto = "NORMAL";
                }
                if (valor > 184)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 34)
                {
                    texto = "BAJOS";
                }
                if (valor >= 34 && valor <= 225)
                {
                    texto = "NORMAL";
                }
                if (valor > 225)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 13-15 años 

        //Edad de 16-18 años
        if (a >= 16 && a <=100)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 28)
                {
                    texto = "BAJOS";
                }
                if (valor >= 28 && valor <= 179)
                {
                    texto = "NORMAL";
                }
                if (valor > 179)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 45)
                {
                    texto = "BAJOS";
                }
                if (valor >= 45 && valor <= 224)
                {
                    texto = "NORMAL";
                }
                if (valor > 224)
                {
                    texto = "ALTOS";
                }
            }
        }
       return texto;
    }
    protected string PonIGG(string valo, string sexo, string edadcompleta)
    {
        float valor = ChecaFloat(valo);
        if (valor == 0)
        {
            return "---";
        }

        string texto = "";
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
        if (a == 0 && m == 0 && d >= 1 && d <= 30)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 197)
                {
                    texto = "BAJOS";
                }
                if (valor >= 197 && valor <= 833)
                {
                    texto = "NORMAL";
                }
                if (valor > 833)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 162)
                {
                    texto = "BAJOS";
                }
                if (valor >= 162 && valor <= 872)
                {
                    texto = "NORMAL";
                }
                if (valor > 872)
                {
                    texto = "ALTOS";
                }
            }

        }

        // fin de 1 - 30 dias

        // de 31 - 182

        if (a == 0 && m >= 1 && m <= 6)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 140)
                {
                    texto = "BAJOS";
                }
                if (valor >= 140 && valor <= 533)
                {
                    texto = "NORMAL";
                }
                if (valor > 533)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 311)
                {
                    texto = "BAJOS";
                }
                if (valor >= 311 && valor <= 664)
                {
                    texto = "NORMAL";
                }
                if (valor > 664)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 31-182

        // de 183-365 dias


        if (a == 0 && m >= 6 && m <= 11)
        {

            if (sexo == "MASCULINO")
            {
                if (valor < 130)
                {
                    texto = "BAJOS";
                }
                if (valor >= 130 && valor <= 823)
                {
                    texto = "NORMAL";
                }
                if (valor > 823)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 325)
                {
                    texto = "BAJOS";
                }
                if (valor >= 325 && valor <= 647)
                {
                    texto = "NORMAL";
                }
                if (valor > 647)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin 183 - 365 dias


        // de 1-3 años
        if (a <= 3 && a >= 1)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 413)
                {
                    texto = "BAJOS";
                }
                if (valor >= 413 && valor <= 1112)
                {
                    texto = "NORMAL";
                }
                if (valor > 1112)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 451)
                {
                    texto = "BAJOS";
                }
                if (valor >= 451 && valor <= 1202)
                {
                    texto = "NORMAL";
                }
                if (valor > 1202)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 1-3 años

        // de 4-6 años

        //Edad de 4-6 años
        if (a <= 6 && a >= 4)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 468)
                {
                    texto = "BAJOS";
                }
                if (valor >= 468 && valor <= 1328)
                {
                    texto = "NORMAL";
                }
                if (valor > 1328)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 560)
                {
                    texto = "BAJOS";
                }
                if (valor >= 560 && valor <= 1319)
                {
                    texto = "NORMAL";
                }
                if (valor > 1319)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 4-6 años

        // de 7 - 9 años

        if (a <= 9 && a >= 7)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 582)
                {
                    texto = "BAJOS";
                }
                if (valor >= 582 && valor <= 1441)
                {
                    texto = "NORMAL";
                }
                if (valor > 1441)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 485)
                {
                    texto = "BAJOS";
                }
                if (valor >= 485 && valor <= 1473)
                {
                    texto = "NORMAL";
                }
                if (valor > 1473)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 7 - 9 

        // de 10 - 12 

        if (a >= 10 && a <= 12)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 685)
                {
                    texto = "BAJOS";
                }
                if (valor >= 685 && valor <= 1620)
                {
                    texto = "NORMAL";
                }
                if (valor > 1620)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 586)
                {
                    texto = "BAJOS";
                }
                if (valor >= 586 && valor <= 1609)
                {
                    texto = "NORMAL";
                }
                if (valor > 1609)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 10-12

        // de 13 - 15 años
        //Edad de 13-15 años
        if (a >= 13 && a <= 15)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 590)
                {
                    texto = "BAJOS";
                }
                if (valor >= 590 && valor <= 1600)
                {
                    texto = "NORMAL";
                }
                if (valor > 1600)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 749)
                {
                    texto = "BAJOS";
                }
                if (valor >= 749 && valor <= 1640)
                {
                    texto = "NORMAL";
                }
                if (valor > 1640)
                {
                    texto = "ALTOS";
                }
            }
        }
        // fin de 13-15 años 

        //Edad de 16-18 años
        if (a >= 16 && a <= 100)
        {
            if (sexo == "MASCULINO")
            {
                if (valor < 522)
                {
                    texto = "BAJOS";
                }
                if (valor >= 522 && valor <= 1703)
                {
                    texto = "NORMAL";
                }
                if (valor > 1703)
                {
                    texto = "ALTOS";
                }
            }
            else
            {
                if (valor < 804)
                {
                    texto = "BAJOS";
                }
                if (valor >= 804 && valor <= 1817)
                {
                    texto = "NORMAL";
                }
                if (valor > 1817)
                {
                    texto = "ALTOS";
                }
            }
        }
       return texto;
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
    protected void btnComponerFechasVacunas_Click(object sender, EventArgs e)
    {
        string xsql = "UPDATE Frascos_Vacunas SET FechaPreparado=convert(varchar,TFecha,103);";
        int x = 0;
        datos cl = new datos();
        try
        {
            x = cl.EjecutaComando(xsql);
        }
        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string xsql  ="";
        xsql = "SELECT   Expediente,NFecha,sistolica,diastolica FROM Notas_Evolucion ";
       
        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        int sis = 0;
        int dia = 0;
        int xNFecha = 0;
        string xExpediente = "";
        try
        {

      
       


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();
            //SqlDataReader datos2 = new SqlDataReader();
            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {
                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    xExpediente = datos.Rows[i]["Expediente"].ToString();
                    xNFecha = Convert.ToInt32(datos.Rows[i]["NFecha"].ToString());
                    sis = Convert.ToInt32(datos.Rows[i]["sistolica"].ToString());
                    dia = Convert.ToInt32(datos.Rows[i]["diastolica"].ToString());

                    if (dia>sis)
                    {
                        xsql = "UPDATE Notas_Evolucion SET sistolica=" + dia + ", diastolica=" + sis;
                        xsql += " WHERE Expediente='" + xExpediente + "' AND NFecha=" + xNFecha;
                        int x = 0;
                        datos d = new datos();
                        x = d.EjecutaComando(xsql);

                    }
                }
            }
        }
        catch (Exception)
        {
            
            throw;
        }          
    }
    protected void btnDWH_Click(object sender, EventArgs e)
    {
        // aqui jalar todos los datos de Notas_Evolucion y actualizar uno a uno el campo edadConsulta
        string xsql = "";
        int xRangoPrimero=0;
        int xRangoUltimo = 0;
        Single xEdadInicial ;
        Single xEdadUltima;
        string xExpediente = "";
        int x = 0;

        xsql = "SELECT        DG.Expediente, P.EdadInicial, U.EdadUltima";
        xsql +=" FROM         Datos_generales AS DG INNER JOIN";
        xsql +=" V_PrimeraConsulta AS P ON DG.Expediente = P.Expediente INNER JOIN";
        xsql +=" V_UltimaConsulta AS U ON DG.Expediente = U.Expediente";
        xsql += " ORDER BY DG.Expediente";


        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();

            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {



                for (int i = 0; i < datos.Rows.Count; i++)
                {
                // POR CADA REGISTRO VERIFICO EL RANGO DE EDAD DEPENDIENDO LA TABLA TBL__RANGOEDADES
                    xExpediente = datos.Rows[i]["Expediente"].ToString();
                    xEdadInicial = Convert.ToSingle(datos.Rows[i]["EdadInicial"]);
                    xEdadUltima = Convert.ToSingle(datos.Rows[i]["EdadUltima"]);

                 
                    datos cl = new datos();
                    try
                    {
                        xsql = "SELECT idRangoEdad FROM Tbl__RangosEdades ";
                        xsql += " WHERE edadDE<=" + xEdadInicial + " AND edadA>=" + xEdadInicial;
                        xRangoPrimero = cl.ObtenerInteger(xsql);

                        xsql = "SELECT idRangoEdad FROM Tbl__RangosEdades ";
                        xsql += " WHERE edadDE<=" + xEdadUltima + " AND edadA>=" + xEdadUltima;
                        xRangoUltimo = cl.ObtenerInteger(xsql);

                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }


                   

                    xsql = "UPDATE Datos_generales SET RangoEdadInicial=" + xRangoPrimero;
                    xsql +=" ,RangoedadUltima=" + xRangoUltimo ;
                    xsql += " WHERE Expediente=" + xExpediente;
                    datos cl1 = new datos();
                    try
                    {
                        x = cl1.EjecutaComando(xsql);
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }


                }
            }
        }

        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }
        ///////
    }
    protected void btnDWHTextos_Click(object sender, EventArgs e)
    {
      
        string xsql = "";
        int x=0;
        
      



        datos cl1 = new datos();
                    try
                    {
                        xsql = "UPDATE     Medio_Ambiente";
                        xsql += " SET       Alotros1 = REPLACE(RTRIM(LTRIM(Alotros1)), '.', ''), Rotros1 = REPLACE(RTRIM(LTRIM(Rotros1)), '.', ''), Amotros1 = REPLACE(RTRIM(LTRIM(Amotros1)), '.', '')";
                        xsql += " WHERE     ({ fn LENGTH(Alotros1) } > 2) OR";
                        xsql += "           ({ fn LENGTH(Amotros1) } > 2) OR";
                        xsql += "           ({ fn LENGTH(Rotros1) } > 2)";
                        x = cl1.EjecutaComando(xsql);


                        xsql = "UPDATE       Diagnostico0_Historia";
                        xsql += " SET                Dalergia_a_alimentos1 = REPLACE(RTRIM(LTRIM(Dalergia_a_alimentos1)), '.', '')";
                        xsql += " WHERE        ({ fn LENGTH(Dalergia_a_alimentos1) } > 2)";
                        x = cl1.EjecutaComando(xsql);
                        this.lblerror.Text = "OK";
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }
        }


    protected void btnVacunasTotales_Click(object sender, EventArgs e)
    {
        // aqui jalar todos los datos de Notas_Evolucion y actualizar uno a uno el campo edadConsulta
        string xsql = "";
       
        string xidVacuna = "";
        string xTipo = "";
        int x = 0;

        xsql = "SELECT    idvacuna,Tipo";
        xsql += " FROM         Vacunas";


        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();

            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {



                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    // POR CADA REGISTRO VERIFICO EL RANGO DE EDAD DEPENDIENDO LA TABLA TBL__RANGOEDADES
                    xidVacuna = datos.Rows[i]["idVacuna"].ToString();
                    xTipo = datos.Rows[i]["Tipo"].ToString();
                   


                 

                    xsql = "UPDATE Vacunas SET Tipo=" + xTipo;
                    xsql += " WHERE idVacuna=" + xidVacuna;
                   
                    datos cl1 = new datos();
                    try
                    {
                        x = cl1.EjecutaComando(xsql);
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }


                }
            }
        }

        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }
        ///////
    }
    protected void btnBandera_Click(object sender, EventArgs e)
    {
        // poner un numero consecutivo en la tabla de Frascos_Vacunas campo bandera

        int x = 0;
        //**
        string xsql = "";
        double xVacuna = 0;

        xsql = "SELECT Vacuna FROM Frascos_Vacunas ORDER BY Vacuna";



        string strConnString = ConfigurationManager.ConnectionStrings["conexion_clinica"].ConnectionString;
        SqlConnection conexion = new SqlConnection(strConnString);
        try
        {


            SqlDataAdapter adapter = new SqlDataAdapter(xsql, conexion);
            DataTable datos = new DataTable();

            adapter.Fill(datos);
            if (datos.Rows.Count > 0)
            {



                for (int i = 0; i < datos.Rows.Count; i++)
                {
                    // POR CADA REGISTRO le pongo el numero consecutivo

                    xVacuna = Convert.ToDouble(datos.Rows[i]["Vacuna"]);


                    xsql = "UPDATE  Frascos_Vacunas SET bandera=" + i;
                    xsql += " WHERE Vacuna=" + xVacuna;

                    datos cl1 = new datos();
                    try
                    {
                        x = cl1.EjecutaComando(xsql);
                    }
                    catch (Exception ex)
                    {
                        this.lblerror.Text = " " + ex.Message;
                    }


                }
            }
        }

        catch (Exception ex)
        {
            this.lblerror.Text = " " + ex.Message;
        }

        //**

    }
} 
    
