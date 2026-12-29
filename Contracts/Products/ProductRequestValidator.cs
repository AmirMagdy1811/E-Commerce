namespace E_Commerce.Contracts.Products
{
    public class ProductRequestValidator : AbstractValidator<ProductRequest>
    {
        public ProductRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .Length(3, 100);
            RuleFor(x => x.Description)
               .NotEmpty()
               .Length(3, 255);
            RuleFor(x => x.Stock_quantity)
                .NotEmpty();

            RuleFor(x => x.Price)
              .GreaterThan(0)
              .Must(x => decimal.Round(x, 2) == x)
              .WithMessage(" the value must be grater than 0 and have a most 2 decimal places ");

        }
    }



}
