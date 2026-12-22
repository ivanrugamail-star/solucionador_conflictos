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
    public partial class AñadirCompañia : Form
    {
        // Atributos
        CompañiasDB companies = new CompañiasDB();

        public AñadirCompañia()
        {
            InitializeComponent();
        }

        private void AñadirCompañia_Load(object sender, EventArgs e)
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

            this.companies.Iniciar();
        }
        // validamos parámetros
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            // Verificar que el número tenga exactamente 9 dígitos
            return phoneNumber.Length == 9 && phoneNumber.All(char.IsDigit);
        }

        // es valido el email metodo
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                // Verificar que detrás del '@' haya al menos un carácter y que el dominio tenga al menos un carácter después del último '.'
                return addr.Address == email && email.Split('@')[1].Contains('.') && email.Split('@')[1].Split('.').Last().Length > 0;
            }
            catch
            {
                return false;
            }
        }
        private void añadirBtn_Click(object sender, EventArgs e)
        {
            try
            {
                string name = nameBox.Text;
                string phoneNumber = tlfBox.Text;
                string email = mailBox.Text;

                // Validar el número de teléfono y el correo electrónico
                if (!IsValidPhoneNumber(phoneNumber))
                {
                    MessageBox.Show("Ingrese un número de teléfono válido (9 dígitos).");
                    return;
                }

                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Ingrese un correo electrónico válido.");
                    return;
                }

                if (companies.SearchCompany(name, Convert.ToInt32(phoneNumber), email) == false && companies.SearchCompanyName(name) == 0)
                {
                    companies.SetCompany(name, Convert.ToInt32(phoneNumber), email);
                    MessageBox.Show("La empresa se ha añadido a la base de datos correctamente.");
                    nameBox.Text = String.Empty;
                    tlfBox.Text = String.Empty;
                    mailBox.Text = String.Empty;
                }
                else
                {
                    MessageBox.Show("La empresa ya está registrada.");
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Error de formato: {ex.Message}");
            }
        }
    }
}
