using System;
using System.Collections.Generic;
using Legaltech2025.Models;
using Legaltech2025.ViewModels;

namespace Legaltech2025.Examples
{
    /// <summary>
    /// Ejemplo de panel de control con indicadores.
    /// </summary>
    public static class EjemploDashboard
    {
        public static void Ejecutar()
        {
            var causas = new List<Causa>
            {
                new Causa { Estado = "Activa", FechaProximoPlazo = DateTime.Now.AddDays(1) },
                new Causa { Estado = "Cerrada" },
                new Causa { Estado = "Activa", FechaProximoPlazo = DateTime.Now.AddDays(5) }
            };
            var dashboard = new DashboardViewModel(causas);
            Console.WriteLine($"Activas: {dashboard.CausasActivas}, Próximas a plazo: {dashboard.CausasProximasPlazo}, Cerradas: {dashboard.CausasCerradas}");
        }
    }
}
