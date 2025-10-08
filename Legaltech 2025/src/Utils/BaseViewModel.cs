using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Legaltech2025.ViewModels
{
    /// <summary>
    /// Clase base para ViewModels que implementa INotifyPropertyChanged.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}