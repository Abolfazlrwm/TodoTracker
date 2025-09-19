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
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<TodoRepository> _logger;


        public TodoRepository(ApplicationDbContext db, ILogger<TodoRepository> logger)
        {
            _db = db;
            _logger = logger;

        }


        public async Task AddAsync(TodoItem item, CancellationToken ct)
        {
            _logger.LogInformation("افزودن تسک جدید برای کاربر {UserId} با عنوان {Title}", item.OwnerId, item.Title);
            await _db.TodoItems.AddAsync(item, ct);
        }

        public Task UpdateAsync(TodoItem item, CancellationToken ct)
        {
            _logger.LogInformation("به‌روزرسانی تسک {TodoId}", item.Id);
            _db.TodoItems.Update(item);
            return Task.CompletedTask;
        }

        public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct)
       => await _db.TodoItems.FirstOrDefaultAsync(x => x.Id == id, ct);

        public async Task<List<TodoItem>> GetByUserAsync(Guid ownerId, CancellationToken ct)
        => await _db.TodoItems
            .AsNoTracking()
            .Where(x => x.OwnerId == ownerId)
            .OrderBy(x => x.DueDate)
            .ToListAsync(ct);

        public Task DeleteAsync(TodoItem item, CancellationToken ct)
        {
            _logger.LogInformation("حذف تسک {TodoId}", item.Id);
            _db.TodoItems.Remove(item);
            return Task.CompletedTask;
        }
    }
}
