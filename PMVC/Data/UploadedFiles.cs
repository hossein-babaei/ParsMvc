using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class UploadedFiles
    {
        [Key]
        public int Id { get; set; }
        
        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50)]
        public string Name { get; set; }

        [Display(Name = "نوع")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(10)]
        public string Type { get; set; }
    }
}
