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
    public partial class CalcularDistancia : Form
    {
        FlightPlanList planList;
        FlightPlan vueloSeleccionado;

        public CalcularDistancia()
        {
            InitializeComponent();
        }

        public void TomaFlightPlanList(FlightPlanList p, FlightPlan vuelo)
        {
            this.planList = p;
            this.vueloSeleccionado = vuelo;
        }

        private void CalcularDistancia_Load(object sender, EventArgs e)
        {
            if (planList.GetNumPlanList() > 1)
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

                // Obtener el segundo vuelo para calcular la distancia
                FlightPlan otroVuelo = ObtenerOtroVuelo();

                // Calcular la distancia usando el método Distancia de FlightPlan
                double distancia = vueloSeleccionado.Distancia(otroVuelo);

                // Actualizar la etiqueta con la distancia calculada
                distanciaLbl.Text = $"La distancia entre {vueloSeleccionado.GetId()} y {otroVuelo.GetId()} es de {distancia:N2} km";
            }
        }

        private FlightPlan ObtenerOtroVuelo()
        {
            // Obtener el índice del vuelo seleccionado en la lista
            int index = planList.GetFlightPlanList().IndexOf(vueloSeleccionado);

            // Seleccionamos el siguiente vuelo en la lista
            int siguienteIndex = (index + 1) % planList.GetNumPlanList(); // Si es el último, volvemos al primero
            return planList.GetFlightPlan(siguienteIndex);
        }

    }
}
