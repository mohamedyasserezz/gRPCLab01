using FleetPulse.OrderService.Models;
using FleetPulse.OrderService.Services;

namespace FleetPulse.OrderService
{
    public sealed class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGrpc();
            builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
            builder.Services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();

            var app = builder.Build();
            ConfigurePipeline(app);
            app.Run();
        }

        private static void ConfigurePipeline(WebApplication app)
        {
            app.MapGrpcService<FleetOperationsService>();
            app.MapGrpcService<VehicleService>();
            app.MapGet("/health", () => Results.Ok(new { status = "ready" }));
        }
    }
}
