using FleetPulse.OrderService.Models;
using Grpc.Core;
using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.OrderService.Services
{
    public sealed class FleetOperationsService : ITI.FleetPulse.OrderService.Protos.FleetOperationsService.FleetOperationsServiceBase
    {
        private readonly IOrderRepository _repository;

        public FleetOperationsService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public override Task<OrderReply> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            var order = BuildOrder(request);
            _repository.Save(order);

            return Task.FromResult(new OrderReply { Order = order });
        }

        public override Task<OrderReply> GetOrder(GetOrderRequest request, ServerCallContext context)
        {
            if (!_repository.TryGet(request.OrderId, out var order) || order is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Order not found"));
            }

            return Task.FromResult(new OrderReply { Order = order });
        }

        public override Task<OrderReply> UpdateOrderStatus(UpdateOrderStatusRequest request, ServerCallContext context)
        {
            if (!_repository.TryGet(request.OrderId, out var order) || order is null)
            {
                throw new RpcException(new Status(StatusCode.NotFound, "Order not found"));
            }

            order.Status = request.NewStatus;
            return Task.FromResult(new OrderReply { Order = order });
        }

        public override Task<ListOrdersReply> ListOrders(ListOrdersRequest request, ServerCallContext context)
        {
            var reply = new ListOrdersReply();
            reply.Orders.AddRange(_repository.Query(request.StatusFilter));
            return Task.FromResult(reply);
        }

        private static Order BuildOrder(CreateOrderRequest request)
        {
            var order = new Order
            {
                OrderId = Guid.NewGuid().ToString(),
                CustomerName = request.CustomerName,
                Status = DeliveryStatus.Pending,
                RequestedAt = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(DateTime.UtcNow),
                EstimatedDeliveryTime = Google.Protobuf.WellKnownTypes.Duration.FromTimeSpan(TimeSpan.FromHours(2))
            };

            order.Items.AddRange(request.Items);
            order.ExtraInfo.Add(request.ExtraInfo);

            if (request.DeliveryNotes != null)
            {
                order.DeliveryNotes = request.DeliveryNotes;
            }

            switch (request.PackageDetailsCase)
            {
                case CreateOrderRequest.PackageDetailsOneofCase.FragilePackage:
                    order.FragilePackage = request.FragilePackage;
                    break;
                case CreateOrderRequest.PackageDetailsOneofCase.ColdPackage:
                    order.ColdPackage = request.ColdPackage;
                    break;
                case CreateOrderRequest.PackageDetailsOneofCase.StandardPackage:
                    order.StandardPackage = request.StandardPackage;
                    break;
            }

            return order;
        }
    }
}
