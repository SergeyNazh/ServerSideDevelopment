namespace WebApp.Contracts.Articles
{
    public sealed record PreviewImage(
        Stream Content,
        string Extension,
        string ContentType,
        long Length);
}
