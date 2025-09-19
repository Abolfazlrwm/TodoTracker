using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Todos.Commands.MarkAsDone
{
    /// <summary>
    /// علامت‌گذاری تسک به‌عنوان انجام‌شده
    /// </summary>
    /// <param name="TodoId"></param>
    /// <param name="OwnerId"></param>
    public sealed record MarkAsDoneCommand(Guid TodoId, Guid OwnerId) : IRequest<Unit>;

}
    