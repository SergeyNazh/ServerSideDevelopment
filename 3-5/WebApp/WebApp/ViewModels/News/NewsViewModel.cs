namespace WebApp.ViewModels.News
{
    internal sealed class NewsViewModel
    {
        internal int Id { get; init; }
        internal string Title { get; init; } = default!;
        internal string Description { get; init; } = default!;
        internal string PreviewImage { get; init; } = default!;
        internal string FullImage { get; init; } = default!;
    }
}
