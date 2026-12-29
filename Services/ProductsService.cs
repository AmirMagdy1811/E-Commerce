
using Azure;
using E_Commerce.Errors;
using Mapster;

namespace E_Commerce.Services
{
    public class ProductsService(IProductRepository productRepository) : IProductsService
    {
        
        private readonly IProductRepository _productRepository = productRepository;

        public async Task<IEnumerable<ProductResponse>> GetAllAsync( string? search=null , CancellationToken cancellation = default)
        {
            var products = await _productRepository.GetAllAsync(search, cancellation);

            return products.Adapt<IEnumerable<ProductResponse>>();

        
        }

        public async Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellation = default)
        {
            var product = await _productRepository.GetAsync(id, cancellation);
            if (product.IsFailure)
                return Result.Failure<ProductResponse>(product.Error);
            var result = product.Value.Adapt<ProductResponse>();

            return Result.Success(result!);

        }

        public async Task<Result<ProductResponse>> AddAsync(ProductRequest request, CancellationToken cancellation = default)
        {
            var product = await _productRepository.AddAsync(request, cancellation);
            if(product.IsFailure)
                 return Result.Failure<ProductResponse>(product.Error);
            return Result.Success(product.Value.Adapt<ProductResponse>());
        }
        public async Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellation = default)
        {
            var currentProduct = await _productRepository.UpdateAsync(id, request, cancellation);
            if (currentProduct.IsFailure)
                return Result.Failure<ProductResponse>(currentProduct.Error);

            return Result.Success(currentProduct.Value.Adapt<ProductResponse>());
        }

        public async Task<Result> ToggleIsActiveAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.ToggleIsActiveAsync(id, cancellationToken);
            if (product.IsFailure)
                return Result.Failure<ProductResponse>(product.Error);
            return Result.Success();
        }


    }
}
