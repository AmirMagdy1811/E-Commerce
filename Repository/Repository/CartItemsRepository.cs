using E_Commerce.Contracts.CartItems;
using E_Commerce.Errors;
using Mapster;

namespace E_Commerce.Repository.Repository
{
    public class CartItemsRepository(ApplicationDbContext context) : ICartItemsRepository
    {
        private readonly ApplicationDbContext _context = context;

  
        public async Task<IEnumerable<Cartitems>> GetAllAsync(CancellationToken cancellation = default)
        {
            return  await _context.Cartitems.AsNoTracking().ToListAsync();
             
        }

        public async Task<Result<Cartitems?>> GetAsync(int id, CancellationToken cancellation = default)
        {
            var cartItemId = await _context.Cartitems.FindAsync(id , cancellation);
            if (cartItemId is null)
                return Result.Failure<Cartitems?>(CartItemError.CartNotFound);
            var cartitem = await _context.Cartitems.SingleOrDefaultAsync(x => x.Cart_item_id == id, cancellation);
            return Result.Success(cartitem);
        }
        public async Task<Result<Cartitems>> AddAsync( CartItemsRequest request, string userId , CancellationToken cancellation = default)
        {

            var product = await _context.Products.FindAsync(request.Product_id);
            if (product is null)
                return Result.Failure<Cartitems>(ProductsError.ProductNotFound);

            var productquantity = product!.Stock_quantity;
            if(productquantity < request.Quantity)
                return Result.Failure<Cartitems>(CartItemError.NotEnoughQuantity);

            var cartItem = new Cartitems
            {
                User_id=userId,
                Product_id=request.Product_id,
                Quantity=request.Quantity,
                Added_at=DateTime.Now
            };

            await _context.Cartitems.AddAsync(cartItem, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return Result.Success(cartItem);
        }
        public async Task<Result<Cartitems>> UpdateAsync(int id, CartItemsRequest request, CancellationToken cancellation = default)
        {
            var currentcartItem = await _context.Cartitems.FindAsync(id, cancellation);
            if (currentcartItem is null)
                return Result.Failure<Cartitems>(CartItemError.CartNotFound);
            currentcartItem =request.Adapt(currentcartItem);

            await _context.SaveChangesAsync(cancellation);
            return  Result.Success(currentcartItem);
        }
    }
}
