namespace WebApp.ViewModels.Contacts
{
    internal sealed class ContactViewModel
    {
        internal string FullName { get; init; } = default!;
        internal string? Email { get; init; }
        internal string? PhoneNumber { get; init; }
    }
}
