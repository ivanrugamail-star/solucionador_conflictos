using FlightLib;
using Microsoft.Win32;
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
    public partial class IniciarSesion : Form
    {
        public IniciarSesion()
        {
            InitializeComponent();
        }

        //Atributos
        BaseDatosUsuarios usuarios=new BaseDatosUsuarios();

        //Antes de iniciar el fomulario, debemos iniciar la base de datos
        private void IniciarSesion_Load(object sender, EventArgs e)
        {
            this.usuarios.Iniciar();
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

        //Le damos al label para registrar un nuevo usuario. Se abrira un form de registro para definir usuario y contraseña
        private void RegistrarseBtn_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Registro reg = new Registro();
            reg.ShowDialog();
            reg.SetData(this.usuarios);
        }

        //Le damos al botón de iniciar sesión que a continuacion comprobara si el usuario y la contraseña estan en la base de datos
        //en la misma fila (es decir que el usuario corresponde a la contraseña y viceversa)
        private void IniciarSesionBtn_Click(object sender, EventArgs e)
        {
            string user = usuarioBox.Text;
            string password = contraseñaBox.Text;

            bool userExists = usuarios.SearchUser(user, password);

            if (!userExists)
            {
                MessageBox.Show("Datos incorrectos o no registrados.");
            }
            else
            {
                MenuPrincipal menu = new MenuPrincipal();
                menu.ShowDialog();
                this.Hide();
            }
        }
    }
}
