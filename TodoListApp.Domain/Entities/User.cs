using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Common;

namespace TodoListApp.Domain.Entities
{
    public class User : AuditableEntity
    {
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string HashedPassword { get; private set; }


        // Navigation Properties
        public ICollection<TodoItem> TodoItems { get; private set; } = new List<TodoItem>();
        public ICollection<Category> Categories { get; private set; } = new List<Category>();



        public User(Guid id, string username, string email, string hashedPassword) : base(id)
        {
            Username = username;
            Email = email;
            HashedPassword = hashedPassword;
        }

       
        private User() { }

    }
}
 //public static User Create(string username, string email, string hashedPassword)
        //{
        //    if (string.IsNullOrWhiteSpace(username))
        //        throw new ArgumentException("Username is required.", nameof(username));
        //    if (string.IsNullOrWhiteSpace(email))
        //        throw new ArgumentException("Email is required.", nameof(email));
        //    // ... more validation

        //    return new User(Guid.NewGuid(), username, email, hashedPassword);
        //}



        ///// <summary>
        ///// Updates the user's password after validating the new hashed password.
        ///// </summary>
        ///// <param name="newHashedPassword">The new password, already hashed.</param>
        //public void ChangePassword(string newHashedPassword)
        //{
        //    if (string.IsNullOrWhiteSpace(newHashedPassword))
        //        throw new ArgumentException("New password cannot be empty.", nameof(newHashedPassword));

        //    // قانون کسب‌وکار: پسورد جدید نباید با پسورد فعلی یکی باشد
        //    if (HashedPassword == newHashedPassword)
        //        throw new InvalidOperationException("New password cannot be the same as the old password.");

        //    HashedPassword = newHashedPassword;
        //    ModifiedAt = DateTime.UtcNow;
        //}

        ///// <summary>
        ///// Updates the user's email after validating the new email format.
        ///// </summary>
        ///// <param name="newEmail">The new email address.</param>
        //public void UpdateEmail(string newEmail)
        //{
        //    if (string.IsNullOrWhiteSpace(newEmail) || !newEmail.Contains('@') || !newEmail.Contains('.'))
        //        throw new ArgumentException("Invalid email format.", nameof(newEmail));

        //    Email = newEmail;
        //    ModifiedAt = DateTime.UtcNow;

        //}

        ///// <summary>
        ///// Changes the user's username. Note:)
        ///// </summary>
        ///// <param name="newUsername">The new username.</param>

        //public void ChangeUsername(string newUsername)
        //{
        //    if (string.IsNullOrWhiteSpace(newUsername))
        //        throw new ArgumentException("Username cannot be empty.", nameof(newUsername));

        //    // قانون کسب‌وکار: نام کاربری جدید نباید با قبلی یکی باشد
        //    if (Username.Equals(newUsername, StringComparison.OrdinalIgnoreCase))
        //        return; // اگر یکسان بود، کاری انجام نده

        //    Username = newUsername;
        //    ModifiedAt = DateTime.UtcNow;
        //}

        // سازنده خالی برای EF Core