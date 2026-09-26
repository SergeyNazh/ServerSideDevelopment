namespace WebApp.Services.Contacts
{
    public class Contact
    {
        public string FullName { get; init; } = default!;
        public string? Email { get; init; }
        public string? PhoneNumber { get; init; }
    }
}
