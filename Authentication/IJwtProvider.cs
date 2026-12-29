namespace E_Commerce.Authentication
{
    public interface IJwtProvider
    {
        (string token, int  expireIn) GenerateTokenAsync(Users user , IEnumerable<string> roles , IEnumerable<string> permissions);
        string? ValidateToken(string token);
    }
}
