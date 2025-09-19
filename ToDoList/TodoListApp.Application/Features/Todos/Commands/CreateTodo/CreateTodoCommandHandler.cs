using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces;
using TodoListApp.Application.Common.Interfaces.Repositories;

using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Implementations;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Todos.Commands.CreateTodo
{
    public sealed class CreateTodoCommandHandler : IRequestHandler<CreateTodoCommand, TodoItem>
    {
        private readonly ITodoRepository _todoRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IUserRepository _userRepo;
        private readonly ITodoDomainService _todoDomain;

        public CreateTodoCommandHandler(
            ITodoRepository todoRepo,
            ICategoryRepository categoryRepo,
            IUserRepository userRepo,
            ITodoDomainService todoDomain)
        {
            _todoRepo = todoRepo;
            _categoryRepo = categoryRepo;
            _userRepo = userRepo;
            _todoDomain = todoDomain;
        }

        public async Task<TodoItem> Handle(CreateTodoCommand request, CancellationToken ct)
        {
            // 1) بررسی وجود کاربر و دسته
            var user = await _userRepo.GetByIdAsync(request.OwnerId, ct)
                       ?? throw new NotFoundException("User", request.OwnerId);

            var category = await _categoryRepo.GetByIdAsync(request.CategoryId, ct)
                          ?? throw new NotFoundException("Category", request.CategoryId);

            // 2) مالکیت دسته
            if (category.OwnerId != user.Id)
                throw new DomainException("Category does not belong to the user.");

            // 3) ایجاد با قوانین دامین
            var todo = _todoDomain.Create(
                id: Guid.NewGuid(),
                title: request.Title,
                dueDate: request.DueDate,
                ownerId: request.OwnerId,
                categoryId: request.CategoryId);

            if (!string.IsNullOrWhiteSpace(request.Description))
                _todoDomain.UpdateDescription(todo, request.Description);

            // 4) ذخیره
            await _todoRepo.AddAsync(todo, ct);

            // SaveChanges در UnitOfWorkBehavior صدا زده می‌شود
            return todo;
        }
    }
}
