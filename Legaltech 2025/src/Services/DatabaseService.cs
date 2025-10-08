using Legaltech2025.Data;

namespace Legaltech2025.Services
{
    public static class DatabaseService
    {
        public static void InitializeDatabase()
        {
            using (var context = new AppDbContext())
            {
                // This will create the database and schema if they don't exist.
                context.Database.EnsureCreated();
            }
        }
    }
}