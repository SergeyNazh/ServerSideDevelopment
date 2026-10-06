using WebApp.Commands.Articles;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Services.Files;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class CreateArticleCommandHandler(
        AppDbContext appDbContext,
        IFileStore fileStore)
        : ICommandHandler<CreateArticleCommand, DataResult<int>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IFileStore _fileStore = fileStore;

        public async Task<DataResult<int>> Handle(
            CreateArticleCommand request, 
            CancellationToken cancellationToken)
        {
            string? savedFileName = null;

            try
            {
                savedFileName = await _fileStore.SaveFileAsync(
                    request.PreviewImage.Content,
                    request.PreviewImage.Extension,
                    cancellationToken);

                var article = new Article
                {
                    Title = request.Title,
                    Content = request.Content,
                    CreatedAt = DateTime.Now,
                    PreviewUrl = $"/{savedFileName}"
                };

                _appDbContext.Articles.Add(article);
                await _appDbContext.SaveChangesAsync(cancellationToken);

                return DataResult<int>.Success(article.Id);
            }
            catch
            {
                if (savedFileName is not null)
                    await _fileStore.RemoveFileAsync(savedFileName);

                throw;
            }
        }
    }
}
