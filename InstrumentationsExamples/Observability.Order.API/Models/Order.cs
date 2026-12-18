namespace Observability.Order.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderCode { get; set; } = default!;
        public DateTime Created { get; set; }
        public int UserId { get; set; }
        public OrderStatus Status { get; set; }

        public List<OrderItem> OrderItems { get; set; } = default!;
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = default!;
    }

    public enum OrderStatus : byte
    {
        Success = 1,
        Failed = 0,
    }
}
