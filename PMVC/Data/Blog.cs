using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMVC.Data
{
    public class Blog
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "شرح")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(512, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Description { get; set; }

        [Display(Name = "تاریخ")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "محتوا")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string Text { get; set; }

        [Display(Name = "تصویر")]
        [StringLength(50)]
        public string Image { get; set; }

        [Display(Name = "بازدید")]
        public int ViewCount { get; set; } = 0;

        [Display(Name = "متا تگ توضیحات سئو")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 50, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string MetaDesc { get; set; }

        [ForeignKey("Writer")]
        [StringLength(450)]
        [Required]
        public string WriterId { get; set; }
        public virtual ApplicationUser Writer { get; set; }

        public virtual ICollection<BlogPostTags> BlogPostTags { get; set; }
        public virtual ICollection<Comment> Comment { get; set; }
    }
}
