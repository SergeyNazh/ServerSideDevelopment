using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Auth
{
    public sealed class RegisterModel
    {
        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; init; } = default!;

        [Required(ErrorMessage = "Введите почту")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Введите корректный формат почты")]
        public string Email { get; init; } = default!;

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        public string Password { get; init; } = default!;
    }
}
