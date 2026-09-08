using Microsoft.AspNetCore.Mvc;
using WebApp.Models;
using WebApp.Models.ViewModels;
using WebApp.Services.Contacts;
using WebApp.Services.News;

namespace WebApp.Controllers
{
    [Route("/")]
    public class MainController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index([FromServices] INewsService newsService) => View(new NewsListViewModel
        {
            News = (await newsService.GetNewsAsync())
                .Select(static n => new NewsModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Description = n.Description,
                    PreviewImage = n.PreviewImage,
                    FullImage = n.FullImage
                })
            .ToArray()
        });

        [HttpGet("[action]")]
        public IActionResult About() => View();

        [HttpGet("[action]")]
        public IActionResult Contacts([FromServices] IContactsService contactsService) => View(new ContactsListViewModel
        {
            Contacts = contactsService.GetContacts()
                .Select(static c => new ContactModel
                {
                    FullName = c.FullName,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber
                })
                .ToArray()
        });

        [HttpGet("[action]/{id:int}")]
        public async Task<IActionResult> Galery(int id, [FromServices] INewsService newsService)
        {
            var news = await newsService.GetNewsAsync();
            var newsById = news.FirstOrDefault(n => n.Id == id);

            if (newsById is null)
                return NotFound();

            return View(new GaleryViewModel
            {
                FullImage = newsById.FullImage
            });
        }
    }
}
