using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;

public partial class grafica : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            try
            {
                Button1.Attributes.Add("onclick", "return CallPrint('imprime')");
                if (Request.QueryString["exp"] != null)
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
                                      ",Tension_Arterial " +
                                      ",Peso_Talla " +
                                      ",Sexo " +
                                      ",Nombre " +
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
                            break;
                        case "t":
                            tipografica = "Talla";
                            tipoY = "CMS";
                            query = "SELECT dg.Expediente " +
                                      ",talla " +
                                      ",Peso_Talla " +
                                      ",Sexo " +
                                      ",Nombre " +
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
                                    numeroY = "80";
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
                            break;
                        default:
                            tipografica = "Peso";
                            tipoY = "KGS";
                            query = "SELECT dg.Expediente " +
                                      ",peso " +
                                      ",Peso_Talla " +
                                      ",Sexo " +
                                      ",Nombre " +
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
                            numeroY = "75";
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
                                    numeroY = "75";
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
                    string arreglo = "";
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string peso = dt.Rows[i][1].ToString();
                        string edad = dt.Rows[i][2].ToString();
                        if (peso != "0" && edad != "0")
                        {
                            arreglo = arreglo + "[" + edad + "," + peso + "], ";
                        }
                    }
                    if (arreglo.Length > 0)
                    {
                        arreglochart = arreglo.Substring(0, arreglo.Length - 2);
                    }
                    string cadena = "";
                    if (arreglochart.Length > 5)
                    {
                        cadena = "myChart.setDataArray([[0,0]," + arreglochart + "], 'black');";

                        sb.Append(@" 	" + cadena + " ");

                        //sb.Append(@" 	myChart.setDataArray([[1, 2], [2, 6],[3, 60], [4, 55], [5, 50], [6, 50], [7, 60], [8, 40], [9, 50], [10, 750]], 'blue'); ");
                        //sb.Append(@" 	myChart.setDataArray([[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70],[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70], [8, 30], [9, 60], [10, 30],[10.1, 30.4]], 'blue'); ");
                        sb.Append(@"   " + Environment.NewLine);
                    }

                    dt = d.obtenerdt(query1);

                    arreglochart = "";
                    string arreglochart1 = "";
                    arreglo = "";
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
                    arreglochart = arreglo.Substring(0, arreglo.Length - 2);
                    cadena = "myChart.setDataArray([" + arreglochart + "], 'green');";
                    sb.Append(@" 	" + cadena + " ");

                    //sb.Append(@" 	myChart.setDataArray([[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70],[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70], [8, 30], [9, 60], [10, 70],[10.5, 30.3]], 'green'); ");
                    sb.Append(@"   " + Environment.NewLine);

                    arreglochart1 = arreglo1.Substring(0, arreglo1.Length - 2);
                    cadena = "myChart.setDataArray([" + arreglochart1 + "], 'gray');";
                    sb.Append(@" 	" + cadena + " ");

                    if (tipo == "ta")
                    {
                        string cadenaextra = "";
                        string arreglochartextra = "";
                        string arreglochartextra1 = "";
                        arreglochartextra = arreglo1m.Substring(0, arreglo1m.Length - 2);
                        cadenaextra = "myChart.setDataArray([" + arreglochartextra + "], 'gray1');";
                        sb.Append(@" 	" + cadenaextra + " ");

                        //sb.Append(@" 	myChart.setDataArray([[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70],[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70], [8, 30], [9, 60], [10, 70],[10.5, 30.3]], 'green'); ");
                        sb.Append(@"   " + Environment.NewLine);

                        arreglochartextra1 = arreglo2m.Substring(0, arreglo2m.Length - 2);
                        cadenaextra = "myChart.setDataArray([" + arreglochartextra1 + "], 'green1');";
                        sb.Append(@" 	" + cadenaextra + " ");
                    }

                    //sb.Append(@" 	myChart.setDataArray([[1, 2], [2, 5],[3, 15], [4, 30], [5, 20], [6, 65], [7, 0], [8, 55], [9, 70], [10, 40],[1, 3], [2, 5],[3, 40], [4, 15], [5, 30], [6, 70], [7, 30], [8, 30], [9, 60], [10, 70], [8, 30], [9, 60], [10, 70],[10, 30]], 'gray'); ");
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

                    for (int i = 20; i < dt.Rows.Count; i++)
                    {
                        string edad = dt.Rows[i][0].ToString();
                        sb.Append(@" 	myChart.setLabelX([" + edad + ", '" + edad + "']); ");
                        sb.Append(@"   " + Environment.NewLine);
                    }
                    //sb.Append(@" 	myChart.setLabelX([2, 'p1']); ");
                    //sb.Append(@"   " + Environment.NewLine);
                    //sb.Append(@" 	myChart.setLabelX([4, 'p2']); ");
                    //sb.Append(@"   " + Environment.NewLine);
                    //sb.Append(@" 	myChart.setLabelX([6, 'p3']); ");
                    //sb.Append(@"   " + Environment.NewLine);
                    //sb.Append(@" 	myChart.setLabelX([8, 'p4']); ");
                    //sb.Append(@"   " + Environment.NewLine);
                    //sb.Append(@" 	myChart.setLabelX([10, 'p5']); ");
                    //sb.Append(@"   " + Environment.NewLine);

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
                    sb.Append(@" 	myChart.setSize(700,370); ");
                    sb.Append(@"   " + Environment.NewLine);
                    sb.Append(@" 	myChart.draw(); ");
                    sb.Append(@"   " + Environment.NewLine);
                    sb.Append(@" </script> ");

                    Literal1.Text = sb.ToString();
                    //Literal2.Text="<div id='graph' align='center'>Loading graph...</div></div>";

                    if (!ClientScript.IsStartupScriptRegistered("JSScript"))
                    {
                        //ClientScript.RegisterStartupScript(this.GetType(), "JSScript", sb.ToString());
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=Panel.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        pnl.RenderControl(hw);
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