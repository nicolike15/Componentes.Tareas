using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Componentes.Tareas
{
    public enum EstadoTarea
    {
        Pendiente,
        EnProceso,
        Hecho
    }

    public partial class TarjetaTarea : UserControl
    {
        public TarjetaTarea()
        {
            InitializeComponent();
        }

        // --- DependencyProperty: Titulo ---
        [Category("Tarea")]
        [Description("Título de la tarea.")]
        public string Titulo
        {
            get => (string)GetValue(TituloProperty);
            set => SetValue(TituloProperty, value);
        }

        public static readonly DependencyProperty TituloProperty =
            DependencyProperty.Register(
                nameof(Titulo),
                typeof(string),
                typeof(TarjetaTarea),
                new PropertyMetadata(string.Empty));

        // --- DependencyProperty: Descripcion ---
        [Category("Tarea")]
        [Description("Descripción detallada de la tarea.")]
        public string Descripcion
        {
            get => (string)GetValue(DescripcionProperty);
            set => SetValue(DescripcionProperty, value);
        }

        public static readonly DependencyProperty DescripcionProperty =
            DependencyProperty.Register(
                nameof(Descripcion),
                typeof(string),
                typeof(TarjetaTarea),
                new PropertyMetadata(string.Empty));

        // --- DependencyProperty: Estado ---
        [Category("Tarea")]
        [Description("Estado actual de la tarea dentro del tablero.")]
        public EstadoTarea Estado
        {
            get => (EstadoTarea)GetValue(EstadoProperty);
            set => SetValue(EstadoProperty, value);
        }

        public static readonly DependencyProperty EstadoProperty =
            DependencyProperty.Register(
                nameof(Estado),
                typeof(EstadoTarea),
                typeof(TarjetaTarea),
                new PropertyMetadata(EstadoTarea.Pendiente));

        // --- RoutedEvent: AvanzarSolicitado ---
        public static readonly RoutedEvent AvanzarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(
                nameof(AvanzarSolicitado),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(TarjetaTarea));

        public event RoutedEventHandler AvanzarSolicitado
        {
            add => AddHandler(AvanzarSolicitadoEvent, value);
            remove => RemoveHandler(AvanzarSolicitadoEvent, value);
        }

        protected virtual void OnAvanzarSolicitado()
        {
            RaiseEvent(new RoutedEventArgs(AvanzarSolicitadoEvent, this));
        }

        // --- RoutedEvent: EliminarSolicitado ---
        public static readonly RoutedEvent EliminarSolicitadoEvent =
            EventManager.RegisterRoutedEvent(
                nameof(EliminarSolicitado),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(TarjetaTarea));

        public event RoutedEventHandler EliminarSolicitado
        {
            add => AddHandler(EliminarSolicitadoEvent, value);
            remove => RemoveHandler(EliminarSolicitadoEvent, value);
        }

        protected virtual void OnEliminarSolicitado()
        {
            RaiseEvent(new RoutedEventArgs(EliminarSolicitadoEvent, this));
        }

        private void BtnAvanzar_Click(object sender, RoutedEventArgs e)
        {
            OnAvanzarSolicitado();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            OnEliminarSolicitado();
        }
    }
}