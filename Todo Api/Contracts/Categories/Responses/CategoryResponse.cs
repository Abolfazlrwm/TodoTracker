namespace Todo_Api.Contracts.Categories.Responses
{
    /// <summary>نمای دسته‌بندی</summary>
    public sealed record CategoryResponse(Guid Id, string Name, Guid OwnerId);
}
