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

        public ObservableCollection<Vehicle> FilteredVehicles { get; } = new ObservableCollection<Vehicle>();

        private string selectedCategory = "Alla";
        public string selectedCategory
        {
            get { return selectedCategory; }
            set
            {
                selectedCategory = value;
                OnPropertyChanged();
                UpdateFilter();
            }
        }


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

        private string searchText = string.Empty;
        public string SearchText
        {
            get { return searchText; }
            set {searchText = value; OnPropertyChanged(); }

        }

        private string searchResult = "Sökresultat visas här . . . ";
        public string SearchResult
        {
            get { return searchResult; }
            set {  searchResult = value; OnPropertyChanged(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand RegisterCommand { get; }

        

       


        protected void OnPropertyChanged([CallerMemberName] string? PropertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
        }

        public MainPageViewModel()
        {
            RegisterCommand = new Command(RegisterVehicle);
            SearchCommand = new Command(SearchVehicle);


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
                UpdateFilter();
                ErrorMessage = string.Empty;
                ClearFields();

            }
            catch (ArgumentException ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        private void SearchVehicle()
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                SearchResult = "Ange ett registreringsnummer för att söka.";
                return;

            }

            string term = searchText.Trim().ToLower();
            Vehicle? found = Vehicles.FirstOrDefault(v => v.RegistrationNumber.ToLower() == term);

            if (found == null)
            {
                SearchResult = "Inget fordon hittades med det registreringsnummret.";
                return;
            }

            string type = found switch
            {
                Car => "Bil",
                Mc => "MC",
                Truck => "Lastbil",
                _ => "Okänt"

            };

            SearchResult = $"Fordon hittat:\n" + $"Registreringsnummer: {found.RegistrationNumber}\n" +
                   $"Tillverkare: {found.Manufacturer}\n" +
                   $"Modell: {found.Model}\n" +
                   $"Typ: {type}\n" +
                   $"{found.GetExtraInfo()}"; 
        }

        private void UpdateFilter()
        {
            IEnumerable<Vehicle> result = SelectedCategory switch
            {
                "Bilar" => Vehicles.OfType<Car>(),
                "MC" => Vehicles.OfType<Mc>(),
                "Lastbil" => Vehicles.OfType<Truck>(),
                _ => Vehicles
            };
            FilteredVehicles.Clear();
            foreach(Vehicle vehicle in result)
            { FilteredVehicles.Add(vehicle); 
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
