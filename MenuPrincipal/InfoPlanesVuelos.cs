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
    public partial class InfoPlanesVuelos : Form
    {
        // Atributos

        FlightPlan plan;
        FlightPlanList planList;
        int position;

        // Inicializamos el formulario
        public InfoPlanesVuelos(FlightPlan p, FlightPlanList planList)
        {
            InitializeComponent();
            this.plan = p;
            this.planList = planList;
        }
        // Establecemos la información del plan de vuelo
        public void SetInfoPlan(int i)
        {
            this.position = i;
        }

        private void InfoPlanesVuelos_Load(object sender, EventArgs e)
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

            IdLbl.Text = plan.GetId();
            VelocidadLbl.Text = plan.GetVelocidad().ToString();
            cpxLbl.Text = plan.GetCurrentPosition().GetX().ToString("F2");
            cpyLbl.Text = plan.GetCurrentPosition().GetY().ToString("F2");
            aeroLbl.Text = plan.GetAerolinea().ToString();
            telefonoBox.Text=plan.GetTelefono().ToString();
            mailBox.Text=plan.GetMail().ToString();
        }

        private void CerrarBtnCLOSE_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
