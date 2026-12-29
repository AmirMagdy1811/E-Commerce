namespace E_Commerce.Entities
{
    public class OrderItems
    {
        public int Order_item_id { get; set; }
        public int Order_id { get; set; }
        public int Product_id { get; set; }
        public int Quantity { get; set; }
       
        public decimal Unit_Price { get; set; }
        public decimal Subtotal { get; set; }

        public Products Product { get; set; } = null!;
        public Orders Order { get; set; } = null!;



    }
}
