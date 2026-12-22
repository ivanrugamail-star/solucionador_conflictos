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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MenuPrincipal
{
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
        }

        //Atributos
        BaseDatosUsuarios usuarios = new BaseDatosUsuarios();

        private void Registro_Load(object sender, EventArgs e)
        {
            usuarios.Iniciar();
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

        // Establecemos los datos
        public void SetData(BaseDatosUsuarios clase)
        {
            this.usuarios = clase;
        }

        // Añade los datos introducidos en el registro en el formulario en la base de datos
        private void RegistrarseBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (userBox != null && contraseñaBox != null)
                {
                    string usuario = userBox.Text;
                    string contraseña = contraseñaBox.Text;
                    bool usernameExists = usuarios.SearchUsername(usuario);
                    if (!usernameExists)
                    {
                        usuarios.SetUsuario(usuario, contraseña);
                        this.Hide();
                        Close();
                        MessageBox.Show("Registro exitoso. Usuario creado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("El usuario ya está registrado. Por favor, elige otro nombre de usuario.");
                    }
                }
                else
                {
                    MessageBox.Show("Los datos ingresados no son válidos.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error de formato: {ex.Message}");
            }
        }
    }
}
