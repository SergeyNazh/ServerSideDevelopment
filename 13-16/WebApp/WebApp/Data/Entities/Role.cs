namespace WebApp.Data.Entities
{
    public sealed class Role : BaseEntity
    {
        public string Name { get; set; } = default!;
        public int Priority { get; set; }
    }
}
