using System;
using System.Collections.Generic;
using System.IO;

namespace Legaltech2025.Templates
{
    /// <summary>
    /// Plantillas legales personalizables.
    /// </summary>
    public static class PlantillasLegales
    {
        public static string Patrocinio = "Yo, {NOMBRE_ABOGADO}, patrocino a {NOMBRE_CLIENTE} en la causa {NUMERO_CAUSA}.";
        public static string Poder = "Otorgo poder a {NOMBRE_ABOGADO} para representar a {NOMBRE_CLIENTE} en la causa {NUMERO_CAUSA}.";
        public static string EscritoProcesal = "A S.S. digo: {CUERPO_ESCRITO}";
    }
}
