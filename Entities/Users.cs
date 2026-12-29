using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Entities
{
    public sealed class Users : IdentityUser
    {
        public List<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<Cartitems> CartItem { get; set; } = [];
        public ICollection<Orders> Orders { get; set; } = [];
    }

    [Owned]
    public class RefreshToken
    {
        public string Token { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresOn { get; set; }
        public DateTime ? RevokedOn { get; set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;
        public bool IsActive => RevokedOn is null && !IsExpired;
    }
}
