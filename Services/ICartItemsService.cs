using E_Commerce.Contracts.CartItems;

namespace E_Commerce.Services
{
    public interface ICartItemsService
    {
        Task<IEnumerable<CartItemsResponse>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<CartItemsResponse ?>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<CartItemsResponse>> AddAsync(CartItemsRequest request, string userId, CancellationToken cancellation = default);
        Task<Result<CartItemsResponse>> UpdateAsync(int id, CartItemsRequest request, CancellationToken cancellation = default);
    }
}
