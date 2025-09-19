using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Features.Categories.Commands.CreateCategory
{

    /// ایجاد دسته جدید (خروجی: Entity)
    public sealed record CreateCategoryCommand(Guid OwnerId, string Name) : IRequest<Category>;

}
