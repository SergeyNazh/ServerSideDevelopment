using FluentValidation;
using WebApp.Contracts.Articles;

namespace WebApp.Validators
{
    public sealed class PreviewImageValidator : AbstractValidator<PreviewImage>
    {
        private const int MaxLength = 2 * 1024 * 1024;
        private static readonly HashSet<string> _allowedExtensions = [
            ".jpg",
            ".png"
            ];

        public PreviewImageValidator()
        {
            RuleFor(static o => o.Length)
                .Must(static v => v <= MaxLength)
                .WithMessage("Изображение превышает допустимый лимит в 2 мб");

            RuleFor(static o => o.Extension)
                .NotEmpty()
                .Must(static v => _allowedExtensions.Contains(v))
                .WithMessage("Изображение имеет недопустимый формат");
        }
    }
}
