using System.Windows;
using Legaltech2025.Services;

namespace Legaltech2025
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DatabaseService.InitializeDatabase();
        }
    }
}
