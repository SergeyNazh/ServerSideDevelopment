using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace WebApp.Options
{
    public sealed class JwtOptions
    {
        public string Issuer { get; init; } = default!;
        public string Audience { get; init; } = default!;
        public string Key { get; init; } = default!;
        public string Algorithm { get; init; } = default!;

        public SecurityKey SecurityKey => new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));
    }
}
