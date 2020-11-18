using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMVC.Data
{
    public class ServicesAttrPrice
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "قیمت")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int Price { get; set; }

        [Required]
        [ForeignKey("Attr")]
        public int AttrId { get; set; }
        public virtual ServicesAttr Attr { get; set; }

        [Required]
        [ForeignKey("Service")]
        public int ServiceId { get; set; }
        public virtual Services Service { get; set; }
    }
}
