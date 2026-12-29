using E_Commerce.Errors;
using E_Commerce.Repository.IRepository;
using Mapster;

namespace E_Commerce.Services
{
    public class CategoriesService(ICategoryRepository categoryRepository) : ICategoriesService
    {
        
        private readonly ICategoryRepository _categoryRepository = categoryRepository;

        public async Task<IEnumerable<CategoriesResponse>> GetAllAsync(CancellationToken cancellation = default)
        {
           
            var categories  = await _categoryRepository.GetAllAsync(cancellation);

            return categories.Adapt<IEnumerable<CategoriesResponse>>();

        }
        public async Task<Result<CategoriesResponse>> GetAsync(int id, CancellationToken cancellation = default)
        {

           var Category = await _categoryRepository.GetAsync(id , cancellation);
            if (Category.IsFailure)
                return Result.Failure<CategoriesResponse>(Category.Error);
            return Result.Success(Category.Value.Adapt<CategoriesResponse>());

        }

        public async Task<Result<CategoriesResponse>> AddAsync(CategoriesRequest request, CancellationToken cancellationToken = default)
        {

            var response = await _categoryRepository.AddAsync(request, cancellationToken);
            if (response.IsFailure)
                return Result.Failure<CategoriesResponse>(response.Error);

            return Result.Success<CategoriesResponse>(response.Value.Adapt<CategoriesResponse>());
        }

        public async Task<Result<CategoriesResponse>> UpdateAsync(int id, CategoriesRequest request, CancellationToken cancellation = default)
        {
            var response = await _categoryRepository.UpdateAsync(id ,request, cancellation);
            if (response.IsFailure)
                return Result.Failure<CategoriesResponse>(response.Error);

            return Result.Success(response.Value.Adapt<CategoriesResponse>());
        }

    }
}
