using Microsoft.EntityFrameworkCore.Storage;
using System.Text.Json;
using WebApp.Commands.Articles;
using WebApp.Data;
using WebApp.Data.Entities;
using WebApp.Data.Enums;
using WebApp.Dtos.Articles;
using WebApp.Services.Files;
using WebApp.Shared;

namespace WebApp.Handlers.Articles
{
    public sealed class CreateArticleCommandHandler(
        AppDbContext appDbContext,
        IFileStore fileStore)
        : ICommandHandler<CreateArticleCommand, DataResult<Article>>
    {
        private readonly AppDbContext _appDbContext = appDbContext;
        private readonly IFileStore _fileStore = fileStore;

        public async Task<DataResult<Article>> Handle(
            CreateArticleCommand request, 
            CancellationToken cancellationToken)
        {
            string? savedFileName = null;
            IDbContextTransaction? dbContextTransaction = null;

            try
            {
                dbContextTransaction = await _appDbContext.Database.BeginTransactionAsync(cancellationToken);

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

                var articleCreatedPayload = new ArticleCreatedPayloadDto
                {
                    Id = article.Id,
                    Title = article.Title
                };

                var outboxMessage = new OutboxMessage
                {
                    Type = "ArticleCreated",
                    Payload = JsonSerializer.Serialize(articleCreatedPayload),
                    Status = OutboxMessageStatusType.Wait,
                    CreatedAt = DateTime.Now
                };

                _appDbContext.OutboxMessages.Add(outboxMessage);
                await _appDbContext.SaveChangesAsync(cancellationToken);
                await dbContextTransaction.CommitAsync(cancellationToken);

                return DataResult<Article>.Success(article);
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
