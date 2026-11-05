using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.Comments
{
    public sealed class ModerateCommentModel
    {
        [Required]
        public bool ModerateStatus { get; set; }
    }
}
