using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class Faq
    {
        [Key]
        public short Id { get; set; }

        [Display(Name = "سؤال")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Question { get; set; }

        [Display(Name = "پاسخ")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(1024, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Answer { get; set; }

        [Display(Name = "ترتیب")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public byte Sort { get; set; }

        [Display(Name = "نوع")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public byte Type { get; set; }

        [Display(Name = "نمایش")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public bool IsShow { get; set; }
    }
}
