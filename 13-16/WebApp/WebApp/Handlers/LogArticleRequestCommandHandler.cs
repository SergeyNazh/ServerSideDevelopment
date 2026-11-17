using WebApp.Commands;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Shared;

namespace WebApp.Handlers
{
    public sealed class LogArticleRequestCommandHandler(AppDbContext appDbContext)
        : ICommandHandler<LogArticleRequestCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;

        public async Task<Result> Handle(
            LogArticleRequestCommand request, 
            CancellationToken cancellationToken)
        {
            var articleRequest = new ArticleRequest
            {
                Url = request.Url,
                RequestedAt = DateTime.UtcNow
            };

            _appDbContext.ArticleRequests.Add(articleRequest);
            await _appDbContext.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
