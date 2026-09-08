namespace WebApp.Models
{
    internal sealed class ContactModel
    {
        internal string FullName { get; init; } = default!;
        internal string? Email { get; init; }
        internal string? PhoneNumber { get; init; }
    }
}
