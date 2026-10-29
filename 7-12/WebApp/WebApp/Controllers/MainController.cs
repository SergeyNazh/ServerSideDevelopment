using Microsoft.AspNetCore.Mvc;
using WebApp.Services.Contacts;
using WebApp.ViewModels.Contacts;

namespace WebApp.Controllers
{
    [Route("/")]
    public class MainController : Controller
    {
        [HttpGet("[action]")]
        public IActionResult About() => View();

        [HttpGet("[action]")]
        public IActionResult Contacts([FromServices] IContactsService contactsService) => View(new ContactsListViewModel
        {
            Contacts = contactsService.GetContacts()
                .Select(static c => new ContactViewModel
                {
                    FullName = c.FullName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber
                })
                .ToArray()
        });
    }
}
