using System;
using System.Collections.Generic;
using System.Linq;
using Legaltech2025.Models;

namespace Legaltech2025.Modules
{
    /// <summary>
    /// Módulo de facturación jurídica.
    /// </summary>
    public class FacturacionModule
    {
        public List<Factura> Facturas { get; set; } = new();
        public void GenerarFactura(int causaId, decimal monto, string descripcion)
        {
            Facturas.Add(new Factura
            {
                Id = Facturas.Count + 1,
                CausaId = causaId,
                Monto = monto,
                Descripcion = descripcion,
                Fecha = DateTime.Now
            });
        }
    }

    public class Factura
    {
        public int Id { get; set; }
        public int CausaId { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
    }
}
