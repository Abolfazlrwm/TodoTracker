using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Common.Interfaces.Security;
using TodoListApp.Application.Features.Users.ChangePassword;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Users.Commands.ChangePassword
{

    /// Handler تغییر رمز عبور
    public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Unit>
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _hasher;
        private readonly IUserDomainService _domain;

        public ChangePasswordCommandHandler(IUserRepository userRepo, IPasswordHasher hasher, IUserDomainService domain)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _domain = domain;
        }

        public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct)
                       ?? throw new NotFoundException("User", request.UserId);

            // صحت رمز فعلی
            if (!_hasher.Verify(user.HashedPassword, request.CurrentPassword))
                throw new UnauthorizedAccessException("Current password is incorrect.");

            var newHash = _hasher.Hash(request.NewPassword);
            _domain.ChangePassword(user, newHash);

            await _userRepo.UpdateAsync(user, ct);
            return Unit.Value;
        }
    }
}
