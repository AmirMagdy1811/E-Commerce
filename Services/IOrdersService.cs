
namespace E_Commerce.Services
{
    public interface IOrdersService
    {
        Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<OrderResponse>> GetAsync(int orderId, CancellationToken cancellation = default);
        Task<Result<UserResponse>> GetByUserIdAsync(string userId, CancellationToken cancellation = default);
        Task<Result<OrderResponse>> AddAsync( string userId, CancellationToken cancellation = default);
        Task<Result<OrderResponse>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellation = default);
    }

    
}
