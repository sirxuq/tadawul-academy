using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TadawulAcademy.Models;

namespace TadawulAcademy.Controllers
{
    public class HomeController : Controller
    {
        // Session: count the pages viewed in this visit
        private void CountVisit()
        {
            var views = HttpContext.Session.GetInt32("PageViews") ?? 0;
            HttpContext.Session.SetInt32("PageViews", views + 1);
        }

        public IActionResult Index()
        {
            CountVisit();

            // Cookie: read the last visit, then save the new one
            ViewBag.LastVisit = Request.Cookies["LastVisit"];
            var options = new CookieOptions();
            options.Expires = DateTimeOffset.Now.AddDays(30);
            options.HttpOnly = true;
            options.IsEssential = true;
            Response.Cookies.Append("LastVisit", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), options);
            return View();
        }

        public IActionResult Learn()
        {
            CountVisit();
            return View();
        }

        public IActionResult Market()
        {
            CountVisit();
            return View();
        }

        public IActionResult About()
        {
            CountVisit();
            return View();
        }

        // Cookie: save the chosen text size
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetTextSize(string size)
        {
            if (size == "small" || size == "normal" || size == "large")
            {
                var options = new CookieOptions();
                options.Expires = DateTimeOffset.Now.AddDays(30);
                options.HttpOnly = true;
                options.IsEssential = true;
                Response.Cookies.Append("TextSize", size, options);
            }
            return RedirectToAction("Learn");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
