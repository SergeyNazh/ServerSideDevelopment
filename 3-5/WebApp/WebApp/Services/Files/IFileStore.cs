namespace WebApp.Services.Files
{
    public interface IFileStore
    {
        Task<string> SaveFileAsync(
            Stream stream, 
            string extension, 
            CancellationToken cancellationToken = default);

        Task RemoveFileAsync(
            string fileName, 
            CancellationToken cancellationToken = default);
    }
}
