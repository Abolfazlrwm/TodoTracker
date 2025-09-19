using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Todos.Requests
{
    /// <summary>
    /// ایجاد تسک جدید 
    /// </summary>
    public sealed class  CreateTodoRequest
    {
        [Required,MinLength(2)]
        public string Titel { get; init; } = default!;

        public string? Description { get; init; }

        [Required]
        public DateOnly DueDate { get; init; }

        [Required]
        public Guid CategoryId { get; init; }
    }
}
