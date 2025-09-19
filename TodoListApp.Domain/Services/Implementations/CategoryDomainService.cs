using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Domain.Services.Implementations
{
    public class CategoryDomainService : ICategoryDomainService
    {
        public Category Create(Guid id, string name, Guid ownerId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Category name is required.");

            if (name.Length > 100)
                throw new DomainException("Category name cannot exceed 100 characters.");

            return new Category(id, name.Trim(), ownerId);
        }

        public void Rename(Category category, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new DomainException("Category name cannot be empty.");

            if (newName.Length > 100)
                throw new DomainException("Category name cannot exceed 100 characters.");

            if (category.Name == newName)
                throw new DomainException("New name cannot be the same as the old name.");

            category.GetType().GetProperty(nameof(Category.Name))!
                .SetValue(category, newName.Trim());

            category.GetType().GetProperty("ModifiedAt")!
                .SetValue(category, DateTime.UtcNow);
        }

    }
}
