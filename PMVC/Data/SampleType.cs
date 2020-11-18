using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class SampleType
    {
        [Key]
        public short Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Title { get; set; }

        public virtual ICollection<Samples> Samples { get; set; }
    }
}
