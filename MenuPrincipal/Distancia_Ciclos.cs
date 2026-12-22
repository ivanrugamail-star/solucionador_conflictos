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
    public partial class Distancia_Ciclos : Form
    {
        // Atributos

        int tiempoCiclo; // tiempo de ciclo
        double distanciaSeguridad; // distancia de seguridad
        bool parametrosAdded = false;

        public Distancia_Ciclos()
        {
            InitializeComponent();
        }
        private void Distancia_Ciclos_Load(object sender, EventArgs e) // fondo de pantalla
        {
            // Obtener la ruta relativa de la imagen 
            string rutaImagen = "Recursos/558778-Cessna Citation CJ4 Gen3 Air-to-Air 002-cb57b9-original-1729515837.jpg";

            // Comprobar si la imagen existe
            if (System.IO.File.Exists(rutaImagen))
            {
                // Establecer la imagen de fondo desde la ruta relativa
                this.BackgroundImage = Image.FromFile(rutaImagen);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        public int DameTiempoCiclo()
        {
            return this.tiempoCiclo;
        }

        // Retornamos la distancia de seguridad
        public double DameDistanciaSeguridad()
        {
            return this.distanciaSeguridad;
        }

        // Retornamos los parámetros añadidos
        public bool AddedCorrectly()
        {
            return this.parametrosAdded;
        }

        // Autorelleno de la distancia de seguridad y el tiempo de ciclo
        private void AutorellenoBtn_Click(object sender, EventArgs e)
        {
            DistanciaSeguridadBox.Text = "45";
            TiempoCicloBox.Text = "5";
        }

        // Recoge parámetros escritos por el usuario
        private void AceptarBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(TiempoCicloBox.Text) <= 0 || Convert.ToDouble(DistanciaSeguridadBox.Text) <= 0)
                {
                    MessageBox.Show("Los parámetros no pueden ser negativos");
                }
                else if (Convert.ToDouble(DistanciaSeguridadBox.Text) >= 300)
                {
                    MessageBox.Show("La distancia de seguridad es demasiado grande, no puede ser mayor a 300.");
                }
                else if (Convert.ToInt32(TiempoCicloBox.Text) >= 50)
                {
                    MessageBox.Show("El tiempo de ciclo es demasiado grande, no puede ser mayor a 50.");
                }
                else
                {
                    tiempoCiclo = Convert.ToInt32(TiempoCicloBox.Text);
                    distanciaSeguridad = Convert.ToDouble(DistanciaSeguridadBox.Text);

                    parametrosAdded = true; // Confirmamos que los parámetros se han añadido correctamente
                    MessageBox.Show("Los parametros se han añadido correctamente");
                    this.Close();
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Error de formato: {ex.Message}");
            }
            this.Close();
        }
    }
}
