using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Common.Interfaces.Repositories
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category, CancellationToken ct);
        Task UpdateAsync(Category category, CancellationToken ct);
        Task<Category?> GetByIdAsync(Guid id, CancellationToken ct);
        Task<List<Category>> GetAllAsync(Guid ownerId, CancellationToken ct);
        Task DeleteAsync(Category category, CancellationToken ct);
    }
}
