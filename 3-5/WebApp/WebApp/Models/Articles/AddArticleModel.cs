using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Articles
{
    public sealed class AddArticleModel
    {
        [Required(ErrorMessage = "Требуется заголовок")]
        public string Title { get; set; } = default!;

        [Required(ErrorMessage = "Требуется содержимое статьи")]
        public string Content { get; set; } = default!;

        [Required(ErrorMessage = "Требуется изображение пред просмотра")]
        public IFormFile PreviewImage { get; set; } = default!;
    }
}
