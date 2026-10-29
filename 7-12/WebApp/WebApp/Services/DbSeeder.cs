using Bogus;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Data.Entities;

namespace WebApp.Services
{
    internal sealed class DbSeeder(
        IServiceProvider serviceProvider)
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        internal async Task SeedAsync(CancellationToken cancellationToken = default)
        {
            await using var asyncServiceScope = _serviceProvider.CreateAsyncScope();
            await using var appDbContext = asyncServiceScope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (await appDbContext.Articles.AnyAsync(cancellationToken))
                return;

            var articleFaker = new Faker<Article>("ru")
                .RuleFor(
                    static a => a.Title,
                    static f => f.Lorem.Sentence(5, 10))
                .RuleFor(
                    static a => a.PreviewUrl,
                    static a => $"https://picsum.dev/800/600?seed={a.UniqueIndex}")
                .RuleFor(
                    static a => a.Content,
                    static f => f.Lorem.Paragraphs(10))
                .RuleFor(
                    static a => a.CreatedAt,
                    static f => f.Date.Past(1, DateTime.Now));

            var articles = articleFaker.GenerateLazy(200);

            appDbContext.Articles.AddRange(articles);
            await appDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
