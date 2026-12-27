using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.VisualBasic;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Data;

/// <summary>
/// Descripción breve de imprimepdf
/// </summary>

public class imprimepdf
{
    protected BaseFont helv;

    public void crearPDF()
    {
        Document doc = new Document();
        //PdfWriter.GetInstance(doc, new FileStream("Sample.pdf", FileMode.Create));
        string pdfpath = "C:\\Users\\Promo\\Documents\\Visual Studio 2010\\WebSites\\clinicaalergica\\";
        try
        {
            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(pdfpath + "Graphics.pdf", FileMode.Create));
            doc.Open();
            PdfContentByte cb = writer.DirectContent;
            //coloca_textoxy("DATOS", cb, 30, 20);
            //"C:\\Users\\Promo\\Documents\\Visual Studio 2010\\WebSites\\clinicaalergica\\formatopdf.jpg"
            //Image img = Image.GetInstance("C:\\Users\\Promo\\Documents\\Visual Studio 2010\\WebSites\\clinicaalergica\\formatopdf.jpg",);
            

            //doc.Add(img);

            agregar_tablaPDF_XY(creardt(), 80, 610, cb, 50, 12);

        }
        catch (Exception ex)
        {

        }

        doc.Close();


    }


    internal void coloca_textoxy(string valor, PdfContentByte cb,Int32 x, Int32 y)
    {
        try
        {
            cb.BeginText();
            helv = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.WINANSI, BaseFont.NOT_EMBEDDED);
            
            cb.SetFontAndSize(helv, 8);
            cb.SetTextMatrix(x, y);
            cb.ShowText(valor);
            cb.EndText();
        }
        catch (Exception ex)
        {

        }
    }

    internal void agregar_tablaPDF_XY(DataTable datos, int x, int y, PdfContentByte cb,Int32 Espx, Int32 Espy)
    {

        int nc, nf, nfila, i;
        Int32 indX = x;
        Int32 indY = y;
        Int32 posx = x;
        Int32 posy = y;

        for (nf = 0; nf <= datos.Rows.Count; nf++)
        {
            indX = x;
            for (nc = 0; nc < datos.Columns.Count; nc++)
            {
                if (nf == 0)
                {
                    coloca_textoxy(datos.Columns[nc].ColumnName, cb, indX, indY);
                }
                else
                {
                    nfila = nf - 1;
                    coloca_textoxy(datos.Rows[nfila][nc].ToString(), cb, indX, indY);
                }
                indX += Espx;
            }
            indY -= Espy;
        }

    }

    public DataTable creardt()
    {         
        //Crear Nuevo DataTable
        DataTable cotizacion = new DataTable();
        //columna codigo
        DataColumn idColumn = new DataColumn();
        idColumn.DataType = System.Type.GetType("System.Int32");
        idColumn.ColumnName = "Codigo";
        cotizacion.Columns.Add(idColumn);
        //columna Cantidad
        DataColumn canColumn = new DataColumn();
        canColumn.DataType = System.Type.GetType("System.Int32");
        canColumn.ColumnName = "Cantidad";
        cotizacion.Columns.Add(canColumn);
        //columna descripcion
        DataColumn desColumn = new DataColumn();
        desColumn.DataType = System.Type.GetType("System.String");
        desColumn.ColumnName = "Descripción";
        cotizacion.Columns.Add(desColumn);
        //Precio por unidad
        DataColumn preColumn = new DataColumn();
        preColumn.DataType = System.Type.GetType("System.String");
        preColumn.ColumnName = "Precio";
        cotizacion.Columns.Add(preColumn);
        //Precio total
        DataColumn totColumn = new DataColumn();
        totColumn.DataType = System.Type.GetType("System.String");
        totColumn.ColumnName = "Precio Total";
        cotizacion.Columns.Add(totColumn);
 
        DataRow filacoti;
        filacoti = cotizacion.NewRow();
        //Agregar Fila
        filacoti[0] = 0;
        filacoti[1] = 0;
        filacoti[2] = "18.00";
        filacoti[3] = "18.00";
        filacoti[4] = "Datos";
        cotizacion.Rows.Add(filacoti);

        DataRow filacoti2;
        filacoti2 = cotizacion.NewRow();
        //Agregar Fila
        filacoti2[0] = 0;
        filacoti2[1] = 0;
        filacoti2[2] = "18.00";
        filacoti2[3]= "18.00";
        filacoti2[4] = "Datos";
        cotizacion.Rows.Add(filacoti2);

        return cotizacion;
    }
}