using Todo_Api.Contracts.Users.Responses;
using TodoListApp.Domain.Entities;

namespace Todo_Api.Mapping
{
    /// <summary>مپ دامنه به مدل پاسخ User</summary>
    public static class UserMappings
    {
        public static UserResponse ToUserResponse(this User u) =>
         new(u.Id, u.Username, u.Email);
    }
}
