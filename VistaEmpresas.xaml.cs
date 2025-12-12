using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace proyecto_final
{
    public partial class VistaEmpresas : Window
    {
        // Constante de la ruta del archivo que contiene los datos
        private const string RUTA_ARCHIVO = @"C:\RegistroEmpresa\DatosEmpresas.txt";

        public VistaEmpresas()
        {
            InitializeComponent();
            // Carga los datos automáticamente al abrir la ventana
            CargarEmpresas();
        }

        // Método principal para leer el archivo y llenar el DataGrid
        private void CargarEmpresas()
        {
            try
            {
                if (!File.Exists(RUTA_ARCHIVO))
                {
                    MessageBox.Show("El archivo de registro no existe.", "Archivo no encontrado", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Lee todas las líneas del archivo
                string[] lineas = File.ReadAllLines(RUTA_ARCHIVO);

                // Si no hay datos (solo encabezado o archivo vacío)
                if (lineas.Length <= 1)
                {
                    dataGridEmpresas.ItemsSource = null; // Limpiar DataGrid
                    MessageBox.Show("El archivo de registro está vacío.", "Sin Datos", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                List<Empresa> listaEmpresas = new List<Empresa>();

                // Procesar cada línea de datos, saltando la primera (el encabezado)
                foreach (string linea in lineas.Skip(1))
                {
                    // Usa el carácter '|' para separar los campos
                    string[] valores = linea.Split('|');

                    // Debe tener exactamente 7 valores para que sea un registro completo
                    if (valores.Length >= 7)
                    {
                        // Mapeo directo de los valores del array al objeto Empresa
                        listaEmpresas.Add(new Empresa
                        {
                            Nombre_Empresa = valores[0],
                            NIT = valores[1],
                            CI_Representante = valores[2],
                            Nombre_Representante = valores[3],
                            Poder = valores[4],
                            Domicilio_Laboral = valores[5],
                            // El último campo puede tener un salto de línea (\n)
                            Doc_Domicilio = valores[6].Replace("\n", "").Replace("\r", "")
                        });
                    }
                }

                // Asignar la lista al DataGrid para que se muestre
                dataGridEmpresas.ItemsSource = listaEmpresas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar los datos: {ex.Message}", "Error de Carga", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarEmpresasDesdeRuta(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("El archivo seleccionado no existe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 1. Leer todas las líneas del archivo
                string[] lineas = File.ReadAllLines(filePath);

                // 2. Si no hay datos (solo encabezado o archivo vacío)
                if (lineas.Length < 1)
                {
                    dataGridEmpresas.ItemsSource = null;
                    MessageBox.Show("El archivo seleccionado está vacío.", "Sin Datos", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Si la primera línea es el encabezado y solo hay una línea, tampoco hay datos válidos.
                if (lineas.Length == 1 && lineas[0].Contains("Nombre_Empresa|NIT|"))
                {
                    dataGridEmpresas.ItemsSource = null;
                    MessageBox.Show("El archivo seleccionado solo contiene el encabezado, no hay registros.", "Sin Datos", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }


                List<Empresa> listaEmpresas = new List<Empresa>();

                // 3. Procesar cada línea de datos: saltar la primera si parece ser el encabezado
                foreach (string linea in lineas.Skip(1))
                {
                    // Usa el carácter '|' para separar los campos, ¡MANTENIENDO EL FORMATO!
                    string[] valores = linea.Split('|');

                    // Aseguramos que haya al menos 7 valores
                    if (valores.Length >= 7)
                    {
                        listaEmpresas.Add(new Empresa
                        {
                            Nombre_Empresa = valores[0],
                            NIT = valores[1],
                            CI_Representante = valores[2],
                            Nombre_Representante = valores[3],
                            Poder = valores[4],
                            Domicilio_Laboral = valores[5],
                            // Limpiar posibles saltos de línea al final del último campo
                            Doc_Domicilio = valores[6].Replace("\n", "").Replace("\r", "")
                        });
                    }
                }

                // 4. Asignar la lista al DataGrid para que se muestre
                dataGridEmpresas.ItemsSource = listaEmpresas;

                MessageBox.Show($"Se cargaron {listaEmpresas.Count} registros de empresas desde el archivo seleccionado.", "Carga Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al cargar o parsear el archivo. Asegúrese que el archivo tiene el formato correcto (delimitado por '|').\nError: {ex.Message}", "Error de Carga", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Evento Click del botón "Cargar Empresas desde TXT"
        private void btnCargar_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                // Solo muestra archivos .txt y .txt delimitados por pipe
                Filter = "Archivos de Texto Delimitados por Pipe (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                Title = "Seleccionar Archivo de Registro de Empresas",
            };

            // 2. Mostrar el diálogo.
            if (openFileDialog.ShowDialog() == true)
            {
                // 3. Si el usuario selecciona un archivo, cargarlo
                CargarEmpresasDesdeRuta(openFileDialog.FileName);
            }
        }

        // Evento Click del botón "Guardar Empresas a TXT" 
        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            // 1. Obtener los datos del DataGrid (que ahora incluyen las ediciones del usuario)
            var listaEmpresas = dataGridEmpresas.ItemsSource as List<Empresa>;

            if (listaEmpresas == null || !listaEmpresas.Any())
            {
                MessageBox.Show("No hay datos en la tabla para exportar o guardar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Configurar SaveFileDialog
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Archivos de Texto Separados por Pipe (*.txt)|*.txt|Todos los archivos (*.*)|*.*",
                FileName = "EmpresasEditadas.txt", // Nombre sugerido
                DefaultExt = "txt",
                Title = "Guardar Cambios de Empresas"
            };

            // 3. Mostrar el diálogo de guardado
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    // 4. Preparar el contenido del archivo con el formato '|'
                    List<string> lineas = new List<string>();

                    // Agregar el encabezado (clave para mantener el formato)
                    lineas.Add("Nombre_Empresa|NIT|CI_Representante|Nombre_Representante|Poder|Domicilio_Laboral|Doc_Domicilio");

                    // Convertir cada objeto Empresa (ahora potencialmente editado) a una línea
                    foreach (var empresa in listaEmpresas)
                    {
                        // Concatenamos los valores usando el delimitador '|'
                        string linea = $"{empresa.Nombre_Empresa}|{empresa.NIT}|{empresa.CI_Representante}|{empresa.Nombre_Representante}|{empresa.Poder}|{empresa.Domicilio_Laboral}|{empresa.Doc_Domicilio.Replace("\n", "").Replace("\r", "")}";
                        lineas.Add(linea);
                    }

                    // 5. Guardar los datos en la ruta seleccionada por el usuario
                    File.WriteAllLines(saveFileDialog.FileName, lineas);

                    MessageBox.Show($"Cambios guardados con éxito en:\n{saveFileDialog.FileName}", "Guardado Exitoso", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al intentar guardar el archivo:\n{ex.Message}", "Error de Guardado", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnGuardarCambios_Click(object sender, RoutedEventArgs e)
        {// 1. FUERZA AL DATA GRID A TERMINAR CUALQUIER EDICIÓN PENDIENTE.
         // Esto asegura que "Jorge" se escriba en la lista de objetos antes de leerla.
            if (!dataGridEmpresas.CommitEdit())
            {
                // Si el commit falla (raro, pero posible), intenta forzar el foco
                dataGridEmpresas.Focus();
            }

            // 2. Obtener los datos del DataGrid (lista de objetos editada)
            var listaEmpresas = dataGridEmpresas.ItemsSource as List<Empresa>;

            if (listaEmpresas == null || !listaEmpresas.Any())
            {
                MessageBox.Show("No hay datos en la tabla para guardar.", "Advertencia", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 3. Preparar el contenido del archivo con el formato '|'
                List<string> lineas = new List<string>
        {
            // Encabezado
            "Nombre_Empresa|NIT|CI_Representante|Nombre_Representante|Poder|Domicilio_Laboral|Doc_Domicilio"
        };

                // Convertir cada objeto Empresa (editado) a una línea
                foreach (var empresa in listaEmpresas)
                {
                    // Concatenamos los valores usando el delimitador '|'
                    string linea = $"{empresa.Nombre_Empresa}|{empresa.NIT}|{empresa.CI_Representante}|{empresa.Nombre_Representante}|{empresa.Poder}|{empresa.Domicilio_Laboral}|{empresa.Doc_Domicilio.Replace("\n", "").Replace("\r", "")}";
                    lineas.Add(linea);
                }

                // 4. GUARDAR DIRECTAMENTE a la ruta fija (sobrescribiendo el archivo original)
                System.IO.File.WriteAllLines(@"C:\RegistroEmpresa\DatosEmpresas.txt", lineas);

                MessageBox.Show($"¡Cambios guardados con éxito y de forma permanente!\nEl archivo '{@"C:\RegistroEmpresa\DatosEmpresas.txt"}' ha sido actualizado.",
                                "Guardado Permanente Exitoso",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error al intentar guardar el archivo. Verifique que la carpeta exista y que tenga permisos de escritura:\n{ex.Message}",
                                "Error de Guardado",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}