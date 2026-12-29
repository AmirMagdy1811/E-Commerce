namespace E_Commerce.Errors
{
    public record CategoriesError 
    {
        public static readonly Error CategoryNotFound =
           new Error("categories.CategoryNotFound", "Category Not Found", StatusCodes.Status404NotFound);

        public static readonly Error DuplicatedNameCategory =
            new Error("categories.DuplicatedNameCategory", "Another Catergory with the same Name is already existed", StatusCodes.Status409Conflict);
    }
}
