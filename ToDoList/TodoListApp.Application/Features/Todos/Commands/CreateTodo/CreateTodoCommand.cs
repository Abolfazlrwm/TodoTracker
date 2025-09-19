using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Domain.Entities;
namespace TodoListApp.Application.Features.Todos.Commands.CreateTodo
{
    public sealed record CreateTodoCommand(
    Guid OwnerId,
    Guid CategoryId,
    string Title,
    DateOnly DueDate,
    string? Description = null
) : IRequest<TodoItem>;

}
