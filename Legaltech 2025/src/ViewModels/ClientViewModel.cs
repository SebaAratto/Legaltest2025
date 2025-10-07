using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Legaltech2025.Models;
using Legaltech2025.Services;

namespace Legaltech2025.ViewModels
{
    public class ClientViewModel : BaseViewModel
    {
        private readonly LegalDataService _dataService;
        public ObservableCollection<Cliente> Clientes { get; private set; }

        private string _newClientName;
        public string NewClientName
        {
            get => _newClientName;
            set
            {
                _newClientName = value;
                OnPropertyChanged();
                // This is a common pattern to trigger CanExecuteChanged for a command
                ((RelayCommand)AddClientCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand AddClientCommand { get; }
        public ICommand AddCaseCommand { get; }

        private Cliente _selectedClientForNewCase;
        public Cliente SelectedClientForNewCase
        {
            get => _selectedClientForNewCase;
            set { _selectedClientForNewCase = value; OnPropertyChanged(); }
        }

        private string _newCaseNumber;
        public string NewCaseNumber
        {
            get => _newCaseNumber;
            set { _newCaseNumber = value; OnPropertyChanged(); }
        }

        private string _newCaseCaratula;
        public string NewCaseCaratula
        {
            get => _newCaseCaratula;
            set { _newCaseCaratula = value; OnPropertyChanged(); }
        }

        public ClientViewModel()
        {
            _dataService = new LegalDataService();
            LoadClients();

            AddClientCommand = new RelayCommand(AddClient, () => !string.IsNullOrWhiteSpace(NewClientName));
            AddCaseCommand = new RelayCommand(AddCase, () => SelectedClientForNewCase != null && !string.IsNullOrWhiteSpace(NewCaseNumber) && !string.IsNullOrWhiteSpace(NewCaseCaratula));
        }

        private void LoadClients()
        {
            var clientsFromDb = _dataService.GetAllClientesWithData();
            Clientes = new ObservableCollection<Cliente>(clientsFromDb);
        }

        private void AddClient()
        {
            var newClient = new Cliente { Nombre = NewClientName };
            _dataService.AddCliente(newClient);

            // Refresh the list from the database to get the new client with its ID
            LoadClients();
            OnPropertyChanged(nameof(Clientes));

            NewClientName = string.Empty;
        }

        private void AddCase()
        {
            var newCase = new Causa
            {
                Numero = NewCaseNumber,
                Caratula = NewCaseCaratula,
                ClienteId = SelectedClientForNewCase.Id,
                FechaIngreso = System.DateTime.Now,
                Estado = "Activa"
            };

            _dataService.AddCausa(newCase);

            LoadClients();
            OnPropertyChanged(nameof(Clientes));

            NewCaseNumber = string.Empty;
            NewCaseCaratula = string.Empty;
            SelectedClientForNewCase = null;
        }
    }
}