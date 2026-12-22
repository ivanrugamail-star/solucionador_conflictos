using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace MenuPrincipal
{
    public partial class MenuPrincipal : Form
    {
        // Atributos

        FlightPlanList planList = new FlightPlanList();
        double distanciaSeguridad;
        int tiempoCiclo;
        bool vuelosAdded = false;
        bool parametrosAdded = false;
        bool ficheroLoaded = false;

        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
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

        // Fase 2.2:Incorporar una primera opción que abra un nuevo formulario en el que introducir los
        // datos de los dos planes de vuelo implicados, verificando que no hay errores en los datos
        // de entrada.Naturalmente, los datos se cargarán en dos objetos de la clase FlightPlan.
        private void introducirPlanesDeVueloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlanesVuelo form = new PlanesVuelo();
            form.ShowDialog();

            this.planList = form.DameFlightPlanList();
            this.vuelosAdded = form.PlansAddedCorrectly();
            ficheroLoaded = form.ListLoadedCorrectly();

        }

        // Fase 2.3: Incorporar una segunda opción al menu que abra un nuevo formulario para introducir
        // la distancia de seguridad y el tiempo de ciclo, verificando que no hay errores en los datos
        // de entrada.
        private void introducirParametrosSimulacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Distancia_Ciclos form2 = new Distancia_Ciclos();
            form2.ShowDialog();

            this.tiempoCiclo = form2.DameTiempoCiclo();
            this.distanciaSeguridad = form2.DameDistanciaSeguridad();
            parametrosAdded = form2.AddedCorrectly();
        }

        // Fase 3.1:  Añadir una tercera opción al menú que abra un formulario en el que se muestre
        // el espacio aéreo y la ubicación inicial de los dos vuelos.
        private void iniciarSimulaciónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if ( (vuelosAdded || ficheroLoaded) && parametrosAdded == true)
            {
                // abrir form si habra conflicto
                if (this.planList.HabraConflicto(distanciaSeguridad))
                {
                    ConflictoDetectado form = new ConflictoDetectado(planList, distanciaSeguridad, tiempoCiclo);
                    form.ShowDialog();
                }
                else
                {
                    EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo, planList);
                    form.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Defina los planes de vuelo y/o los parametros.");
            }
        }
        private void verCompañiaToolStripMenuItem_Click(object sender, EventArgs e)
        //Formulario donde salen las compañias
        {
            DatosCompañias a = new DatosCompañias();
            a.ShowDialog();
        }

        private void añadirCompañiasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AñadirCompañia a = new AñadirCompañia();
            a.ShowDialog();
        }

        private void funcionesBtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Para mejorar y facilitar el uso de nuestra herramienta de resolución de conclifto hemos implementado:" +
                "\n"+"\n" + "- Añade más de dos planes de vuelo de forma manual sin tener que cargar necesariamente un fichero."
                +"\n"+"\n" + "- Permite descargar un documento PDF con todos los cambios de velocidad realizados antes de iniciar la simulación " +
                "para poder evitar conflictos y comunicarlos a las compañías y aeronaves afectadas más fácilmente."
                +"\n"+ "\n" + "- En caso que haya conflictos en el espacio aéreo, descarga un documento PDF donde aparecen aquellos aviones afectados."
                +"\n"+ "\n" + "- Para poder centrarte en la trayectoria de un avión o de varios en concreto, aplica nuestro filtro en el espacio aéreo."
                +"\n"+ "\n" + "- Si lo deseas, duplica la velocidad de los vuelos para acelerar la simulación.");
        }
    }
}
