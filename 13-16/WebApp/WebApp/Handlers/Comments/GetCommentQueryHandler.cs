using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Data;
using WebApp.Dtos.Comments;
using WebApp.Queries.Comments;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class GetCommentQueryHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache)
        : IQueryHandler<GetCommentQuery, DataResult<CommentDto>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;

        public async Task<DataResult<CommentDto>> Handle(
            GetCommentQuery request, 
            CancellationToken cancellationToken)
        {
            var key = $"comment_{request.CommentId}";

            var comment = await _memoryCache.GetOrCreateAsync(
                key,
                async (cacheEntry) =>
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

                    return comment;
                },
                new()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            if (comment is null)
                return DataResult<CommentDto>.Failure("Комментарий не найден");

            return comment;
        }
    }
}
