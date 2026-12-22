using FlightLib;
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

namespace MenuPrincipal
{
    public partial class ResolverConflicto : Form
    {
        //Atributos

        FlightPlanList planList;
        double distanciaSeguridad;
        int tiempoCiclo;
        DataGridViewCheckBoxColumn velCheckBox = new DataGridViewCheckBoxColumn();

        // Listas de velocidades iniciales y actuales
        List<double> initialVelocidades = new List<double>();
        List<double> currentVelocidades = new List<double>();

        // Inicializamos el formulario
        public ResolverConflicto(FlightPlanList planList, double distanciaSeguridad, int cicloTiempo)
        {
            InitializeComponent();

            this.planList = planList;
            this.distanciaSeguridad = distanciaSeguridad;
            this.tiempoCiclo = cicloTiempo;

            MostrarResultados();
        }

        private void ResolverConflicto_Load(object sender, EventArgs e)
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

        // Mostramos los resultados de la resolución del conflicto
        private void MostrarResultados()
        {
            velocidadesGridView.RowCount = planList.GetNumPlanList();
            velocidadesGridView.ColumnCount = 6;
            velocidadesGridView.RowHeadersVisible = false;

            velocidadesGridView.Columns[0].HeaderCell.Value = "ID";
            velocidadesGridView.Columns[1].HeaderCell.Value = "Aerolinea";
            velocidadesGridView.Columns[2].HeaderCell.Value = "E-mail";
            velocidadesGridView.Columns[3].HeaderCell.Value = "Teléfono";
            velocidadesGridView.Columns[4].HeaderCell.Value = "Velocidad inicial";
            velocidadesGridView.Columns[5].HeaderCell.Value = "Velocidad nueva";

            velCheckBox.HeaderText = "Seleccionar";
            velCheckBox.Name = "CheckBoxColumn";
            velocidadesGridView.Columns.Add(velCheckBox);

            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                velocidadesGridView.Rows[i].Cells[0].Value = planList.GetFlightPlan(i).GetId();
                velocidadesGridView.Rows[i].Cells[1].Value = planList.GetFlightPlan(i).GetAerolinea();
                velocidadesGridView.Rows[i].Cells[2].Value = planList.GetFlightPlan(i).GetMail();
                velocidadesGridView.Rows[i].Cells[3].Value = planList.GetFlightPlan(i).GetTelefono();
                velocidadesGridView.Rows[i].Cells[4].Value = planList.GetFlightPlan(i).GetInitialVelocidad();
                velocidadesGridView.Rows[i].Cells[5].Value = planList.GetFlightPlan(i).GetVelPropuesta();
            }
        }

        // Botón para cambiar todas las velocidades a su nueva velocidad
        private void CambiarTodasBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Close();

            StreamWriter w = new StreamWriter("Informe.txt");
            int i = 0;
            while ( i <  velocidadesGridView.Rows.Count)
            {
                planList.GetFlightPlan(i).SetVelocidad(Convert.ToDouble(velocidadesGridView.Rows[i].Cells[5].Value));
                if (Convert.ToInt32(velocidadesGridView.Rows[i].Cells[4].Value) != Convert.ToInt32(velocidadesGridView.Rows[i].Cells[5].Value))
                {
                    w.WriteLine("El avion de la compañia {0}, con identificador {1} y con correo {2} y nº de teléfono {3}," +
                            " ha tenido un cambio de velocidad de {4} a {5}. Notifique los cambios. \n", planList.GetFlightPlan(i).GetAerolinea()
                            , planList.GetFlightPlan(i).GetId(), planList.GetFlightPlan(i).GetMail(), planList.GetFlightPlan(i).GetTelefono(), planList.GetFlightPlan(i).GetInitialVelocidad()
                            , planList.GetFlightPlan(i).GetVelocidad());

                    planList.GetFlightPlan(i).SetCambioVelocidad(true);

                }
                i++;
            }
            AvisoCompañia formulario = new AvisoCompañia(planList,distanciaSeguridad,tiempoCiclo);
            formulario.Show();
        }

        private void cambiarSeleccionadasBtn_Click(object sender, EventArgs e)
        {
            StreamWriter w = new StreamWriter("Informe.txt");
            bool seleccionada = false;
            foreach (DataGridViewRow row in velocidadesGridView.Rows)
            {
                // Verifica si la casilla de verificación está marcada
                DataGridViewCheckBoxCell checkBox = (DataGridViewCheckBoxCell)row.Cells["CheckBoxColumn"];

                if (Convert.ToBoolean(checkBox.Value))
                {
                    seleccionada = true;
                    int i = row.Index;
                    if (Convert.ToInt32(velocidadesGridView.Rows[i].Cells[4].Value) == Convert.ToInt32(velocidadesGridView.Rows[i].Cells[5].Value))
                    {
                        MessageBox.Show("Has seleccionado una fila donde no se aplica ningún cambio de velocidad para resolver el conflicto.");
                    }
                    else
                    {
                        planList.GetFlightPlan(i).SetVelocidad(planList.GetFlightPlan(i).GetVelPropuesta());
                        w.WriteLine("El avion de la compañia {0}, con identificador {1} y con correo {2} y nº de teléfono {3}," +
                            " ha tenido un cambio de velocidad de {4} a {5}. Notifique los cambios. \n", planList.GetFlightPlan(i).GetAerolinea()
                            , planList.GetFlightPlan(i).GetId(), planList.GetFlightPlan(i).GetMail(), planList.GetFlightPlan(i).GetTelefono(), planList.GetFlightPlan(i).GetInitialVelocidad()
                            , planList.GetFlightPlan(i).GetVelocidad());

                        planList.GetFlightPlan(i).SetCambioVelocidad(true);
                    }
                }
            }
            if (!seleccionada)
            {
                MessageBox.Show("No has seleccionado ninguna casilla, van a suceder colisiones.");
                EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo,planList);
                form.ShowDialog();
            }
            else
            {
                AvisoCompañia formulario = new AvisoCompañia(planList, distanciaSeguridad, tiempoCiclo);
                formulario.Show();
            }
            w.Close();
            this.Close();
            this.Hide();
        }
    }
}
