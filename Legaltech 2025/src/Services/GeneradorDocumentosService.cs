using System;
using System.IO;
using System.Collections.Generic;

namespace Legaltech2025.Services
{
    /// <summary>
    /// Servicio para generación de documentos legales a partir de plantillas.
    /// </summary>
    public class GeneradorDocumentosService
    {
        public string GenerarDocumento(string plantilla, Dictionary<string, string> campos)
        {
            string contenido = plantilla;
            foreach (var campo in campos)
            {
                contenido = contenido.Replace($"{{{{{campo.Key}}}}}", campo.Value);
            }
            return contenido;
        }
    }
}
