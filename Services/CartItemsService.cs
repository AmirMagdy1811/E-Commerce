using E_Commerce.Contracts.CartItems;
using Mapster;

namespace E_Commerce.Services
{
    public class CartItemsService(ICartItemsRepository cartItemsRepository) : ICartItemsService
    {
        private readonly ICartItemsRepository _cartItemsRepository = cartItemsRepository;

       
        public async Task<IEnumerable<CartItemsResponse>> GetAllAsync(CancellationToken cancellation = default)
        {
            var cartItems = await _cartItemsRepository.GetAllAsync(cancellation);
            return cartItems.Adapt<IEnumerable<CartItemsResponse>>();
        }

        public async Task<Result<CartItemsResponse?>> GetAsync(int id, CancellationToken cancellation = default)
        {
            var cartItem = await _cartItemsRepository.GetAsync(id, cancellation);
            if (cartItem.IsFailure)
                return Result.Failure<CartItemsResponse?>(cartItem.Error);

            return Result.Success(cartItem.Value.Adapt<CartItemsResponse>());
        }

        public async Task<Result<CartItemsResponse>> AddAsync(CartItemsRequest request, string userId , CancellationToken cancellation = default)
        {
            var cartItem = await _cartItemsRepository.AddAsync(request, userId, cancellation);
            if (cartItem.IsFailure)
                return Result.Failure<CartItemsResponse>(cartItem.Error);

            return Result.Success(cartItem.Value.Adapt<CartItemsResponse>());
        }

        public async Task<Result<CartItemsResponse>> UpdateAsync(int id, CartItemsRequest request, CancellationToken cancellation = default)
        {

            var cartItem = await _cartItemsRepository.UpdateAsync(id,request,cancellation);
            if (cartItem.IsFailure)
                return Result.Failure<CartItemsResponse>(cartItem.Error);

            return Result.Success(cartItem.Value.Adapt<CartItemsResponse>());
        }
    }
}
