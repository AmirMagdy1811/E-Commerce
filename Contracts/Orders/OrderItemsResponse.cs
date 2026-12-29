namespace E_Commerce.Contracts.Orders
{
    public record OrderItemsResponse
   (
       int Product_id , 
       int Quantity , 
       decimal Unit_Price ,
       decimal Subtotal
   );

}
