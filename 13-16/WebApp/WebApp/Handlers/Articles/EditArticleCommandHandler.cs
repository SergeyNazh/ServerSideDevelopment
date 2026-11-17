using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Commands.Articles;
using WebApp.Data;
using WebApp.Services.Files;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class EditArticleCommandHandler(
        AppDbContext appDbContext,
        IMemoryCache memoryCache,
        IFileStore fileStore)
        : ICommandHandler<EditArticleCommand, Result>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IMemoryCache _memoryCache = memoryCache;
        private readonly IFileStore _fileStore = fileStore;

        public async Task<Result> Handle(
            EditArticleCommand request, 
            CancellationToken cancellationToken)
        {
            string? savedFileName = null;

            try
            {
                var article = await _appDbContext.Articles
                    .FirstOrDefaultAsync(
                        a => a.Id == request.Id,
                        cancellationToken);

                if (article is null)
                    return Result.Failure("Статья не найдена");

                article.Title = request.Title;
                article.Content = request.Content;

                if (request.PreviewImage is not null)
                {
                    var previewImage = request.PreviewImage;
                    
                    savedFileName = await _fileStore.SaveFileAsync(
                        previewImage.Content,
                        previewImage.Extension,
                        cancellationToken);

                    article.PreviewUrl = $"/{savedFileName}";
                }

                await _appDbContext.SaveChangesAsync(cancellationToken);

                _memoryCache.Remove($"arrticle_{request.Id}");

                return Result.Success();
            }
            catch
            {
                if (savedFileName is not null)
                    await _fileStore.RemoveFileAsync(savedFileName, CancellationToken.None);

                throw;
            }
        }
    }
}
