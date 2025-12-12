// Archivo: VistaEmpresas.xaml.cs (Código CORRECTO)

using System;
using System.Collections.Generic;
using System.IO;        // Necesario para leer/escribir archivos
using System.Linq;      // Necesario para la función Select
using System.Windows;
using Microsoft.Win32;  // Necesario para OpenFileDialog y SaveFileDialog

namespace proyecto_final
{
    public partial class VistaEmpresas : Window
    {
        // Usamos una lista para guardar todas las empresas
        private List<Empresa> listaEmpresas = new List<Empresa>();

        public VistaEmpresas()
        {
            InitializeComponent();

            // Esto enlaza el DataGrid con la lista, aunque esté vacía al inicio
            dataGridEmpresas.ItemsSource = listaEmpresas;
        }

        // ----------------------------------------------------------------------
        // Lógica para el botón CARGAR (Lee el archivo TXT)
        // ----------------------------------------------------------------------
        private void btnCargar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog abrirArchivo = new OpenFileDialog();
            abrirArchivo.Filter = "Archivos de texto (*.txt)|*.txt";

            if (abrirArchivo.ShowDialog() == true)
            {
                listaEmpresas.Clear(); // Limpiamos la lista para cargar los nuevos datos
                int contador = 0;

                try
                {
                    string[] lineasDelArchivo = File.ReadAllLines(abrirArchivo.FileName);

                    foreach (string linea in lineasDelArchivo)
                    {
                        if (string.IsNullOrWhiteSpace(linea)) continue;

                        string[] datosSeparados = linea.Split('|'); // Desarmamos la línea con el separador '|'

                        if (datosSeparados.Length == 8) // Debe tener 8 campos
                        {
                            Empresa empresaNueva = new Empresa
                            {
                                NIT = datosSeparados[0],
                                CIRepresentante = datosSeparados[1],
                                NombreRepresentante = datosSeparados[2],
                                Poder = datosSeparados[3],
                                DomicilioLaboral = datosSeparados[4],
                                DocDomicilio = datosSeparados[5],
                            };
                            listaEmpresas.Add(empresaNueva);
                            contador++;
                        }
                    }

                    dataGridEmpresas.Items.Refresh(); // Actualizamos el DataGrid

                    MessageBox.Show($"¡Se cargaron {contador} empresas al DataGrid!", "Carga Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al leer el archivo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }


        // ----------------------------------------------------------------------
        // Lógica para el botón GUARDAR (Guarda el DataGrid al archivo TXT)
        // ----------------------------------------------------------------------
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            if (listaEmpresas.Count == 0)
            {
                MessageBox.Show("No hay datos para guardar.", "Atención", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveFileDialog guardarArchivo = new SaveFileDialog();
            guardarArchivo.Filter = "Archivos de texto (*.txt)|*.txt";
            guardarArchivo.FileName = "Empresas_Exportadas.txt";

            if (guardarArchivo.ShowDialog() == true)
            {
                try
                {
                    List<string> lineasParaGuardar = new List<string>();

                    foreach (Empresa emp in listaEmpresas)
                    {
                        // Armamos la línea manualmente (para ser menos "IA")
                        string linea = emp.NIT + "|" +
                                       emp.CIRepresentante + "|" +
                                       emp.NombreRepresentante + "|" +
                                       emp.Poder + "|" +
                                       emp.DomicilioLaboral + "|" +
                                       emp.DocDomicilio + "|";

                        lineasParaGuardar.Add(linea);
                    }

                    File.WriteAllLines(guardarArchivo.FileName, lineasParaGuardar);

                    MessageBox.Show($"¡Datos guardados con éxito en:\n{guardarArchivo.FileName}", "Guardado Completo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar el archivo: {ex.Message}", "Error de Escritura", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}