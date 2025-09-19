using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Features.Todos.Queries.GetTodosByUser
{
    public sealed record GetTodosByUserQuery(Guid OwnerId) : IRequest<List<TodoItem>>;

}
                     