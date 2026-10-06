using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos.Comments;
using WebApp.Queries.Comments;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class GetCommentQueryHandler(AppDbContext appDbContext)
        : IQueryHandler<GetCommentQuery, DataResult<CommentDto>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<DataResult<CommentDto>> Handle(
            GetCommentQuery request, 
            CancellationToken cancellationToken)
        {
            var comment = await _appDbContext.Comments
                .AsNoTracking()
                .Include(static c => c.User)
                .Where(c => c.Id == request.CommentId)
                .Select(static c => new CommentDto
                {
                    Id = c.Id,
                    ArticleId = c.ArticleId,
                    UserName = c.User.Name,
                    Text = c.Text,
                    IsModerated = c.IsModerated,
                    CreatedAt = c.CreatedAt
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (comment is null)
                return DataResult<CommentDto>.Failure("Комментарий не найден");

            return comment;
        }
    }
}
