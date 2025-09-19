using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TodoListApp.Application.Features.Users.Commands.ChangeEmail
{
    /// <summary>
    /// اعتبارسنجی ورودی‌های تغییر ایمیل.
    /// </summary>
    public sealed class ChangeEmailCommandValidator : AbstractValidator<ChangeEmailCommand>
    {
        public ChangeEmailCommandValidator()
        {
            // UserId باید مقداردهی شده باشد
            RuleFor(x => x.UserId)
                .NotEmpty();

            // ایمیل جدید باید معتبر و با طول منطقی باشد
            RuleFor(x => x.NewEmail)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);
        }
    }
}
