using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Categories.Requests
{/// <summary>ایجاد دسته‌بندی</summary>
    public sealed class CreateCategoryRequest
    {
        [Required, MinLength(2)]
        public string Name { get; init; } = default!;
    
}
}
