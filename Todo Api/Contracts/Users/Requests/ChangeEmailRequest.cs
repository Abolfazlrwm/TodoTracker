using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace Todo_Api.Contracts.Users.Requests
{
    ///<summary>نغییر ایمیل </summary>
    public sealed class ChangeEmailRequest
    {
        [Required, EmailAddress]
        public string newEmail { get; init; }=default;


    }
}
