using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class ShortLink
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "کلید")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} باید {1} کاراکتر باشد.")]
        public string ShortKey { get; set; }

        [Display(Name = "نوع")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public byte Type { get; set; }

        [Display(Name = "شناسه مورد")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int ItemId { get; set; }
    }
}
