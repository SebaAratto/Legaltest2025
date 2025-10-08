using Legaltech2025.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System;
using System.Collections.Generic;

namespace Legaltech2025.ViewModels
{
    /// <summary>
    /// ViewModel para la gestión y visualización de plazos críticos.
    /// </summary>
    public class DeadlineViewModel
    {
        public ObservableCollection<PlazoViewModel> PlazosProximos { get; set; } = new ObservableCollection<PlazoViewModel>();

        public DeadlineViewModel(IEnumerable<Cliente> clientes)
        {
            ActualizarPlazos(clientes);
        }

        public void ActualizarPlazos(IEnumerable<Cliente> clientes)
        {
            PlazosProximos.Clear();
            var todasLasCausas = clientes.SelectMany(c => c.Causas);

            var plazos = todasLasCausas
                .Where(c => c.FechaProximoPlazo.HasValue)
                .Select(c => new
                {
                    Causa = c,
                    DiasRestantes = (c.FechaProximoPlazo.Value.Date - DateTime.Today).TotalDays
                })
                .Where(p => p.DiasRestantes >= 0 && p.DiasRestantes <= 7) // Consideramos plazos en los próximos 7 días
                .OrderBy(p => p.DiasRestantes);

            foreach (var p in plazos)
            {
                string urgencia;
                if (p.DiasRestantes <= 1) urgencia = "Crítico";
                else if (p.DiasRestantes <= 3) urgencia = "Urgente";
                else urgencia = "Próximo";

                PlazosProximos.Add(new PlazoViewModel
                {
                    NumeroCausa = p.Causa.Numero,
                    CaratulaCausa = p.Causa.Caratula,
                    NombreCliente = p.Causa.Cliente.Nombre,
                    FechaPlazo = p.Causa.FechaProximoPlazo.Value,
                    DiasRestantes = (int)p.DiasRestantes,
                    Urgencia = urgencia
                });
            }
        }
    }

    /// <summary>
    /// Representa la información de un plazo para la vista.
    /// </summary>
    public class PlazoViewModel
    {
        public string NumeroCausa { get; set; }
        public string CaratulaCausa { get; set; }
        public string NombreCliente { get; set; }
        public DateTime FechaPlazo { get; set; }
        public int DiasRestantes { get; set; }
        public string Urgencia { get; set; }
    }
}