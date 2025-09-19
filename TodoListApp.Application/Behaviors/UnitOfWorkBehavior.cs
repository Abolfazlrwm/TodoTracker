using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Interfaces;

namespace TodoListApp.Application.Behaviors
{

    /// پس از اجرای موفق هر Command، SaveChangesAsync فراخوانی می‌شود
    public sealed class UnitOfWorkBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    {
        private readonly IApplicationDbContext _db;

        public UnitOfWorkBehavior(IApplicationDbContext db) => _db = db;

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var response = await next();

            if (typeof(TRequest).Name.EndsWith("Command", StringComparison.OrdinalIgnoreCase))
            {
                await _db.SaveChangesAsync(cancellationToken);
            }

            return response;
        }
    }
}