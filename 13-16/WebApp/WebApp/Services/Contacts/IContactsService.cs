namespace WebApp.Services.Contacts
{
    public interface IContactsService
    {
        IReadOnlyCollection<Contact> GetContacts();
    }
}
