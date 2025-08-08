using System;
using System.Collections.Generic;
using System.Linq;
using Legaltech2025.Models;

namespace Legaltech2025.Utils
{
    /// <summary>
    /// Utilidad para búsqueda avanzada en expedientes.
    /// </summary>
    public static class BusquedaUtil
    {
        public static IEnumerable<Causa> BuscarPorPalabraClave(IEnumerable<Causa> causas, string palabra)
        {
            return causas.Where(c => c.Caratula.Contains(palabra, StringComparison.OrdinalIgnoreCase));
        }
        public static IEnumerable<Causa> BuscarPorFecha(IEnumerable<Causa> causas, DateTime fecha)
        {
            return causas.Where(c => c.FechaIngreso.Date == fecha.Date);
        }
        public static IEnumerable<Causa> BuscarPorTipoResolucion(IEnumerable<Causa> causas, string tipo)
        {
            return causas.Where(c => c.Estado.Contains(tipo, StringComparison.OrdinalIgnoreCase));
        }
        public static IEnumerable<Causa> BuscarPorEtapa(IEnumerable<Causa> causas, string etapa)
        {
            return causas.Where(c => c.EtapaProcesal.Contains(etapa, StringComparison.OrdinalIgnoreCase));
        }
    }
}
