using Grpc.Net.Client;
using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.Client
{
    internal static class Program
    {
        private static async Task Main(string[] args)
        {
            await RunSampleAsync();
        }

        private static async Task RunSampleAsync()
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7172");
            var client = new FleetOperationsService.FleetOperationsServiceClient(channel);

            var request = CreateSampleOrder();
            var created = await client.CreateOrderAsync(request);
            var orderId = created.Order.OrderId;

            Console.WriteLine("[order] created");
            Console.WriteLine($"[order] id={created.Order.OrderId}");

            var fetched = await client.GetOrderAsync(new GetOrderRequest { OrderId = orderId });
            Console.WriteLine($"[order] fetched customer={fetched.Order.CustomerName}");

            var updated = await client.UpdateOrderStatusAsync(new UpdateOrderStatusRequest
            {
                OrderId = orderId,
                NewStatus = DeliveryStatus.Delivered
            });
            Console.WriteLine($"[order] updated status={updated.Order.Status}");

            var allOrders = await client.ListOrdersAsync(new ListOrdersRequest());
            foreach (var order in allOrders.Orders)
            {
                Console.WriteLine($"[order] summary {order.OrderId} | {order.CustomerName} | {order.Status}");
            }
        }

        private static CreateOrderRequest CreateSampleOrder()
        {
            var request = new CreateOrderRequest { CustomerName = "Ahmed" };
            request.Items.Add(new OrderItem
            {
                ProductName = "Laptop",
                Quantity = 1,
                Price = 25000,
                WeightKg = 2.5
            });
            request.ExtraInfo.Add("City", "Cairo");
            request.DeliveryNotes = "Call before delivery";
            request.StandardPackage = new StandardPackage();
            return request;
        }
    }
}
