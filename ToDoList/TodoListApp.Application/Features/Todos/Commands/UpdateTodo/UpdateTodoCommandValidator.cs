using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateTodo
{

    public sealed class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
    {
        public UpdateTodoCommandValidator()
        {
            RuleFor(x => x.TodoId).NotEmpty();
            RuleFor(x => x.OwnerId).NotEmpty();

            // Validate Title only if provided
            When(x => x.Title != null, () =>
            {
                RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            });

            // Validate DueDate only if provided
            When(x => x.DueDate.HasValue, () =>
            {
                RuleFor(x => x.DueDate.Value)
                    .Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow))
                    .WithMessage("Due date cannot be in the past.");
            });

            // Validate Status only if provided
            When(x => x.Status.HasValue, () =>
            {
                RuleFor(x => x.Status.Value)
                    .IsInEnum()
                    .WithMessage("Invalid status value.");
            });
        }
    }
}
