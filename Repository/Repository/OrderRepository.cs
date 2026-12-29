using E_Commerce.Contracts.Orders;
using E_Commerce.Errors;
using MailKit.Search;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;

namespace E_Commerce.Repository.Repository
{
    public class OrderRepository(ApplicationDbContext context ) : IOrderRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Orders>> GetAllAsync(CancellationToken cancellation = default)
        {
            var result = await _context.Orders

                .Include(x=>x.OrderItem)
                .AsNoTracking().ToListAsync(cancellation);
            return result;
        }

        public async Task<Result<Orders>> GetAsync(int orderId, CancellationToken cancellation = default)
        {
            var IsExistedId = await findId(orderId);
            if (IsExistedId == null)
                return Result.Failure<Orders>(OrdersError.OrderNotFound);
            var order = await _context.Orders
                .Include(x=>x.OrderItem)
                .SingleOrDefaultAsync(x=>x.Order_id==orderId, cancellation);

            return Result.Success(order!);
        }

        public async Task<Result<Users>> GetByUserIdAsync(string userId, CancellationToken cancellation = default)
        {
            var IsExitedUserId = await _context.Orders.AnyAsync(x => x.User_id == userId);
                if(!IsExitedUserId)
                    return Result.Failure<Users>(UserError.UserNotFound);
            var user = await _context.Users
                .Include(x => x.Orders)
                .ThenInclude(x=>x.OrderItem)
                .SingleOrDefaultAsync(x => x.Id == userId);

            return Result.Success(user!);

        }
       
        public async Task<Result<Orders>> AddAsync(string userId, CancellationToken cancellation = default)
        {
            var cartItems = await _context.Cartitems
                   .Include(x => x.Product)
                   .Where(x => x.User_id == userId)
                   .ToListAsync(cancellation);

            if (cartItems.Count == 0)
                return Result.Failure<Orders>(CartItemError.CartNotFound);

            foreach (var cartItem in cartItems)
            {
                if (cartItem.Product.Stock_quantity < cartItem.Quantity)
                    return Result.Failure<Orders>(CartItemError.NotEnoughQuantity);
            }

            var order = new Orders
            {
                User_id = userId,
                OrderDate = DateTime.Now,
                Status = OrderStatus.Pending,
                Total_amount = 0
            };

            await _context.Orders.AddAsync(order);

            decimal totalAmount = 0;

            foreach (var cartItem in cartItems)
            {
                var product = cartItem.Product;
                var subTotal = product.Price * cartItem.Quantity;

                var orderItem = new OrderItems
                {
                    Product_id = product.Product_id,
                    Quantity = cartItem.Quantity,
                    Unit_Price = product.Price,
                    Subtotal = subTotal,

                    Product = product
                };

                order.OrderItem.Add(orderItem);

                product.Stock_quantity -= cartItem.Quantity;
                totalAmount += subTotal;
            }

            order.Total_amount = totalAmount;

            _context.Cartitems.RemoveRange(cartItems);

            await _context.SaveChangesAsync(cancellation);

            return Result.Success(order);

        }

        public async Task<IDbContextTransaction> BeginTransactionAsync( CancellationToken cancellation = default)
        {
            return await _context.Database.BeginTransactionAsync(cancellation);
        }

        public async Task<Result<Orders>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellation = default)
        {
            var currentOrder = await _context.Orders.FindAsync(id, cancellation);
            if(currentOrder is null)
                return Result.Failure<Orders>(OrdersError.OrderNotFound);
             currentOrder=request.Adapt(currentOrder);  
            await _context.SaveChangesAsync(cancellation);

            var order = await _context.Orders.Include(x => x.OrderItem)
                .ThenInclude(x=>x.Product)
                .SingleOrDefaultAsync(x => x.Order_id == id);

            return Result.Success(order!);
        }

        private  async Task<int?> findId (int id)
        {
            var IsExistedId = await _context.Orders.FindAsync(id);
            if (IsExistedId is null)
                return null;
            return id;
            
        }

       
    }
}
