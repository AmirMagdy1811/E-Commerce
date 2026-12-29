using E_Commerce.Abstractions.Consts;

namespace E_Commerce.Contracts.Authentication
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();


            RuleFor(x => x.Password)
                .NotEmpty()
                .Matches(RegixPattern.Password)
                .WithMessage("Password should be at least 8 digit and should be contains lowercase , NonAlrhnumeric and uppercase");

            RuleFor(x => x.UserName)
                .NotEmpty()
                .MaximumLength(256);
        }

    }

  



}
