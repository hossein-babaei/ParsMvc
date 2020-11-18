using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class CommentScore
    {
        [Key]
        public int Id { get; set; }

        public bool Type { get; set; }

        [Required]
        [StringLength(450)]
        public string UserId { get; set; }

        [Required]
        public int CommentId { get; set; }
        public virtual Comment Comment { get; set; }
    }
}
