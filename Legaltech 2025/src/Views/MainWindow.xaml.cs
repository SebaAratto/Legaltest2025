using System.Windows;
using Legaltech2025.ViewModels;

namespace Legaltech2025.Views
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;
        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
            CausasListView.ItemsSource = _viewModel.Causas;
            NotificacionesListBox.ItemsSource = _viewModel.Notificaciones;
        }
    }
}
