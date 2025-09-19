using MediatR;
using TodoListApp.Application.Common.Interfaces.Repositories;
using TodoListApp.Domain.Entities;

namespace TodoListApp.Application.Features.Categories.Queries.GetCategories
{
    public sealed record GetCategoriesQuery(Guid OwnerId) : IRequest<List<Category>>;

    public sealed class GetCategoriesQueryHandler
        : IRequestHandler<GetCategoriesQuery, List<Category>>
    {
        private readonly ICategoryRepository _repository;

        public GetCategoriesQueryHandler(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Category>> Handle(GetCategoriesQuery request, CancellationToken ct)
        {
            return await _repository.GetAllAsync(request.OwnerId, ct);
        }
    }
}
