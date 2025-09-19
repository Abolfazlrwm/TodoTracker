namespace Todo_Api.Contracts.Users.Responses
{
    ///<summary>نمای خروجی کاربر</summary>
    public sealed record UserResponse(Guid Id ,string UserName,string Email);
}
