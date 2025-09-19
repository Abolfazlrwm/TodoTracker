namespace Todo_Api.Services
{/// <summary>
/// سرویس تولید JWT برای احراز هویت.
/// </summary>
    public interface IJwtTokenService
    {
        /// <summary>تولید توکن JWT و زمان انقضاء آن</summary>
        string GenerateToken(Guid userId, string userName,string email,out DateTime expiresAt);
    }
}
