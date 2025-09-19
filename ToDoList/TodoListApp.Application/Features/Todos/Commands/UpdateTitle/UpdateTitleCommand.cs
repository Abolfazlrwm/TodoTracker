using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Todos.Commands.UpdateTitle
{
    public sealed record UpdateTitleCommand(Guid TodoId, Guid OwnerId, string NewTitle) : IRequest<Unit>;
}
