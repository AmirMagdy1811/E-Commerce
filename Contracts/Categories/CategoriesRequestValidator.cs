

namespace E_Commerce.Contracts.Categories
{
    public class CategoriesRequestValidator : AbstractValidator<CategoriesRequest>
    {
        public CategoriesRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(3, 100);
            RuleFor(x => x.Description)
               .NotEmpty()
               .Length(3, 255);

        }
    }
}
