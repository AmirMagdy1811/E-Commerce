namespace E_Commerce.Contracts.Categories
{
    public record CategoriesResponse(int Category_id ,
         string Name,
         string Description ,
        DateTime Created_at,
        IEnumerable<ProductResponse> Products
        );
   

}
