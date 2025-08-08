using System;
using System.Collections.Generic;
using Legaltech2025.Models;
using Legaltech2025.Services;
using Legaltech2025.Templates;

namespace Legaltech2025.Examples
{
    /// <summary>
    /// Ejemplo de generación de documento legal a partir de plantilla.
    /// </summary>
    public static class EjemploGeneracionDocumento
    {
        public static void Ejecutar()
        {
            var campos = new Dictionary<string, string>
            {
                {"NOMBRE_ABOGADO", "Dra. Ana Torres"},
                {"NOMBRE_CLIENTE", "Juan Pérez"},
                {"NUMERO_CAUSA", "12345-2025"}
            };
            var servicio = new GeneradorDocumentosService();
            string doc = servicio.GenerarDocumento(PlantillasLegales.Patrocinio, campos);
            Console.WriteLine(doc);
        }
    }
}
