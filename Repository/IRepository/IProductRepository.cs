namespace E_Commerce.Repository.IRepository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Products>> GetAllAsync(string? search = null ,CancellationToken cancellation = default);
        Task<Result<Products>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<Products>> AddAsync(ProductRequest request, CancellationToken cancellation = default);
        Task<Result> ToggleIsActiveAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<Products>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellation = default);
    }
}
