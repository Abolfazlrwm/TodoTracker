using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoListApp.Application.Features.Categories.Commands.RenameCategory
{
    public sealed class RenameCategoryCommandValidator: AbstractValidator<RenameCategoryCommand>
    {
        public RenameCategoryCommandValidator()
        {
            RuleFor(x => x.CategoryId).NotEmpty();
            RuleFor(x => x.OwnerId).NotEmpty();
            RuleFor(x => x.NewName).NotEmpty().MaximumLength(100);
        }
    }
}
