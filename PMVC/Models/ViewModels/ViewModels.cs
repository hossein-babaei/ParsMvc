using PMVC.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PMVC.Models.ViewModels
{
    public class HomeVM
    {
        public List<Faq> Faq { get; set; }
        public List<HomeBlogDetialVM> Blog { get; set; }
        public List<HomeSampleVM> Sample { get; set; }
    }

    public class HomeSampleVM
    {
        public string Id { get; set; }

        public short Sort { get; set; }

        public string Route { get; set; }

        public string Title { get; set; }

        public string Subtitle { get; set; }

        public string Type { get; set; }

        public string Thumbnail { get; set; }

        public string Banner { get; set; }
    }

    public class HomeBlogDetialVM
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string EncodedTitle { get; set; }

        public string Description { get; set; }

        public DateTime Date { get; set; }

        public string Image { get; set; }
    }

    public class CommentAdminVM
    {
        public Comment Comment { get; set; }

        public string WriterName { get; set; }

        public string Email { get; set; }
    }

    public class ProfileVM
    {
        public string Id { get; set; }

        public string Title { get; set; }

        public byte Type { get; set; }

        public string Href { get; set; }

        public int? CommentCount { get; set; }

        public DateTime Date { get; set; }
    }

    public class ChangePasswordVM
    {
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور فعلی")]
        public string OldPassword { get; set; }

        [Display(Name = "کلمه عبور جدید")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 6)]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "کلمه عبور باید حداقل 6 کاراکتر طول داشته باشد و ترکیبی از اعداد ('0'-'9') و حروف انگلیسی کوچک ('a'-'z') باشد.")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور جدید")]
        [Compare("NewPassword", ErrorMessage = "تکرار کلمه عبور با کلمه عبور وارد شده همخوانی ندارد.")]
        public string ConfirmPassword { get; set; }
    }

    public class EditProfileVM
    {
        public string Id { get; set; }

        [Display(Name = "نام")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} باید بین 2 الی 128 حرف باشد.")]
        public string Firstname { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} باید بین 2 الی 128 حرف باشد.")]
        public string Lastname { get; set; }

        [Display(Name = "ایمیل")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده صحیح نیست.")]
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string Avatar { get; set; }
    }
}
