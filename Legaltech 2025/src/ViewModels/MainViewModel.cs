using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Timers;
using System.Windows.Input;
using Legaltech2025.Models;

namespace Legaltech2025.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentViewModel;
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToDeadlinesCommand { get; }
        public ICommand NavigateToDocumentsCommand { get; }
        public ICommand NavigateToClientsCommand { get; }

        private List<Cliente> _clientes = new List<Cliente>();
        private readonly ObservableCollection<string> _notificaciones = new ObservableCollection<string>();
        private readonly Timer _timer;

        public MainViewModel()
        {
            var dataService = new Services.LegalDataService();
            _clientes = dataService.GetAllClientesWithData();

            // Seed data if the database is empty
            if (!_clientes.Any())
            {
                SeedDatabase(dataService);
                _clientes = dataService.GetAllClientesWithData();
            }

            var dashboardViewModel = new DashboardViewModel(_clientes, _notificaciones);
            var deadlineViewModel = new DeadlineViewModel(_clientes);
            var documentoViewModel = new DocumentoViewModel(_clientes);
            var clientViewModel = new ClientViewModel();

            NavigateToDashboardCommand = new RelayCommand(o => CurrentViewModel = dashboardViewModel);
            NavigateToDeadlinesCommand = new RelayCommand(o => CurrentViewModel = deadlineViewModel);
            NavigateToDocumentsCommand = new RelayCommand(o => CurrentViewModel = documentoViewModel);
            NavigateToClientsCommand = new RelayCommand(o => CurrentViewModel = clientViewModel);

            CurrentViewModel = dashboardViewModel;

            _timer = new Timer(60000); // 1 minuto
            _timer.Elapsed += RevisarPlazosCriticos;
            _timer.Start();
        }

        private void SeedDatabase(Services.LegalDataService dataService)
        {
            var cliente1 = new Cliente { Nombre = "Empresa ABC" };
            var cliente2 = new Cliente { Nombre = "Juan Pérez" };

            var causa1 = new Causa { Numero = "12345-2025", Caratula = "Empresa ABC c/ Constructora XYZ", Estado = "Activa", FechaIngreso = DateTime.Now.AddMonths(-2), FechaProximoPlazo = DateTime.Now.AddDays(2), EtapaProcesal = "Trámite", Cliente = cliente1 };
            var causa2 = new Causa { Numero = "67890-2025", Caratula = "Pérez c/ Seguros El Roble", Estado = "Próxima a plazo fatal", FechaIngreso = DateTime.Now.AddMonths(-1), FechaProximoPlazo = DateTime.Now.AddHours(20), EtapaProcesal = "Sentencia", Cliente = cliente2 };
            var causa3 = new Causa { Numero = "11223-2024", Caratula = "Empresa ABC c/ Proveedor A", Estado = "Activa", FechaIngreso = DateTime.Now.AddYears(-1), FechaProximoPlazo = DateTime.Now.AddDays(10), EtapaProcesal = "Prueba", Cliente = cliente1 };

            causa1.Documentos.Add(new Documento { Nombre = "DemandaInicial.pdf", Tipo = ".pdf", FechaCreacion = DateTime.Now.AddMonths(-2), RutaArchivo = "C:\\dummy\\path1" });
            causa1.Documentos.Add(new Documento { Nombre = "PruebaConfesional.docx", Tipo = ".docx", FechaCreacion = DateTime.Now.AddDays(-10), RutaArchivo = "C:\\dummy\\path2" });

            cliente1.Causas.Add(causa1);
            cliente1.Causas.Add(causa3);
            cliente2.Causas.Add(causa2);

            dataService.AddCliente(cliente1);
            dataService.AddCliente(cliente2);
        }

        private void RevisarPlazosCriticos(object sender, ElapsedEventArgs e)
        {
            var todasLasCausas = _clientes.SelectMany(c => c.Causas);
            foreach (var causa in todasLasCausas)
            {
                if (causa.FechaProximoPlazo.HasValue && (causa.FechaProximoPlazo.Value - DateTime.Now).TotalHours < 24)
                {
                    var notificacion = $"Alerta: La causa {causa.Numero} del cliente {causa.Cliente.Nombre} está próxima a un plazo fatal.";
                    if (!_notificaciones.Contains(notificacion))
                    {
                        System.Windows.Application.Current.Dispatcher.Invoke(() => _notificaciones.Add(notificacion));
                    }
                }
            }
        }
    }
}
