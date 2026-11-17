using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Queries.Articles;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class GetArticleByIdQueryHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache,
        ILogger<GetArticleByIdQueryHandler> logger)
        : IQueryHandler<GetArticleByIdQuery, DataResult<Article>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;
        private readonly ILogger<GetArticleByIdQueryHandler> _logger = logger;

        public async Task<DataResult<Article>> Handle(
            GetArticleByIdQuery request, 
            CancellationToken cancellationToken)
        {
            var key = $"article_{request.Id}";

            var article = await _memoryCache.GetOrCreateAsync(
                key, 
                async (cacheEntry) =>
                {
                    var article = await _appDbContext.Articles
                        .AsNoTracking()
                        .Include(static a => a.Comments
                            .Where(static c => c.IsModerated == true)
                            .OrderBy(static c => c.CreatedAt))
                            .ThenInclude(static a => a.User)
                        .FirstOrDefaultAsync(
                            a => a.Id == request.Id,
                            cancellationToken);

                    return article;
                }, 
                new()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
                });

            return article is not null
                ? article
                : DataResult<Article>.Failure("Статья не найдена");
        }
    }
}
