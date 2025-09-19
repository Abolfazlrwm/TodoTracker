namespace Todo_Api.Contracts.Todos.Responses
{
    /// <summary>نمای خروجی تسک</summary>

    public sealed record TodoResponse(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    DateOnly DueDate,
    Guid CategoryId,
    Guid OwnerId

        );

}
