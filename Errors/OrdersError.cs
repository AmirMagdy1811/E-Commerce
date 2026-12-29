namespace E_Commerce.Errors
{
    public record OrdersError
    {
        public static readonly Error BadOrderRequest =
           new Error("Orders.BadOrderRequest", "Bad Order Request", StatusCodes.Status400BadRequest);


        public static readonly Error OrderNotFound =
          new Error("Orders.OrderNotFound", "Order Not Found", StatusCodes.Status404NotFound);

        public static readonly Error OrderCreationFailed =
         new Error("Orders.OrderCreationFailed", "Order Creation Failed", StatusCodes.Status417ExpectationFailed);
    }
}

