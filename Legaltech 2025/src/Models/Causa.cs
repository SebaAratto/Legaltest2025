namespace Legaltech2025.Models
{
    /// <summary>
    /// Representa una causa judicial.
    /// </summary>
    public class Causa
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public string Caratula { get; set; }
        public string Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime? FechaProximoPlazo { get; set; }
        public string EtapaProcesal { get; set; }
        public List<Documento> Documentos { get; set; } = new List<Documento>();
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
