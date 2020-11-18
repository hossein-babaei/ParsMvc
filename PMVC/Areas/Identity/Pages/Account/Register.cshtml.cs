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
using Microsoft.Extensions.Logging;
using PMVC.Data;
using reCAPTCHA.AspNetCore;

namespace PMVC.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IRecaptchaService _recaptcha;
        private readonly IWebHostEnvironment _environment;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            IRecaptchaService recaptcha,
            IWebHostEnvironment environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _recaptcha = recaptcha;
            _environment = environment;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Display(Name = "آدرس ایمیل")]
            [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
            [EmailAddress(ErrorMessage = "قالب ایمیل وارد شده صحیح نمی باشد. آدرس ایمیل صحیح: name@domain.com")]
            public string Email { get; set; }

            [Display(Name = "نام")]
            [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
            [StringLength(128, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 2)]
            public string Firstname { get; set; }

            [Display(Name = "نام خانوادگی")]
            [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
            [StringLength(128, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 2)]
            public string Lastname { get; set; }

            [Display(Name = "کلمه عبور")]
            [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
            [StringLength(100, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 6)]
            [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "کلمه عبور باید حداقل 6 کاراکتر طول داشته باشد و ترکیبی از اعداد ('0'-'9') و حروف انگلیسی کوچک ('a'-'z') باشد.")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "تکرار کلمه عبور")]
            [Compare("Password", ErrorMessage = "تکرار کلمه عبور با کلمه عبور وارد شده همخوانی ندارد.")]
            public string ConfirmPassword { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (ModelState.IsValid)
            {
                var recaptcha = await _recaptcha.Validate(Request);
                if (recaptcha.success)
                {
                    var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email, Firstname = Input.Firstname, Lastname = Input.Lastname };
                    var result = await _userManager.CreateAsync(user, Input.Password);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("User created a new account with password.");

                        var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                        var callbackUrl = Url.Page(
                            "/Account/ConfirmEmail",
                            pageHandler: null,
                            values: new { userId = user.Id, code = code },
                            protocol: Request.Scheme);

                        string body = System.IO.File.ReadAllText(Path.Combine(_environment.WebRootPath, "email\\confirmation.html"));
                        body = body.Replace("[user-name]", $"{Input.Firstname} {Input.Lastname}");
                        body = body.Replace("[link]", $"<a class='button' href='{HtmlEncoder.Default.Encode(callbackUrl)}'>فعالسازی حساب کاربری</a>");

                        await _emailSender.SendEmailAsync(Input.Email, "فعالسازی حساب کاربری Pars MVC", body);

                        //await _signInManager.SignInAsync(user, isPersistent: false);
                        //return LocalRedirect(returnUrl);
                        return RedirectToPage("./RegisterSuccess");
                    }
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                else
                {
                    TempData["msg"] = "سرور شما را به عنوان ربات تشخیص داده است. لطفا دوباره امتحان کنید. |danger";
                }
            }

            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
