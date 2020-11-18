using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Data
{
    public class ContactUs
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام و نام خانوادگی")]
        [Required(ErrorMessage = "تکمیل کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string FullName { get; set; }

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "تکمیل کردن {0} الزامی است.")]
        [EmailAddress(ErrorMessage = "متن وارد شده شباهتی به ایمیل ندارد!")]
        public string Email { get; set; }

        [Display(Name = "موضوع")]
        [Required(ErrorMessage = "تکمیل کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 3, ErrorMessage = "{0} باید بین {2} تا {1} کاراکتر باشد.")]
        public string Subject { get; set; }

        [Display(Name = "متن پیام")]
        [Required(ErrorMessage = "تکمیل کردن {0} الزامی است.")]
        public string Message { get; set; }

        [Display(Name = "تلفن همراه")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} باید {1} کاراکتر باشد.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "وضعیت")]
        public bool Status { get; set; } = false;

        [Display(Name = "تاریخ ثبت")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

        [Display(Name = "تاریخ پاسخ")]
        public DateTime? AnswerDate { get; set; }

        [StringLength(256)]
        public string AdminName { get; set; }
        [StringLength(450)]
        public string AdminId { get; set; }
    }
}
