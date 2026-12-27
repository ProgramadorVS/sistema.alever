using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;

public partial class informes_Default : System.Web.UI.Page
{
       
    protected void Page_Load(object sender, EventArgs e)
    {
        pdfViewer.Text = CreatePdfObjectTag("LabelGen.ashx?dpi=" + DropDownList1.SelectedItem.ToString() + "&prodId=" + TextBox2.Text + "&prodName=" + TextBox1.Text + "&out=PDF");
    }

    private string CreatePdfObjectTag(string pdfUrl)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("<object type=\"application/pdf\" ");
        sb.Append("data=\"");
        sb.Append(pdfUrl);
        sb.Append("#toolbar=1&navpanes=0&scrollbar=1&page=1&zoom=100\" width=\"600px\" height=\"400px\" VIEWASTEXT><p>It appears you don't have a PDF plugin for your browser. <a target=\"_blank\" href=\"");
        sb.Append(pdfUrl);
        sb.Append("\">Click here to download the PDF file.</a></p></object>");
        return sb.ToString();        
    }
}													