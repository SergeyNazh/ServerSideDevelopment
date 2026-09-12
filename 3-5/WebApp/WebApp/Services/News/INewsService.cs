namespace WebApp.Services.News
{
    public interface INewsService
    {
        ValueTask<IReadOnlyCollection<News>> GetNewsAsync();
    }
}
