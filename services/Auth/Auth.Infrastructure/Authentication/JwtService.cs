using Auth.Domain.Entities;
using Auth.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Infrastructure.Authentication
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _settings;
        private readonly IConfiguration _configuration;
        public JwtService(IOptions<JwtSettings> options, IConfiguration configuration)
        {
            _settings = options.Value;
            _configuration = configuration;
        }
        public string GenerateAccessToken(User user,string service)
        {
            var secret = _configuration["Jwt:Secret"];
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("Secret", secret)
            };
            claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r.ToString())));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secret));
            //var key = new SymmetricSecurityKey(
            //    Encoding.UTF8.GetBytes(_settings.Secret));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                //audience: _settings.Audience,
                audience:service,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateAccessTokenRS256(User user, string service)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };
            claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r.ToString())));

            using var rsa = RSA.Create();
            rsa.ImportFromPem(_settings.RsaPrivateKey);

            var key = new RsaSecurityKey(rsa);

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.RsaSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: service,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpirationMinutes),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
