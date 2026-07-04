using ITI.FleetPulse.OrderService.Protos;

namespace FleetPulse.OrderService.Models
{
    public interface IOrderRepository
    {
        void Save(Order order);
        bool TryGet(string orderId, out Order? order);
        IReadOnlyList<Order> Query(DeliveryStatus? statusFilter = null);
    }

    public sealed class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<string, Order> _storage = new();

        public void Save(Order order)
        {
            _storage[order.OrderId] = order;
        }

        public bool TryGet(string orderId, out Order? order)
        {
            return _storage.TryGetValue(orderId, out order);
        }

        public IReadOnlyList<Order> Query(DeliveryStatus? statusFilter = null)
        {
            return statusFilter is null or DeliveryStatus.Unspecified
                ? _storage.Values.ToList()
                : _storage.Values.Where(order => order.Status == statusFilter).ToList();
        }
    }
}
