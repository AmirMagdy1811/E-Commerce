namespace E_Commerce.Contracts.Authentication
{
    public record RefreshTokenRequest(
     string Token,
     string RefreshToken
);

}
