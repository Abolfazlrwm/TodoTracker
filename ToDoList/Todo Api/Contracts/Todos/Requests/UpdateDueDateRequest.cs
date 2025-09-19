using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Todos.Requests
{
    /// <summary>
    /// بروزرسانی تاریخ موعد 
    /// </summary>
    public sealed class UpdateDueDateRequest
    {
        [Required]
        public DateOnly DueDate { get;init;}
    }
}
