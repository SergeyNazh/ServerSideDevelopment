namespace WebApp.Models
{
    internal sealed class NewsModel
    {
        internal int Id { get; init; }
        internal string Title { get; init; } = default!;
        internal string Description { get; init; } = default!;
        internal string PreviewImage { get; init; } = default!;
        internal string FullImage { get; init; } = default!;
    }
}
