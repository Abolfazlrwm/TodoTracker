using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateTitle
{
    public sealed class UpdateTitleCommandHandler : IRequestHandler<UpdateTitleCommand, Unit>
    {
        private readonly ITodoRepository _todoRepo;
        private readonly ITodoDomainService _todoDomain;

        public UpdateTitleCommandHandler(ITodoRepository todoRepo, ITodoDomainService todoDomain)
        {
            _todoRepo = todoRepo;
            _todoDomain = todoDomain;
        }
        public async Task<Unit> Handle(UpdateTitleCommand request, CancellationToken ct)
        {
            var todo = await _todoRepo.GetByIdAsync(request.TodoId, ct)
                       ?? throw new NotFoundException("TodoItem", request.TodoId);

            if (todo.OwnerId != request.OwnerId)
                throw new UnauthorizedAccessException("You are not the owner of this todo.");

            _todoDomain.UpdateTitle(todo, request.NewTitle);
            await _todoRepo.UpdateAsync(todo, ct);

            return Unit.Value;
        }
    }
}