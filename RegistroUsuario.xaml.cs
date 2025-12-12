using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.IO;


namespace proyecto_final

{

    /// <summary>

    /// Lógica de interacción para RegistrarEmpresa.xaml

    /// </summary>

    public partial class RegistroUsuario : Window

    {

        private readonly string rutaYnombreArch = "C:\\Logins\\Logins.txt";

        public RegistroUsuario()

        {

            InitializeComponent();

        }

        private void btnLimpiar_Click(object sender, RoutedEventArgs e)

        {

            txtNIT.Clear();

            txtCIRepresentante.Clear();

            txtNombreRepresentante.Clear();

            txtPoder.Clear();

            txtDomicilioLaboral.Clear();

            txtDocDomicilio.Clear();
            txtNombreEmpresa.Clear();

        }

        private void btnRegistrar_Click(object sender, RoutedEventArgs e)
        {
            // Validar campos requeridos (AHORA SON 7 CAMPOS)
            if (txtNombreEmpresa.Text == "" || txtNIT.Text == "" || txtCIRepresentante.Text == "" || txtNombreRepresentante.Text == "" || txtPoder.Text == "" || txtDomicilioLaboral.Text == "" || txtDocDomicilio.Text == "")
            {
                MessageBox.Show("Debe completar todos los campos.", "Atención", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            try
            {
                // 1. Definiciones de ruta
                const string RUTA_BASE = @"C:\RegistroEmpresa";
                string rutaCompleta = RUTA_BASE + "\\" + "DatosEmpresas.txt";

                // Asegurar que la carpeta exista
                System.IO.Directory.CreateDirectory(RUTA_BASE);

                // 2. Escribir ENCABEZADO (Header) solo si el archivo es nuevo
                if (!System.IO.File.Exists(rutaCompleta))
                {
                    // ¡ENCABEZADO ACTUALIZADO A 7 CAMPOS!
                    const string ENCABEZADO = "Nombre_Empresa|NIT|CI_Representante|Nombre_Representante|Poder|Domicilio_Laboral|Doc_Domicilio\n";
                    System.IO.File.AppendAllText(rutaCompleta, ENCABEZADO);
                }

                // 3. Preparar la nueva línea de DATOS
                // ¡LÍNEA DE DATOS ACTUALIZADA A 7 CAMPOS!
                string nuevaLinea = $"{txtNombreEmpresa.Text}|{txtNIT.Text}|{txtCIRepresentante.Text}|{txtNombreRepresentante.Text}|{txtPoder.Text}|{txtDomicilioLaboral.Text}|{txtDocDomicilio.Text}\n";

                // 4. Guardar la línea en el archivo
                System.IO.File.AppendAllText(rutaCompleta, nuevaLinea);

                MessageBox.Show("Registro guardado con éxito.", "Éxito");
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error");
            }
        }



        private void txtNIT_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void txtCIRepresentante_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void txtNombreRepresentante_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexLetras = new Regex("^[a-zA-Z\\s]+$");
            e.Handled = !regexLetras.IsMatch(e.Text);
        }

        private void txtPoder_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexLetras = new Regex("^[a-zA-Z\\s]+$");
            e.Handled = !regexLetras.IsMatch(e.Text);
        }

        private void txtDomicilioLaboral_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex RegexDomicilio = new Regex("^[a-zA-Z0-9\\s]+$");
            e.Handled = !RegexDomicilio.IsMatch(e.Text);
        }

        private void txtDocDomicilio_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex RegexDocDomicil = new Regex("^[a-zA-Z0-9\\s]+$");
            e.Handled = !RegexDocDomicil.IsMatch(e.Text);
        }

        private void txtNombreEmpresa_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regexNombre = new Regex("^[a-zA-Z\\s]+$");
            e.Handled = !regexNombre.IsMatch(e.Text);
        }

        private void btnRegresar_Click(object sender, RoutedEventArgs e)
        {
            WinSignUp winSignUp = new WinSignUp();

            
            winSignUp.Show();

            
            this.Close();
        }
    }

}
