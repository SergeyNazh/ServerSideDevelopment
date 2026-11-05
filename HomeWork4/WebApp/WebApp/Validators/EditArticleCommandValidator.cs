using FluentValidation;
using WebApp.Commands.Articles;
using WebApp.Contracts.Articles;

namespace WebApp.Validators
{
    public sealed class EditArticleCommandValidator : AbstractValidator<EditArticleCommand>
    {
        private readonly IValidator<PreviewImage> _previewImageValidator;

        public EditArticleCommandValidator(IValidator<PreviewImage> previewImageValidator)
        {
            _previewImageValidator = previewImageValidator;

            RuleFor(static o => o.Title)
                .NotEmpty()
                .WithMessage("Заголовок обязателен");

            RuleFor(static o => o.Content)
                .NotEmpty()
                .WithMessage("Содержимое обязательно");

            RuleFor(static o => o.PreviewImage)
                .SetValidator(_previewImageValidator!)
                .When(o => o is not null);
        }
    }
}
