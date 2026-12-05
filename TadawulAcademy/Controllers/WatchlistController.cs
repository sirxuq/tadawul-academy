using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using TadawulAcademy.Data;
using TadawulAcademy.Models;

namespace TadawulAcademy.Controllers
{
    public class WatchlistController : Controller
    {
        private readonly ApplicationDbContext _db;

        public WatchlistController(ApplicationDbContext db)
        {
            _db = db;
        }

        private int UserId
        {
            get { return HttpContext.Session.GetInt32("UserId") ?? 0; }
        }

        // Session check: only a logged-in user may open any Watchlist page
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
            {
                context.Result = RedirectToAction("Login", "Account", new { returnUrl = Request.Path.ToString() });
            }
            base.OnActionExecuting(context);
        }

        // READ: list
        public async Task<IActionResult> Index()
        {
            var items = await _db.WatchItems.Where(w => w.AppUserId == UserId).OrderBy(w => w.Ticker).ToListAsync();
            return View(items);
        }

        // READ: one item
        public async Task<IActionResult> Details(int? id)
        {
            var item = await _db.WatchItems.FirstOrDefaultAsync(w => w.Id == id && w.AppUserId == UserId);
            if (item == null) return NotFound();
            return View(item);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create()
        {
            return View(new WatchItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Ticker,Company,Note")] WatchItem item)
        {
            if (ModelState.IsValid && await _db.WatchItems.AnyAsync(w => w.AppUserId == UserId && w.Ticker == item.Ticker))
            {
                ModelState.AddModelError("Ticker", "This ticker is already in your watchlist.");
            }
            if (!ModelState.IsValid) return View(item);

            item.AppUserId = UserId;
            item.DateAdded = DateTime.Now;
            _db.WatchItems.Add(item);
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // UPDATE
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            var item = await _db.WatchItems.FirstOrDefaultAsync(w => w.Id == id && w.AppUserId == UserId);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ticker,Company,Note")] WatchItem posted)
        {
            var item = await _db.WatchItems.FirstOrDefaultAsync(w => w.Id == id && w.AppUserId == UserId);
            if (item == null) return NotFound();

            if (ModelState.IsValid && await _db.WatchItems.AnyAsync(w => w.AppUserId == UserId && w.Ticker == posted.Ticker && w.Id != id))
            {
                ModelState.AddModelError("Ticker", "This ticker is already in your watchlist.");
            }
            if (!ModelState.IsValid) return View(posted);

            item.Ticker = posted.Ticker;
            item.Company = posted.Company;
            item.Note = posted.Note;
            await _db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            var item = await _db.WatchItems.FirstOrDefaultAsync(w => w.Id == id && w.AppUserId == UserId);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _db.WatchItems.FirstOrDefaultAsync(w => w.Id == id && w.AppUserId == UserId);
            if (item != null)
            {
                _db.WatchItems.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // SEARCH
        public IActionResult SearchForm()
        {
            return View();
        }

        public async Task<IActionResult> ShowSearchResult(string? term)
        {
            term = (term ?? "").Trim();
            ViewBag.Term = term;
            var found = await _db.WatchItems
                .Where(w => w.AppUserId == UserId && (w.Ticker.Contains(term) || w.Company.Contains(term)))
                .OrderBy(w => w.Ticker).ToListAsync();
            return View(found);
        }
    }
}
