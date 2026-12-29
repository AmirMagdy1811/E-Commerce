namespace E_Commerce.Contracts.Products
{
    public record ProductResponse(int Product_id ,
        int Category_id, 
        string Name, 
        string Description,
        decimal Price,
        int Stock_quantity ,
        DateTime Created_at ,
        bool IsActive);



}
