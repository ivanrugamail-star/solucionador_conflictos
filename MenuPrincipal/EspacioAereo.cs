using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace MenuPrincipal
{
    public partial class EspacioAereo : Form
    {
        // Atributos
        FlightPlanList initialPlan = new FlightPlanList();
        FlightPlanList planList = new FlightPlanList();
        int tiempoCiclo;
        double distanciaSeguridad;
        List<PictureBox> vuelos = new List<PictureBox>();
        List<Label> ids=new List<Label>();
        string nombreFichero;
        string nombrePosicionesFichero;
        bool ficheroGuardado;
        float escala;

        private void EspacioAereo_Load(object sender, EventArgs e) // fondo de pantalla
        {
            // Obtener la ruta relativa de la imagen 
            string rutaImagen = "Recursos/558778-Cessna Citation CJ4 Gen3 Air-to-Air 002-cb57b9-original-1729515837.jpg";

            // Comprobar si la imagen existe
            if (System.IO.File.Exists(rutaImagen))
            {
                // Establecer la imagen de fondo desde la ruta relativa
                this.BackgroundImage = System.Drawing.Image.FromFile(rutaImagen);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private RectangleF ObtenerLimitesEspacioAereo()
        {
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var vuelo in planList.GetFlightPlanList())
            {
                var posInicial = vuelo.GetInitialPosition();
                var posFinal = vuelo.GetFinalPosition();
                var posActual = vuelo.GetCurrentPosition();

                minX = (float)Math.Min(minX, Math.Min(posInicial.GetX(), Math.Min(posFinal.GetX(), posActual.GetX())));
                minY = (float)Math.Min(minY, Math.Min(posInicial.GetY(), Math.Min(posFinal.GetY(), posActual.GetY())));
                maxX = (float)Math.Max(maxX, Math.Max(posInicial.GetX(), Math.Max(posFinal.GetX(), posActual.GetX())));
                maxY = (float)Math.Max(maxY, Math.Max(posInicial.GetY(), Math.Max(posFinal.GetY(), posActual.GetY())));

            }

            return new RectangleF(minX, minY, maxX - minX, maxY - minY);
        }
        private PointF EscalarCoordenadas(float x, float y, RectangleF limites, Size panelSize)
        {
            float escalaX = panelSize.Width / limites.Width;
            float escalaY = panelSize.Height / limites.Height;
            float escala = Math.Min(escalaX, escalaY); // Mantén proporción

            float offsetX = (panelSize.Width - limites.Width * escala) / 2; // Centra horizontalmente
            float offsetY = (panelSize.Height - limites.Height * escala) / 2; // Centra verticalmente

            float escaladoX = (x - limites.X) * escala + offsetX;
            float escaladoY = (y - limites.Y) * escala + offsetY;

            return new PointF(escaladoX, escaladoY);
        }


        private void Pinteo()
        {
            var limites = ObtenerLimitesEspacioAereo();
            Size panelSize = SimPanel.Size;

            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                var vuelo = planList.GetFlightPlan(i);
                var posActual = vuelo.GetCurrentPosition();

                // Escala la posición actual al tamaño del panel
                PointF posEscalada = EscalarCoordenadas((float)posActual.GetX(), (float)posActual.GetY(), limites, panelSize);

                // Ajusta la posición del PictureBox correspondiente
                vuelos[i].Location = new Point((int)posEscalada.X - vuelos[i].Width / 2,
                                               (int)posEscalada.Y - vuelos[i].Height / 2);
                ids[i].Location= new Point((int)posEscalada.X,(int)posEscalada.Y);
            }
        }

        public void PintarAvion()
        {
            int i = 0;

            // Carga la imagen una vez fuera del bucle
            string imagenPath = "Recursos/walking-triangular-arrow-interface-symbol_55284.png";
            Bitmap imagenOriginal = (Bitmap)System.Drawing.Image.FromFile(imagenPath);

            while (i < planList.GetNumPlanList())
            {
                int cpx = (int)planList.GetFlightPlan(i).GetCurrentPosition().GetX();
                int cpy = (int)planList.GetFlightPlan(i).GetCurrentPosition().GetY();
                PictureBox representacion = new PictureBox();
                FlightPlan vuelo = planList.GetFlightPlan(i);

                // Definimos las características del PictureBox
                representacion.ClientSize = new Size(20, 20);
                representacion.SizeMode = PictureBoxSizeMode.StretchImage;

                // Calcula el ángulo del avión y rota la imagen
                float angulo = (float)(vuelo.GetAngle() + 90);
                Bitmap imagenRotada = RotarImagen(imagenOriginal, angulo);

                // Asigna la imagen rotada al PictureBox
                representacion.Image = imagenRotada;
                SimPanel.Controls.Add(representacion);
                vuelos.Add(representacion);

                representacion.Tag = i;
                representacion.Click += new System.EventHandler(this.InfoPlanesVuelos);

                // ID label
                Label idLbl = new Label();
                idLbl.Text = Convert.ToString(planList.GetFlightPlan(i).GetId());
                idLbl.Location = new Point(27 + cpx / 2, (-15) + cpy / 2);
                idLbl.Size = new Size(50, 23);
                idLbl.BackColor = Color.Transparent;
                idLbl.TextAlign = ContentAlignment.MiddleCenter;
                idLbl.Font = new System.Drawing.Font("Arial", 8, FontStyle.Bold);

                SimPanel.Controls.Add(idLbl);
                ids.Add(idLbl);
                i++;
            }

            Pinteo();
            timer2.Interval = 100;
            timer2.Start();
        }

        // Orientamos en dirección a la trayectoria la imagen del avión
        private Bitmap RotarImagen(Bitmap originalImage, float angle)
        {
            Bitmap rotatedImage = new Bitmap(originalImage.Width, originalImage.Height);
            rotatedImage.SetResolution(originalImage.HorizontalResolution, originalImage.VerticalResolution);

            using (Graphics g = Graphics.FromImage(rotatedImage))
            {
                g.TranslateTransform(originalImage.Width / 2, originalImage.Height / 2);
                g.RotateTransform(angle);
                g.TranslateTransform(-originalImage.Width / 2, -originalImage.Height / 2);
                g.DrawImage(originalImage, new Point(0, 0));
            }
            return rotatedImage;
        }

        public EspacioAereo(FlightPlanList planList, double distanciaSeguridad, int tiempoCiclo, FlightPlanList initialPlan)
        {
            InitializeComponent();
            this.initialPlan= initialPlan;
            this.planList = planList;
            this.tiempoCiclo = tiempoCiclo;
            this.distanciaSeguridad = distanciaSeguridad;

            PintarAvion();
            SimPanel.Paint += new PaintEventHandler(PintarDistanciaSeguridad);
            SimPanel.Invalidate();   
        }

        // Fase 4.1:Añadir al formulario de simulación un botón que hace que los dos aviones se muevan
        // un ciclo.
        private void MoverBtn_Click(object sender, EventArgs e)
        {
            planList.Mover(tiempoCiclo);
            Pinteo();
            SimPanel.Paint += new PaintEventHandler(PintarDistanciaSeguridad);
            SimPanel.Invalidate();
            for (int i = 0; (i < planList.GetFlightPlanList().Count); i++)
            {
                if (planList.GetFlightPlanList()[i].HasArrived())
                { planList.GetFlightPlanList()[i].SetVelocidad(0); }
            }
        }

        // Fase 5.1:. Añadir el código necesario para que al clicar el usuario sobre uno de los aviones se
        // abra un formulario que muestre la información de ese avión.

        private void InfoPlanesVuelos(object sender, EventArgs e)
        {
            PictureBox representacion = (PictureBox)sender;
            int i = (int)representacion.Tag;
            InfoPlanesVuelos f = new InfoPlanesVuelos(planList.GetFlightPlan(i), planList);
            f.SetInfoPlan(i);
            f.ShowDialog();
            f.Close();
        }

        // Fase 6.1:  Añadir el código necesario para mostrar una línea del origen al destino del plan de
        // vuelo y comprueba que los aviones se mueven a través de dicha trayectoria.
        private void SimPanel_Paint(object sender, PaintEventArgs e)
        {
            var limites = ObtenerLimitesEspacioAereo(); // Obtén los límites del espacio aéreo
            Size panelSize = SimPanel.Size; // Tamaño del panel de simulación

            Graphics graphics = e.Graphics;

            // Define las plumas (Pen) para las trayectorias
            using (Pen penTrayectoria1 = new Pen(Color.Gray))
            using (Pen penTrayectoria2 = new Pen(Color.Red))
            {
                foreach (var vuelo in planList.GetFlightPlanList())
                {
                    var inicial = vuelo.GetInitialPosition(); // Posición inicial del vuelo
                    var actual = vuelo.GetCurrentPosition(); // Posición actual del vuelo
                    var final = vuelo.GetFinalPosition(); // Posición final del vuelo

                    // Escala las coordenadas de cada posición
                    PointF posInicialEscalada = EscalarCoordenadas((float)inicial.GetX(), (float)inicial.GetY(), limites, panelSize);
                    PointF posActualEscalada = EscalarCoordenadas((float)actual.GetX(), (float)actual.GetY(), limites, panelSize);
                    PointF posFinalEscalada = EscalarCoordenadas((float)final.GetX(), (float)final.GetY(), limites, panelSize);

                    // Dibuja las trayectorias
                    graphics.DrawLine(penTrayectoria2, posActualEscalada, posFinalEscalada); // Línea desde inicio a destino
                    graphics.DrawLine(penTrayectoria1, posInicialEscalada, posActualEscalada); // Línea desde inicio a posición actual
                }
            } // Las plumas se eliminan automáticamente al salir del bloque "using"
        }



        // Fse 7.1: Añadir el código necesario para dibujar una elipse alrededor de cada avión mostrando
        // el tamaño de la distancia de seguridad. El avión se debe situar en el centro de la elipse
        // cuando realizamos el movimiento a lo largo de la trayectoria.
        private void PintarDistanciaSeguridad(object sender, PaintEventArgs e)
        {
            System.Drawing.Graphics graphics = e.Graphics;

            // Obtén los límites y el tamaño del panel
            var limites = ObtenerLimitesEspacioAereo();
            Size panelSize = SimPanel.Size;

            // Calcula la escala para ajustar las coordenadas al panel
            float escalaX = panelSize.Width / limites.Width;
            float escalaY = panelSize.Height / limites.Height;
            this.escala = Math.Min(escalaX, escalaY); // Mantén proporción
            int r = Convert.ToInt32(this.distanciaSeguridad*escala);

            int i = 0;
            while (i < planList.GetNumPlanList())
            {
                Position posActual = planList.GetFlightPlan(i).GetCurrentPosition();

                // Escala la posición actual del avión
                PointF posEscalada = EscalarCoordenadas((float)posActual.GetX(), (float)posActual.GetY(), limites, panelSize);

                // Dibuja el círculo de distancia de seguridad (elipse)
                Point locationCirc = new Point((int)posEscalada.X - r / 2, (int)posEscalada.Y - r / 2);
                System.Drawing.Rectangle circ = new System.Drawing.Rectangle(locationCirc, new Size(r, r));
                graphics.DrawEllipse(Pens.Black, circ); // Dibuja el borde del círculo

                i++;
            }
        }


        // Fase 8.1: Incorporar al formulario de simulación los botones y código necesarios para poder
        //realizar una simulación automática(iniciar y detener simulación automática). 
        private void timer1_Tick(object sender, EventArgs e)
        {
            planList.Mover(tiempoCiclo);
            for (int i = 0; (i < planList.GetFlightPlanList().Count); i++)
            {
                if (planList.GetFlightPlanList()[i].HasArrived())
                { planList.GetFlightPlanList()[i].SetVelocidad(0); }
            }
            SimPanel.Invalidate();
            Pinteo();
        }

        private void IniciarPic_Click(object sender, EventArgs e) // Inicia la simulación automatica
        {
            timer1.Interval = 100;
            timer1.Start();
        }

        private void DetenerPic_Click(object sender, EventArgs e) // Detien la simulacion automatica
        {
            timer1.Stop();
        }

        // Fase 9.1: Incorporar al formulario de simulación un nuevo botón que al ser clicado muestra un
        // formulario con un DataGridView que muestra los datos de los dos vuelos.
        private void datosPlanesVueloBtn_Click(object sender, EventArgs e)
        {
            MostrarDatosVuelos form = new MostrarDatosVuelos();
            form.TomaFlightPlanList(planList, distanciaSeguridad);
            form.Show();
        }

        // Fase 10.1: Añadir el código necesario para informar al usuario, durante la simulación, del momento
        // en el que los vuelos están a una distancia inferior a la de seguridad.
        private void PintarAvionesRojoConflicto(object sender, PaintEventArgs e)
        {
            // Pintamos el círculo de los aviones en rojo cuando entran en colisión
            System.Drawing.Graphics graphics = e.Graphics;
            int r = Convert.ToInt32(this.distanciaSeguridad*this.escala);

            // Creamos el pincel de color rojo
            SolidBrush myBrush = new SolidBrush(Color.Red);

            // Obtener los límites del espacio aéreo
            var limites = ObtenerLimitesEspacioAereo();
            Size panelSize = SimPanel.Size;

            Position icp, kcp;

            for (int i = 0; i < planList.GetFlightPlanList().Count; i++)
            {
                for (int k = i + 1; k < planList.GetFlightPlanList().Count; k++)
                {
                    // Comprobamos si hay conflicto entre los vuelos
                    if (planList.GetFlightPlanList()[i].HayConflicto(planList.GetFlightPlanList()[k], distanciaSeguridad))
                    {
                        // Obtenemos las posiciones actuales de los aviones
                        icp = planList.GetFlightPlan(i).GetCurrentPosition();
                        kcp = planList.GetFlightPlan(k).GetCurrentPosition();

                        // Escalamos las posiciones de los aviones al tamaño del panel
                        PointF pos1Escalada = EscalarCoordenadas((float)icp.GetX(), (float)icp.GetY(), limites, panelSize);
                        PointF pos2Escalada = EscalarCoordenadas((float)kcp.GetX(), (float)kcp.GetY(), limites, panelSize);

                        // Dibujamos los círculos rojos alrededor de los aviones en conflicto
                        graphics.FillEllipse(myBrush, new System.Drawing.Rectangle((int)pos1Escalada.X - r / 2,
                            (int)pos1Escalada.Y - r / 2, r, r));
                        graphics.FillEllipse(myBrush, new System.Drawing.Rectangle((int)pos2Escalada.X - r / 2,
                            (int)pos2Escalada.Y - r / 2, r, r));
                    }
                }
            }

            // Limpiamos los recursos del pincel
            myBrush.Dispose();
        }


        private void timer2_Tick(object sender, EventArgs e)
        // Timer2 detecta colicion entre vuelos
        {
            bool conflicto = false;

            for (int i = 0; i < planList.GetFlightPlanList().Count; i++)
            {
                for (int k = i + 1; k < planList.GetFlightPlanList().Count; k++)
                {
                    if (planList.GetFlightPlanList()[i].HayConflicto(planList.GetFlightPlanList()[k], distanciaSeguridad))
                    {
                        conflicto = true;
                        SimPanel.Paint += new PaintEventHandler(PintarAvionesRojoConflicto);
                    }
                }
            }
            alarmaLbl.Visible = conflicto;
        }

        // Fase 10.2: Añadir al formulario un botón que al clicar en él se informará al usuario de si los vuelos
        // entrarán en conflicto o no.
        private void conflictoBtn_Click(object sender, EventArgs e)
        {
            if (planList.HabraConflicto(distanciaSeguridad))
            {
                MessageBox.Show("Conflictos detectados: " + planList.AvionesEnConflictoMensaje(distanciaSeguridad));
            }
            else
            {
                MessageBox.Show("No se ha detectado ningún conflicto.");
            }
        }

        //Al darle al boton, se deshará el ultimo movimento hecho
        private void DeshacerBtn_Click(object sender, EventArgs e)
        {
            planList.DeshacerMovimiento(tiempoCiclo);
            Pinteo();
            SimPanel.Paint += new PaintEventHandler(PintarDistanciaSeguridad);
            SimPanel.Invalidate();
        }

        //El timer 3 retrocede automaticamente
        private void timer3_Tick(object sender, EventArgs e)
        {
            planList.DeshacerMovimiento(tiempoCiclo);
            if (planList.GetFlightPlan(1).GetCurrentPosition() == planList.GetFlightPlan(1).GetInitialPosition())
            { 
              timer1.Stop();
              timer3.Stop();
            }
        }

        private void guardarBtn_Click(object sender, EventArgs e)
        {
            NombreFicheroGuardar form=new NombreFicheroGuardar();
            form.ShowDialog();
            this.nombreFichero=form.GetNombreFichero();
            this.ficheroGuardado = form.Saved();
            this.nombrePosicionesFichero = "PositionsList" + nombreFichero;
            if (ficheroGuardado)
            {
                planList.EscribirFlightPlanList(planList.GetFlightPlanList(), nombreFichero);
                planList.EscribirPositionsList(planList.GetPositionsList(),nombrePosicionesFichero);
            }
            else
            { MessageBox.Show("El nombre del fichero no se ha guardado correctamente"); }
        }

        private void duplicarvelocidadBtn_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                double velocidadActual = planList.GetFlightPlan(i).GetVelocidad();

                double nuevaVelocidad = velocidadActual * 2;

                planList.GetFlightPlan(i).SetVelocidad(nuevaVelocidad);
            }
        }

        private void FiltroBtn_Click(object sender, EventArgs e)
        {
            Filtro filtro = new Filtro(this.initialPlan,this.distanciaSeguridad,this.tiempoCiclo);
            this.Close();
            this.Hide();
            filtro.ShowDialog();
            this.planList=filtro.GetNewPlanList();
            this.initialPlan = filtro.GetOldPlanList();
            EspacioAereo form = new EspacioAereo(planList, distanciaSeguridad, tiempoCiclo, initialPlan);
            form.ShowDialog();
        }

        private void desactivarBtn_Click(object sender, EventArgs e)
        {
            EspacioAereo form = new EspacioAereo(initialPlan, distanciaSeguridad, tiempoCiclo, initialPlan);
            this.Close();
            this.Hide();
            form.ShowDialog();
        }

        private void reiniciarBtn_Click(object sender, EventArgs e)
        {
            planList.Restart();
            Pinteo();
            SimPanel.Paint += new PaintEventHandler(PintarDistanciaSeguridad);
            SimPanel.Invalidate();
        }

        //A continuación se creará un documento pdf que contendrá los conflictos existentes en el espacio aéreo
        private void pdfBtn_Click(object sender, EventArgs e)
        {
            if (planList.HabraConflicto(distanciaSeguridad))
            {
                SaveFileDialog guardar = new SaveFileDialog();
                guardar.FileName = "Conflictos_" + DateTime.Now.ToString("ddMMyyyyHHmmss") + ".pdf";
                guardar.Filter = "Archivos PDF|*.pdf";
                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                    {
                        Document pdfdoc = new Document(PageSize.A4, 25, 25, 25, 25);
                        PdfWriter writer = PdfWriter.GetInstance(pdfdoc, stream);
                        pdfdoc.Open();

                        pdfdoc.Add(new Phrase(""));

                        pdfdoc.Add(new Phrase("\bCONFLICTOS DETECTADOS: \b" + planList.AvionesEnConflictoMensaje(distanciaSeguridad)));

                        pdfdoc.Close();
                        stream.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("No se ha creado un PDF por falta de conflictos en el espacio aéreo.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DistanciaVuelos form = new DistanciaVuelos(planList,distanciaSeguridad);
            form.ShowDialog();
        }
    }
}
