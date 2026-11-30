using System.Collections.ObjectModel;
using PRG_MAUI_Car_Register.Model;
using PRG_MAUI_Car_Register.ViewModel;

namespace PRG_MAUI_Car_Register.View
{
    public partial class MainPage : ContentPage
    {
        private readonly MainPageViewModel viewModel;
        private readonly ObservableCollection<Vehicle> vehicleList;

        public MainPage()
        {
            InitializeComponent();
            viewModel = new MainPageViewModel();
            BindingContext = viewModel;
            vehicleList = viewModel.Vehicles;

        }



        private void OnRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            IEnumerable<Vehicle> filteredList;

            if (radioCar.IsChecked)
            {
                filteredList = vehicleList.OfType<Car>();
            }
            else if (radioMC.IsChecked)
            {
                filteredList = vehicleList.OfType<Mc>();
            }
            else if (radioTruck.IsChecked)
            {
                filteredList = vehicleList.OfType<Truck>();
            }
            else
            {
                filteredList = vehicleList;
            }
            listViewVehicles.ItemsSource = filteredList;

        }

    }
}