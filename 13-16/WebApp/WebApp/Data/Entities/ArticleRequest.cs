namespace WebApp.Data.Entities
{
    public class ArticleRequest : BaseEntity
    {
        public string Url { get; set; } = default!;
        public DateTime RequestedAt { get; set; }
    }
}
