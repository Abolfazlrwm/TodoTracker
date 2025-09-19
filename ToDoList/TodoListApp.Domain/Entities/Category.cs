using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Common;

namespace TodoListApp.Domain.Entities
{
    public class Category: AuditableEntity
    {
        public string Name { get; private set; }
        public Guid OwnerId { get; private set; }
        // Navigation Properties
        public User Owner { get; private set; }
        public ICollection<TodoItem> TodoItems { get; private set; } = new List<TodoItem>();
        public Category(Guid id, string name, Guid ownerId) : base(id)
        {
            Name = name;
            OwnerId = ownerId;
        }

      

        private Category() { }
    }
}
  //public static Category Create(string name, Guid ownerId)
        //{
        //    if (string.IsNullOrWhiteSpace(name))
        //        throw new ArgumentException("Category name is required.", nameof(name));

        //    return new Category(Guid.NewGuid(), name, ownerId);
        //}

        //public void UpdateName(string newName)
        //{
        //    if (string.IsNullOrWhiteSpace(newName))
        //        throw new ArgumentException("Category name is required.", nameof(newName));

        //    Name = newName;
        //}