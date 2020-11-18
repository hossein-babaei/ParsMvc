using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMVC.Data
{
    public class Comment
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "متن نظر")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(1024, MinimumLength = 15, ErrorMessage = "عنوان باید بین 20 تا 1024 کاراکتر باشد.")]
        public string Text { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        public bool IsConfirmed { get; set; } = false;

        public int Parent { get; set; }

        public int BlogId { get; set; }
        public virtual Blog Blog { get; set; }

        [Required]
        [StringLength(450)]
        [ForeignKey("User")]
        public string UserId { get; set; }
        public virtual ApplicationUser User { get; set; }

        public virtual ICollection<CommentScore> CommentScore { get; set; }
    }
}
