using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Queries.Articles;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class GetArticleByIdQueryHandler(
        AppDbContext appDbContext,
        ILogger<GetArticleByIdQueryHandler> logger)
        : IQueryHandler<GetArticleByIdQuery, DataResult<Article>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly ILogger<GetArticleByIdQueryHandler> _logger = logger;

        public async Task<DataResult<Article>> Handle(
            GetArticleByIdQuery request, 
            CancellationToken cancellationToken)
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

            return article is not null
                ? article
                : DataResult<Article>.Failure("Статья не найдена");
        }
    }
}
