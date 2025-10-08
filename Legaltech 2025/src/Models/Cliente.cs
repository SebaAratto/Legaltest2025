using System.Collections.Generic;

namespace Legaltech2025.Models
{
    /// <summary>
    /// Representa un cliente del estudio jurídico.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Causa> Causas { get; set; } = new List<Causa>();
    }
}