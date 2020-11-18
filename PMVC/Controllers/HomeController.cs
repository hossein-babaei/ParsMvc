using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMVC.Data;
using PMVC.Models;
using PMVC.Models.ViewModels;
using reCAPTCHA.AspNetCore.Attributes;
using X.PagedList;

namespace PMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ILinkTools _linkTools;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, ILinkTools linkTools, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _linkTools = linkTools;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        [Route("job")]
        public IActionResult Job()
        {
            return Json("This website developer is Hossein Babaei. https://parsmvc.ir");
        }

        public async Task<IActionResult> Index()
        {
            List<int> faqSort = new List<int> { 1,2,3 };

            var model = new HomeVM
            {
                Faq = await db.Faq.Where(a => a.IsShow && faqSort.Contains(a.Sort)).ToListAsync(),
                Blog = await db.Blog.AsNoTracking().Select(a => new HomeBlogDetialVM
                {
                    Date = a.Date,
                    Description = a.Description,
                    Id = a.Id,
                    Image = a.Image,
                    Title = a.Title,
                    EncodedTitle = _linkTools.EncodePersianLink(a.Title)
                }).OrderByDescending(a => a.Date).Take(3).ToListAsync(),
                Sample = await db.Samples.Select(a => new HomeSampleVM
                {
                    Banner = a.Banner,
                    Id = a.Id,
                    Route = a.Route,
                    Sort = a.Sort,
                    Subtitle = a.Subtitle,
                    Thumbnail = a.Thumbnail,
                    Title = a.Title,
                    Type = a.Type.Title
                }).OrderBy(a => a.Sort).Take(3).ToListAsync()
            };

            return View(model);
        }

        [Route("under-construction")]
        public ActionResult UnderConstruction()
        {
            return View();
        }

        [Route("b/{key}")]
        public async Task<IActionResult> ShortLinkRedirect(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest();
            }
            var i = await db.ShortLink.Where(a => a.ShortKey.Equals(key)).SingleOrDefaultAsync();
            if (i != null)
            {
                if (i.Type.Equals((int)ShortLinkType.Blog))
                {
                    var b = await db.Blog.SingleOrDefaultAsync(a => a.Id.Equals(i.ItemId));
                    string title = _linkTools.EncodePersianLink(b.Title);
                    return RedirectToAction("BlogDetail", "Home", new { id = b.Id, title });
                }
                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }

        [Route("blog/{p?}")]
        public async Task<IActionResult> Blog(int? p)
        {
            if (p >= 1000)
            {
                var item = await db.Blog.FindAsync(p);
                if (item == null)
                    return NotFound();

                return RedirectToActionPermanent("BlogDetail", new { id = item.Id, title = _linkTools.EncodePersianLink(item.Title) });
            }
            var data = db.Blog.OrderByDescending(a => a.Date);
            var pageNum = p ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BlogSearch(int? page, string key, byte order)
        {
            if (string.IsNullOrWhiteSpace(key))
                return BadRequest("کلید جستجو نباید خالی باشد.");

            var data = db.Blog.Where(a => a.Title.Contains(key));

            if (order.Equals(0))
                data = data.OrderBy(a => a.Date);
            else
                data = data.OrderByDescending(a => a.Date);

            var pageNum = page ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            ViewBag.key = key;
            ViewBag.order = order;

            return PartialView("_Blog");
        }

        [Route("blog/{id}/{title?}")]
        public async Task<IActionResult> BlogDetail(int? id, string title)
        {
            if (!id.HasValue)
                return NotFound();

            var item = await db.Blog.FindAsync(id.Value);

            if (item == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(title))
            {
                return RedirectToActionPermanent("BlogDetail", new { id = item.Id, title = _linkTools.EncodePersianLink(item.Title.ToLower()) });
            }
            else
            {
                var decodedTitle = _linkTools.DecodePersianLink(title).Trim();
                if (decodedTitle != item.Title.ToLower().Trim())
                {
                    return RedirectToActionPermanent("BlogDetail", new { id = item.Id, title = _linkTools.EncodePersianLink(item.Title.ToLower()) });
                }
            }

            if (User.Identity.IsAuthenticated)
            {
                ViewBag.userId = _userManager.GetUserId(User);
                if (!User.Identity.Name.Equals("hossein.babaei.dev@gmail.com"))
                {
                    item.ViewCount += 1;
                    db.Update(item);
                    await db.SaveChangesAsync();
                }
            }
            else
            {
                item.ViewCount += 1;
                db.Update(item);
                await db.SaveChangesAsync();
            }

            var key = await db.ShortLink.SingleAsync(a => a.ItemId.Equals(item.Id) && a.Type.Equals((int)ShortLinkType.Blog));
            ViewData["ShortLink"] = System.Net.WebUtility.UrlEncode($"https://parsmvc.ir/b/{key.ShortKey}");

            return View(item);
        }

        [Route("blog/tag/{id}/{title}/{p?}")]
        public async Task<IActionResult> BlogTags(string id, string title, int? p)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var tag = await db.Tag.SingleOrDefaultAsync(a => a.UniqueName.Equals(id));

            if (tag == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(title))
            {
                return RedirectToActionPermanent("BlogTags", new { id = tag.Id, title = _linkTools.EncodePersianLink(tag.Name.ToLower()) });
            }
            else
            {
                var decodedTitle = _linkTools.DecodePersianLink(title).Trim();
                if (decodedTitle != tag.Name.ToLower().Trim())
                {
                    return RedirectToActionPermanent("BlogTags", new { id = tag.Id, title = _linkTools.EncodePersianLink(tag.Name.ToLower()) });
                }
            }

            var blogIds = await db.BlogPostTags.AsNoTracking().Where(a => a.TagId.Equals(tag.Id)).Select(a => a.PostId).ToListAsync();

            var data = db.Blog.Where(a => blogIds.Contains(a.Id)).OrderByDescending(a => a.Date);
            var pageNum = p ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            ViewBag.tag = tag;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetComments(int id)
        {
            return PartialView("_Comments", await db.Comment.Where(a => a.BlogId.Equals(id) && a.IsConfirmed).ToListAsync());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveComment(Comment c, int? parent)
        {
            if (ModelState.IsValid)
            {
                if (parent.HasValue)
                {
                    if (!await db.Comment.AnyAsync(a => a.BlogId.Equals(c.BlogId) && a.Id.Equals(parent.Value)))
                    {
                        TempData["msg"] = "سیستم هوشمند تشخیص فرم های مخرب، درخواست شما را مخرب شناسایی کرده است. |danger";
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                    c.Parent = parent.Value;
                }
                else
                {
                    c.Parent = 0;
                }
                c.IsConfirmed = false;
                c.UserId = _userManager.GetUserId(User);
                c.Date = DateTime.Now;
                db.Add(c);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "سپاس از زمانی که برای نوشتن دیدگاه خود صرف کرده اید. دیدگاه شما ثبت شد، پس از تایید نمایش داده می شود. |success";
                }
                catch (Exception)
                {
                    TempData["msg"] = "خطای برقراری ارتباط با سرور رخ داده است. لطفا دوباره تلاش کنید. |danger";
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<PartialViewResult> ReplayComment(int id, int blogId)
        {
            ViewBag.blogId = blogId;
            ViewData["CommentDetail"] = await db.Comment.FindAsync(id);

            return PartialView("_ReplayComment");
        }

        [HttpPost]
        public async Task<IActionResult> ReplayComment(Comment c)
        {
            if (ModelState.IsValid)
            {
                c.IsConfirmed = false;
                c.UserId = _userManager.GetUserId(User);
                c.Date = DateTime.Now;
                db.Add(c);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "سپاس از زمانی که برای نوشتن دیدگاه خود صرف کرده اید. دیدگاه شما ثبت شد، پس از تایید نمایش داده می شود. |success";
                }
                catch (Exception)
                {
                    TempData["msg"] = "خطای برقراری ارتباط با سرور رخ داده است. لطفا دوباره تلاش کنید. |danger";
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [Authorize]
        public async Task<JsonResult> CommentAction(int id, int type)
        {
            string msg = "رای شما با موفقیت ثبت شد.";
            string status = "success";

            string userId = _userManager.GetUserId(User);
            if (await db.CommentScore.AnyAsync(a => a.CommentId.Equals(id) && a.UserId.Equals(userId)))
            {
                msg = "شما یک بار به این دیدگاه رای داده اید.";
                status = "danger";
                return Json(new { msg, status });
            }

            var item = new CommentScore
            {
                CommentId = id,
                UserId = userId
            };

            if (type.Equals(1))
                item.Type = true;
            else
                item.Type = false;

            db.Add(item);
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception)
            {
                msg = "خطای برقراری ارتباط با سرور رخ داده است. لطفا دوباره تلاش کنید.";
                status = "danger";
            }

            return Json(new { msg, status });
        }
        
        [HttpGet]
        [Route("contact")]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [Route("contact")]
        [ValidateRecaptcha]
        public async Task<IActionResult> Contact(ContactUs c)
        {
            if (ModelState.IsValid)
            {
                c.CreateDate = DateTime.Now;
                c.Status = false;
                db.ContactUs.Add(c);
                await db.SaveChangesAsync();
                TempData["mail"] = c.Subject;
                TempData["msg"] = "پیام شما با موفقیت ارسال شد. لطفا ایمیل خود را برای دریافت پاسخ بررسی نمائید. |success";
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return RedirectToAction("Contact");
        }

        [Route("about")]
        public ViewResult About()
        {
            return View();
        }

        [Route("site-price")]
        public IActionResult EstimatePrice()
        {
            return View();
        }

        [HttpGet]
        [Route("portfolio")]
        public async Task<IActionResult> Samples()
        {
            ViewBag.PageNumber = 1;
            return View(await db.Samples.Select(a => new HomeSampleVM
                {
                    Banner = a.Banner,
                    Id = a.Id,
                    Route = a.Route,
                    Sort = a.Sort,
                    Subtitle = a.Subtitle,
                    Thumbnail = a.Thumbnail,
                    Title = a.Title,
                    Type = a.Type.Title
                }).OrderBy(a => a.Sort).Take(12).ToListAsync());
        }

        [HttpPost]
        public async Task<PartialViewResult> Samples(int page)
        {
            ViewBag.PageNumber = page;
            return PartialView("_Samples", await db.Samples.Select(a => new HomeSampleVM
                {
                    Banner = a.Banner,
                    Id = a.Id,
                    Route = a.Route,
                    Sort = a.Sort,
                    Subtitle = a.Subtitle,
                    Thumbnail = a.Thumbnail,
                    Title = a.Title,
                    Type = a.Type.Title
                }).OrderBy(a => a.Sort).Skip(12 * (page - 1)).Take(12).ToListAsync());
        }

        [Route("portfolio/detail/{route}")]
        public async Task<IActionResult> SampleDetail(string route)
        {
            if (string.IsNullOrEmpty(route))
            {
                return NotFound();
            }
            var item = await db.Samples.SingleOrDefaultAsync(a => a.Route.Equals(route));
            if (item != null)
            {
                return View(item);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<JsonResult> MailAdmin(string subject, string type)
        {
            string sub = "";
            string body = "";

            switch (type)
            {
                case "contact":
                    sub = "پیام جدید از فرم تماس داری";
                    body = $"یه پیام جدید از فرم تماس پارس ام وی سی برات اومده. موضوعش اینه: {subject}";
                    break;
                case "comment":
                    sub = "کامنت جدید داری";
                    body = $"نظر جدید ثبت شده: {subject}";
                    break;
                default:
                    break;
            }

            await _emailSender.SendEmailAsync("hossein.babaei.dev@gmail.com", sub, body);
            return Json(true);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
