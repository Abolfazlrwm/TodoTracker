using System.ComponentModel.DataAnnotations;

namespace Todo_Api.Contracts.Users.Requests
{
    public class AuthenticateRequest
    {
        [Required]
        public string Identifier { get; init; } = default;

        [Required]
        public string Password { get; init; } = default;
    }
}
