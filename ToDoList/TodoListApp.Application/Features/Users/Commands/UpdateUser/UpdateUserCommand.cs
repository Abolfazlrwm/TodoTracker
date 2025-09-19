using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Users.Commands.UpdateUser
{
    public sealed record UpdateUserCommand(
         Guid UserId,
         string? NewEmail,  
         string? OldPassword,  // Required if NewPassword is provided
         string? NewPassword) : IRequest<Unit>;  
}

