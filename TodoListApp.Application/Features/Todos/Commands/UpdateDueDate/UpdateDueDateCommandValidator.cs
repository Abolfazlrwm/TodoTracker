using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using TodoListApp.Application.Features.Todos.Commands.UpdateTitle;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateDueDate
{

    public sealed class UpdateDueDateCommandValidator : AbstractValidator<UpdateDueDateCommand>
    {
        public UpdateDueDateCommandValidator()
        {
            RuleFor(x => x.TodoId).NotEmpty();
            RuleFor(x => x.OwnerId).NotEmpty();
            RuleFor(x => x.NewDueDate)
                .Must(d => d >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Due date cannot be in the past.");
        }
    }
}