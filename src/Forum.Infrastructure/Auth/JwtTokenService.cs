using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Forum.Application.Interfaces;
using Forum.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth
{
    /// <summary>
    /// Service responsible for generating JWT tokens for authenticated users.
    /// Uses configured JwtOptions for issuer, audience, signing key, and expiration.
    /// </summary>
    public sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtService
    {
        
        private readonly JwtOptions _opt = options.Value;
        /// <summary>
        /// Creates a signed JWT token containing user identity and role claims.
        /// </summary>

        public Task<string> CreateAsync(Guid userId, string email, string userName, IList<string> roles)
        {
           
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userId.ToString()),

                new(JwtRegisteredClaimNames.Email, email),

                new(ClaimTypes.NameIdentifier, userId.ToString()),

                new(ClaimTypes.Name, userName)
            };

         
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Key));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _opt.Issuer,                                   
                audience: _opt.Audience,                               
                claims: claims,                                        
                notBefore: DateTime.UtcNow,                            
                expires: DateTime.UtcNow.AddMinutes(_opt.ExpiresInMinutes), 
                signingCredentials: creds);                            

            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
