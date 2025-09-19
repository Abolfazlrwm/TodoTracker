using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using TodoListApp.Application.Common.Exceptions;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Entities;
using TodoListApp.Domain.Services.Interfaces;

namespace TodoListApp.Application.Features.Categories.Commands.CreateCategory
{
    public sealed class CreateCategoryCommandHandler: IRequestHandler<CreateCategoryCommand, Category>
    {
        private readonly ICategoryRepository _catRepo;
        private readonly IUserRepository _userRepo;
        private readonly ICategoryDomainService _domain;
        public CreateCategoryCommandHandler(ICategoryRepository catRepo, IUserRepository userRepo, ICategoryDomainService domain)
        {
            _catRepo = catRepo;
            _userRepo = userRepo;
            _domain = domain;
        }

        public async Task<Category> Handle(CreateCategoryCommand request, CancellationToken ct)
        {
            // بررسی مالک
            var user = await _userRepo.GetByIdAsync(request.OwnerId, ct)
                       ?? throw new NotFoundException("User", request.OwnerId);

            // ایجاد با قوانین دامین
            var category = _domain.Create(Guid.NewGuid(), request.Name, user.Id);

            // ذخیره
            await _catRepo.AddAsync(category, ct);
            return category;
        }

    }
   
}
