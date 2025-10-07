using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Legaltech2025.Models;

namespace Legaltech2025.ViewModels
{
    /// <summary>
    /// ViewModel for the main dashboard, showing active cases and notifications.
    /// </summary>
    public class DashboardViewModel : BaseViewModel
    {
        public ObservableCollection<Causa> Causas { get; }
        public ObservableCollection<string> Notificaciones { get; }

        public DashboardViewModel(IEnumerable<Cliente> clientes, ObservableCollection<string> notificaciones)
        {
            Causas = new ObservableCollection<Causa>(clientes.SelectMany(c => c.Causas));
            Notificaciones = notificaciones;
        }
    }
}