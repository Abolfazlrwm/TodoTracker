using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Features.Users.Commands.RegisterUser
{
    public sealed record RegisterUserCommand(string Username, string Email, string Password) : IRequest<User>;
}
