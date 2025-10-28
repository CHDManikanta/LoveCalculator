using LoveCalculator.Data;
using LoveCalculator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoveCalculator.Controllers
{
    public class HistoryController : Controller
    {
        private readonly LoveDbContext _db;
        public HistoryController(LoveDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index(string? q, string sort = "date_desc", int page = 1)
        {
            const int PageSize = 10;

            var query = _db.LoveResults.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(r => r.Me.Contains(q) || r.BoyfriendOrGirlfriend.Contains(q));
            }

            query = sort switch
            {
                "date_asc" => query.OrderBy(r => r.CalculatedAt),
                "score_desc" => query.OrderByDescending(r => r.Score),
                "score_asc" => query.OrderBy(r => r.Score),
                _ => query.OrderByDescending(r => r.CalculatedAt),
            };

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            var vm = new HistoryViewModel
            {
                Results = items,
                Page = page,
                PageSize = PageSize,
                Total = total,
                Query = q,
                Sort = sort
            };

            return View(vm);
        }
    }

    public class HistoryViewModel
    {
        public List<LoveResult> Results { get; set; } = new List<LoveResult>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int Total { get; set; }
        public string? Query { get; set; }
        public string Sort { get; set; } = "date_desc";
    }
}
