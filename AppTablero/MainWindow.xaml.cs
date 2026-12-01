using System;
using System.IO;
using System.Windows;

namespace AppTablero
{
    public partial class MainWindow : Window
    {
        private readonly string _rutaJson =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tareas.json");

        public MainWindow()
        {
            InitializeComponent();
            MiTablero.CargarDesdeJson(_rutaJson);
        }

        private void BtnAnadir_Click(object sender, RoutedEventArgs e)
        {
            string titulo = TxtTitulo.Text.Trim();
            string descripcion = TxtDescripcion.Text.Trim();

            if (string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("Escribe un título para la tarea.", "Aviso",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MiTablero.AgregarTarea(titulo, descripcion);
            TxtTitulo.Clear();
            TxtDescripcion.Clear();
            TxtTitulo.Focus();
        }

        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MiTablero.GuardarEnJson(_rutaJson);
        }
    }
}