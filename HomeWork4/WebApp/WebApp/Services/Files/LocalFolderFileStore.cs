namespace WebApp.Services.Files
{
    internal sealed class LocalFolderFileStore(IWebHostEnvironment webHostEnvironment) : IFileStore
    {
        private readonly IWebHostEnvironment _webHostEnvironment = webHostEnvironment;

        public async Task<string> SaveFileAsync(
            Stream stream, 
            string extension, 
            CancellationToken cancellationToken = default)
        {
            var folderPath = _webHostEnvironment.WebRootPath;
            var fileNamePath = Guid.NewGuid() + extension;
            var fullPath = Path.Combine(folderPath, fileNamePath);

            await using var fileStream = File.Create(fullPath);
            await stream.CopyToAsync(fileStream, cancellationToken);
            await fileStream.FlushAsync(cancellationToken);

            return fileNamePath;
        }

        public Task RemoveFileAsync(
            string fileName, 
            CancellationToken cancellationToken = default)
        {
            File.Delete(fileName);

            return Task.CompletedTask;
        }
    }
}
