using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Componentes.Tareas
{
    public partial class TableroTareas : UserControl
    {
        private Point _puntoInicioArrastre;

        public TableroTareas()
        {
            InitializeComponent();
        }

        public void AgregarTarea(string titulo, string descripcion)
        {
            CrearYRegistrarTarjeta(titulo, descripcion, EstadoTarea.Pendiente);
        }

        private TarjetaTarea CrearYRegistrarTarjeta(string titulo, string descripcion, EstadoTarea estado)
        {
            var tarjeta = new TarjetaTarea
            {
                Titulo = titulo,
                Descripcion = descripcion,
                Estado = estado
            };

            tarjeta.AvanzarSolicitado += Tarjeta_AvanzarSolicitado;
            tarjeta.EliminarSolicitado += Tarjeta_EliminarSolicitado;

            // Soporte para arrastrar la tarjeta
            tarjeta.PreviewMouseLeftButtonDown += Tarjeta_PreviewMouseLeftButtonDown;
            tarjeta.MouseMove += Tarjeta_MouseMove;

            ColocarTarjetaEnColumna(tarjeta, estado);
            return tarjeta;
        }

        private void ColocarTarjetaEnColumna(TarjetaTarea tarjeta, EstadoTarea estado)
        {
            if (tarjeta.Parent is Panel panelAnterior)
            {
                panelAnterior.Children.Remove(tarjeta);
            }

            tarjeta.Estado = estado;

            switch (estado)
            {
                case EstadoTarea.Pendiente:
                    PanelPendiente.Children.Add(tarjeta);
                    break;
                case EstadoTarea.EnProceso:
                    PanelEnProceso.Children.Add(tarjeta);
                    break;
                case EstadoTarea.Hecho:
                    PanelHecho.Children.Add(tarjeta);
                    break;
            }
        }

        private void Tarjeta_AvanzarSolicitado(object sender, RoutedEventArgs e)
        {
            if (e.Source is not TarjetaTarea tarjeta) return;

            if (tarjeta.Estado == EstadoTarea.Pendiente)
            {
                ColocarTarjetaEnColumna(tarjeta, EstadoTarea.EnProceso);
            }
            else if (tarjeta.Estado == EstadoTarea.EnProceso)
            {
                ColocarTarjetaEnColumna(tarjeta, EstadoTarea.Hecho);
            }
        }

        private void Tarjeta_EliminarSolicitado(object sender, RoutedEventArgs e)
        {
            if (e.Source is not TarjetaTarea tarjeta) return;

            if (tarjeta.Parent is Panel panel)
            {
                panel.Children.Remove(tarjeta);
            }
        }

        // --- Drag & Drop ---
        private void Tarjeta_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _puntoInicioArrastre = e.GetPosition(null);
        }

        private void Tarjeta_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;
            if (sender is not TarjetaTarea tarjeta) return;

            // Evita iniciar arrastre si se hace clic en un botón
            if (e.OriginalSource is DependencyObject dep && EncontrarAncestro<Button>(dep) != null)
                return;

            Point posicionActual = e.GetPosition(null);
            if (Math.Abs(posicionActual.X - _puntoInicioArrastre.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(posicionActual.Y - _puntoInicioArrastre.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                DragDrop.DoDragDrop(tarjeta, tarjeta, DragDropEffects.Move);
            }
        }

        private void Columna_DragOver(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(typeof(TarjetaTarea)))
            {
                e.Effects = DragDropEffects.None;
            }
            else
            {
                e.Effects = DragDropEffects.Move;
            }
            e.Handled = true;
        }

        private void Columna_Drop(object sender, DragEventArgs e)
        {
            if (sender is not StackPanel panelDestino) return;
            if (!e.Data.GetDataPresent(typeof(TarjetaTarea))) return;

            if (e.Data.GetData(typeof(TarjetaTarea)) is TarjetaTarea tarjeta)
            {
                EstadoTarea nuevoEstado = panelDestino.Name switch
                {
                    nameof(PanelPendiente) => EstadoTarea.Pendiente,
                    nameof(PanelEnProceso) => EstadoTarea.EnProceso,
                    nameof(PanelHecho) => EstadoTarea.Hecho,
                    _ => tarjeta.Estado
                };

                ColocarTarjetaEnColumna(tarjeta, nuevoEstado);
            }
            e.Handled = true;
        }

        private static T? EncontrarAncestro<T>(DependencyObject actual) where T : DependencyObject
        {
            while (actual != null)
            {
                if (actual is T encontrado) return encontrado;
                actual = System.Windows.Media.VisualTreeHelper.GetParent(actual);
            }
            return null;
        }

        // --- Persistencia JSON (Fase 5) ---
        private record TareaDto(string Titulo, string Descripcion, EstadoTarea Estado);

        public void GuardarEnJson(string rutaArchivo)
        {
            var todasLasTarjetas = PanelPendiente.Children.OfType<TarjetaTarea>()
                .Concat(PanelEnProceso.Children.OfType<TarjetaTarea>())
                .Concat(PanelHecho.Children.OfType<TarjetaTarea>())
                .Select(t => new TareaDto(t.Titulo, t.Descripcion, t.Estado))
                .ToList();

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(todasLasTarjetas, opciones);
            File.WriteAllText(rutaArchivo, json);
        }

        public void CargarDesdeJson(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo)) return;

            string json = File.ReadAllText(rutaArchivo);
            var tareas = JsonSerializer.Deserialize<List<TareaDto>>(json);
            if (tareas == null) return;

            PanelPendiente.Children.Clear();
            PanelEnProceso.Children.Clear();
            PanelHecho.Children.Clear();

            foreach (var dto in tareas)
            {
                CrearYRegistrarTarjeta(dto.Titulo, dto.Descripcion, dto.Estado);
            }
        }
    }
}