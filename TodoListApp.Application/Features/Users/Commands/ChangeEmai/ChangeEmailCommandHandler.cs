using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Features.Users.Commands.ChangeEmail;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Users.Commands.ChangeEmail
{

    /// <summary>
    /// هندلر تغییر ایمیل کاربر.
    /// نکته: ذخیره تغییرات توسط UnitOfWorkBehavior انجام می‌شود.
    /// </summary>
    public sealed class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand, Unit>
    {
        private readonly IUserRepository _users;
        private readonly IUserDomainService _userDomainService;
        public ChangeEmailCommandHandler(IUserRepository users, IUserDomainService userDomainService)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
            _userDomainService = userDomainService ?? throw new ArgumentNullException(nameof(userDomainService));
        }
        public async Task<Unit> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
        {
            // 1) یافتن کاربر
            var user = await _users.GetByIdAsync(request.UserId, cancellationToken);
            if (user is null)
                throw new NotFoundException(nameof(User), request.UserId);

            // 2) اگر ایمیل جدید همان ایمیل فعلی است، نیازی به تغییر نیست
            if (string.Equals(user.Email, request.NewEmail, StringComparison.OrdinalIgnoreCase))
                return Unit.Value;

            // 3) بررسی یکتا بودن ایمیل جدید
            var exists = await _users.GetByEmailAsync(request.NewEmail, cancellationToken);
            if (exists is not null && exists.Id != user.Id)
                throw new DomainException("این ایمیل قبلاً برای حساب دیگری ثبت شده است.");

            // 4) اعمال تغییر
            _userDomainService.ChangeEmail(user, request.NewEmail);

            // اگر Repository شما نیاز به Update صریح دارد، این خط را فعال کنید.
            // _users.Update(user);

            // 5) UnitOfWorkBehavior در پایان Pipeline تغییرات را SaveChanges می‌کند.
            return Unit.Value;
        }
    }
}
