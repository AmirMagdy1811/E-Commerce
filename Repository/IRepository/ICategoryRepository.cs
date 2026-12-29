namespace E_Commerce.Repository.IRepository
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Categories>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<Categories>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<Categories>> AddAsync(CategoriesRequest request, CancellationToken cancellation = default);
        Task<Result<Categories>> UpdateAsync(int id, CategoriesRequest request, CancellationToken cancellation = default);

    }
}
