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
    public partial class AñadirMasFlightPlan : Form
    {
        public AñadirMasFlightPlan()
        {
            InitializeComponent();
        }

        //Atributo
        bool añadir;

        private void AñadirMasFlightPlan_Load(object sender, EventArgs e) // fondo de pantalla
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

        // retorna true si queremos añadir otro flight plan
        public bool AñadirOtroPlan()
        {
            return this.añadir;
        }

        //si le damos a aceptar añadiremos otros dos planes mas
        private void aceptarBtn_Click(object sender, EventArgs e)
        {
            añadir = true;
            this.Close();
        }
        //No añadimos mas planes de vuelos
        private void cancelarBtn_Click(object sender, EventArgs e)
        {
            añadir = false;
            this.Close();
        }
    }
}
