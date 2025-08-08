using System;
using Legaltech2025.Data;
using Legaltech2025.Examples;

namespace Legaltech2025
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inicialización de base de datos local
            var db = new LocalDbContext("legaltech2025.db");
            db.Inicializar();

            // Ejemplos funcionales
            Console.WriteLine("--- Ejemplo de generación de documento ---");
            EjemploGeneracionDocumento.Ejecutar();

            Console.WriteLine("--- Ejemplo de búsqueda avanzada ---");
            EjemploBusqueda.Ejecutar();

            Console.WriteLine("--- Ejemplo de autenticación 2FA ---");
            Ejemplo2FA.Ejecutar();

            Console.WriteLine("--- Ejemplo de dashboard ---");
            EjemploDashboard.Ejecutar();
        }
    }
}
