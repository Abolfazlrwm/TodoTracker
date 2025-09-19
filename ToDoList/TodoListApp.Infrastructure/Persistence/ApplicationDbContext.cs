using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApp.Application.Common.Interfaces;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Category> Categories => Set<Category>();

        public DbSet<TodoItem> TodoItems => Set<TodoItem>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var utcNow = DateTime.UtcNow;
            foreach (var entry in ChangeTracker.Entries())
            {
                var created = entry.Entity.GetType().GetProperty("CreatedAt");
                var modified = entry.Entity.GetType().GetProperty("ModifiedAt");

                if (entry.State == EntityState.Added)
                {
                    created?.SetValue(entry.Entity, utcNow);
                    modified?.SetValue(entry.Entity, utcNow);
                }
                else if (entry.State == EntityState.Modified)
                {
                    modified?.SetValue(entry.Entity, utcNow);
                }
            }
            return await base.SaveChangesAsync(cancellationToken);


        }
    }

}