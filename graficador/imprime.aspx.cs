using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Data;

public partial class graficador_imprime : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                if (Request.QueryString["exp"] != null)
                {
                    scriptGrafica();

                    if (Request.QueryString["t"] != null) // tiene tipo de tabla
                    {
                        // aqui le pongo la informacion dependiedo la tabla ( en el grid )
                        string xtipo = Request.QueryString["t"];
                        switch (xtipo)
                        {
                            case "p":
                                this.gvembarquesconfirmados.Visible = true;
                                this.gvtalla.Visible = false;
                                this.gvtencionarterial.Visible = false;
                                break;

                            case "t":
                                this.gvembarquesconfirmados.Visible = false;
                                this.gvtalla.Visible = true;
                                this.gvtencionarterial.Visible = false;
                                break;

                            case "ta":
                                this.gvembarquesconfirmados.Visible = false;
                                this.gvtalla.Visible = false;
                                this.gvtencionarterial.Visible = true;
                                break;
                            case "pm":
                                this.gvembarquesconfirmados.Visible = true;
                                this.gvtalla.Visible = false;
                                this.gvtencionarterial.Visible = false;
                                break;
                            case "tm":
                                this.gvembarquesconfirmados.Visible = false;
                                this.gvtalla.Visible = true;
                                this.gvtencionarterial.Visible = false;
                                break;
                        }


                    }
                    else // si es null es de peso
                    {
                        this.gvembarquesconfirmados.Visible = true;
                        this.gvtalla.Visible = false;
                        this.gvtencionarterial.Visible = false;
                    }

                }
            }
            catch (Exception ex)
            {

            }
        }
    }


    public void scriptGrafica()
    {
        string expediente = "0";
        if (Request.QueryString["exp"].ToString().Trim() != "") { expediente = Request.QueryString["exp"].ToString(); }
        //tipo de grafica
        string tipo = "p";
        string zoom = "75";
        if (Request.QueryString["t"] != null) { tipo = Request.QueryString["t"].ToString(); }
        if (Request.QueryString["z"] != null) { zoom = Request.QueryString["z"].ToString(); }

        datos d = new datos();
        //Se crea datatable para armar la cadena chart
        DataTable dt = new DataTable();
        string query = "";
        string query1 = "";
        string tipografica = "";
        string sexo = "";
        string tipoY = "";
        string numeroY = "0";

        switch (tipo)
        {
            case "ta":
                tipografica = "T/A";
                tipoY = "mmHg";
                query = "SELECT dg.Expediente " +
                          ",sistolica " +
                          ",diastolica " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                query1 = "SELECT [Edad] " +
                            ",[D_Minimos] " +
                            ",[D_Maximos] " +
                            ",[S_Minimos] " +
                            ",[S_Maximos] " +
                        "FROM Datos_TA";
                numeroY = "150";
                // pnltencion.Visible = true;
                //  pnltalla.Visible = false;
                // pnlpeso.Visible = false;
                break;
            case "t":
                tipografica = "Talla";
                tipoY = "CMS";
                query = "SELECT dg.Expediente " +
                          ",talla " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo    
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niñas";
                }
                else
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niños";
                }
                numeroY = "200";
                switch (zoom)
                {
                    case "1":
                        numeroY = "90";
                        break;
                    case "2":
                        numeroY = "100";
                        break;
                    case "3":
                        numeroY = "150";
                        break;
                    default:
                        numeroY = "200";
                        break;
                }
                //  pnltencion.Visible = false;
                //  pnltalla.Visible = true;
                //   pnlpeso.Visible = false;
                break;

            case "tm":
                tipografica = "Talla / MES";
                tipoY = "CMS";
                query = "SELECT dg.Expediente " +
                          ",talla " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal *12 as xedadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " AND edadactualdecimal<2.4 order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo    
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [Clave] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niñas WHERE clave<25";
                }
                else
                {
                    query1 = "SELECT [Clave] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niños WHERE clave<25";
                }
                numeroY = "100";
                switch (zoom)
                {
                    case "1":
                        numeroY = "90";
                        break;
                    case "2":
                        numeroY = "95";
                        break;
                    case "3":
                        numeroY = "98";
                        break;
                    default:
                        numeroY = "100";
                        break;
                }

                break;
            case "pm":
                //***

                tipografica = "Peso MES";
                tipoY = "KGS";
                query = "SELECT dg.Expediente " +
                          ",ne.peso " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal*12 as xedadactualdecimal " + // me da los meses
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " AND edadactualdecimal<2.3 order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [clave] as Edad " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niñas WHERE clave<25";
                }
                else
                {
                    query1 = "SELECT [clave] as Edad " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niños WHERE clave<25";
                }
                numeroY = "20";
                switch (zoom)
                {
                    case "1":
                        numeroY = "5";
                        break;
                    case "2":
                        numeroY = "10";
                        break;
                    case "3":
                        numeroY = "15";
                        break;
                    default:
                        numeroY = "20";
                        break;
                }


                break;

            //**
            default: // tabla de pesos
                tipografica = "Peso AÑO";
                tipoY = "KGS";
                query = "SELECT dg.Expediente " +
                          ",ne.peso " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niñas";
                }
                else
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niños";
                }
                numeroY = "85";
                switch (zoom)
                {
                    case "1":
                        numeroY = "16";
                        break;
                    case "2":
                        numeroY = "20";
                        break;
                    case "3":
                        numeroY = "60";
                        break;
                    default:
                        numeroY = "85";
                        break;
                }

                break;
        }


        //Inicia el código javascript para crear grafica :)
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@" <script type=""text/javascript"">");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	var myChart = new JSChart('graph', 'line'); ");
        sb.Append(@"   " + Environment.NewLine);

        string nombre = dt.Rows[0][4].ToString();

        string arreglochart = "";
        string arreglochart1 = "";
        string arreglo = "";
        string arreglod = "";
        // aqui genera el vector con los datos del paciente
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string peso = "";
            string peso2 = "";
            string edad = "";
            edad = dt.Rows[i][5].ToString();
            peso = dt.Rows[i][1].ToString();

            if (peso != "0" && edad != "0")
            {
                arreglo = arreglo + "[" + edad + "," + peso + "], ";
            }
            if (tipo == "ta")
            {
                peso2 = dt.Rows[i][2].ToString();

                if (peso2 != "0" && edad != "0")
                {
                    arreglod = arreglod + "[" + edad + "," + peso2 + "], ";
                }
            }

        }
        if (arreglo.Length > 0) // le quita dos espacios 
        {
            arreglochart = arreglo.Substring(0, arreglo.Length - 2);
        }
        // este es para la TA 2
        if (arreglod.Length > 0) // le quita dos espacios 
        {
            arreglochart1 = arreglod.Substring(0, arreglod.Length - 2);
        }


        string cadena = "";// guardo los datos del paciente aqui para reutilizar lso vectores
        if (arreglochart.Length > 5)
        {
            cadena = "myChart.setDataArray([" + arreglochart + "], 'black');";

            sb.Append(@" 	" + cadena + " ");
            sb.Append(@"   " + Environment.NewLine);

        }

        if (arreglochart1.Length > 5)
        {
            cadena = "myChart.setDataArray([" + arreglochart1 + "], 'black1');";
            sb.Append(@" 	" + cadena + " ");
            sb.Append(@"   " + Environment.NewLine);
        }

        dt = d.obtenerdt(query1);// aqui las lineas que van desde los valores de las tablas

        arreglochart = "";
        arreglochart1 = "";
        arreglo = ""; // reinicializo todos los vectores para volver a calcular
        string arreglo1 = "";
        string arreglo1m = "";
        string arreglo2m = "";
        //Maximos y minimos de pesos, talla y ta
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string pesomin = dt.Rows[i][1].ToString();
            string pesomax = dt.Rows[i][2].ToString();

            string edad = dt.Rows[i][0].ToString();

            arreglo = arreglo + "[" + edad + "," + pesomin + "], ";
            arreglo1 = arreglo1 + "[" + edad + "," + pesomax + "], ";

            if (tipo == "ta")
            {
                string pessomin = dt.Rows[i][3].ToString();
                string pessomax = dt.Rows[i][4].ToString();

                arreglo1m = arreglo1m + "[" + edad + "," + pessomin + "], ";
                arreglo2m = arreglo2m + "[" + edad + "," + pessomax + "], ";
            }
        }
        arreglochart = arreglo.Substring(0, arreglo.Length - 2); // le quito los dos caracteres
        cadena = "myChart.setDataArray([" + arreglochart + "], 'green');"; // pongo los datos de la tabla valores minimos
        sb.Append(@" 	" + cadena + " ");
        sb.Append(@"   " + Environment.NewLine);

        arreglochart1 = arreglo1.Substring(0, arreglo1.Length - 2);
        cadena = "myChart.setDataArray([" + arreglochart1 + "], 'green1');"; // pongo los datos de la tabla valores maximos
        sb.Append(@" 	" + cadena + " ");

        if (tipo == "ta")
        {
            string cadenaextra = "";
            string arreglochartextra = "";
            string arreglochartextra1 = "";
            arreglochartextra = arreglo1m.Substring(0, arreglo1m.Length - 2);
            cadenaextra = "myChart.setDataArray([" + arreglochartextra + "], 'gray1');";
            sb.Append(@" 	" + cadenaextra + " ");

            sb.Append(@"   " + Environment.NewLine);

            arreglochartextra1 = arreglo2m.Substring(0, arreglo2m.Length - 2);
            cadenaextra = "myChart.setDataArray([" + arreglochartextra1 + "], 'gray');";
            sb.Append(@" 	" + cadenaextra + " ");
        }

        sb.Append(@"   " + Environment.NewLine);

        sb.Append(@" 	myChart.setAxisPaddingBottom(40); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTextPaddingBottom(10); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisValuesNumberY(5); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setIntervalStartY(0); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setIntervalEndY(" + numeroY + "); ");
        sb.Append(@"   " + Environment.NewLine);

        //**************
        if (tipo == "pm" || tipo == "tm")
        {

            sb.Append(@" 	myChart.setLabelX([1, '1m']); ");
            sb.Append(@"   " + Environment.NewLine);

            sb.Append(@" 	myChart.setLabelX([2, '2m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([3, '3m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([4, '4m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([5, '5m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([6, '6m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([7, '7m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([8, '8m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([9, '9m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([10, '10m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([11, '11m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([12, '12m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([15, '15m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([18, '18m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([24, '24m']); ");
            sb.Append(@"   " + Environment.NewLine);
        }
        //**************
        else
        {
            sb.Append(@" 	myChart.setLabelX([.5, '6m']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([1, '1a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([2, '2a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([3, '3a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([4, '4a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([5, '5a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([6, '6a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([7, '7a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([8, '8a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([9, '9a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([10, '10a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([11, '11a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([12, '12a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([13, '13a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([14, '14a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([15, '15a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([16, '16a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([17, '17a']); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setLabelX([18, '18a']); ");
            sb.Append(@"   " + Environment.NewLine);
        }
        sb.Append(@" 	myChart.setTitle('Paciente: " + nombre + "  -  ::Gráfica de " + tipografica + ":: ');");
        sb.Append(@"   " + Environment.NewLine);

        if (tipo == "pm" || tipo == "tm")
        {
            sb.Append(@" 	myChart.setAxisNameX('MESES');");
            sb.Append(@"   " + Environment.NewLine);
        }
        else
        {
            sb.Append(@" 	myChart.setAxisNameX('AÑOS');");
            sb.Append(@"   " + Environment.NewLine);
        }


        sb.Append(@" 	myChart.setAxisNameY('" + tipoY + "');");
        sb.Append(@"   " + Environment.NewLine);

        sb.Append(@" 	myChart.setAxisValuesNumberX(5); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setShowXValues(false); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTitleColor('#454545'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisValuesColor('#454545'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#A4D314', 'green'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#94be12', 'green1'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#BBBBBB', 'gray'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#afafaf', 'gray1'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#000000', 'black'); ");
        sb.Append(@"   " + Environment.NewLine);


        if (tipo == "pm" || tipo == "tm")
        {

            sb.Append(@" 	myChart.setTooltip([1]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([2]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([3]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([4]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([5]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([6]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([7]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([8]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([9]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([10]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([11]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([12]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([15]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([18]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([24]); ");
            sb.Append(@"   " + Environment.NewLine);


        }
        else
        {
            sb.Append(@" 	myChart.setTooltip([0.5]); ");
            sb.Append(@"   " + Environment.NewLine);

            sb.Append(@" 	myChart.setTooltip([1]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([2]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([3]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([4]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([5]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([6]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([7]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([8]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([9]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([10]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([11]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([12]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([13]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([14]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([15]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([16]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([17]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([18]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([19]); ");
            sb.Append(@"   " + Environment.NewLine);
            sb.Append(@" 	myChart.setTooltip([20]); ");
            sb.Append(@"   " + Environment.NewLine);
        }


        sb.Append(@" 	myChart.setFlagColor('#9D16FC'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setFlagRadius(4); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setBackgroundColor('#ffffff') ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setSize(700,450); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.draw(); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" </script> ");

        Literal1.Text = sb.ToString();

    }
    public void scriptGrafica_()
    {
        string expediente = "0";
        if (Request.QueryString["exp"].ToString().Trim() != "") { expediente = Request.QueryString["exp"].ToString(); }
        //tipo de grafica
        string tipo = "p";
        string zoom = "75";
        if (Request.QueryString["t"] != null) { tipo = Request.QueryString["t"].ToString(); }
        if (Request.QueryString["z"] != null) { zoom = Request.QueryString["z"].ToString(); }

        datos d = new datos();
        //Se crea datatable para armar la cadena chart
        DataTable dt = new DataTable();
        string query = "";
        string query1 = "";
        string tipografica = "";
        string sexo = "";
        string tipoY = "";
        string numeroY = "0";

        switch (tipo)
        {
            case "ta":
                tipografica = "T/A";
                tipoY = "mmHg";
                query = "SELECT dg.Expediente " +
                          ",sistolica " +
                          ",diastolica " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                query1 = "SELECT [Edad] " +
                            ",[D_Minimos] " +
                            ",[D_Maximos] " +
                            ",[S_Minimos] " +
                            ",[S_Maximos] " +
                        "FROM Datos_TA";
                numeroY = "150";
                pnltencion.Visible=true;
                pnltalla.Visible=false;
                pnlpeso.Visible = false;
                break;
            case "t":
                tipografica = "Talla";
                tipoY = "CMS";
                query = "SELECT dg.Expediente " +
                          ",talla " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo    
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niños";
                }
                else
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Talla_Niñas";
                }
                numeroY = "200";
                switch (zoom)
                {
                    case "1":
                        numeroY = "90";
                        break;
                    case "2":
                        numeroY = "100";
                        break;
                    case "3":
                        numeroY = "150";
                        break;
                    default:
                        numeroY = "200";
                        break;
                }
                pnltencion.Visible=false;
                pnltalla.Visible=true;
                pnlpeso.Visible = false;
                break;
            default: // tabla de pesos
                tipografica = "Peso";
                tipoY = "KGS";
                query = "SELECT dg.Expediente " +
                          ",ne.peso " +
                          ",Peso_Talla " +
                          ",Sexo " +
                          ",Nombre,edadactualdecimal " +
                      "FROM Notas_Evolucion as ne " +
                      "JOIN Datos_generales as dg on ne.Expediente=dg.Expediente " +
                      "Where dg.Expediente= " + expediente + " order by NFecha ";
                dt = d.obtenerdt(query);
                //Verificar sexo
                sexo = dt.Rows[0][3].ToString();
                if (sexo == "False")
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niños";
                }
                else
                {
                    query1 = "SELECT [Edad] " +
                            ",[Minimos] " +
                            ",[Maximos] " +
                        "FROM Datos_Peso_Niñas";
                }
                numeroY = "85";
                switch (zoom)
                {
                    case "1":
                        numeroY = "16";
                        break;
                    case "2":
                        numeroY = "20";
                        break;
                    case "3":
                        numeroY = "60";
                        break;
                    default:
                        numeroY = "85";
                        break;
                }
                pnltencion.Visible=false;
                pnltalla.Visible=false;
                pnlpeso.Visible = true;
                break;
        }


        //Inicia el código javascript para crear grafica :)
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@" <script type=""text/javascript"">");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	var myChart = new JSChart('graph', 'line'); ");
        sb.Append(@"   " + Environment.NewLine);

        string nombre = dt.Rows[0][4].ToString();

        string arreglochart = "";
        string arreglochart1 = "";
        string arreglo = "";
        string arreglod = "";
        // aqui genera el vector con los datos del paciente
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string peso = "";
            string peso2 = "";
            string edad = "";
            edad = dt.Rows[i][5].ToString();
            peso = dt.Rows[i][1].ToString(); //sistolica
              
               if (peso != "0" && edad != "0")
               {
                   arreglo = arreglo + "[" + edad + "," + peso + "], ";
               }
               if (tipo == "ta") { 
                   peso2 = dt.Rows[i][2].ToString(); 
              
                   if (peso2 != "0" && edad != "0")
                   {
                       arreglod = arreglod + "[" + edad + "," + peso2 + "], ";
                   }
               }
   
        }
        if (arreglo.Length > 0) // le quita dos espacios 
        {
            arreglochart = arreglo.Substring(0, arreglo.Length - 2);
        }
        // este es para la TA 2
        if (arreglod.Length > 0) // le quita dos espacios 
        {
            arreglochart1 = arreglod.Substring(0, arreglod.Length - 2);
        }


        string cadena = "";// guardo los datos del paciente aqui para reutilizar lso vectores
        if (arreglochart.Length > 5)
        {
            cadena = "myChart.setDataArray([" + arreglochart + "], 'black');";

            sb.Append(@" 	" + cadena + " ");
            sb.Append(@"   " + Environment.NewLine);
         
        }

        if (arreglochart1.Length > 5)
        {
            cadena = "myChart.setDataArray([" + arreglochart1 + "], 'black1');";
            sb.Append(@" 	" + cadena + " ");
            sb.Append(@"   " + Environment.NewLine);
        }

        dt = d.obtenerdt(query1);// aqui las lineas que van desde los valores de las tablas

        arreglochart = "";
        arreglochart1 = "";
        arreglo = ""; // reinicializo todos los vectores para volver a calcular
        string arreglo1 = "";
        string arreglo1m = "";
        string arreglo2m = "";
        //Maximos y minimos de pesos, talla y ta
        for (int i = 0; i < dt.Rows.Count; i++)
        {
            string pesomin = dt.Rows[i][1].ToString();
            string pesomax = dt.Rows[i][2].ToString();

            string edad = dt.Rows[i][0].ToString();

            arreglo = arreglo + "[" + edad + "," + pesomin + "], ";
            arreglo1 = arreglo1 + "[" + edad + "," + pesomax + "], ";

            if (tipo == "ta")
            {
                string pessomin = dt.Rows[i][3].ToString();
                string pessomax = dt.Rows[i][4].ToString();

                arreglo1m = arreglo1m + "[" + edad + "," + pessomin + "], ";
                arreglo2m = arreglo2m + "[" + edad + "," + pessomax + "], ";
            }
        }
        arreglochart = arreglo.Substring(0, arreglo.Length - 2); // le quito los dos caracteres
        cadena = "myChart.setDataArray([" + arreglochart + "], 'green');"; // pongo los datos de la tabla valores minimos
        sb.Append(@" 	" + cadena + " ");
        sb.Append(@"   " + Environment.NewLine);

        arreglochart1 = arreglo1.Substring(0, arreglo1.Length - 2);
        cadena = "myChart.setDataArray([" + arreglochart1 + "], 'green1');"; // pongo los datos de la tabla valores maximos
        sb.Append(@" 	" + cadena + " ");

        if (tipo == "ta")
        {
            string cadenaextra = "";
            string arreglochartextra = "";
            string arreglochartextra1 = "";
            arreglochartextra = arreglo1m.Substring(0, arreglo1m.Length - 2);
            cadenaextra = "myChart.setDataArray([" + arreglochartextra + "], 'gray1');";
            sb.Append(@" 	" + cadenaextra + " ");

            sb.Append(@"   " + Environment.NewLine);

            arreglochartextra1 = arreglo2m.Substring(0, arreglo2m.Length - 2);
            cadenaextra = "myChart.setDataArray([" + arreglochartextra1 + "], 'gray');";
            sb.Append(@" 	" + cadenaextra + " ");
        }

        sb.Append(@"   " + Environment.NewLine);

        sb.Append(@" 	myChart.setAxisPaddingBottom(40); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTextPaddingBottom(10); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisValuesNumberY(5); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setIntervalStartY(0); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setIntervalEndY(" + numeroY + "); ");
        sb.Append(@"   " + Environment.NewLine);

         sb.Append(@" 	myChart.setLabelX([0.02, '0.02']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.05, '0.05']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.08, '0.08']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.11, '0.11']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.14, '0.14']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.17, '0.17']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.2, '0.2']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([0.23, '0.23']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([2.26, '2.26']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([3.3, '3.3']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([4, '4']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([4.3, '4.3']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([5.6, '5.6']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([6.6, '6.6']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([8, '8']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([9.5, '9.5']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([11, '11']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([13, '13']); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLabelX([16, '16']); ");
        sb.Append(@"   " + Environment.NewLine);

      
        sb.Append(@" 	myChart.setTitle('Paciente: " + nombre + "  -  ::Gráfica de " + tipografica + ":: ');");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisNameX('MESES / AÑOS');");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisNameY('" + tipoY + "');");
        sb.Append(@"   " + Environment.NewLine);

        sb.Append(@" 	myChart.setAxisValuesNumberX(5); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setShowXValues(false); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTitleColor('#454545'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setAxisValuesColor('#454545'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#A4D314', 'green'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#94be12', 'green1'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#BBBBBB', 'gray'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#afafaf', 'gray1'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setLineColor('#000000', 'black'); ");
        sb.Append(@"   " + Environment.NewLine);
   

        sb.Append(@" 	myChart.setTooltip([0.2]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([0.3]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([0.4]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([0.5]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([1]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([2]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([3]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([4]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([5]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([6]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([7]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([8]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([9]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([10]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([11]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([12]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([13]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([14]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([15]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([16]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([17]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([18]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([19]); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setTooltip([20]); ");
        sb.Append(@"   " + Environment.NewLine);
 
         
        sb.Append(@" 	myChart.setFlagColor('#9D16FC'); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setFlagRadius(4); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setBackgroundColor('#ffffff') ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.setSize(700,350); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" 	myChart.draw(); ");
        sb.Append(@"   " + Environment.NewLine);
        sb.Append(@" </script> ");

        Literal1.Text = sb.ToString();
  
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        //pnl.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        return;
    }
}