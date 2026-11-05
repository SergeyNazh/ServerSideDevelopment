using FluentValidation;
using WebApp.Commands.Comments;

namespace WebApp.Validators
{
    public sealed class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
    {
        public UpdateCommentCommandValidator()
        {
            RuleFor(static o => o.CommentId)
                .Must(static v => v > 0)
                .WithMessage("Неверное значение");

            RuleFor(static o => o.UserId)
                .Must(static v => v > 0)
                .WithMessage("Неверное значение");

            RuleFor(static o => o.Text)
                .NotEmpty()
                .WithMessage("Неверное значение");
        }
    }
}
