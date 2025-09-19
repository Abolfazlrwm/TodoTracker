using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Domain.Services.Implementations
{

    public class UserDomainService : IUserDomainService
    {
        public User Create(Guid id, string username, string email, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new DomainException("Username cannot be empty.");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Email cannot be empty.");

            if (string.IsNullOrWhiteSpace(hashedPassword))
                throw new DomainException("Password is required.");

            return new User(id, username.Trim(), email.Trim(), hashedPassword);
        }

        public void ChangePassword(User user, string newHashedPassword)
        {
            if (string.IsNullOrWhiteSpace(newHashedPassword))
                throw new DomainException("New password cannot be empty.");

            if (user.HashedPassword == newHashedPassword)
                throw new DomainException("New password cannot be the same as the old password.");

            user.GetType().GetProperty(nameof(User.HashedPassword))!
                .SetValue(user, newHashedPassword);

            user.GetType().GetProperty("ModifiedAt")!
                .SetValue(user, DateTime.UtcNow);
        }

        public void ChangeEmail(User user, string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail))
                throw new DomainException("Email cannot be empty.");

            if (user.Email == newEmail)
                throw new DomainException("New email cannot be the same as the old one.");

            user.GetType().GetProperty(nameof(User.Email))!
                .SetValue(user, newEmail.Trim());

            user.GetType().GetProperty("ModifiedAt")!
                .SetValue(user, DateTime.UtcNow);
        }
    }
}
