using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace MenuPrincipal
{
    public partial class PlanesVuelo : Form
    {
        // Atributos

        string idA, idB, aerolineaA, aerolineaB; // identificador y nombre de la aerolinea
        double velA, velB, ixa, iya, cxa, cya, fxa, fya, ixb, iyb, cxb, cyb, fxb, fyb; // velocidades, coordenadas 
        string nombreFichero; //El nombre del fichero que queremos cargar
        string nombrePosicionesFichero; //El nombre del fichero que contiene las posiciones de los flight plans
        bool planesAdded; //Verifica si se ha cargado o no el fichero de planes de vuelo
        FlightPlan planA, planB; // recuperamos los FlightPlan
        FlightPlanList planList = new FlightPlanList(); // creamos un FlightPlanList para los vuelos
        bool ficheroCargado;
        int telefonoA,telefonoB;
        string mailA,mailB;
        CompañiasDB compañias=new CompañiasDB(); //Accedemos a la base de datos para que el autorelleno pueda usar los datos de las compañias ya definidas

        public bool GetPlanesAdded ()
        { return planesAdded; }

        // Retornamos True/False dependiendo si se ha cargado el fichero
        public bool ListLoadedCorrectly()
        {
            return this.ficheroCargado;
        }
        //Cargamos flight plans definidos en un fichero de texto existente
        private void cargarficheroBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt";

            DialogResult result = openFileDialog.ShowDialog();

            if (result == DialogResult.OK)
            {
                nombreFichero = openFileDialog.FileName;
                nombrePosicionesFichero = "PositionsList" + Path.GetFileNameWithoutExtension(nombreFichero) + ".txt";

                if (VerificarEscructuraFichero(nombreFichero))
                {
                    if (VerificarEscructuraPosiciones(nombrePosicionesFichero))
                    {
                        planList.SetFlightPlanList(planList.LeerFlightPlanList(nombreFichero));
                        planList.SetPositionsList(planList.LeerPositionsList(nombrePosicionesFichero));
                        if (planList.GetFlightPlanList()==null)
                        {
                            MessageBox.Show("El archivo no cumple con la estructura esperada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Lista cargada correctamente");
                            this.planesAdded = true;
                            this.ficheroCargado = true;
                            this.Close();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("El archivo no cumple con la estructura esperada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        //Debemos verificar que el fichero de planes de vuelo tiene la estructura correcta
        private bool VerificarEscructuraFichero(string nombreFichero)
        {
            try
            {
                StreamReader r = new StreamReader(nombreFichero);
                string linea = r.ReadLine();
                string[] trozos = linea.Split('\t');
                return trozos.Length == 11;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar la estructura del archivo: {ex.Message}");
                return false;
            }
        }

        //Seguidamente, debemos verificar que el fichero de posiciones de los diferentes planes de vuelo tiene la estructura correcta
        private bool VerificarEscructuraPosiciones(string nombreFichero)
        {
            try
            {
                StreamReader r = new StreamReader(nombreFichero);
                string linea = r.ReadLine();
                string[] trozos = linea.Split('\t');
                return trozos.Length == 2;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al verificar la estructura del archivo: {ex.Message}");
                return false;
            }
        }
        private void conflictobtn_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            compañias.Iniciar();
            DataTable dt = compañias.SeeAllData();
            int randomAeroA = random.Next(0, dt.Rows.Count);
            int randomAeroB = random.Next(0, dt.Rows.Count);
            Compañia randomAerolineaA = new Compañia(Convert.ToString(dt.Rows[randomAeroA][0]),
                                                   Convert.ToInt32(dt.Rows[randomAeroA][1]),
                                                   Convert.ToString(dt.Rows[randomAeroA][2]));

            Compañia randomAerolineaB = new Compañia(Convert.ToString(dt.Rows[randomAeroB][0]),
                                       Convert.ToInt32(dt.Rows[randomAeroB][1]),
                                       Convert.ToString(dt.Rows[randomAeroB][2]));
            IdBoxA.Text = "1";
            aerolineaBoxA.Text = randomAerolineaA.GetName();
            ixBoxA.Text = Convert.ToString(595.71);
            iyBoxA.Text = Convert.ToString(515.46);
            fxBoxA.Text = Convert.ToString(727);
            fyBoxA.Text = Convert.ToString(218);
            VelBoxA.Text = Convert.ToString(50);
            mailBoxA.Text = randomAerolineaA.GetEmail();
            telefonoBoxA.Text = Convert.ToString(randomAerolineaA.GetTlf());

            IdBoxB.Text = "2";
            aerolineaBoxB.Text = randomAerolineaB.GetName(); ;
            ixBoxB.Text = Convert.ToString(515.27);
            iyBoxB.Text = Convert.ToString(249.43);
            fxBoxB.Text = Convert.ToString(863.61);
            fyBoxB.Text = Convert.ToString(569.41);
            VelBoxB.Text = Convert.ToString(66);
            mailBoxB.Text = randomAerolineaB.GetEmail(); ;
            telefonoBoxB.Text = Convert.ToString(randomAerolineaB.GetTlf());
        }

        private void PlanesVuelo_Load(object sender, EventArgs e)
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

        public PlanesVuelo()
        {
            InitializeComponent();
        }

        public FlightPlanList DameFlightPlanList()
        // Devolvemos el FlightPlanList
        {
            return planList;
        }

        public bool PlansAddedCorrectly()
        // Devolvemos los planes añadidos
        {
            return this.planesAdded;
        }

        private void AutorellenoBtn_Click(object sender, EventArgs e) 
        // Autorellenar las casillas
        {
            Random random = new Random();

            int randomIdA = random.Next(100, 10000);
            int randomIdB = random.Next(100, 10000);
            int randomIxA = random.Next(0, 900);
            int randomIxB = random.Next(0, 900);
            int randomIyA = random.Next(0, 700);
            int randomIyB = random.Next(0, 700);
            int randomFxA = random.Next(0, 900);
            int randomFxB = random.Next(0, 900);
            int randomFyA = random.Next(0, 700);
            int randomFyB = random.Next(0, 700);
            int randomVelA = random.Next(50, 150);
            int randomVelB = random.Next(50, 150);

            compañias.Iniciar();
            DataTable dt=compañias.SeeAllData();
            int randomAeroA = random.Next(0, dt.Rows.Count);
            int randomAeroB = random.Next(0, dt.Rows.Count);
            Compañia randomAerolineaA=new Compañia(Convert.ToString(dt.Rows[randomAeroA][0]), 
                                                   Convert.ToInt32(dt.Rows[randomAeroA][1]), 
                                                   Convert.ToString(dt.Rows[randomAeroA][2]));

            Compañia randomAerolineaB = new Compañia(Convert.ToString(dt.Rows[randomAeroB][0]),
                                       Convert.ToInt32(dt.Rows[randomAeroB][1]),
                                       Convert.ToString(dt.Rows[randomAeroB][2]));

            IdBoxA.Text = randomIdA.ToString();
            ixBoxA.Text = randomIxA.ToString();
            iyBoxA.Text = randomIyA.ToString();
            fxBoxA.Text = randomFxA.ToString();
            fyBoxA.Text = randomFyA.ToString();
            VelBoxA.Text = randomVelA.ToString();
            aerolineaBoxA.Text = randomAerolineaA.GetName();
            mailBoxA.Text = randomAerolineaA.GetEmail();
            telefonoBoxA.Text = randomAerolineaA.GetTlf().ToString();

            IdBoxB.Text = randomIdB.ToString();
            ixBoxB.Text = randomIxB.ToString();
            iyBoxB.Text = randomIyB.ToString();
            fxBoxB.Text = randomFxB.ToString();
            fyBoxB.Text = randomFyB.ToString();
            VelBoxB.Text = randomVelB.ToString();
            aerolineaBoxB.Text = randomAerolineaB.GetName();
            mailBoxB.Text=randomAerolineaB.GetEmail();
            telefonoBoxB.Text=randomAerolineaB.GetTlf().ToString();
        }

        private void AñadirPlanesBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (IdBoxA.Text == "" || IdBoxB.Text == "" ||
                    ixBoxA.Text == "" || ixBoxB.Text == "" || iyBoxA.Text == "" || iyBoxB.Text == "" ||
                    fxBoxA.Text == "" || fxBoxB.Text == "" || fyBoxA.Text == "" || fyBoxB.Text == "" ||
                    VelBoxA.Text == "" || VelBoxB.Text == "" || aerolineaBoxA.Text== "" || aerolineaBoxB.Text=="" 
                    || mailBoxA.Text == "" || mailBoxB.Text == "" || telefonoBoxA.Text == "" || telefonoBoxB.Text == "")
                {
                    MessageBox.Show("Por favor, antes de añadir vuelos rellene todos los parámetros. ");
                }
                else
                {
                    // Vuelo A
                    idA = IdBoxA.Text.ToString();
                    aerolineaA = aerolineaBoxA.Text.ToString();
                    velA = Convert.ToDouble(VelBoxA.Text);
                    ixa = Convert.ToDouble(ixBoxA.Text);
                    iya = Convert.ToDouble(iyBoxA.Text);
                    cxa = Convert.ToDouble(ixBoxA.Text);
                    cya = Convert.ToDouble(iyBoxA.Text);
                    fxa = Convert.ToDouble(fxBoxA.Text);
                    fya = Convert.ToDouble(fyBoxA.Text);
                    telefonoA = Convert.ToInt32(telefonoBoxA.Text);
                    mailA=mailBoxA.Text.ToString();



                    // Vuelo B
                    idB = IdBoxB.Text;
                    aerolineaB = aerolineaBoxB.Text.ToString();
                    velB = Convert.ToDouble(VelBoxB.Text);
                    ixb = Convert.ToDouble(ixBoxB.Text);
                    iyb = Convert.ToDouble(iyBoxB.Text);
                    cxb = Convert.ToDouble(ixBoxB.Text);
                    cyb = Convert.ToDouble(iyBoxB.Text);
                    fxb = Convert.ToDouble(fxBoxB.Text);
                    fyb = Convert.ToDouble(fyBoxB.Text);
                    telefonoB = Convert.ToInt32(telefonoBoxB.Text);
                    mailB = mailBoxA.Text.ToString();

                    // Delimitamos los rangos de las coordenadas
                    if (ixa < 0 || iya < 0 || fxa < 0 || fya < 0 || ixb < 0 || iyb < 0 || fxb < 0 || fyb < 0 || velB < 0 || velA < 0)
                    {
                        MessageBox.Show("Los valores deben ser positivos.");
                    }
                    else if (ixa >= 900 || iya >= 700 || fxa >= 900 || fya >= 700 || ixb >= 900 || iyb >= 700 || fxb >= 900 || fyb >= 700)
                    {
                        MessageBox.Show("Los valores de X tienen que ser menores de 900 y los valores de Y tienen que ser menores de 700.");
                    }
                    else if (telefonoA.ToString().Length != 9 || telefonoB.ToString().Length != 9)
                    {
                        MessageBox.Show("Los valores del teléfono tinen que tener  9 dígitos.");
                    }

                    else
                    {
                        planA = new FlightPlan(idA, aerolineaA, velA, cxa, cya, fxa, fya,mailA,telefonoA);
                        planB = new FlightPlan(idB, aerolineaB, velB, cxb, cyb, fxb, fyb, mailB, telefonoB);

                        // añadimos planes de vuelo
                        planList.AddFlightPlan(planA);
                        planList.AddFlightPlan(planB);
                        planList.AddPositionStack(planA.GetPositionsStack());
                        planList.AddPositionStack(planA.GetPositionsStack());

                        planesAdded = true; // Confirmamos que los planes de vuelo se han añadido correctamente
                    }
                    AñadirMasFlightPlan form = new AñadirMasFlightPlan();
                    form.ShowDialog();

                    if (!form.AñadirOtroPlan())
                    {
                        this.Close();
                    }
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Error al introducir los datos: {ex.Message}");
            }
        }
    }
}

