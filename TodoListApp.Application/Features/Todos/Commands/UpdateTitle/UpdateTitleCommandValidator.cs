using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateTitle
{
    public sealed class UpdateTitleCommandValidator : AbstractValidator<UpdateTitleCommand>
    {
        public UpdateTitleCommandValidator()
        {
            RuleFor(x => x.TodoId).NotEmpty();
            RuleFor(x => x.OwnerId).NotEmpty();
            RuleFor(x => x.NewTitle).NotEmpty().MaximumLength(200);
        }
    }
}
