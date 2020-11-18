using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class BlogPostTags
    {
        [Key]
        public int Id { get; set; }

        public int PostId { get; set; }
        public virtual Blog Post { get; set; }

        public int TagId { get; set; }
        public virtual Tag Tag { get; set; }
    }
}
