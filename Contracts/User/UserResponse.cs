using E_Commerce.Contracts.Orders;

namespace E_Commerce.Contracts.User
{
    public record UserResponse(
    string Id,
    IEnumerable<OrderResponse> Orders);
        
    
    
}
