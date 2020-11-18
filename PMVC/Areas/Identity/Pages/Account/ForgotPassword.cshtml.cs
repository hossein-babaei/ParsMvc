using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PMVC.Data;

namespace PMVC.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<ApplicationUser> userManager, IWebHostEnvironment environment, IEmailSender emailSender)
        {
            _userManager = userManager;
            _environment = environment;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Display(Name = "آدرس ایمیل")]
            [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
            [EmailAddress(ErrorMessage = "قالب ایمیل وارد شده صحیح نمی باشد. آدرس ایمیل صحیح: name@domain.com")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);
                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    return RedirectToPage("./ForgotPasswordConfirmation");
                }

                // For more information on how to enable account confirmation and password reset please 
                // visit https://go.microsoft.com/fwlink/?LinkID=532713
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { code },
                    protocol: Request.Scheme);

                string body = System.IO.File.ReadAllText(Path.Combine(_environment.WebRootPath, "email\\forgot-password.html"));
                body = body.Replace("[user-name]", $"{user.Firstname} {user.Lastname}");
                body = body.Replace("[link]", $"<a class='button' href='{HtmlEncoder.Default.Encode(callbackUrl)}'>بازیابی کلمه عبور</a>");

                await _emailSender.SendEmailAsync( Input.Email, "بازیابی کلمه عبور", body);

                return RedirectToPage("./ForgotPasswordConfirmation");
            }

            return Page();
        }
    }
}
