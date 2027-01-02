using E_Commerce.Authentication;
using E_Commerce.Contracts.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace E_Commerce.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService , IOptions<JwtOptions> jwtPptions ) : ControllerBase
    {
        private readonly IAuthService _authService = authService;
        private readonly JwtOptions _JwtPptions = jwtPptions.Value;

        [HttpPost("")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request , CancellationToken cancellationToken)
        {
            var authResult = await _authService.GetTokenAsync(request.Email, request.Password ,cancellationToken);

            // return authResult is null ? BadRequest("Inavalid  email/Password ") : Ok(authResult);
            return authResult.IsSuccess ? Ok(authResult.Value) : authResult.ToProblem();
        }


        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshTokenAsync([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var authResult = await _authService.GetRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

            return authResult is null ? BadRequest("Inavalid  token ") : Ok(authResult);
        }


        [HttpPut("revoke-refresh-token")]
        public async Task<IActionResult> RevokeRefreshTokenAsync([FromBody]RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var isRvoked = await _authService.RevokeRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);

            return isRvoked ? Ok() : BadRequest("Operation Failed ");
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request, CancellationToken cancellationToken)
        {
            var result = await _authService.RegisterAsync(request , cancellationToken);

            
            return result.IsSuccess ? Ok() : result.ToProblem();
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmailAsync([FromBody] ConfirmationEmailRequest request)
        {
            var result = await _authService.ConfirmationEmailAsync(request);

          
            return result.IsSuccess ? Ok() : result.ToProblem();
        }

        [HttpPost("resend-confirm-email")]
        public async Task<IActionResult> ResendConfirmEmailAsync([FromBody] ResendConfirmationEmailRequest request)
        {
            var result = await _authService.ResendConfirmationEmailAsync(request);

            
            return result.IsSuccess ? Ok() : result.ToProblem();
        }


    }
}
