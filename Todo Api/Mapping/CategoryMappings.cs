using Todo_Api.Contracts.Categories.Responses;
using TodoListApp.Domain.Entities;

namespace Todo_Api.Mapping
{
    /// <summary>مپ دامنه به مدل پاسخ Category</summary>
    public static class CategoryMappings
    {
        public static CategoryResponse ToCategoryResponse(this Category c) =>
            new(c.Id, c.Name, c.OwnerId);
    }
}   