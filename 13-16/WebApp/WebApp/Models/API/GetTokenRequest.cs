using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.API
{
    public sealed class GetTokenRequest
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; init; } = default!;

        [Required]
        public string Password { get; init; } = default!;
    }
}
