namespace WebApp.Services.News
{
    public sealed class News
    {
        public int Id { get; init; }
        public string Title { get; init; } = default!;
        public string Description { get; init; } = default!;
        public string PreviewImage { get; init; } = default!;
        public string FullImage { get; init; } = default!;
    }
}
