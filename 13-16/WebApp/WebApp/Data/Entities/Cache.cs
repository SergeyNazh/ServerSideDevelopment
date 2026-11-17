namespace WebApp.Data.Entities
{
    public class Cache
    {
        public string Key { get; set; } = default!;
        public string? Payload { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
