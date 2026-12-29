namespace E_Commerce.Entities
{
    public class Cartitems
    {

        public int Cart_item_id { get; set; }
        public string User_id { get; set; } = string.Empty;
        public int Product_id { get; set; }
        public int Quantity { get; set; }

        public Users User { get; set; } = null!;
        public Products Product { get; set; } = null!;
        public DateTime Added_at { get; set; } = DateTime.Now;
    }
}
