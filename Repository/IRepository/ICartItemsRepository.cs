using E_Commerce.Contracts.CartItems;

namespace E_Commerce.Repository.IRepository
{
    public interface ICartItemsRepository
    {
        Task<IEnumerable<Cartitems>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<Cartitems?>> GetAsync(int id, CancellationToken cancellation = default);
        Task<Result<Cartitems>> AddAsync(CartItemsRequest request, string userId, CancellationToken cancellation = default);
        Task<Result<Cartitems>> UpdateAsync(int id, CartItemsRequest request, CancellationToken cancellation = default);

    }
}
