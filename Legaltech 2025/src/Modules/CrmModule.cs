using System;
using System.Collections.Generic;
using Legaltech2025.Models;

namespace Legaltech2025.Modules
{
    /// <summary>
    /// Módulo CRM jurídico para gestión de clientes y contactos.
    /// </summary>
    public class CrmModule
    {
        public List<Cliente> Clientes { get; set; } = new();
        public void AgregarCliente(string nombre, string email, string telefono)
        {
            Clientes.Add(new Cliente
            {
                Id = Clientes.Count + 1,
                Nombre = nombre,
                Email = email,
                Telefono = telefono
            });
        }
    }

    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
