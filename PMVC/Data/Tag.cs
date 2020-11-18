using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class Tag
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Name { get; set; }

        [Display(Name = "عنوان مسیر (انگلیسی)")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string UniqueName { get; set; }

        public virtual ICollection<BlogPostTags> BlogPostTags { get; set; }
    }
}
