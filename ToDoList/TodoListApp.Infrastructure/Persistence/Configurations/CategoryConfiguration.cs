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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> b)
        {
           b.HasKey(x=>x.Id);
            b.Property(x=>x.Name).IsRequired().HasMaxLength(100);
            b.HasOne(x => x.Owner)
          .WithMany(u => u.Categories)
          .HasForeignKey(x => x.OwnerId)
          .OnDelete(DeleteBehavior.Cascade);
            // یکتایی نام دسته برای هر کاربر
            b.HasIndex(x => new { x.OwnerId, x.Name }).IsUnique();
        }
    }
}
