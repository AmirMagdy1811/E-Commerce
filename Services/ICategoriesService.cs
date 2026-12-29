namespace E_Commerce.Services
{
    public interface ICategoriesService
    {
        Task<IEnumerable<CategoriesResponse>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<CategoriesResponse>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<CategoriesResponse>> AddAsync(CategoriesRequest request , CancellationToken cancellation=default);
        Task<Result<CategoriesResponse>> UpdateAsync(int id, CategoriesRequest request, CancellationToken cancellation = default);

    }
}
