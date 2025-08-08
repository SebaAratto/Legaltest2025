using System.Collections.ObjectModel;
using Legaltech2025.Models;
using System.Timers;

namespace Legaltech2025.ViewModels
{
    /// <summary>
    /// ViewModel principal para la gestión de causas y notificaciones.
    /// </summary>
    public class MainViewModel
    {
        public ObservableCollection<Causa> Causas { get; set; } = new();
        public ObservableCollection<string> Notificaciones { get; set; } = new();
        private Timer _timer;

        public MainViewModel()
        {
            // Simulación de carga de causas
            CargarCausasSimuladas();
            // Configuración de temporizador para alertas
            _timer = new Timer(60000); // 1 minuto
            _timer.Elapsed += RevisarPlazosCriticos;
            _timer.Start();
        }

        private void CargarCausasSimuladas()
        {
            Causas.Add(new Causa { Id = 1, Numero = "12345-2025", Caratula = "Pérez c/ García", Estado = "Activa", FechaIngreso = DateTime.Now.AddMonths(-2), FechaProximoPlazo = DateTime.Now.AddDays(2), EtapaProcesal = "Trámite" });
            Causas.Add(new Causa { Id = 2, Numero = "67890-2025", Caratula = "López c/ Estado", Estado = "Próxima a plazo fatal", FechaIngreso = DateTime.Now.AddMonths(-1), FechaProximoPlazo = DateTime.Now.AddHours(20), EtapaProcesal = "Sentencia" });
        }

        private void RevisarPlazosCriticos(object sender, ElapsedEventArgs e)
        {
            foreach (var causa in Causas)
            {
                if (causa.FechaProximoPlazo.HasValue && (causa.FechaProximoPlazo.Value - DateTime.Now).TotalHours < 24)
                {
                    Notificaciones.Add($"Alerta: La causa {causa.Numero} está próxima a un plazo fatal.");
                }
            }
        }
    }
}
