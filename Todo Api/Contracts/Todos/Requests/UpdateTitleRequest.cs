using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Todos.Requests
{
    /// <summary>بروزرسانی عنوان</summary>
    public sealed class UpdateTitleRequest
    {
        [Required, MinLength(2)]
        public string Titel { get; init; } = default!;
    }
}
