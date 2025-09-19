using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Categories.Requests
{
    ///<summary>تغییر نام دسته بندی</summary>

    public sealed class RenameCategoryRequest
    {
        [Required, MinLength(2)]
        public string NewName { get; init; } = default!;

    }
}
