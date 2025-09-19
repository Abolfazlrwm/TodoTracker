using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace TodoListApp.Application.Features.Users.Commands.ChangeEmail
{

    /// <summary>
    /// دستور تغییر ایمیل کاربر.
    /// </summary>
    /// <param name="UserId">شناسه کاربر</param>
    /// <param name="NewEmail">ایمیل جدید</param>
    public sealed record ChangeEmailCommand(Guid UserId, string NewEmail) : IRequest<Unit>;
}
