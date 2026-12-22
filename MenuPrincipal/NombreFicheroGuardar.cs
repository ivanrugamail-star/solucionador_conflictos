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
    public partial class NombreFicheroGuardar : Form
    {
        //Atributo
        string nombreFichero;
        bool guardado;
        public NombreFicheroGuardar()
        {
            InitializeComponent();
        }
    private void NombreFicheroGuardad_Load(object sender, EventArgs e)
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
    public void SetNombreFichero(string nombreFichero)
        { this.nombreFichero = nombreFichero; }
        public string GetNombreFichero()
        { return this.nombreFichero; }
        public bool Saved()
        { return this.guardado; }

        private void GuardarBtn_Click(object sender, EventArgs e)
        {
            this.nombreFichero=nombreBox.Text;
            if (!nombreFichero.EndsWith(".txt"))
            { MessageBox.Show("El nombre del fichero debe acabar con .txt"); }
            else
            { 
                guardado = true;
                this.Close();
            }
        }
    }
}
