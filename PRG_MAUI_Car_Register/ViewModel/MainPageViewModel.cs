using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;

namespace PRG_MAUI_Car_Register.ViewModel
{
    class MainPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<Vehicle> Vehicles { get; } = new ObservableCollection<Vehicle>();


        private string registrationNumber = string.Empty;
        public string RegistrationNumber
        {
            get { return registrationNumber; }
            set 
            { 
            registrationNumber = value;
                OnPropertyChanged();
            }
        }

        private int selectedtypeIndex = 0;
        public int SelectedTypeIndex
        {
            get { return  selectedtypeIndex; }
            set { selectedtypeIndex = value; OnPropertyChanged(); }
        }

        private string manufacturer = string.Empty;
        public string Manufacturer
        {
            get { return manufacturer; }
            set { manufacturer = value; OnPropertyChanged(); }
        }

        private string vehicleModel = string.Empty;
        public string VehicleModel
        {
            get { return vehicleModel; }
            set { vehicleModel = value; OnPropertyChanged(); }
        }

        private string yearText = string.Empty;
        public string YearText
        {
            get { return yearText; }
            set { yearText = value; OnPropertyChanged(); }
        }


        protected void OnPropertyChanged([CallerMemberName] string? PropertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }

        public MainPageViewModel()
        { }
    }
}