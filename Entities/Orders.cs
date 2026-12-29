namespace E_Commerce.Entities
{
    public class Orders
    {
        public int Order_id { get; set; }
        public string User_id { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal Total_amount { get; set; }
        public Users User { get; set; } = null!;
        public ICollection<OrderItems> OrderItem { get; set; } = [];

    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled
    }
}
