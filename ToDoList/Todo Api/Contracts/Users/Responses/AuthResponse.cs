namespace Todo_Api.Contracts.Users.Responses
{
    /// <summary>خروجی لاگین شامل توکن</summary>
    public sealed record AuthResponse(string Token,DateTime ExpiresAt, UserResponse User);
}
