using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Categories.Commands.RenameCategory
{
    /// تغییر نام دسته
    public sealed record RenameCategoryCommand(Guid CategoryId, Guid OwnerId, string NewName) : IRequest<Unit>;
}
