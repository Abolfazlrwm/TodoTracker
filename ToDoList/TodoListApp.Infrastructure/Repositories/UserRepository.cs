using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Entities;
using TodoListApp.Infrastructure.Persistence;

namespace TodoListApp.Infrastructure.Repositories
{
    public  class UserRepository:IUserRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<UserRepository> _logger;
        public UserRepository(ApplicationDbContext db, ILogger<UserRepository> logger )
        {
            _db =db;
            _logger = logger;
            
        }

        public async Task AddAsync(User user, CancellationToken ct)
        {
            _logger.LogInformation("افزودن کاربر جدید با ایمیل {Email}", user.Email);
          
            await _db.Users.AddAsync(user, ct);
        }

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct)
          => await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email, ct);

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken ct)
          => await _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);



        public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct) =>
            await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == username, ct);


        public Task UpdateAsync(User user, CancellationToken ct)
        {
            _logger.LogInformation("به‌روزرسانی کاربر {UserId}", user.Id);
            _db.Users.Update(user);
            return Task.CompletedTask;
        }
    }
}
