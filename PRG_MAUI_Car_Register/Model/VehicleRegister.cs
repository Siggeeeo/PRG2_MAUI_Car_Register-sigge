using System.Collections.ObjectModel;


namespace PRG_MAUI_Car_Register.Model
{
    class VehicleRegister
    {
        public static VehicleRegister Instance { get; } = new VehicleRegister();
        
        public ObservableCollection<Vehicle> Vehicles { get; } = new ObservableCollection<Vehicle>();
        
        private VehicleRegister() 
    {
    }
    }
}

