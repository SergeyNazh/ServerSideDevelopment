using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Data;
using WebApp.Data.Enums;
using WebApp.Dtos.Comments;
using WebApp.Queries.Comments;
using WebApp.Shared;

namespace WebApp.Handlers.Comments
{
    public sealed class GetCommentsForModerationQueryHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache)
        : IQueryHandler<GetCommentsForModerationQuery, DataResult<IReadOnlyCollection<CommentDto>>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;

        public async Task<DataResult<IReadOnlyCollection<CommentDto>>> Handle(
            GetCommentsForModerationQuery request, 
            CancellationToken cancellationToken)
        {
            var canSee = await _appDbContext.Users
                .AnyAsync(
                    u => u.Id == request.UserId
                        && u.Roles.Any(r => r.Name == Roles.ModeartorRoleName),
                    cancellationToken);

            if (!canSee)
                return DataResult<IReadOnlyCollection<CommentDto>>.Failure("Ошибка валидации");

            var key = "commentsForModeration";

            var comments = await _memoryCache.GetOrCreateAsync(
                key,
                async (cacheEntry) =>
                {
                    var comments = await _appDbContext.Comments
                        .AsNoTracking()
                        .Include(static c => c.User)
                        .Where(c => c.IsModerated == null)
                        .OrderByDescending(a => a.UpdatedAt)
                        .Select(static c => new CommentDto
                        {
                            Id = c.Id,
                            ArticleId = c.Id,
                            UserName = c.User.Name,
                            Text = c.Text,
                            CreatedAt = c.CreatedAt,
                            UpdatedAt = c.UpdatedAt,
                            IsModerated = c.IsModerated
                        })
                        .ToArrayAsync(cancellationToken);

                    return comments;
                },
                new()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            return DataResult<IReadOnlyCollection<CommentDto>>.Success(comments!);
        }
    }
}
