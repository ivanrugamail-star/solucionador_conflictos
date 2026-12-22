using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MenuPrincipal
{
    public partial class ConflictoDetectado : Form
    {
        // Atributos

        FlightPlanList planList;
        double distanciaSeguridad;
        int tiempoCiclo;

        private void ConflictoDetectado_Load(object sender, EventArgs e)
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
        }    

        public ConflictoDetectado(FlightPlanList planList, double distanciaSeguridad, int tiempoCiclo)
        {
            InitializeComponent();

            this.planList = planList;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = tiempoCiclo;
        }

        private void AceptarBtn_Click(object sender, EventArgs e)
        // Si se acepta la resolución del conflicto
        {
            // Resuelve el conflicto en caso de que sea posible
            if (!planList.ConflictoResuelto(distanciaSeguridad))
            {
                MessageBox.Show("No se ha podido solucionar el conflicto, van a suceder colisiones");
                CancelarBtn.PerformClick();
            }
            else
            {

                if (planList.ResuelveConflicto(distanciaSeguridad) == -1)
                {
                    MessageBox.Show("No se ha podido solucionar el conflicto");
                    CancelarBtn.PerformClick();
                }
                else
                {
                    this.Close();
                    ResolverConflicto form2 = new ResolverConflicto(planList, distanciaSeguridad, tiempoCiclo);
                    form2.ShowDialog();

                }
            }
        }

        private void CancelarBtn_Click(object sender, EventArgs e)
        // Conflicto ignorado, se iniciará la simulación con las velocidades dadas por el usuario.
        {
            this.Close();
            EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo, planList);
            form.ShowDialog();

        }
    }
}
