namespace WebApp.Models.ViewModels
{
    internal sealed class ContactsListViewModel
    {
        internal IReadOnlyCollection<ContactModel> Contacts { get; init; } = default!;
    }
}
