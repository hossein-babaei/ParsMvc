using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Helpers;
using MD.PersianDateTime.Standard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PMVC.Data;
using PMVC.Models;
using PMVC.Models.ViewModels;
using ResizeImageASPNETCore;
using X.PagedList;

namespace PMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ILinkTools _linkTools;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpContextAccessor _httpContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(
            ApplicationDbContext context,
            ILinkTools linkTools,
            IEmailSender emailSender,
            IWebHostEnvironment environment,
            IHttpContextAccessor accessor,
            UserManager<ApplicationUser> userManager)
        {
            db = context;
            _linkTools = linkTools;
            _emailSender = emailSender;
            _environment = environment;
            _httpContext = accessor;
            _userManager = userManager;
        }

        [HttpPost]
        public ActionResult CkEditor(IFormFile upload, string CKEditorFuncNum, string CKEditor, string langCode)
        {
            if (upload.Length <= 0) return null;

            if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\upload")))
            {
                Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\upload"));
            }

            string name = Path.GetRandomFileName();
            string ext = Path.GetExtension(upload.FileName).ToLower();

            var fileName = name + ext;
            var path = Path.Combine(_environment.WebRootPath, "img\\upload", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                upload.CopyTo(stream);
            }
            //-saving to database
            var uf = new UploadedFiles
            {
                Name = name,
                Type = ext
            };
            db.UploadedFiles.Add(uf);
            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateException)
            {
                System.IO.File.Delete(path);
                return StatusCode(404);
            }
            //-
            var url = $"{"/img/upload/"}{fileName}";

            return Json(new { uploaded = true, url });
        }


        public IActionResult Index()
        {
            string ip = _httpContext.HttpContext?.Connection?.RemoteIpAddress?.ToString();
            ViewData["ip"] = ip;
            return View();
        }

        [HttpPost]
        [ResponseCache(Duration = 60)]
        public async Task<JsonResult> AdminNotifications()
        {
            int contacts = await db.ContactUs.AsNoTracking().Where(a => !a.Status).CountAsync();

            int sum = contacts;
            return Json(new { contacts, sum });
        }

        [Route("{controller:slugify}/{action:slugify}/{color}")]
        public async Task<IActionResult> ChangeTheme(string color)
        {
            string userId = _userManager.GetUserId(User);
            var theme = await db.AdminTheme.SingleOrDefaultAsync(a => a.UserId.Equals(userId));
            if (theme != null)
            {
                theme.Theme = color;
                db.Update(theme);
            }
            else
            {
                db.Add(new AdminTheme
                {
                    Theme = color,
                    UserId = userId
                });
            }

            HttpContext.Request.Cookies.TryGetValue("parsmvcTheme", out string cookie);
            if (!string.IsNullOrWhiteSpace(cookie))
            {
                if (HttpContext.Request.Cookies.ContainsKey("parsmvcTheme"))
                {
                    HttpContext.Response.Cookies.Delete("parsmvcTheme");
                }
            }
            HttpContext.Response.Cookies.Append("parsmvcTheme", color, new CookieOptions
            {
                IsEssential = true,
                Expires = DateTimeOffset.Now.AddYears(1),
                HttpOnly = true,
                Path = HttpContext.Request.PathBase.HasValue ? HttpContext.Request.PathBase.ToString() : "/",
                Secure = HttpContext.Request.IsHttps
            });
            await db.SaveChangesAsync();
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [Route("{controller:slugify}/{action:slugify}/{parent?}")]
        public async Task<IActionResult> Service(int? parent)
        {
            if (parent.HasValue && parent.Value > 0)
            {
                var parentDetail = await db.Services.FindAsync(parent);
                ViewData["parentName"] = parentDetail.Title;
                ViewData["parent"] = parent.Value;
                var data = await db.Services.AsNoTracking().Where(a => a.ParentId.Equals(parent)).OrderBy(a => a.Id).ToListAsync();
                return View(data);
            }
            else
            {
                ViewData["parent"] = 0;
                var data = await db.Services.AsNoTracking().Where(a => a.ParentId == 0).OrderBy(a => a.Id).ToListAsync();
                return View(data);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Service([Bind("Title,Introduction,ParentId")]Services s)
        {
            if (ModelState.IsValid)
            {
                db.Services.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات با موفقیت انجام شد. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = e.Message + " |danger";
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public IActionResult ServiceInfo(int id)
        {
            return PartialView("~/Views/Admin/Edit/Service.cshtml", db.Services.AsNoTracking().SingleOrDefault(a => a.Id.Equals(id)));
        }

        [HttpPost]
        public async Task<IActionResult> EditService(Services s)
        {
            if (ModelState.IsValid)
            {
                var ss = await db.Services.FindAsync(s.Id);
                ss.Title = s.Title;
                ss.Introduction = s.Introduction;
                db.Services.Update(ss);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات با موفقیت انجام شد. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = e.Message + " |danger";
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [Route("{controller:slugify}/{action:slugify}/{parent?}")]
        public async Task<IActionResult> Attribute(int? parent)
        {
            if (parent.HasValue && parent.Value > 0)
            {
                var parentDetail = await db.ServicesAttr.FindAsync(parent);
                ViewData["parentName"] = parentDetail.Title;
                ViewData["parent"] = parent.Value;
                var data = await db.ServicesAttr.AsNoTracking().Where(a => a.ParentId.Equals(parent)).OrderBy(a => a.Id).ToListAsync();
                return View(data);
            }
            else
            {
                ViewData["parent"] = 0;
                var data = await db.ServicesAttr.AsNoTracking().Where(a => a.ParentId == 0).OrderBy(a => a.Id).ToListAsync();
                return View(data);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Attribute([Bind("Title,IsDefault,ParentId")]ServicesAttr s)
        {
            if (ModelState.IsValid)
            {
                db.ServicesAttr.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات با موفقیت انجام شد. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = e.Message + " |danger";
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public IActionResult AttributeInfo(int id)
        {
            return PartialView("~/Views/Admin/Edit/Attribute.cshtml", db.ServicesAttr.AsNoTracking().SingleOrDefault(a => a.Id.Equals(id)));
        }

        [HttpPost]
        public async Task<IActionResult> EditAttribute(ServicesAttr s)
        {
            if (ModelState.IsValid)
            {
                var ss = await db.ServicesAttr.FindAsync(s.Id);
                if (ss != null)
                {
                    ss.IsDefault = s.IsDefault;
                    ss.Title = s.Title;
                    db.ServicesAttr.Update(ss);
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["msg"] = "عملیات با موفقیت انجام شد. |success";
                    }
                    catch (Exception e)
                    {
                        TempData["msg"] = e.Message + " |danger";
                    }
                }
            }
            else
            {
                TempData["msg"] = "اطلاعات را بررسی و با دقت بیشتر وارد کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public IActionResult ServiceAttrPrice(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Contact(int? pageNumber)
        {
            var data = db.ContactUs.OrderByDescending(a => a.CreateDate);
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpPost]
        public JsonResult ChangeContactStatus(int id)
        {
            var i = db.ContactUs.Find(id);
            i.Status = true;
            db.ContactUs.Update(i);
            try
            {
                db.SaveChanges();
                return Json(true);
            }
            catch (Exception)
            {
                return Json(false);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var i = await db.ContactUs.FindAsync(id);
            if (i != null)
            {
                db.ContactUs.Remove(i);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات با موفقیت انجام شد. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = e.Message + " |danger";
                }
            }
            return RedirectToAction("Contact");
        }

        [HttpGet]
        public async Task<IActionResult> Blog(int? pageNumber)
        {
            var data = db.Blog.OrderByDescending(a => a.Date);
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateBlog()
        {
            ViewData["tags"] = await db.Tag.AsNoTracking().ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateBlog(Blog b, string rawDate, int[] tags, IFormFile picture)
        {
            if (ModelState.IsValid)
            {
                if (picture != null)
                {
                    if (picture.Length <= 512000)
                    {
                        if (picture.ContentType == "image/jpeg" || picture.ContentType == "image/png")
                        {
                            var fileName = Path.GetRandomFileName() + Path.GetExtension(picture.FileName).ToLower();
                            var path = Path.Combine(_environment.WebRootPath, "img\\blog", fileName);
                            using (var stream = new FileStream(path, FileMode.Create))
                            {
                                await picture.CopyToAsync(stream);
                            }

                            using (Image img = Image.FromStream(picture.OpenReadStream()))
                            {
                                var x = img.Resize(375, 250, true);
                                var pathSm = Path.Combine(_environment.WebRootPath, "img\\blog", "md-" + fileName);
                                x.Save(pathSm);
                            }

                            using (Image img = Image.FromStream(picture.OpenReadStream()))
                            {
                                var x = img.Resize(90, 60, true);
                                var pathSm = Path.Combine(_environment.WebRootPath, "img\\blog", "sm-" + fileName);
                                x.Save(pathSm);
                            }

                            b.Image = fileName;

                            var dateTime = rawDate.Split(' ');
                            var date = dateTime[0];
                            var time = dateTime[1];
                            var Date = date.PersianToEnglish().Split('/');
                            var Time = time.PersianToEnglish().Split(':');
                            b.Date = new PersianDateTime(Convert.ToInt32(Date[0]), Convert.ToInt32(Date[1]), Convert.ToInt32(Date[2]), Convert.ToInt32(Time[0]), Convert.ToInt32(Time[1]), Convert.ToInt32(Time[2])).ToDateTime();
                            b.WriterId = _userManager.GetUserId(User);
                            db.Add(b);
                            try
                            {
                                await db.SaveChangesAsync();

                                string shortLink = _linkTools.GenerateShortLink(5, ShortLinkType.Blog);
                                db.ShortLink.Add(new ShortLink
                                {
                                    ItemId = b.Id,
                                    ShortKey = shortLink,
                                    Type = (int)ShortLinkType.Blog
                                });

                                if (tags.Length > 0)
                                {
                                    foreach (var item in tags)
                                    {
                                        db.BlogPostTags.Add(new BlogPostTags
                                        {
                                            PostId = b.Id,
                                            TagId = item
                                        });
                                    }
                                }

                                await db.SaveChangesAsync();

                                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                            }
                            catch (Exception e)
                            {
                                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                            }
                        }
                        else
                        {
                            TempData["msg"] = "لطفا از فرمت jpg  یا png استفاده کنید |danger";
                        }
                    }
                    else
                    {
                        TempData["msg"] = "حجم تصویر بیشتر از 512 کیلوبایت است |danger";
                    }
                }
                else
                {
                    TempData["msg"] = "لطفا یک تصویر انتخاب کنید. |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا مقادیر فرم را بررسی و دوباره ارسال کنید. |danger";
            }
            return RedirectToAction("Blog");
        }

        [HttpGet]
        public async Task<IActionResult> EditBlog(int? id)
        {
            if (!id.HasValue)
            {
                return NotFound();
            }
            var item = await db.Blog.FindAsync(id.Value);
            var currentTags = await db.BlogPostTags.AsNoTracking().Where(a => a.PostId.Equals(id.Value)).Select(a => a.TagId).ToListAsync();
            ViewData["currentTags"] = await db.Tag.AsNoTracking().Where(a => currentTags.Contains(a.Id)).Select(a => a.Id).ToListAsync();
            ViewData["tags"] = await db.Tag.AsNoTracking().ToListAsync();
            return View(item);
        }

        [HttpPost]
        public async Task<IActionResult> EditBlog(Blog b, string rawDate, int[] tags, IFormFile picture)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrWhiteSpace(rawDate))
                {
                    var dateTime = rawDate.Split(' ');
                    var date = dateTime[0];
                    var time = dateTime[1];
                    var Date = date.PersianToEnglish().Split('/');
                    var Time = time.PersianToEnglish().Split(':');
                    b.Date = new PersianDateTime(Convert.ToInt32(Date[0]), Convert.ToInt32(Date[1]), Convert.ToInt32(Date[2]), Convert.ToInt32(Time[0]), Convert.ToInt32(Time[1]), Convert.ToInt32(Time[2])).ToDateTime();
                }

                var currentTags = await db.BlogPostTags.Where(a => a.PostId.Equals(b.Id)).ToListAsync();
                if (currentTags.Count > 0)
                {
                    db.BlogPostTags.RemoveRange(currentTags.AsEnumerable());
                }
                if (tags.Length > 0)
                {
                    foreach (var item in tags)
                    {
                        db.BlogPostTags.Add(new BlogPostTags
                        {
                            PostId = b.Id,
                            TagId = item
                        });
                    }
                }
                if (picture != null)
                {
                    if (picture.Length <= 512000)
                    {
                        if (picture.ContentType == "image/jpeg" || picture.ContentType == "image/png")
                        {
                            var oldPic = Path.Combine(_environment.WebRootPath, "img\\blog", b.Image);

                            string name = Path.GetRandomFileName();
                            string ext = Path.GetExtension(picture.FileName).ToLower();
                            var fileName = name + ext;
                            var path = Path.Combine(_environment.WebRootPath, "img\\blog", fileName);
                            using (var stream = new FileStream(path, FileMode.Create))
                            {
                                await picture.CopyToAsync(stream);
                            }

                            using (Image img = Image.FromStream(picture.OpenReadStream()))
                            {
                                var x = img.Resize(375, 250, true);
                                var pathSm = Path.Combine(_environment.WebRootPath, "img\\blog", "md-" + fileName);
                                x.Save(pathSm);
                            }

                            using (Image img = Image.FromStream(picture.OpenReadStream()))
                            {
                                var x = img.Resize(90, 60, true);
                                var pathSm = Path.Combine(_environment.WebRootPath, "img\\blog", "sm-" + fileName);
                                x.Save(pathSm);
                            }

                            b.Image = fileName;
                            db.Update(b);
                            try
                            {
                                await db.SaveChangesAsync();
                                if (System.IO.File.Exists(oldPic))
                                {
                                    try
                                    {
                                        System.IO.File.Delete(oldPic);
                                    }
                                    catch (Exception e)
                                    {
                                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                                        return RedirectToAction("Blog");
                                    }
                                }
                                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                            }
                            catch (Exception e)
                            {
                                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                            }
                        }
                        else
                        {
                            TempData["msg"] = "لطفا از فرمت jpg  یا png استفاده کنید |danger";
                        }
                    }
                    else
                    {
                        TempData["msg"] = "حجم تصویر بیشتر از 512 کیلوبایت است |danger";
                    }
                }
                else
                {
                    db.Update(b);
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                    }
                    catch (Exception e)
                    {
                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                    }
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا مقادیر فرم را بررسی و دوباره ارسال کنید. |danger";
            }
            return RedirectToAction("Blog");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBlog(int id)
        {
            var i = await db.Blog.FindAsync(id);
            if (i != null)
            {
                var path = Path.Combine(_environment.WebRootPath, "img\\blog", i.Image);
                var pathMd = Path.Combine(_environment.WebRootPath, "img\\blog", "md-" + i.Image);
                var pathSm = Path.Combine(_environment.WebRootPath, "img\\blog", "sm-" + i.Image);

                db.RemoveRange(i.Comment.AsEnumerable());
                db.Remove(i);
                try
                {
                    System.IO.File.Delete(path);
                    System.IO.File.Delete(pathMd);
                    System.IO.File.Delete(pathSm);

                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> Tag(int? pageNumber)
        {
            var data = db.Tag.AsNoTracking();
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await data.OrderByDescending(a => a.Id).ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Tag(Tag t)
        {
            if (ModelState.IsValid)
            {
                int c = db.Tag.Where(a => a.UniqueName.Equals(t.UniqueName)).Count();
                if (c > 0)
                {
                    TempData["msg"] = "این عنوان مسیر از قبل ثبت شده است. لطفا قبل از ارسال با استفاده ار دکمه قرمز رنگ بررسی نمایید. |danger";
                }
                else
                {
                    await db.Tag.AddAsync(t);
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                    }
                    catch (DbUpdateException e)
                    {
                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                    }
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return RedirectToAction("Tag");
        }

        [HttpPost]
        public JsonResult TagDuplicate(string value)
        {
            string msg = "";
            string status = "";
            if (string.IsNullOrWhiteSpace(value))
            {
                msg = "لطفا عنوان مسیر را تایپ نمائید.";
                status = "danger";
            }
            else
            {
                int c = db.Tag.AsNoTracking().Where(a => a.UniqueName.Equals(value)).Count();
                if (c > 0)
                {
                    msg = "این عنوان مسیر از قبل ثبت شده است.";
                    status = "danger";
                }
                else
                {
                    msg = "این عنوان مسیر از قبل ثبت نشده است و می توانید آن را ثبت نمائید.";
                    status = "success";
                }
            }
            return Json(new { msg, status });
        }

        [HttpPost]
        public IActionResult TagInfo(int id)
        {
            return PartialView("~/Views/Admin/Edit/Tag.cshtml", db.Tag.AsNoTracking().SingleOrDefault(a => a.Id.Equals(id)));
        }

        [HttpPost]
        public async Task<IActionResult> EditTag(Tag t)
        {
            if (ModelState.IsValid)
            {
                int c = db.Tag.Where(a => a.UniqueName.Equals(t.UniqueName) && a.Id != t.Id).Count();
                if (c > 0)
                {
                    TempData["msg"] = "این عنوان مسیر از قبل ثبت شده است. لطفا قبل از ارسال با استفاده ار دکمه قرمز رنگ بررسی نمایید. |danger";
                }
                else
                {
                    var tag = await db.Tag.FindAsync(t.Id);
                    tag.Name = t.Name;
                    tag.UniqueName = t.UniqueName;
                    db.Tag.Update(tag);
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                    }
                    catch (DbUpdateException e)
                    {
                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                    }
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return RedirectToAction("Tag");
        }

        [HttpPost]
        public IActionResult DeleteTag(int id)
        {
            var t = db.Tag.Find(id);
            db.Tag.Remove(t);
            try
            {
                db.SaveChanges();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (DbUpdateException e)
            {
                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
            }
            return RedirectToAction("Tag");
        }

        [HttpGet]
        public async Task<IActionResult> Comment(int? pageNumber)
        {
            var data = (from a in db.Comment
                        join b in db.ApplicationUser on a.UserId equals b.Id
                        select new CommentAdminVM
                        {
                            Comment = a,
                            WriterName = b.Firstname + " " + b.Lastname,
                            Email = b.Email
                        }).OrderByDescending(a => a.Comment.Date);
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CommentDetail(int id)
        {
            var data = await db.Comment.FindAsync(id);
            return PartialView("_CommentDetail", data);
        }

        [HttpPost]
        public async Task<IActionResult> Comment(Comment i)
        {
            var c = await db.Comment.FindAsync(i.Id);
            if (c != null)
            {
                c.IsConfirmed = i.IsConfirmed;
                c.Text = i.Text;
                db.Update(c);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteComment(int id)
        {
            var i = await db.Comment.FindAsync(id);
            if (i != null)
            {
                db.Comment.Remove(i);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> Faq()
        {
            return View(await db.Faq.OrderBy(a => a.Sort).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Faq(Faq f)
        {
            if (ModelState.IsValid)
            {
                db.Faq.Add(f);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> FaqDetail(short id)
        {
            return PartialView("~/Views/Admin/Edit/Faq.cshtml", await db.Faq.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditFaq(Faq f)
        {
            if (ModelState.IsValid)
            {
                db.Update(f);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFaq(short id)
        {
            try
            {
                db.Remove(await db.Faq.FindAsync(id));
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (Exception e)
            {
                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> SampleType()
        {
            return View(await db.SampleType.OrderBy(a => a.Id).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> SampleType(SampleType s)
        {
            if (ModelState.IsValid)
            {
                db.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> SampleTypeDetail(short id)
        {
            return PartialView("~/Views/Admin/Edit/SampleType.cshtml", await db.SampleType.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditSampleType(SampleType s)
        {
            if (ModelState.IsValid)
            {
                var item = await db.SampleType.FindAsync(s.Id);
                item.Title = s.Title;
                db.Update(item);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> Samples(int? pageNumber)
        {
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await db.Samples.OrderBy(a => a.Sort).ToPagedListAsync(pageNum, 10);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> CreateSample()
        {
            ViewData["types"] = await db.SampleType.AsNoTracking().OrderBy(a => a.Title).ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateSample(Samples s, IFormFile thumbImage, IFormFile bannerImage)
        {
            if (ModelState.IsValid)
            {
                if (await db.Samples.AnyAsync(a => a.Sort.Equals(s.Sort)))
                {
                    TempData["msg"] = $"نمونه کار با ترتیب شماره '{s.Sort}' از قبل ثبت شده و تکراری است. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                
                if (await db.Samples.AnyAsync(a => a.Route.Equals(s.Route)))
                {
                    TempData["msg"] = $"نمونه کار با مسیر اختصاصی '{s.Route}' از قبل ثبت شده و تکراری است. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                if (thumbImage == null || bannerImage == null)
                {
                    TempData["msg"] = $"تصاویر مورد نیاز را انتخاب نمائید. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                s.Id = Guid.NewGuid().ToString();

                string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + s.Id);
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                string name = s.Title.ToLower().Replace(' ', '-');

                string thumbExt = Path.GetExtension(thumbImage.FileName).ToLower();
                var thumbName = name + "-" + Path.GetRandomFileName().Substring(0, 3) + thumbExt;
                using (var stream = new FileStream(Path.Combine(path, thumbName), FileMode.Create))
                {
                    await thumbImage.CopyToAsync(stream);
                }
                s.Thumbnail = thumbName;

                string bannerExt = Path.GetExtension(bannerImage.FileName).ToLower();
                var bannerName = name + "-" + Path.GetRandomFileName().Substring(0, 3) + bannerExt;
                using (var stream = new FileStream(Path.Combine(path, bannerName), FileMode.Create))
                {
                    await bannerImage.CopyToAsync(stream);
                }
                s.Banner = bannerName;

                db.Add(s);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> EditSample(string id)
        {
            ViewData["types"] = await db.SampleType.AsNoTracking().OrderBy(a => a.Title).ToListAsync();
            return View(await db.Samples.FindAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> EditSample(Samples s, IFormFile thumbImage, IFormFile bannerImage)
        {
            if (ModelState.IsValid)
            {
                if (await db.Samples.AnyAsync(a => a.Sort.Equals(s.Sort) && !a.Id.Equals(s.Id)))
                {
                    TempData["msg"] = $"نمونه کار با ترتیب شماره '{s.Sort}' از قبل ثبت شده و تکراری است. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }
                if (await db.Samples.AnyAsync(a => a.Route.Equals(s.Route) && !a.Id.Equals(s.Id)))
                {
                    TempData["msg"] = $"نمونه کار با مسیر اختصاصی '{s.Route}' از قبل ثبت شده و تکراری است. |danger";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var item = await db.Samples.FindAsync(s.Id);

                if (thumbImage != null)
                {
                    string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + s.Id);
                    try
                    {
                        System.IO.File.Delete(Path.Combine(path, s.Thumbnail));
                    }
                    catch (Exception e)
                    {
                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message}. Details: {e.InnerException.Message} |danger";
                        return Redirect(Request.Headers["Referer"].ToString());
                    }
                    string name = s.Title.ToLower().Replace(' ', '-');

                    string thumbExt = Path.GetExtension(thumbImage.FileName).ToLower();
                    var thumbName = name + "-" + Path.GetRandomFileName().Substring(0, 3) + thumbExt;
                    using (var stream = new FileStream(Path.Combine(path, thumbName), FileMode.Create))
                    {
                        await thumbImage.CopyToAsync(stream);
                    }
                    item.Thumbnail = thumbName;
                }
                else
                {
                    if (item.Title != s.Title)
                    {
                        string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + s.Id, s.Thumbnail);

                        string name = s.Title.ToLower().Replace(' ', '-') + "-" + Path.GetRandomFileName().Substring(0, 3);
                        string ext = Path.GetExtension(path).ToLower();
                        var fileName = name + ext;
                        var newPath = Path.Combine(_environment.WebRootPath, "img\\product\\" + s.Id, fileName);

                        try
                        {
                            System.IO.File.Move(path, newPath);

                            item.Thumbnail = fileName;
                            item.Title = s.Title;
                            db.Update(item);
                            await db.SaveChangesAsync();
                        }
                        catch (Exception e)
                        {
                            TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message}. Details: {e.InnerException.Message} |danger";
                            return Redirect(Request.Headers["Referer"].ToString());
                        }

                    }
                }

                if (bannerImage != null)
                {
                    string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + s.Id);
                    try
                    {
                        System.IO.File.Delete(Path.Combine(path, s.Banner));
                    }
                    catch (Exception e)
                    {
                        TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                        throw;
                    }
                    string name = s.Title.ToLower().Replace(' ', '-');

                    string bannerExt = Path.GetExtension(bannerImage.FileName).ToLower();
                    var bannerName = name + "-" + Path.GetRandomFileName().Substring(0, 3) + bannerExt;
                    using (var stream = new FileStream(Path.Combine(path, bannerName), FileMode.Create))
                    {
                        await bannerImage.CopyToAsync(stream);
                    }
                    item.Banner = bannerName;
                }
                else
                {
                    if (item.Title != s.Title)
                    {
                        string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + s.Id, s.Banner);

                        string name = s.Title.ToLower().Replace(' ', '-') + "-" + Path.GetRandomFileName().Substring(0, 3);
                        string ext = Path.GetExtension(path).ToLower();
                        var fileName = name + ext;
                        var newPath = Path.Combine(_environment.WebRootPath, "img\\product\\" + s.Id, fileName);

                        try
                        {
                            System.IO.File.Move(path, newPath);

                            item.Banner = fileName;
                            item.Title = s.Title;
                            db.Update(item);
                            await db.SaveChangesAsync();
                        }
                        catch (Exception e)
                        {
                            TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message}. Details: {e.InnerException.Message} |danger";
                            return Redirect(Request.Headers["Referer"].ToString());
                        }

                    }
                }

                item.JobTime = s.JobTime;
                item.DesignerName = s.DesignerName;
                item.CustomerName = s.CustomerName;
                item.ProjectDescription = s.ProjectDescription;
                item.Route = s.Route;
                item.Sort = s.Sort;
                item.Subtitle = s.Subtitle;
                item.TypeId = s.TypeId;
                item.Title = s.Title;
                item.Skills = s.Skills;
                db.Update(item);
                try
                {
                    await db.SaveChangesAsync();
                    TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. جزئیات: خطای اعتبار سنجی فرم رخ داده است؛ لطفا فرم را بررسی کنید. |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSample(string id)
        {
            try
            {
                var item = await db.Samples.FindAsync(id);
                string path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + id);
                try
                {
                    System.IO.File.Delete(Path.Combine(path, item.Thumbnail));
                    System.IO.File.Delete(Path.Combine(path, item.Banner));
                    if (item.SampleGallery.Count > 0)
                    {
                        foreach (var gallery in item.SampleGallery)
                        {
                            System.IO.File.Delete(Path.Combine(path, gallery.ImageName));
                        }
                    }
                }
                catch (Exception e)
                {
                    string err = $"عملیات با خطا مواجه شد. جزئیات: {e.Message}. ";

                    if (e.InnerException != null)
                        err += $"Details: {e.InnerException.Message} ";
                    err += "|danger";
                    TempData["msg"] = err;

                    return Redirect(Request.Headers["Referer"].ToString());
                }
                db.Remove(item);
                await db.SaveChangesAsync();
                TempData["msg"] = "عملیات موفقیت آمیز بود. |success";
            }
            catch (Exception e)
            {
                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        public async Task<IActionResult> SampleGallery(string id)
        {
            ViewData["sample"] = await db.Samples.FindAsync(id);
            return View(await db.SampleGallery.Where(a => a.SampleId.Equals(id)).ToListAsync());
        }

        [HttpPost]
        public async Task<JsonResult> UploadSampleGallery(List<IFormFile> images, string sampleId)
        {
            if (images != null)
            {
                if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\sample\\" + sampleId)))
                {
                    Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\sample\\" + sampleId));
                }

                foreach (var image in images)
                {
                    string name = Path.GetRandomFileName();
                    string ext = Path.GetExtension(image.FileName).ToLower();

                    var fileName = name + ext;
                    var path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + sampleId, fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    using (Image img = Image.FromStream(image.OpenReadStream()))
                    {
                        var x = img.Resize(600, 600, false);
                        var pathSm = Path.Combine(_environment.WebRootPath, "img\\sample\\" + sampleId, "sm-" + fileName);
                        x.Save(pathSm);
                    }

                    db.Add(new SampleGallery
                    {
                        ImageName = fileName,
                        SampleId = sampleId
                    });

                    try
                    {
                        await db.SaveChangesAsync();
                    }
                    catch (DbUpdateException)
                    {
                        return Json(false);
                    }
                }
                return Json(true);
            }
            else
            {
                return Json(false);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RemoveSamplePicture(int id)
        {
            var gallery = await db.SampleGallery.FindAsync(id);
            var path = Path.Combine(_environment.WebRootPath, "img\\sample\\" + gallery.SampleId);
            if (System.IO.File.Exists(Path.Combine(path, gallery.ImageName)))
            {
                try
                {
                    System.IO.File.Delete(Path.Combine(path, gallery.ImageName));
                    if (System.IO.File.Exists(Path.Combine(path, "sm-" + gallery.ImageName)))
                    {
                        System.IO.File.Delete(Path.Combine(path, "sm-" + gallery.ImageName));
                    }

                    db.Remove(gallery);
                    try
                    {
                        await db.SaveChangesAsync();
                        TempData["msg"] = "تصویر با موفقیت حذف شد. |success";
                    }
                    catch (DbUpdateException e)
                    {
                        TempData["msg"] = $"خطای سرور {e.Message} |danger";
                    }
                }
                catch (Exception e)
                {
                    TempData["msg"] = $"خطای سرور {e.Message} |danger";
                }
            }
            else
            {
                TempData["msg"] = "تصویر پیدا نشد! |danger";
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> Gallery(int? pageNumber)
        {
            var data = db.UploadedFiles.AsNoTracking().OrderByDescending(a => a.Id);
            var pageNum = pageNumber ?? 1;
            var onePageOfData = await data.ToPagedListAsync(pageNum, 24);
            ViewBag.data = onePageOfData;
            return View();
        }

        [HttpPost]
        public async Task<JsonResult> Gallery(List<IFormFile> images)
        {
            if (images == null)
            {
                return Json(false);
            }
            var validTypes = new string[] { "image/jpeg", "image/png", "image/gif" };
            foreach (var img in images)
            {
                if (validTypes.Contains(img.ContentType))
                {
                    if (!Directory.Exists(Path.Combine(_environment.WebRootPath, "img\\upload")))
                    {
                        Directory.CreateDirectory(Path.Combine(_environment.WebRootPath, "img\\upload"));
                    }

                    string name = Path.GetRandomFileName();
                    string ext = Path.GetExtension(img.FileName).ToLower();
                    var fileName = name + ext;
                    var path = Path.Combine(_environment.WebRootPath, "img\\upload", fileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await img.CopyToAsync(stream);
                    }
                    var up = new UploadedFiles
                    {
                        Name = name,
                        Type = ext
                    };
                    await db.UploadedFiles.AddAsync(up);
                }
                else
                {
                    TempData["msg"] = $"فرمت فایل {img.FileName} مجاز نیست. |danger";
                }
            }
            try
            {
                await db.SaveChangesAsync();
            }
            catch (Exception e)
            {
                TempData["msg"] = $"عملیات با خطا مواجه شد. جزئیات: {e.Message} |danger";
                return Json(false);
            }
            return Json(true);
        }

        [HttpPost]
        public JsonResult DeleteUploadedFile(int id)
        {
            var up = db.UploadedFiles.Find(id);
            string msg;
            string status;
            if (up != null)
            {
                string path = Path.Combine(_environment.WebRootPath, "img\\upload", up.Name + "" + up.Type);
                if (System.IO.File.Exists(path))
                {
                    try
                    {
                        System.IO.File.Delete(path);
                    }
                    catch (Exception e)
                    {
                        msg = e.Message;
                        status = "danger";
                        return Json(new { msg, status });
                    }
                }
                db.UploadedFiles.Remove(up);
                try
                {
                    db.SaveChanges();
                    msg = "تصویر با موفقیت حذف شد.";
                    status = "success";
                }
                catch (Exception e)
                {
                    msg = e.Message;
                    status = "danger";
                }
            }
            else
            {
                msg = "تصویر پیدا نشد!";
                status = "danger";
            }
            return Json(new { msg, status });
        }

        [HttpPost]
        public ActionResult ResizeImage(IFormFile img, int? width, int? height, bool? force, bool? isDownload)
        {
            if (img == null || !width.HasValue || !height.HasValue || !force.HasValue || !isDownload.HasValue)
            {
                TempData["msg"] = "عملیات با خطا مواجه شد. لطفا مقادیر فرم را بررسی و دوباره ارسال کنید. |danger";
                return Redirect(Request.Headers["Referer"].ToString());
            }
            using (Image i = Image.FromStream(img.OpenReadStream()))
            {
                string format = img.ContentType;
                if (isDownload.Value)
                    return File(i.Resize(width.Value, height.Value, force.Value).ToByteArray(format), format, "resized-" + img.FileName);
                else
                    return File(i.Resize(width.Value, height.Value, force.Value).ToByteArray(format), format);
            }
        }
    }
}