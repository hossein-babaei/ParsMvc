using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PMVC.Data
{
    public class Samples
    {
        [Key]
        [StringLength(50)]
        [Display(Name = "شناسه")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Display(Name = "ترتیب")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public short Sort { get; set; }

        [Display(Name = "مسیر اختصاصی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 2, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Route { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "نام طراح")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string DesignerName { get; set; }

        [Display(Name = "توضیح کوتاه")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string Subtitle { get; set; }

        public string Thumbnail { get; set; }

        [Display(Name = "نام مشتری")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string CustomerName { get; set; }

        [Display(Name = "توضیح تکمیلی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string ProjectDescription { get; set; }

        [Display(Name = "مهارت های استفاده شده")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string Skills { get; set; }

        public string Banner { get; set; }

        [Display(Name = "زمان همکاری")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string JobTime { get; set; }


        [Display(Name = "نوع")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [ForeignKey("Type")]
        public short TypeId { get; set; }
        public virtual SampleType Type { get; set; }
        public virtual ICollection<SampleGallery> SampleGallery { get; set; }
    }
}
