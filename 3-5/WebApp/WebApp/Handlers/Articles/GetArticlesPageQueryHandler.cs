using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WebApp.Data;
using WebApp.Options;
using WebApp.Queries.Articles;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class GetArticlesPageQueryHandler(
        AppDbContext appDbContext,
        IOptions<ArticlesPageOptions> articlesPageOptions,
        ILogger<GetArticlesPageQueryHandler> logger)
        : IQueryHandler<GetArticlesPageQuery, DataResult<ArticlesPage>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IOptions<ArticlesPageOptions> _articlesPageOptions = articlesPageOptions;
        private readonly ILogger<GetArticlesPageQueryHandler> _logger = logger;

        public async Task<DataResult<ArticlesPage>> Handle(
            GetArticlesPageQuery request, 
            CancellationToken cancellationToken)
        {
            try
            {
                var query = _appDbContext.Articles
                    .AsNoTracking()
                    .OrderByDescending(static a => a.CreatedAt)
                        .ThenBy(static a => a.Title);

                var count = await query.CountAsync(cancellationToken);
                var takeCount = _articlesPageOptions.Value.TakeCount;
                var pagesCount = count % takeCount == 0
                    ? count / takeCount
                    : count / takeCount + 1;

                if (request.Page > pagesCount)
                    return DataResult<ArticlesPage>.Failure($"Страница {request.Page} не найдена");

                var skipCount = (request.Page - 1) * _articlesPageOptions.Value.TakeCount;

                var articles = await query
                    .Skip(skipCount)
                    .Take(takeCount)
                    .ToArrayAsync(cancellationToken);

                return new ArticlesPage
                {
                    TotalPagesCount = pagesCount,
                    CurrentPage = request.Page,
                    Articles = articles
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());

                return DataResult<ArticlesPage>.Failure("Не удалось получить статьи");
            }
        }
    }
}
