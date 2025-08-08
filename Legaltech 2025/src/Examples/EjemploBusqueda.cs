using System;
using System.Collections.Generic;
using Legaltech2025.Models;
using Legaltech2025.Utils;

namespace Legaltech2025.Examples
{
    /// <summary>
    /// Ejemplo de búsqueda avanzada en causas.
    /// </summary>
    public static class EjemploBusqueda
    {
        public static void Ejecutar()
        {
            var causas = new List<Causa>
            {
                new Causa { Numero = "12345-2025", Caratula = "Pérez c/ García", Estado = "Activa", FechaIngreso = DateTime.Now.AddMonths(-2), EtapaProcesal = "Trámite" },
                new Causa { Numero = "67890-2025", Caratula = "López c/ Estado", Estado = "Cerrada", FechaIngreso = DateTime.Now.AddMonths(-1), EtapaProcesal = "Sentencia" }
            };
            var resultado = BusquedaUtil.BuscarPorPalabraClave(causas, "Pérez");
            foreach (var c in resultado)
                Console.WriteLine($"Causa encontrada: {c.Numero} - {c.Caratula}");
        }
    }
}
