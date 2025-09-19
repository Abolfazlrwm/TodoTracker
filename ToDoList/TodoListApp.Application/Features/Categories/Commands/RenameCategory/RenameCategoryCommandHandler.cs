using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Categories.Commands.RenameCategory
{
    public sealed class RenameCategoryCommandHandler : IRequestHandler<RenameCategoryCommand, Unit>
    {
        private readonly ICategoryRepository _catRepo;
        private readonly ICategoryDomainService _domain;

        public RenameCategoryCommandHandler(ICategoryRepository catRepo, ICategoryDomainService domain)
        {
            _catRepo = catRepo;
            _domain = domain;
        }

        public async Task<Unit> Handle(RenameCategoryCommand request, CancellationToken ct)
        {
            var category = await _catRepo.GetByIdAsync(request.CategoryId, ct)
                           ?? throw new NotFoundException("Category", request.CategoryId);

            if (category.OwnerId != request.OwnerId)
                throw new UnauthorizedAccessException("You are not the owner of this category.");

            _domain.Rename(category, request.NewName);
            await _catRepo.UpdateAsync(category, ct);

            return Unit.Value;
        }
    }
}
