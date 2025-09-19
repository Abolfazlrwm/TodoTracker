using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Category> Categories { get; }   // ← این خط ضروریه
        DbSet<TodoItem> TodoItems { get; }
        DbSet<User> Users { get; }
    
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
