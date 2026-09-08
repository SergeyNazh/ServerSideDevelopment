using System.Text.Json;

namespace WebApp.Services.News
{
    internal sealed class JsonNewsService(IWebHostEnvironment webHostEnvironment) : INewsService
    {
        private readonly IWebHostEnvironment _webHostEnvironment = webHostEnvironment;
        private readonly SemaphoreSlim _asyncLock = new (1, 1);
        private readonly JsonSerializerOptions _jsonSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
        private IReadOnlyCollection<News>? _news;

        public async ValueTask<IReadOnlyCollection<News>> GetNewsAsync()
        {
            await _asyncLock.WaitAsync();

            try
            {
                if (_news is null)
                {
                    var path = Path.Combine(
                        _webHostEnvironment.WebRootPath,
                        "data.json");

                    await using var fileStream = File.OpenRead(path);
                    _news = (await JsonSerializer.DeserializeAsync<IReadOnlyCollection<News>>(fileStream, _jsonSerializerOptions))!;
                }
                return _news;
            }
            finally
            {
                _asyncLock.Release();
            }
        }
    }
}
