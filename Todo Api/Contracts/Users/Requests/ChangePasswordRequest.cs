using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Users.Requests
{
    /// <summary>
    /// نغییر رمز عبور 
    /// </summary>
    public sealed class ChangePasswordRequest
    {
        [Required]
        public string OldPassword { get; set; } = default!;

        [Required, MinLength(6)]
        public string NewPassword { get; set; } = default!;
    }
}
