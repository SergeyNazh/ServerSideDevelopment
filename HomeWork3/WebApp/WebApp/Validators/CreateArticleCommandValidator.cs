using FluentValidation;
using WebApp.Commands.Articles;
using WebApp.Contracts.Articles;

namespace WebApp.Validators
{
    public sealed class CreateArticleCommandValidator : AbstractValidator<CreateArticleCommand>
    {
        private readonly IValidator<PreviewImage> _previewImageValidator;

        public CreateArticleCommandValidator(IValidator<PreviewImage> previewImageValidator)
        {
            _previewImageValidator = previewImageValidator;

            RuleFor(static o => o.Title)
                .NotEmpty()
                .WithMessage("Заголовок обязателен");

            RuleFor(static o => o.Content)
                .NotEmpty()
                .WithMessage("Содержимое обязательно");

            RuleFor(static o => o.PreviewImage)
                .NotNull()
                .WithMessage("Изображение обязательно")
                .SetValidator(_previewImageValidator);
        }
    }
}
