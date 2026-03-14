using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.Kernel.Pdf;
//using iText.Bouncycastleconnector.Ocsp;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.IO.Font.Constants;
namespace PDFchange
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string src = txtOrigen.Text; //"D:\\PROYECTOS\\Yovas\\Archivo PDF\\archivo_original_CS.pdf";
            string dest = txtDestino.Text;// "D:\\PROYECTOS\\Yovas\\Archivo PDF\\archivo_modificado_CS.pdf";

            PdfReader reader = new PdfReader(src);
            PdfWriter writer = new PdfWriter(dest);
            PdfDocument pdfDoc = new PdfDocument(reader, writer);

            // Obtener el diccionario de información del documento
            PdfDocumentInfo info = pdfDoc.GetDocumentInfo();

            // Modificar propiedades
            info.SetTitle("Declaración Anual 2024");
            info.SetAuthor("Procoimex");

            // Las fechas en iText se pueden manejar con cadenas siguiendo el estándar PDF
            // D:YYYYMMDDHHmmSSOHH'mm'
            info.SetMoreInfo("CreationDate", "D:20240330185000-06'00'");

            pdfDoc.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                txtOrigen.Text = openFileDialog1.FileName;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                txtDestino.Text = saveFileDialog1.FileName;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string source = txtOrigen.Text;// "PCI9210278Q6.36.2024.pdf";
                string dest = txtDestino.Text;// "PCI_Fecha_Modificada.pdf";
                int x=int.Parse(textBox1.Text);
                int y=int.Parse(textBox2.Text);
                string texto= textBox3.Text;
                using (PdfReader reader = new PdfReader(source))
                using (PdfWriter writer = new PdfWriter(dest))
                using (PdfDocument pdfDoc = new PdfDocument(reader, writer))
                {
                    // El documento tiene 30 páginas, según el snippet la fecha aparece en la pág 1 y 29
                    // Vamos a modificar la página 1 como ejemplo
                    PdfPage page = pdfDoc.GetPage(1);
                    PdfCanvas canvas = new PdfCanvas(page);

                    // 1. Dibujar un rectángulo blanco para tapar la fecha original
                    // Los valores (x, y, ancho, alto) dependen de la posición exacta
                    // En el SAT suele estar en la parte superior derecha
                    canvas.SaveState()
                          .SetFillColor(ColorConstants.WHITE)
                          .Rectangle(x, y, 150, 10) // Coordenadas aproximadas
                          .Fill()
                          .RestoreState();

                    // 2. Escribir la nueva fecha encima
                    PdfFont font = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
                    canvas.BeginText()
                          .SetFontAndSize(font, 8)
                          .MoveText(x, y) // Misma posición que el rectángulo
                          //.MoveText(400, 600) // Misma posición que el rectángulo
                          .ShowText(texto)
//                          .ShowText("01/03/2027 10:00")
                          .EndText();

                    pdfDoc.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
