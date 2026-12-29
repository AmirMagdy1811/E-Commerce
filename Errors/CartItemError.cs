namespace E_Commerce.Errors
{
    public record CartItemError
    {
        public static readonly Error CartNotFound =
           new Error("CartItem.CategoryNotFound", "CartItem Not Found", StatusCodes.Status404NotFound);

        public static readonly Error NotEnoughQuantity  =
           new Error("CartItem.NotEnoughQuantity ", "Not Enough Quantity in stock ", StatusCodes.Status400BadRequest);

    }
}
