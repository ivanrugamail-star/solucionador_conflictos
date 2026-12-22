using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuPrincipal
{
    public partial class DistanciaVuelos : Form
    {
        FlightPlanList planList = new FlightPlanList();
        double distanciaSeguridad;
        public DistanciaVuelos(FlightPlanList planList, double distanciaSeguridad)
        {
            InitializeComponent();
            this.planList = planList;
            this.distanciaSeguridad= distanciaSeguridad;
        }

        private void DistanciaVuelos_Load(object sender, EventArgs e)
        {
            // Obtener la ruta relativa de la imagen 
            string rutaImagen = "Recursos/558778-Cessna Citation CJ4 Gen3 Air-to-Air 002-cb57b9-original-1729515837 - copia.jpg";

            // Comprobar si la imagen existe
            if (System.IO.File.Exists(rutaImagen))
            {
                // Establecer la imagen de fondo desde la ruta relativa
                this.BackgroundImage = Image.FromFile(rutaImagen);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            distanciasGridView.ColumnCount = planList.GetNumPlanList()+1;
            distanciasGridView.RowCount = planList.GetNumPlanList()+1;
            distanciasGridView.Rows[0].Cells[0].Value = "Identificadores";
            for (int j=1;j<=planList.GetNumPlanList(); j++)
            {
                distanciasGridView.Rows[0].Cells[j].Value = Convert.ToString(planList.GetFlightPlan(j-1).GetId());
            }
            for (int l=1;l<=planList.GetNumPlanList();l++)
            {
                distanciasGridView.Rows[l].Cells[0].Value= Convert.ToString(planList.GetFlightPlan(l-1).GetId());
            }

            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                for (int k = i + 1; k < planList.GetNumPlanList(); k++)
                {
                    double distancia = planList.GetFlightPlan(i).Distancia(planList.GetFlightPlan(k));
                    distanciasGridView.Rows[i+1].Cells[k+1].Value = distancia.ToString("F2");
                    distanciasGridView.Rows[k+1].Cells[i+1].Value = distancia.ToString("F2");
                    if (distancia<distanciaSeguridad)
                    {
                        distanciasGridView.Rows[i+1].Cells[k+1].Style.BackColor= Color.LightSkyBlue;
                        distanciasGridView.Rows[k+1].Cells[i+1].Style.BackColor = Color.LightSkyBlue;
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Hide();
        }

    }
}
