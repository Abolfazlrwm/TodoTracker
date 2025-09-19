using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TodoListApp.Application.Common.Interfaces;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IApplicationDbContext _db;
        private readonly ILogger _logger;

        public CategoryRepository(IApplicationDbContext db, ILogger<CategoryRepository> logger)
        {
            _db = db;
            _logger = logger;
        }
        public async Task AddAsync(Category category, CancellationToken ct)
        {
            _logger.LogInformation("افزودن دسته جدید برای کاربر {UserId} با نام {Name}", category.OwnerId, category.Name);
            await _db.Categories.AddAsync(category, ct);
        }
        public Task UpdateAsync(Category category, CancellationToken ct)
        {
            _logger.LogInformation("به‌روزرسانی دسته {CategoryId}", category.Id);
            _db.Categories.Update(category);
            return Task.CompletedTask;
        }

        public async Task<Category?> GetByIdAsync(Guid id, CancellationToken ct) => await _db.Categories.FirstOrDefaultAsync
            (x => x.Id == id, ct);

        public Task DeleteAsync(Category category, CancellationToken ct)
        {
            _logger.LogInformation("حذف دسته {CategoryId}", category.Id);
            _db.Categories.Remove(category);
            return Task.CompletedTask;

        }

        public async Task<List<Category>> GetAllAsync(Guid ownerId, CancellationToken ct)
        {
            _logger.LogInformation("دریافت همه دسته‌های کاربر {UserId}", ownerId);

            return await _db.Categories
                .Where(c => c.OwnerId == ownerId)
                .OrderBy(c => c.Name) // مرتب‌سازی الفبایی)
                .ToListAsync(ct);
        }
    }
}
