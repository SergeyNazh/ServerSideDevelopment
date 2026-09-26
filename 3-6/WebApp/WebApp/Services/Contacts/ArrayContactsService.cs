namespace WebApp.Services.Contacts
{
    internal sealed class ArrayContactsService : IContactsService
    {
        private readonly IReadOnlyCollection<Contact> _contacts = [ 
            new() 
            {
                FullName = "Иванов Иван Иванович",
                Email = "ivanovii@gmail.com",
                PhoneNumber = "8 999 999 99 99"
            }
        ];

        public IReadOnlyCollection<Contact> GetContacts()
            => _contacts;
    }
}
