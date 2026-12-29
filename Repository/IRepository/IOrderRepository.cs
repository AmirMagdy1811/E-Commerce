using E_Commerce.Contracts.Orders;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections;

namespace E_Commerce.Repository.IRepository
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Orders>> GetAllAsync(CancellationToken cancellation = default);
        Task<Result<Orders>> GetAsync( int orderId , CancellationToken cancellation = default);
        Task<Result<Users>> GetByUserIdAsync(string userId, CancellationToken cancellation = default);
       
        Task<Result<Orders>> AddAsync(string userId, CancellationToken cancellation = default);
        Task<Result<Orders>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellation = default);

        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellation = default);
     
    }
}
