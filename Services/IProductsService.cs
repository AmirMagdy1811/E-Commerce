namespace E_Commerce.Services
{
    public interface IProductsService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync(string? search=null , CancellationToken cancellation = default);
        Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<ProductResponse>> AddAsync(ProductRequest request, CancellationToken cancellation = default);
        Task<Result> ToggleIsActiveAsync(int id, CancellationToken cancellationToken=default);

        Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellation = default);

    }
}
