using Auth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Domain.Interfaces
{
    public interface IJwtService
    {
        string GenerateAccessToken(User user, string service);

        string GenerateAccessTokenRS256(User user, string service);
    }
}
