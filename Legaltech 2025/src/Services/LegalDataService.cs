using System.Collections.Generic;
using System.Linq;
using Legaltech2025.Data;
using Legaltech2025.Models;
using Microsoft.EntityFrameworkCore;

namespace Legaltech2025.Services
{
    public class LegalDataService
    {
        public List<Cliente> GetAllClientesWithData()
        {
            using (var context = new AppDbContext())
            {
                return context.Clientes
                    .Include(c => c.Causas)
                        .ThenInclude(ca => ca.Documentos)
                    .ToList();
            }
        }

        public void AddCliente(Cliente cliente)
        {
            using (var context = new AppDbContext())
            {
                context.Clientes.Add(cliente);
                context.SaveChanges();
            }
        }

        public void AddCausa(Causa causa)
        {
            using (var context = new AppDbContext())
            {
                context.Causas.Add(causa);
                context.SaveChanges();
            }
        }

        public void AddDocumento(Documento documento)
        {
            using (var context = new AppDbContext())
            {
                context.Documentos.Add(documento);
                context.SaveChanges();
            }
        }

        // Add more methods for updating and deleting as needed.
    }
}