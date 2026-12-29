using E_Commerce.Abstractions.Consts;
using E_Commerce.Authentication;
using E_Commerce.Contracts.Authentication;
using E_Commerce.Errors;
using E_Commerce.Templates;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Cryptography;
using System.Text;

namespace E_Commerce.Services
{
    public class AuthService(UserManager<Users> userManager,
        IJwtProvider jwtProvider,
        ILogger<AuthService> logger , 
        IEmailService emailService ,
        ApplicationDbContext context
        ) : IAuthService
    {
        private readonly UserManager<Users> _userManager = userManager;
        private readonly IJwtProvider _jwtProvider = jwtProvider;
        private readonly ILogger<AuthService> _logger = logger;
        private readonly IEmailService _emailService = emailService;
        private readonly ApplicationDbContext _context = context;
        private readonly int _refreshTokenExpiryDay = 14;

        public async Task<Result<AuthResponse>> GetTokenAsync(string email, string password, CancellationToken cancellation = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return Result.Failure<AuthResponse>(UserError.UserNotFound);

            var IsInvalid = await _userManager.CheckPasswordAsync(user, password);
            if (!IsInvalid)
                return Result.Failure<AuthResponse>(UserError.InvalidCredintial);

            if (!user.EmailConfirmed)
                return Result.Failure<AuthResponse>(UserError.EmailNotConfirmed);

            //ممكن استخدم ال signIn Manager بدل اخر اتنين اتشك زى فى ال SurveyBasket
            var (roles, permissions) = await GetUserRolesAndPermissions(user , cancellation);
            var (token, expireIn) = _jwtProvider.GenerateTokenAsync(user , roles , permissions);
            var refreshToken = GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDay);

            user.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                ExpiresOn = refreshTokenExpiration
            });

            await _userManager.UpdateAsync(user);

            var response = new AuthResponse(user.Id, user.Email, token, expireIn, refreshToken, refreshTokenExpiration);
            return Result.Success(response);
        }


        public async Task<AuthResponse?> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellation = default)
        {
            var userId = _jwtProvider.ValidateToken(token);
            if (userId is null)
                return null;
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return null;
            var userRefreshToken = user.RefreshTokens.SingleOrDefault(x => x.Token == refreshToken && x.IsActive);
            if (userRefreshToken is null)
                return null;

            userRefreshToken.RevokedOn = DateTime.UtcNow;

            var (roles , permissions) = await GetUserRolesAndPermissions(user, cancellation);
            var (newToken, expireIn) = _jwtProvider.GenerateTokenAsync(user, roles, permissions);
            var newRefreshToken = GenerateRefreshToken();
            var refreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDay);

            user.RefreshTokens.Add(new RefreshToken
            {
                Token = newRefreshToken,
                ExpiresOn = refreshTokenExpiration
            });

            await _userManager.UpdateAsync(user);


            return new AuthResponse(user.Id, user.Email, newToken, expireIn, newRefreshToken, refreshTokenExpiration);

        }

        public async Task<bool> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellation = default)
        {

            var userId = _jwtProvider.ValidateToken(token);
            if (userId is null)
                return false;
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return false;
            var userRefreshToken = user.RefreshTokens.SingleOrDefault(x => x.Token == refreshToken && x.IsActive);
            if (userRefreshToken is null)
                return false;

            userRefreshToken.RevokedOn = DateTime.UtcNow;

            await _userManager.UpdateAsync(user);

            return true;

        }

        public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellation = default)
        {
            var emailIsExisted = await _userManager.Users.AnyAsync(x => x.Email == request.Email);
            if (emailIsExisted)
                Result.Failure(UserError.DuplicatedEmail);
            var user = request.Adapt<Users>();

            var result = await _userManager.CreateAsync(user, request.Password);

            if (result.Succeeded)
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                _logger.LogInformation("Confirmation Code {Code} ", code);

                SendEmailAsync(user.Email!, user.UserName!, code);

                return Result.Success();
            }

            var error = result.Errors.First();

            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        public async Task<Result> ConfirmationEmailAsync(ConfirmationEmailRequest request)
        {
            if (await _userManager.FindByIdAsync(request.UserId) is not { } user)
                return Result.Failure(UserError.InvalidCode);

            if (user.EmailConfirmed)
                return Result.Failure(UserError.DuplicatedConfirmation);

            var code = request.Code;
            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return Result.Failure(UserError.InvalidCode);
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, DefaultRoles.Member);
                return Result.Success();
            }

               
            var error = result.Errors.First();

            return Result.Failure(new Error(error.Code, error.Description, StatusCodes.Status400BadRequest));
        }

        public async Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request)
        {
            if (await _userManager.FindByEmailAsync(request.Email) is not { } user)
                return Result.Success();

            if (user.EmailConfirmed)
                return Result.Failure(UserError.DuplicatedConfirmation);

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            _logger.LogInformation("Confirmation Code {Code} ", code);

            SendEmailAsync(user.Email!, user.UserName!, code );

            return Result.Success();

        }


        public static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        private async Task<( IEnumerable<string> roles, IEnumerable<string> permissions)> GetUserRolesAndPermissions(Users user ,CancellationToken cancellationToken)
        {
            var userRole = await _userManager.GetRolesAsync(user);

            var userPermissions = await (from r in _context.Roles
                                         join p in _context.RoleClaims
                                         on r.Id equals p.RoleId
                                         where userRole.Contains(r.Name!)
                                         select p.ClaimValue!)
                                         .Distinct()
                                         .ToListAsync(cancellationToken);

            return (userRole, userPermissions);
        }

        private async void SendEmailAsync(string email ,string userName , string confirmationCode  )
        {

            var subject = ConfirmationEmailTemplate.Subject();

            var body = ConfirmationEmailTemplate.GetBody(userName , confirmationCode);

            await _emailService.SendEmailAsync(email , subject, body );
        }
    }
}
