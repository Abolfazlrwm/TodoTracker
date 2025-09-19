using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Services.Interfaces
{
    public interface IUserDomainService
    {
        User Create(Guid id, string username, string email, string hashedPassword);
        void ChangePassword(User user, string newHashedPassword);
        void ChangeEmail(User user, string newEmail);
    }
}
