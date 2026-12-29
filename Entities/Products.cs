namespace E_Commerce.Entities
{
    public class Products
    {
        
        public int Product_id { get; set; }
        public int Category_id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock_quantity { get; set; }
        public DateTime Created_at { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public Categories Category { get; set; } = null!;
        
        public ICollection<OrderItems> OrderItem { get; set; } = [];
        public ICollection<Cartitems> CartItem { get; set; } = [];
    }
}
