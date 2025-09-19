
using System.Security.Claims;

namespace Todo_Api.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;

        }

        /// بررسی وضعیت احراز هویت از طریق Identity
        public bool IsAuthenticated =>
     _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public Guid GetUserId()
        {
           var  userIdClaim=_httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.Parse(userIdClaim);
            // برای حالت توسعه (بدون JWT)
            if (string.IsNullOrEmpty(userIdClaim))
            {
                userIdClaim = _httpContextAccessor.HttpContext?.
                    Request.Headers["X_User_Id"].FirstOrDefault();
            }

            if (Guid.TryParse(userIdClaim, out var userId))
                return userId;

            throw new InvalidOperationException("User ID not found");
        }
    }
}
