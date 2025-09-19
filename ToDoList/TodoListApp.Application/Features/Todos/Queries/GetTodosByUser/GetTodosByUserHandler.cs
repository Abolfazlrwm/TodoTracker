using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Features.Todos.Queries.GetTodosByUser
{
    /// Handler دریافت تسک‌های کاربر
    public sealed class GetTodosByUserHandler : IRequestHandler<GetTodosByUserQuery, List<TodoItem>>
    {
        private readonly ITodoRepository _repo;
        public GetTodosByUserHandler(ITodoRepository repo) => _repo = repo;

        public async Task<List<TodoItem>> Handle(GetTodosByUserQuery request, CancellationToken ct)
        {
            var items = await _repo.GetByUserAsync(request.OwnerId, ct);
            return items;
        }
    }
}
