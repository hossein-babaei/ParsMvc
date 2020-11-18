using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PMVC.Controllers
{
    public class ErrorController : Controller
    {
        [Route("error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            ViewBag.Path = statusCodeResult.OriginalPath;
            ViewBag.QS = statusCodeResult.OriginalQueryString;
            ViewBag.Code = statusCode;

            ViewBag.Message = statusCode switch
            {
                404 => "صفحه ای که شما به دنبال آن می گردید، پیدا نشد.",
                502 => "درخواست ارسالی شما به سرور نا معتبر است.",
                400 => "درخواست ارسالی شما به سرور نا معتبر است.",
                _ => $"خطا با کد {statusCode} رخ داده است.",
            };
            return View("CustomError");
        }
    }
}
