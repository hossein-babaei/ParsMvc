using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class ServicesAttr
    {
        [Key]
        [Display(Name = "شناسه")]
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Title { get; set; }

        public int ParentId { get; set; }

        [Display(Name = "وضعیت")]
        [Required(ErrorMessage = "تکمیل کردن {0} الزامی است.")]
        public bool IsDefault { get; set; }

        public virtual ICollection<ServicesAttrPrice> ServicesAttrPrice { get; set; }
    }
}
