namespace WebApp.Dtos.Articles
{
    public class ArticleCreatedPayloadDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
    }
}
