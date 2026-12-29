namespace E_Commerce.Contracts.Orders
{
    public record OrderResponse
    (
        int Order_id ,
        string User_id ,
        DateTime OrderDate,
        string Status ,
        decimal Total_amount ,
        IEnumerable<OrderItemsResponse> OrderItem
    );

}
