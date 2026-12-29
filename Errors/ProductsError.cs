namespace E_Commerce.Errors
{
    public record ProductsError
    {
        public static readonly Error ProductNotFound =
           new Error("Producs.ProductsNotFound", "Product Not Found", StatusCodes.Status404NotFound);

        public static readonly Error DuplicatedNameProduct =
            new Error("Product.DuplicatedNameProduct", "Another Product with the same Name is already existed", StatusCodes.Status409Conflict);
    }
}
