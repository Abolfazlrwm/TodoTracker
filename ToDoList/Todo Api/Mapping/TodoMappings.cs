using Todo_Api.Contracts.Todos.Responses;
using TodoListApp.Domain.Entities;

namespace Todo_Api.Mapping
{/// <summary>مپ دامنه به مدل پاسخ Todo</summary>
    public static class TodoMappings
    {
        public static TodoResponse ToTodoResponse(this TodoItem t) =>
            new(
               t.Id,
               t.Title,
               t.Description,
               t.Status.ToString(),
               t.DueDate,
               t.CategoryId,
               t.OwnerId

                );

    }

}
