using System;
using System.Collections.Generic;
using System.Linq;
using Legaltech2025.Models;

namespace Legaltech2025.ViewModels
{
    /// <summary>
    /// ViewModel para el panel de control con indicadores clave.
    /// </summary>
    public class DashboardViewModel
    {
        public int CausasActivas { get; set; }
        public int CausasProximasPlazo { get; set; }
        public int CausasCerradas { get; set; }

        public DashboardViewModel(IEnumerable<Causa> causas)
        {
            CausasActivas = causas.Count(c => c.Estado == "Activa");
            CausasProximasPlazo = causas.Count(c => c.FechaProximoPlazo.HasValue && (c.FechaProximoPlazo.Value - DateTime.Now).TotalDays < 3);
            CausasCerradas = causas.Count(c => c.Estado == "Cerrada");
        }
    }
}
