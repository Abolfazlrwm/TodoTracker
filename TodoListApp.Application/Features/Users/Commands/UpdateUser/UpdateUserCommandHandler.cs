using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Application.Common.Interfaces.Security;
using TodoListApp.Domain.Exceptions;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Users.Commands.UpdateUser
{

    public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Unit>
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _hasher;
        private readonly IUserDomainService _domain;

        public UpdateUserCommandHandler(IUserRepository userRepo, IPasswordHasher hasher, IUserDomainService domain)
        {
            _userRepo = userRepo;
            _hasher = hasher;
            _domain = domain;
        }

        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdAsync(request.UserId, ct)
                       ?? throw new NotFoundException("User", request.UserId);

            // Apply updates only for provided fields (partial update)
            if (!string.IsNullOrWhiteSpace(request.NewEmail))
            {
                _domain.ChangeEmail(user, request.NewEmail);
            }

            if (!string.IsNullOrWhiteSpace(request.NewPassword))
            {
                if (string.IsNullOrWhiteSpace(request.OldPassword))  // تغییر به IsNullOrWhiteSpace برای consistency
                    throw new UnauthorizedAccessException("Old password is required to change password.");

                // Verify current password
                if (!_hasher.Verify(user.HashedPassword, request.OldPassword))
                    throw new UnauthorizedAccessException("Current password is incorrect.");

                var newHash = _hasher.Hash(request.NewPassword);
                _domain.ChangePassword(user, newHash);
            }

            await _userRepo.UpdateAsync(user, ct);
            return Unit.Value;
        }
    }
}
