using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using FlightLib;

namespace MenuPrincipal
{
    public partial class AvisoCompañia : Form
    {
        FlightPlanList planList=new FlightPlanList();
        double distanciaSeguridad;
        int tiempoCiclo;
        public AvisoCompañia(FlightPlanList planList, double distanciaSeguridad, int tiempoCiclo)
        {
            InitializeComponent();
            this.planList = planList;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
        }

        private void descargarBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.FileName = "CambiosVelocidad_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".pdf";
            guardar.Filter = "Archivos PDF|*.pdf";
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                {
                    Document pdfdoc = new Document(PageSize.A4, 25, 25, 25, 25);
                    PdfWriter writer = PdfWriter.GetInstance(pdfdoc, stream);
                    pdfdoc.Open();

                    pdfdoc.Add(new Phrase(""));
                    for (int i = 0;i<planList.GetNumPlanList();i++)
                    {
                        if (planList.GetFlightPlan(i).GetCambiovelocidad()==true)
                        {
                            pdfdoc.Add(new Phrase("\bMODIFICACIONES DE VELOCIDAD: \b" + "El avion de la compañia "+ planList.GetFlightPlan(i).GetAerolinea()+", con identificador "+ planList.GetFlightPlan(i).GetId() +
                                " y con correo "+ planList.GetFlightPlan(i).GetMail() + " y nº de teléfono "+ planList.GetFlightPlan(i).GetTelefono() + "," +
                            " ha tenido un cambio de velocidad de "+ planList.GetFlightPlan(i).GetInitialVelocidad()
                            + " a "+ planList.GetFlightPlan(i).GetVelocidad() + ". Notifique los cambios. \n"));
                        }
                    }
                    pdfdoc.Close();
                    stream.Close();
                }
            }
            MessageBox.Show("PDF creado con éxito");
            this.Close();
            this.Hide();
            EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo, planList);
            form.ShowDialog();
        }

        private void AvisoCompañia_Load(object sender, EventArgs e)
        {
            // Obtener la ruta relativa de la imagen 
            string rutaImagen = "Recursos/558778-Cessna Citation CJ4 Gen3 Air-to-Air 002-cb57b9-original-1729515837 - copia.jpg";

            // Comprobar si la imagen existe
            if (System.IO.File.Exists(rutaImagen))
            {
                // Establecer la imagen de fondo desde la ruta relativa
                this.BackgroundImage = System.Drawing.Image.FromFile(rutaImagen);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void cerrarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Hide();
            EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo, planList);
            form.ShowDialog();
        }
    }
}
