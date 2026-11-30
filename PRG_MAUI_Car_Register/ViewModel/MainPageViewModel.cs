using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;
using System.Windows.Input;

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
            get { return selectedtypeIndex; }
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

        private string errorMessage = string.Empty;
        public string ErrorMessage
        {

            get { return errorMessage; }
            set { errorMessage = value; OnPropertyChanged(); }
        }
        public ICommand RegisterCommand { get; }


        protected void OnPropertyChanged([CallerMemberName] string? PropertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }

        public MainPageViewModel()
        {
            RegisterCommand = new Command(RegisterVehicle);


        }

        private void RegisterVehicle()
        {
            try
            {
                Vehicle vehicle = CreateVehicle(SelectedTypeIndex, Manufacturer);

                vehicle.RegistrationNumber = RegistrationNumber;
                vehicle.Model = VehicleModel;
                vehicle.Year = Vehicle.ParseYear(YearText);

                Vehicles.Add(vehicle);
                ErrorMessage = string.Empty;
                ClearFields();

            }
            catch (ArgumentException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private Vehicle CreateVehicle(int typeIndex, string manufacturer)
        {
            if (string.IsNullOrWhiteSpace(manufacturer))
                throw new ArgumentException("Tillverkare Måste Anges");

            string brand = manufacturer.Trim().ToLower();

            return (typeIndex, brand) switch
            {
                (0, "volvo") => new Volvo(),
                (0, "fiat") => new Fiat(),
                (1, "yamaha") => new Yamaha(),
                (1, "honda") => new Honda(),
                (2, "scania") => new Scania(),
                (2, "iveco") => new Iveco(),
                _ => throw new ArgumentException(
                      "Okänd tillverkare för vald typ. Bil: Volvo, Fiat. MC: Yamaha, Honda. Lastbil: Scania, Iveco.")
            };

        }

        private void ClearFields()
        {
            RegistrationNumber = string.Empty;
            Manufacturer = string.Empty;
            VehicleModel = string.Empty;
            YearText = string.Empty;
        }

    }
}