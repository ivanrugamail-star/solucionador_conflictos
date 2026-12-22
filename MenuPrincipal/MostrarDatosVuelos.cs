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
    public partial class MostrarDatosVuelos : Form
    {
        // Atributos

        FlightPlanList planList;
        double distanciaSeguridad;

        public MostrarDatosVuelos()
        {
            InitializeComponent();
            VuelosGridView.CellClick += new DataGridViewCellEventHandler(VuelosGridView_CellClick);
        }

        public void TomaFlightPlanList(FlightPlanList p, double distanciaSeguridad)
        // Lista con los FlightPlans
        {
            this.planList = p;
            this.distanciaSeguridad = distanciaSeguridad;
        }

        private void MostrarDatosVuelos_Load(object sender, EventArgs e)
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

            VuelosGridView.RowCount = planList.GetNumPlanList();
            VuelosGridView.ColumnCount = 7;
            VuelosGridView.Columns[0].HeaderCell.Value = "Identificador";
            VuelosGridView.Columns[1].HeaderCell.Value = "Aerolínea";
            VuelosGridView.Columns[2].HeaderCell.Value = "E-mail";
            VuelosGridView.Columns[3].HeaderCell.Value = "Teléfono";
            VuelosGridView.Columns[4].HeaderCell.Value = "Velocidad";
            VuelosGridView.Columns[5].HeaderCell.Value = "Coordenada x";
            VuelosGridView.Columns[6].HeaderCell.Value = "Coordenada y";


            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                VuelosGridView.Rows[i].Cells[0].Value = planList.GetFlightPlan(i).GetId();
                VuelosGridView.Rows[i].Cells[1].Value = planList.GetFlightPlan(i).GetAerolinea();
                VuelosGridView.Rows[i].Cells[2].Value = planList.GetFlightPlan(i).GetMail();
                VuelosGridView.Rows[i].Cells[3].Value = planList.GetFlightPlan(i).GetTelefono();
                VuelosGridView.Rows[i].Cells[4].Value = planList.GetFlightPlan(i).GetVelocidad();
                string cpx = planList.GetFlightPlan(i).GetCurrentPosition().GetX().ToString("N2");
                VuelosGridView.Rows[i].Cells[5].Value = cpx;
                string cpy = planList.GetFlightPlan(i).GetCurrentPosition().GetY().ToString("N2");
                VuelosGridView.Rows[i].Cells[6].Value = cpy;
                
            }
        }

        // Fase 9.2: Añadir el código necesario para que al clicar sobre la fila correspondiente a un vuelo se
        // abra un nuevo formulario que muestre la distancia entre ese vuelo y el otro
        private void VuelosGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar que la fila seleccionada es válida
            if (e.RowIndex >= 0 && e.RowIndex < planList.GetNumPlanList())
            {
                // Obtener el vuelo seleccionado basado en la fila
                FlightPlan vueloSeleccionado = planList.GetFlightPlan(e.RowIndex);

                // Abrir un nuevo formulario para calcular la distancia
                CalcularDistancia CalcularDistancia = new CalcularDistancia();
                CalcularDistancia.TomaFlightPlanList(planList, vueloSeleccionado);
                CalcularDistancia.ShowDialog();
            }
        }

        // Fase 6.1: Change speeds in any moment during simulation and restart simulation. 
        private void VuelosView_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;  // Índice de la fila
            int j = e.ColumnIndex;  // Índice de la columna

            // Solo modificar la velocidad si la columna editada es la de velocidad (j == 1)
            if (j == 1)
            {
                double nuevaVelocidad;

                // Validar que el valor introducido sea numérico y convertirlo a double
                if (!double.TryParse(VuelosGridView.Rows[i].Cells[j].Value.ToString(), out nuevaVelocidad))
                {
                    MessageBox.Show("Introduce un valor numérico válido para la velocidad.");
                    return; // Salir si no es un valor válido
                }

                // Comprobar si la velocidad es positiva y dentro del rango permitido
                if (nuevaVelocidad <= 0)
                {
                    MessageBox.Show("La velocidad tiene que ser positiva.");
                }
                else if (nuevaVelocidad > 750)
                {
                    MessageBox.Show("El valor de la velocidad tiene que ser menor o igual a 750 unidades.");
                }
                else
                {
                    // Modificar la velocidad del vuelo
                    planList.GetFlightPlan(i).SetVelocidad(nuevaVelocidad);

                    // Reiniciar todos los vuelos después de modificar la velocidad
                    planList.Restart();
                }
            }
        }




        private void CerrarBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
