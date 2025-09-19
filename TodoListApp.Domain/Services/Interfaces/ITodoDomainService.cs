using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Domain.Services.Interfaces
{
    public interface ITodoDomainService
    {
        TodoItem Create(Guid id, string title, DateOnly dueDate, Guid ownerId, Guid categoryId);
        void MarkAsDone(TodoItem todo);
        void UpdateTitle(TodoItem todo, string newTitle);
        void UpdateDueDate(TodoItem todo, DateOnly newDueDate);
        void UpdateDescription(TodoItem todo, string? description);
    }
}
