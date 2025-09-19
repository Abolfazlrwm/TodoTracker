using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Enums;

namespace TodoListApp.Application.Common.Interfaces.Repositories
{
    public interface ITodoRepository
    {
        Task AddAsync(TodoItem item, CancellationToken ct);
        Task UpdateAsync(TodoItem item, CancellationToken ct);
        Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<TodoItem>> GetByUserAsync(Guid ownerId, CancellationToken ct);
        public Task DeleteAsync(TodoItem item, CancellationToken ct);
    }
}
