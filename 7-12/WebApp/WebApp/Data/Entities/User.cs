namespace WebApp.Data.Entities
{
    public sealed class User : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        
        public List<Role> Roles { get; set; }
    }
}
