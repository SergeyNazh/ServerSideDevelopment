namespace WebApp.ViewModels.Contacts
{
    internal sealed class ContactsListViewModel
    {
        internal IReadOnlyCollection<ContactViewModel> Contacts { get; init; } = default!;
    }
}
