using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace TodoListApp.Application.Behaviors
{
    //MediatR->IPipelineBehavior
    public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
            => _validators = validators;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();
            // این کانتکست شامل داده‌های لازم برای والیدیتورها است
            var context = new ValidationContext<TRequest>(request);
            // اجرای تمام والیدیتورها به‌صورت ناهمگام و جمع‌آوری نتایج آنها
            // Task.WhenAll تمام تسک‌های والیدیت را هم‌زمان اجرا می‌کند و زمانی به اتمام می‌رسد
            var results = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            // استخراج خطاها از نتایج والیدیتورها و حذف مقادیر null
            var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

            if (failures.Count != 0)
                throw new ValidationException(failures);

            return await next();
        }
    }
}