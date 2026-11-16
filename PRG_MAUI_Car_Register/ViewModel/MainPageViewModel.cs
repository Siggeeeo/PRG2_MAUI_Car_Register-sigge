using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class MainPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? PropertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }

        public MainPageViewModel()
        { }
    }
}