namespace E_Commerce.Contracts.Authentication
{
    public record AuthResponse(string Id,
        string? Email,
        string Token,
        int ExpireIn,
        string RefreshToken ,
        DateTime RefreshTokenExpiration 
        );
}
