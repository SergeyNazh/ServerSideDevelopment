namespace WebApp.Dtos.API
{
    public class ArticlesPageDto
    {
        public IReadOnlyCollection<ArticleBriefDto> Articles { get; init; } = default!;
        public int CurrentPage { get; init; }
        public int TotalPagesCount { get; init; }
    }
}
