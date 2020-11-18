using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class Services
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "توضیحات")]
        public string Introduction { get; set; }

        public int ParentId { get; set; }

        public virtual ICollection<ServicesAttrPrice> ServicesAttrPrice { get; set; }
    }
}
