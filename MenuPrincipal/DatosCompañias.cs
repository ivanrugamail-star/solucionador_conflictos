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
    public partial class DatosCompañias : Form
    {
        // Atributos
        DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
        CompañiasDB companies = new CompañiasDB();

        // Inicializamos el formulario
        public DatosCompañias()
        {
            InitializeComponent();
        }
        // Cargamos Tabla
        private void DatosCompañias_Load(object sender, EventArgs e)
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

            //Tabla 
            companies.Iniciar();
            compañiasTabla.ColumnCount = 3;
            compañiasTabla.Columns[0].HeaderText = "Nombre";
            compañiasTabla.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            compañiasTabla.Columns[1].HeaderText = "Teléfono";
            compañiasTabla.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            compañiasTabla.Columns[2].HeaderText = "Email";
            compañiasTabla.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            compañiasTabla.RowHeadersVisible = false;
            compañiasTabla.Columns.Add(checkBoxColumn);

            compañiasTabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; /// Ajusto el ancho de las columnas

            DataTable dt = companies.SeeAllData();
            int i = 0;
            while (i < dt.Rows.Count)
            {
                compañiasTabla.Rows.Add(dt.Rows[i]["name"], dt.Rows[i]["telephone"], dt.Rows[i]["email"]);
                i++;
            }

        }

        // Eliminamos una compañia
        private void eliminarBtn_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in compañiasTabla.Rows)
            {
                for (int i = compañiasTabla.Rows.Count - 1; i >= 0; i--)
                {
                    if (Convert.ToBoolean(compañiasTabla.Rows[i].Cells[3].Value) == true)
                    {
                        companies.DeleteCompany(Convert.ToString(compañiasTabla.Rows[i].Cells[0].Value), Convert.ToInt32(compañiasTabla.Rows[i].Cells[1].Value), Convert.ToString(compañiasTabla.Rows[i].Cells[2].Value));
                        compañiasTabla.Rows.RemoveAt(i);
                    }
                }
            }

        }

        // Cerramos Formulario
        private void cerrarBtn_Click(object sender, EventArgs e)
        {
            companies.Cerrar();
            Close();
        }
    }
}
