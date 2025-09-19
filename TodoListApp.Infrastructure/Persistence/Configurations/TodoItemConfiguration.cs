using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Infrastructure.Persistence.Configurations
{
    public class TodoItemConfiguration : IEntityTypeConfiguration<TodoItem>
    {
        public void Configure(EntityTypeBuilder<TodoItem> b)
        {
            b.HasKey(x => x.Id);

            b.Property(x => x.Title).IsRequired().HasMaxLength(200);
            b.Property(x => x.Description).HasMaxLength(1000);

            b.Property(x => x.Status).HasConversion<int>().IsRequired();

            // DateOnly در SQL Server
            b.Property(x => x.DueDate);

            b.HasOne<User>()
             .WithMany(u => u.TodoItems)
             .HasForeignKey(x => x.OwnerId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne<Category>()
             .WithMany(c => c.TodoItems)
             .HasForeignKey(x => x.CategoryId)
             .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => new { x.OwnerId, x.CategoryId });
            b.HasIndex(x => x.Status);
        }
    }
}
