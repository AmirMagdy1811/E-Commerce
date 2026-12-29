using E_Commerce.Contracts.Authentication;

namespace E_Commerce.Services
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> GetTokenAsync(string email, string password, CancellationToken cancellation = default);
        Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellation = default);
        Task<AuthResponse?> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellation = default);
        Task<bool> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellation = default);
        Task<Result> ConfirmationEmailAsync(ConfirmationEmailRequest request);
        Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request);

    }
}
