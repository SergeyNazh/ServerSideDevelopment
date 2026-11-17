using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Articles
{
    public sealed class EditArticleModel
    {
        [Required(ErrorMessage = "Требуется заголовок")]
        public string Title { get; set; } = default!;

        [Required(ErrorMessage = "Требуется содержимое статьи")]
        public string Content { get; set; } = default!;
        public IFormFile? PreviewImage { get; set; }
    }
}
