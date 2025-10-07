namespace Legaltech2025.Models
{
    /// <summary>
    /// Representa un documento legal asociado a una causa.
    /// </summary>
    public class Documento
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string RutaArchivo { get; set; }
        public int CausaId { get; set; }
    }
}
