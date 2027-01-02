namespace E_Commerce.Contracts.Orders
{
    public class OrderRequestValidator : AbstractValidator<OrderRequest>
    {
        public OrderRequestValidator()
        {
            RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid order status.");




        }
    }



}
