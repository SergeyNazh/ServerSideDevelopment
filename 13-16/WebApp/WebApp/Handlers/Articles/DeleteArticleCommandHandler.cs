using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Commands.Articles;
using WebApp.Data;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class DeleteArticleCommandHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache)
        : ICommandHandler<DeleteArticleCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;

        public async Task<Result> Handle(
            DeleteArticleCommand request, 
            CancellationToken cancellationToken)
        {
            var count = await _appDbContext.Articles
                .Where(a => a.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            _memoryCache.Remove($"article_{request.Id}");

            return count == 0
                ? Result.Failure("Статья не найдена")
                : Result.Success();
        }
    }
}
