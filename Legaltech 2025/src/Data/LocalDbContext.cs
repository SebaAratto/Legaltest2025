using System;
using System.Collections.Generic;
using System.Data.SQLite;
using Legaltech2025.Models;

namespace Legaltech2025.Data
{
    /// <summary>
    /// Contexto de datos local con SQLite.
    /// </summary>
    public class LocalDbContext
    {
        private readonly string _connectionString;
        public LocalDbContext(string dbPath)
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
        }

        public void Inicializar()
        {
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"CREATE TABLE IF NOT EXISTS Causas (
                Id INTEGER PRIMARY KEY,
                Numero TEXT,
                Caratula TEXT,
                Estado TEXT,
                FechaIngreso TEXT,
                FechaProximoPlazo TEXT,
                EtapaProcesal TEXT
            );";
            cmd.ExecuteNonQuery();
        }

        public List<Causa> ObtenerCausas()
        {
            var causas = new List<Causa>();
            using var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Causas";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                causas.Add(new Causa
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Numero = reader["Numero"].ToString(),
                    Caratula = reader["Caratula"].ToString(),
                    Estado = reader["Estado"].ToString(),
                    FechaIngreso = DateTime.Parse(reader["FechaIngreso"].ToString()),
                    FechaProximoPlazo = string.IsNullOrEmpty(reader["FechaProximoPlazo"].ToString()) ? null : DateTime.Parse(reader["FechaProximoPlazo"].ToString()),
                    EtapaProcesal = reader["EtapaProcesal"].ToString()
                });
            }
            return causas;
        }
    }
}
