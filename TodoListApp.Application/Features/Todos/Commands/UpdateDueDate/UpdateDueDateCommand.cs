using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateDueDate
{

    /// فرمان تغییر تاریخ موعد
    public sealed record UpdateDueDateCommand(Guid TodoId, Guid OwnerId, DateOnly NewDueDate) : IRequest<Unit>;

}
