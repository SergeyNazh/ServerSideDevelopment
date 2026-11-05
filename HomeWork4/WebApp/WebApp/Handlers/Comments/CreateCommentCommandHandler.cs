using Microsoft.EntityFrameworkCore;
using WebApp.Commands.Comments;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Data.Enums;
using WebApp.Dtos.Comments;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class CreateCommentCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<CreateCommentCommand, DataResult<CommentDto>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<DataResult<CommentDto>> Handle(
            CreateCommentCommand request, 
            CancellationToken cancellationToken)
        {
            var user = await _appDbContext.Users
                .Include(u => u.Roles)
                .FirstOrDefaultAsync(
                    u => u.Id == request.UserId,
                    cancellationToken);

            if (user is null)
                return DataResult<CommentDto>.Failure("Пользователь не найден");

            var article = await _appDbContext.Articles
                .FirstOrDefaultAsync(
                    a => a.Id == request.ArticleId,
                    cancellationToken);

            if (article is null)
                return DataResult<CommentDto>.Failure("Статья не найдена");

            var comment = new Comment
            {
                ArticleId = article.Id,
                User = user,
                Text = request.Text,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsModerated = user.Roles.Any(r => r.Name == Roles.ModeartorRoleName) ? true : null
            };

            _appDbContext.Comments.Add(comment);
            await _appDbContext.SaveChangesAsync(cancellationToken);

            return new CommentDto
            {
                Id = comment.Id,
                ArticleId = comment.ArticleId,
                UserName = comment.User.Name,
                Text = comment.Text,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                IsModerated = comment.IsModerated
            };
        }
    }
}
