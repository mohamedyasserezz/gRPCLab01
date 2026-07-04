using Grpc.Net.Client;
using ITI.FleetPulse.VehicleService.Protos;

namespace Vehicle.Client
{
    internal static class Program
    {
        private static async Task Main(string[] args)
        {
            await RunVehicleSampleAsync();
        }

        private static async Task RunVehicleSampleAsync()
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7172");
            var vehicleClient = new VehicleService.VehicleServiceClient(channel);

            var registration = new RegisterVehicleRequest
            {
                PlateNumber = "ABC-123",
                VehicleType = VehicleType.Truck,
                CapacityKg = 2500
            };

            var registered = await vehicleClient.RegisterVehicleAsync(registration);
            var vehicleId = registered.Vehicle.VehicleId;

            Console.WriteLine("[vehicle] registered");
            Console.WriteLine($"[vehicle] id={registered.Vehicle.VehicleId}");

            var fetched = await vehicleClient.GetVehicleAsync(new GetVehicleRequest { VehicleId = vehicleId });
            Console.WriteLine($"[vehicle] fetched plate={fetched.Vehicle.PlateNumber}");
        }
    }
}
