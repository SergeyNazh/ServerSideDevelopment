using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Comments
{
    public sealed class AddCommentModel
    {
        [Required]
        public string Text { get; set; } = null!;
    }
}
