using AuditLogging.Data;
using AuditLogging.Dto;
using AuditLogging.Entity;
using AuditLogging.Interface;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace AuditLogging.Services
{
    public class TokenServices(AppDbContext context, IConfiguration configuration) : ITokenServices
    {
        public string CreateToken(User user)
        {
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.UserName!),
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Role!)
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
            var TokenDescriptor = new JwtSecurityToken(
                  issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                  audience: configuration.GetValue<string>("AppSettings:Audience"),
                  claims: claim,
                  expires: DateTime.UtcNow.AddDays(7),
                  signingCredentials: creds
                );
            return new JwtSecurityTokenHandler().WriteToken(TokenDescriptor);
        }
        public string GenerateRefreshToken()
        {
            var RandomNumbers = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(RandomNumbers);
            return Convert.ToBase64String(RandomNumbers);
        }
        public async Task<string> GenerateAndSaveRefreshToken(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshtokenExpiry = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;
        }
        public async Task<TokenResponseDto> CreateTokenHandler(User user)
        {
            return new TokenResponseDto
            {
                AccessToken = CreateToken(user),
                RefReshToken = await GenerateAndSaveRefreshToken(user)
            };
        }
    }
}
