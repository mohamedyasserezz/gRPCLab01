using ITI.FleetPulse.VehicleService.Protos;

namespace FleetPulse.OrderService.Models
{
    public interface IVehicleRepository
    {
        void Save(Vehicle vehicle);
        bool TryGet(string vehicleId, out Vehicle? vehicle);
    }

    public sealed class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly Dictionary<string, Vehicle> _storage = new();

        public void Save(Vehicle vehicle)
        {
            _storage[vehicle.VehicleId] = vehicle;
        }

        public bool TryGet(string vehicleId, out Vehicle? vehicle)
        {
            return _storage.TryGetValue(vehicleId, out vehicle);
        }
    }
}
