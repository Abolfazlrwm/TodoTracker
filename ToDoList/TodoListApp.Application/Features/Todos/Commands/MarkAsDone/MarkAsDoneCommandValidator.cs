using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoListApp.Application.Features.Todos.Commands.MarkAsDone
{
    public sealed class MarkAsDoneCommandValidator:AbstractValidator<MarkAsDoneCommand>
    {
        public MarkAsDoneCommandValidator() { 
       RuleFor(x=>x.TodoId).NotEmpty();
            RuleFor(x=>x.OwnerId).NotEmpty();


        }
    }
}
