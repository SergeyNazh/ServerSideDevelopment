using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Dtos.Comments;
using WebApp.Queries.Comments;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class GetCommentsForArticleQueryHandler(AppDbContext appDbContext)
        : IQueryHandler<GetCommentsForArticleQuery, DataResult<IReadOnlyCollection<CommentDto>>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<DataResult<IReadOnlyCollection<CommentDto>>> Handle(
            GetCommentsForArticleQuery request, 
            CancellationToken cancellationToken)
        {
            var comments = _appDbContext.Comments
                .AsNoTracking()
                .Include(static c => c.User)
                .Where(a => a.ArticleId == request.ArticleId
                    && (request.Moderated == null || a.IsModerated == request.Moderated.Value))
                .Select(static a => new CommentDto
                {
                    Id = a.Id,
                    ArticleId = a.Id,
                    UserName = a.User.Name,
                    Text = a.User.Name,
                    CreatedAt = a.CreatedAt,
                    IsModerated = a.IsModerated
                })
                .ToArrayAsync(cancellationToken);

            return DataResult<IReadOnlyCollection<CommentDto>>.Success((IReadOnlyCollection<CommentDto>)comments);
        }
    }
}
