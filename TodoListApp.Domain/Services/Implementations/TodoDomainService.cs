using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Enums;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Domain.Services.Implementations
{
    public class TodoDomainService : ITodoDomainService
    {
        public TodoItem Create(Guid id, string title, DateOnly dueDate, Guid ownerId, Guid categoryId)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new DomainException("Title is required.");

            if (dueDate < DateOnly.FromDateTime(DateTime.UtcNow))
                throw new DomainException("Due date cannot be in the past.");

            return new TodoItem(id, title.Trim(), dueDate, ownerId, categoryId);
        }

        public void MarkAsDone(TodoItem todo)
        {
            var statusProp = todo.GetType().GetProperty(nameof(TodoItem.Status))!;
            var currentStatus = statusProp.GetValue(todo);

           
            if (currentStatus?.ToString() == "Done")
                throw new DomainException("Task is already completed.");

            statusProp.SetValue(todo, Enum.Parse(currentStatus!.GetType(), "Done"));

            todo.GetType().GetProperty("ModifiedAt")!
                .SetValue(todo, DateTime.UtcNow);
        }

        public void UpdateTitle(TodoItem todo, string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new DomainException("Title cannot be empty.");

            todo.GetType().GetProperty(nameof(TodoItem.Title))!
                .SetValue(todo, newTitle.Trim());

            todo.GetType().GetProperty("ModifiedAt")!
                .SetValue(todo, DateTime.UtcNow);
        }

        public void UpdateDueDate(TodoItem todo, DateOnly newDueDate)
        {
            if (newDueDate < DateOnly.FromDateTime(DateTime.UtcNow))
                throw new DomainException("Due date cannot be in the past.");

            todo.GetType().GetProperty(nameof(TodoItem.DueDate))!
                .SetValue(todo, newDueDate);

            todo.GetType().GetProperty("ModifiedAt")!
                .SetValue(todo, DateTime.UtcNow);
        }

        public void UpdateDescription(TodoItem todo, string? description)
        {
            todo.GetType().GetProperty(nameof(TodoItem.Description))!
                .SetValue(todo, description?.Trim());

            todo.GetType().GetProperty("ModifiedAt")!
                .SetValue(todo, DateTime.UtcNow);
        }
    }
}
