using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Infrastructure.Authentication
{
    public class JwtSettings
    {
        public string Secret { get; set; } = string.Empty;

        public string RsaPrivateKey { get; set; } = string.Empty;

        public string RsaPublicKey { get; set; } = string.Empty;

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int AccessTokenExpirationMinutes { get; set; }

        public int RefreshTokenExpirationDays { get; set; }
    }
}
