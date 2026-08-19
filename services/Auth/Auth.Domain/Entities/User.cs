using Auth.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string Password { get; private set; } = null!;
        public UserStatus Status { get; private set; }
        public List<UserRole> Roles { get; private set; } = new();

        private User()
        {

        }

        public User(string name, string email, string password, IEnumerable<UserRole>? roles = null) {
            Id = Guid.NewGuid();
            Name= name;
            Email= email;
            Password= password;
            Status = UserStatus.Active;
            Roles = roles?.ToList() ?? new List<UserRole> { UserRole.Customer };
        }

    }
}
