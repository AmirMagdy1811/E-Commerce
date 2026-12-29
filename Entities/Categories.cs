namespace E_Commerce.Entities
{
    public class Categories
    {

        
        public int Category_id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;



        public DateTime Created_at { get; set; } = DateTime.Now;

        public ICollection<Products> Products { get; set; } = [];
    }
}
