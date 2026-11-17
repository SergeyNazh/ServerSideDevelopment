using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Comments
{
    public sealed class UpdateCommentModel
    {
        [Required]
        public string Text { get; set; } = null!;
    }
}
