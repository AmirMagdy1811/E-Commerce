
using Microsoft.IdentityModel.Tokens;
using Microsoft.IdentityModel.Tokens.Experimental;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace E_Commerce.Authentication
{
    public class JwtProvider(IOptions<JwtOptions> options ) : IJwtProvider
    {
        private readonly JwtOptions _options = options.Value;

        public (string token, int expireIn ) GenerateTokenAsync(Users user, IEnumerable<string> roles, IEnumerable<string> permissions)
        {
            Claim[] claims = [
                new (JwtRegisteredClaimNames.Sub , user.Id),
                new (JwtRegisteredClaimNames.Email , user.Email!),
                
                new (JwtRegisteredClaimNames.Jti , Guid.CreateVersion7().ToString() ),
                new (nameof(roles) , JsonSerializer.Serialize(roles) , JsonClaimValueTypes.JsonArray),
                new (nameof(permissions) , JsonSerializer.Serialize(permissions) , JsonClaimValueTypes.JsonArray)
            ];

            var symetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key!));
            var signingCredintials = new SigningCredentials(symetricSecurityKey, SecurityAlgorithms.HmacSha256);

            

            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.ExpiryMinutes),
                signingCredentials: signingCredintials 


             );

            return (token: new JwtSecurityTokenHandler().WriteToken(token), expiresIn: _options.ExpiryMinutes! * 60);
        }

        public string? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var symetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key!));
            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    IssuerSigningKey = symetricSecurityKey,
                    ValidateIssuerSigningKey = true ,
                    ValidateIssuer=false,
                    ValidateAudience=false,
                    ClockSkew=TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                return jwtToken.Claims.First(x => x.Type == JwtRegisteredClaimNames.Sub).Value;

            }
            catch
            {
                return null;
            }

            
        }
    }
}
