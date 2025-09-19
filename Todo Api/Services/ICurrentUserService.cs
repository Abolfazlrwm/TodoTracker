namespace Todo_Api.Services
{
    public interface ICurrentUserService
    {
        // شناسه یکتای کاربر لاگین شده
        Guid GetUserId();
        //  آیا کاربر احراز هویت شده است؟
        bool IsAuthenticated { get; }
    }
}
