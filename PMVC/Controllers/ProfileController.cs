using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMVC.Models;
using PMVC.Data;
using PMVC.Models.ViewModels;
using reCAPTCHA.AspNetCore;
using X.PagedList;

namespace PMVC.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IRecaptchaService _recaptcha;
        private readonly ILinkTools _linkTools;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(ApplicationDbContext context, IRecaptchaService recaptcha, ILinkTools linkTools, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            db = context;
            _recaptcha = recaptcha;
            _linkTools = linkTools;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [Route("profile/{id}/{type?}/{p?}")]
        public async Task<IActionResult> Index(string id, string type, int? p)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }
            if (!await _userManager.Users.AnyAsync(a => a.Email.Equals(id)))
            {
                TempData["msg"] = "کاربر مورد نظر شما وجود ندارد. |danger";
                return RedirectToActionPermanent("Index");
            }
            var user = await _userManager.FindByNameAsync(id);

            ViewData["UserInfo"] = user;

            IQueryable<ProfileVM> data;

            if (string.IsNullOrWhiteSpace(type) || type.Equals("comments"))
            {
                data = db.Comment.Where(a => a.UserId.Equals(user.Id)).Select(a => new ProfileVM
                {
                    Id = a.Id.ToString(),
                    CommentCount = a.Blog.Comment.Count,
                    Date = a.Date,
                    Href = $"https://parsmvc.ir/blog/{a.BlogId}/",
                    Title = a.Blog.Title,
                    Type = (byte)ProfileVMType.Comment
                });
            }
            else
            {
                data = db.Blog.Where(a => a.WriterId.Equals(user.Id)).Select(a => new ProfileVM
                {
                    Id = a.Id.ToString(),
                    CommentCount = a.Comment.Count,
                    Date = a.Date,
                    Href = $"https://parsmvc.ir/blog/{a.Id}/",
                    Title = a.Title,
                    Type = (byte)ProfileVMType.Post
                });
            }

            var pageNum = p ?? 1;
            var onePageOfData = await data.OrderByDescending(a => a.Date).ToPagedListAsync(pageNum, 12);

            foreach (var item in onePageOfData)
            {
                item.Href += _linkTools.EncodePersianLink(item.Title.ToLower().Trim());
            }

            ViewBag.data = onePageOfData;
            ViewBag.type = type;

            return View();
        }

        [HttpPost]
        public async Task<PartialViewResult> IndexPartial(string id, string type, int? p)
        {
            var user = await _userManager.FindByNameAsync(id);
            IQueryable<ProfileVM> data;
            if (type.Equals("comments"))
            {
                data = db.Comment.Where(a => a.UserId.Equals(user.Id)).Select(a => new ProfileVM
                {
                    Id = a.Id.ToString(),
                    CommentCount = a.Blog.Comment.Count,
                    Date = a.Date,
                    Href = $"https://parsmvc.ir/blog/{a.BlogId}/",
                    Title = a.Blog.Title,
                    Type = (byte)ProfileVMType.Comment
                });
            }
            else
            {
                data = db.Blog.Where(a => a.WriterId.Equals(user.Id)).Select(a => new ProfileVM
                {
                    Id = a.Id.ToString(),
                    CommentCount = a.Comment.Count,
                    Date = a.Date,
                    Href = $"https://parsmvc.ir/blog/{a.Id}/",
                    Title = a.Title,
                    Type = (byte)ProfileVMType.Post
                });
            }

            var pageNum = p ?? 1;
            var onePageOfData = await data.OrderByDescending(a => a.Date).ToPagedListAsync(pageNum, 12);

            foreach (var item in onePageOfData)
            {
                item.Href += _linkTools.EncodePersianLink(item.Title.ToLower().Trim());
            }

            ViewBag.data = onePageOfData;
            ViewBag.type = type;

            return PartialView("_Index");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordVM c)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
            }

            var changePasswordResult = await _userManager.ChangePasswordAsync(user, c.OldPassword, c.NewPassword);
            if (!changePasswordResult.Succeeded)
            {
                foreach (var error in changePasswordResult.Errors)
                {
                    if (error.Code.Equals("PasswordRequiresLower"))
                    {
                        error.Description = "کلمه عبور باید حاوی یک حرف انگلیسی کوچک باشد ('a'-'z')";
                    }
                    if (error.Code.Equals("PasswordRequiresDigit"))
                    {
                        error.Description = "کلمه عبور باید حاوی یک عدد باشد ('0'-'9')";
                    }
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View();
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["msg"] = "کلمه عبور شما با موفقیت تغییر یافت. |success";
            return RedirectToAction("Index", "Home");
        }
    }
}