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
    public partial class Filtro : Form
    {
        FlightPlanList planList;
        FlightPlanList NewplanList=new FlightPlanList();
        int tiempoCiclo;
        double distanciaSeguridad;
        DataGridViewCheckBoxColumn filtroCheckBox = new DataGridViewCheckBoxColumn();



        public FlightPlanList GetOldPlanList()
        {
            return this.planList;
        }
        public Filtro(FlightPlanList planList,double distancia,int tiempo)
        {
            this.planList=planList;
            this.tiempoCiclo=tiempo;
            this.distanciaSeguridad=distancia;
            InitializeComponent();
        }
        //Nos retornará una lista con los vuelos filtrados
        public FlightPlanList GetNewPlanList()
        { return this.NewplanList; }
        private void Filtro_Load(object sender, EventArgs e)
        {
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
            filtroDataView.RowCount = planList.GetNumPlanList();
            filtroDataView.ColumnCount = 2;
            filtroDataView.RowHeadersVisible = false;

            filtroDataView.Columns[0].HeaderCell.Value = "ID";
            filtroDataView.Columns[1].HeaderCell.Value = "Compañía";

            filtroCheckBox.HeaderText = "Seleccionar";
            filtroCheckBox.Name = "CheckBoxColumn";
            filtroDataView.Columns.Add(filtroCheckBox);

            for (int i = 0; i < planList.GetNumPlanList(); i++)
            {
                filtroDataView.Rows[i].Cells[0].Value = planList.GetFlightPlan(i).GetId();
                filtroDataView.Rows[i].Cells[1].Value = planList.GetFlightPlan(i).GetAerolinea();
            }
        }

        private void aceptarBTN_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in filtroDataView.Rows)
            {
                // Verifica si la casilla de verificación está marcada
                DataGridViewCheckBoxCell checkBox = (DataGridViewCheckBoxCell)row.Cells["CheckBoxColumn"];

                if (Convert.ToBoolean(checkBox.Value))
                {
                    int i = row.Index;
                    NewplanList.AddFlightPlan(planList.GetFlightPlan(i));
                    NewplanList.AddPositionStack(planList.GetPositionStack(i));
                }
            }
            this.Hide();
            this.Close();
        }
    }
}
