using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Users.Requests
{
    /// <summary>مدل ورودی ثبت‌نام</summary>
    public sealed class RegisterUserRequest
    {
        [Required, MinLength(3)]
        public string Username { get; init; } = default!;

        [Required, EmailAddress]
        public string Email { get; init; } = default!;

        [Required, MinLength(6)]
        public string Password { get; init; } = default!;
    }
}
