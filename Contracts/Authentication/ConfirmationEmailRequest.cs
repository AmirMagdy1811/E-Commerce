namespace E_Commerce.Contracts.Authentication
{
    public record ConfirmationEmailRequest(
  string UserId,
  string Code
  );
}
